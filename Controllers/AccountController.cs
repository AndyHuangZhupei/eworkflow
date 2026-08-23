using System.Security.Claims;
using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EWorkflow.Controllers;

// ": Controller" = 繼承。AccountController 是一種 Controller,所以自動拿到
// View(...) / RedirectToAction(...) / HttpContext 這些內建功能,不用自己寫。
public class AccountController : Controller
{
    // private readonly 欄位:這個 class 自己的狀態,只能在下面的建構子賦值一次,
    // 之後不能再被改掉,外部(其他 controller)也讀不到、改不到。
    private readonly AppDbContext _db;

    // 這個直接 "= new()" 建出來,不用注入,因為它沒有需要替換的第二種實作
    // (對照 CLAUDE.md 的 minimum abstraction:不必要就不做成可注入的抽象)。
    private readonly PasswordHasher<User> _hasher = new();

    // 建構子:每次有 HTTP 請求要交給這個 controller 處理時,ASP.NET Core 會呼叫這裡,
    // 自動把 Program.cs 裡 AddDbContext<AppDbContext>() 註冊過的實例傳進來(Dependency Injection)。
    // 對照 Laravel:等同於 Service Container 自動把 __construct() 的參數解析、注入進來。
    public AccountController(AppDbContext db)
    {
        // db(參數)存進 _db(欄位)。兩個名字不同(靠底線區分),不用寫 this._db = db 消歧義,
        // 對照 PHP 的 $this->db = $db;。
        _db = db;
    }

    // [HttpGet]:只回應 GET 請求。這個版本只負責顯示一個空白的登入表單。
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    // [HttpPost]:只回應表單送出(POST)。跟上面的 Login() 同名但參數不同,叫做「多載(overload)」,
    // 框架靠 [HttpGet]/[HttpPost] 決定實際請求要呼叫哪一個。
    // [ValidateAntiForgeryToken]:檢查表單裡的 CSRF token,對照 Laravel 的 @csrf + VerifyCsrfToken。
    // model 參數是 ASP.NET Core 的 model binding 自動從表單欄位(name="Username"/"Password")填進來的。
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        // ModelState.IsValid:檢查 LoginViewModel 上的 [Required] 這類 Data Annotation 是否通過。
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // "u => u.Username == model.Username" 是 LINQ 的 lambda 寫法:意思是「對每一筆 u
        // (一筆 User),檢查 u.Username 是否等於 model.Username」。EF Core 會把這段 C#
        // 翻譯成 SQL 的 WHERE 條件送去資料庫查,不是先把全部使用者撈回來記憶體再篩選。
        var user = _db.Users.SingleOrDefault(u => u.Username == model.Username);
        if (user == null || !IsPasswordCorrect(user, model.Password))
        {
            // Same message for "no such user" and "wrong password" so a caller can't
            // use the error to figure out which usernames exist (user enumeration).
            model.ErrorMessage = "帳號或密碼錯誤";
            return View(model);
        }

        // 帳號密碼都驗證通過,才會執行到這裡。
        await SignInUserAsync(user);
        return RedirectToAction("Index", "Home");
    }

    // 沒有對應角色的人被 [Authorize(Roles = "...")] 擋下來時,框架預設會轉來這裡
    // (Program.cs 沒特別設定的話,Cookie 驗證預設的 AccessDeniedPath 就是這個網址)。
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // 登出:把登入時寫入的 Cookie 狀態清掉,對應登入時的 SignInAsync。
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    // 把「拿使用者輸入的明文密碼跟資料庫存的 hash 比對」這件事獨立成一個方法,
    // 讓上面的 Login(POST) 讀起來像一句一句的流程,不用一次看懂雜湊比對細節。
    private bool IsPasswordCorrect(User user, string password)
    {
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        // Checking "not Failed" instead of "== Success" on purpose: SuccessRehashNeeded
        // also means the password was correct, just hashed with an older setting.
        return result != PasswordVerificationResult.Failed;
    }

    // 把使用者身份包成一組 Claims(可以想成「一張寫著使用者是誰的通行證」),
    // 交給 Cookie 驗證機制加密後,透過 Set-Cookie 寫進瀏覽器。
    // 之後每個請求,Program.cs 裡的 app.UseAuthentication() 都會反過來把這張「通行證」還原成 HttpContext.User。
    private async Task SignInUserAsync(User user)
    {
        // "new(...)" 沒寫型別名稱,叫 target-typed new:因為左邊已經宣告是 List<Claim>,
        // C# 知道 { } 裡面要塞的是 Claim,所以 new(...) 可以省略寫 "new Claim(...)"。
        // 後面的 "{ new(...), new(...) }" 是集合初始設定式:建立 List 的同時直接塞進資料。
        // NameIdentifier 存使用者的 Id(不是名字):之後送簽核申請時,才知道
        // RequesterId 該填多少,不用每次都再查一次資料庫。
        // Role 存角色(Employee/Approver):[Authorize(Roles = "Approver")] 就是
        // 靠這個 claim 判斷要不要放行,不用每次都重新查資料庫確認身分。
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }
}
