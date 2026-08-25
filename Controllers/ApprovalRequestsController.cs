using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EWorkflow.Controllers;

// 繼承 AuthenticatedController(定義在 AuthenticatedController.cs):[Authorize] 跟
// GetCurrentUserIdOrSignOutAsync() 都從那邊來,不用在這裡重複寫一次。
public class ApprovalRequestsController : AuthenticatedController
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

        // model.StartDate!.Value:上面 ModelState.IsValid 已經確認過
        // [Required] 通過,代表 StartDate/EndDate 這兩個 DateOnly? 一定有值,
        // 但編譯器看不出這層關係,所以用 "!" 跟它說「這裡我保證不是 null」,
        // 再用 .Value 把 DateOnly? 轉成不含 "?" 的 DateOnly。
        var request = new ApprovalRequest
        {
            Content = model.Content,
            LeaveType = model.LeaveType,
            StartDate = model.StartDate!.Value,
            EndDate = model.EndDate!.Value,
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
}
