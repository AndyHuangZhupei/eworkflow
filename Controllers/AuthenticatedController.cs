using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EWorkflow.Controllers;

// "拿目前登入者的 Id" 這件事,ApprovalRequestsController 跟 SampleQcRequestsController
// 兩邊原本各寫了一份一模一樣的程式碼。抽成共用的 base class 讓兩邊繼承,以後這裡的邏輯
// 要改(例如換一種 claim 來源),只要改一個地方——這跟 PHP 裡把共用邏輯抽到父類別、
// 或是 Laravel 的 abstract Controller 基底類別是同樣的概念。
//
// [Authorize] 貼在這裡,繼承的 Controller 會自動套用,不用每個子類別各貼一次。
[Authorize]
public abstract class AuthenticatedController : Controller
{
    // 回傳型別是 "int?"(nullable int,可以是 null):正常情況一定拿得到 Id,
    // 但如果使用者的 Cookie 是在我們還沒存 NameIdentifier 這個 claim 之前登入的
    // (例如改版前的舊 session),就會沒有這個 claim。與其讓程式崩潰,這裡直接
    // 把這個過期的登入狀態清掉、回傳 null,讓呼叫端導去登入頁重新登入。
    protected async Task<int?> GetCurrentUserIdOrSignOutAsync()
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
