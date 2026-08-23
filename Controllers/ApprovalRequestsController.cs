using System.Security.Claims;
using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EWorkflow.Controllers;

// 貼在整個 class 上面的 [Authorize] 會套用到裡面每一個 action,
// 不用每個方法都各貼一次——沒登入的人連 Index/Create 都進不來。
[Authorize]
public class ApprovalRequestsController : Controller
{
    private readonly AppDbContext _db;

    public ApprovalRequestsController(AppDbContext db)
    {
        _db = db;
    }

    // 我送出過的申請列表,只顯示自己的,不會撈到別人的申請。
    public async Task<IActionResult> Index()
    {
        var requesterId = await GetCurrentUserIdOrSignOutAsync();
        if (requesterId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var requests = await _db.ApprovalRequests
            .Where(r => r.RequesterId == requesterId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateApprovalRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateApprovalRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var requesterId = await GetCurrentUserIdOrSignOutAsync();
        if (requesterId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var request = new ApprovalRequest
        {
            Title = model.Title,
            Content = model.Content,
            RequesterId = requesterId.Value
        };
        _db.ApprovalRequests.Add(request);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // 待審核清單:只有 Approver 看得到([Authorize(Roles = "Approver")]),
    // 而且刻意排除自己送出的申請(r.RequesterId != currentUserId)——
    // 就算是 Approver,自己的申請也不該出現在「我可以審核」的清單裡。
    [Authorize(Roles = "Approver")]
    public async Task<IActionResult> Pending()
    {
        var currentUserId = await GetCurrentUserIdOrSignOutAsync();
        if (currentUserId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // .Include(r => r.Requester):預設查 ApprovalRequest 不會順便把關聯的
        // User 撈出來(避免每次查詢都多做不必要的 join),要顯示 Requester.Username
        // 就要明確叫 EF Core「這次順便查」。
        var requests = await _db.ApprovalRequests
            .Include(r => r.Requester)
            .Where(r => r.Status == RequestStatus.Pending && r.RequesterId != currentUserId)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Approver")]
    public async Task<IActionResult> Approve(int id)
    {
        var currentUserId = await GetCurrentUserIdOrSignOutAsync();
        if (currentUserId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // 雙重防護:就算有人跳過畫面直接打 POST,伺服器端還是要擋自己審自己。
        // RequesterId 不會被別人同時改掉,所以這裡先單獨查一次沒有競爭問題。
        var request = await _db.ApprovalRequests.SingleOrDefaultAsync(r => r.Id == id);
        if (request != null && request.RequesterId == currentUserId)
        {
            return Forbid();
        }

        // ExecuteUpdateAsync 直接送一條「UPDATE ... WHERE Id = @id AND Status = Pending」
        // 給資料庫,不是先查出來改欄位、再整包存回去(那樣中間有時間差)。這樣兩個請求
        // 幾乎同時處理同一筆時,資料庫本身保證這個更新是 atomic(不可分割)的:
        // 只有第一個先到的會真的改到資料,晚到的那個因為 Status 已經不是 Pending 了,
        // WHERE 條件不成立,不會更新到任何東西,不會發生「後蓋前」。
        await _db.ApprovalRequests
            .Where(r => r.Id == id && r.Status == RequestStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.Status, RequestStatus.Approved)
                .SetProperty(r => r.ReviewerId, currentUserId)
                .SetProperty(r => r.ReviewedAt, DateTime.UtcNow));

        return RedirectToAction("Pending");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Approver")]
    public async Task<IActionResult> Reject(RejectApprovalRequestViewModel model)
    {
        var currentUserId = await GetCurrentUserIdOrSignOutAsync();
        if (currentUserId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            // TempData:資料存起來,但只保證活到「下一次請求」,對照 Laravel 的
            // session()->flash(...)——常拿來裝「redirect 之後要顯示一次的訊息」。
            TempData["Error"] = "請填寫駁回理由";
            return RedirectToAction("Pending");
        }

        var request = await _db.ApprovalRequests.SingleOrDefaultAsync(r => r.Id == model.RequestId);
        if (request != null && request.RequesterId == currentUserId)
        {
            return Forbid();
        }

        await _db.ApprovalRequests
            .Where(r => r.Id == model.RequestId && r.Status == RequestStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.Status, RequestStatus.Rejected)
                .SetProperty(r => r.ReviewerId, currentUserId)
                .SetProperty(r => r.ReviewedAt, DateTime.UtcNow)
                .SetProperty(r => r.RejectReason, model.Reason));

        return RedirectToAction("Pending");
    }

    // "User" 這裡不是我們自己寫的 Models.User,是 Controller 繼承來的內建屬性
    // (型別是 ClaimsPrincipal),代表「目前登入者的身份」——跟登入時
    // HttpContext.SignInAsync 存進去的那組 Claims 是同一份資料。
    //
    // 回傳型別是 "int?"(nullable int,可以是 null):正常情況一定拿得到 Id,
    // 但如果使用者的 Cookie 是在我們還沒存 NameIdentifier 這個 claim 之前登入的
    // (例如改版前的舊 session),就會沒有這個 claim。與其讓程式崩潰,這裡直接
    // 把這個過期的登入狀態清掉、回傳 null,讓呼叫端導去登入頁重新登入。
    private async Task<int?> GetCurrentUserIdOrSignOutAsync()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (idClaim != null)
        {
            return int.Parse(idClaim);
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return null;
    }
}
