using System.Security.Claims;
using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

        var requests = _db.ApprovalRequests
            .Where(r => r.RequesterId == requesterId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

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
        _db.SaveChanges();

        return RedirectToAction("Index");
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
