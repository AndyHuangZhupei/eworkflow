using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// "options => ...":這是 lambda(匿名函式),把一段「等一下要怎麼設定」的程式碼
// 當參數傳進去,AddDbContext 內部會在需要時才呼叫它。跟直接傳一個值不同,
// 傳的是「一段待執行的邏輯」。先把連線字串取出來存成變數,讓 lambda 裡面只做
// 一件事(設定要用哪個連線字串),不用在同一行裡又查設定又呼叫方法。
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// ".AddAuthentication(...).AddCookie(...)" 這種一路用 "." 接下去的寫法叫
// fluent chaining(串接呼叫):AddAuthentication 回傳一個物件,直接在後面
// 繼續呼叫它的方法,不用另外宣告變數存中間結果。
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

// 這裡的 "using (...)" 跟檔案最上面 "using EWorkflow.Data;" 的 using 是兩個不同東西:
// 上面的 using 是「引入命名空間」,這裡的 using(...) { } 是「這個區塊用完後,
// 自動把裡面建立的資源釋放掉」(這裡是釋放 DI 的 scope)。對照 PHP:PHP 沒有
// 這種語法,通常靠變數離開作用域或手動 unset,C# 讓框架保證「用完一定清乾淨」。
//
// 整段包在 IsDevelopment() 裡:test/approver 這兩個帳號的密碼是寫死在原始碼裡的
// (任何看得到 repo 的人都知道),只能是開發用的假帳號。之前沒加這層判斷,等於
// 「只要重啟一次」就會把這兩個已知密碼的帳號補回來,就算正式環境的管理員手動
// 刪過也一樣——那樣的行為只能留在開發環境。
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = new PasswordHasher<User>();

        // 逐一檢查每個帳號存不存在,而不是「Users 表全空才 seed」——這樣之後不管
        // 資料庫裡已經累積了什麼資料,缺哪個測試帳號就補哪個,不會因為表不是空的就整批跳過。
        if (!db.Users.Any(u => u.Username == "test"))
        {
            var testUser = new User { Username = "test", Role = UserRole.Employee };
            testUser.PasswordHash = hasher.HashPassword(testUser, "Test123!");
            db.Users.Add(testUser);
        }

        // Approver 帳號,才能用兩個帳號測「申請人」跟「審核人」兩種不同角色的畫面跟權限。
        if (!db.Users.Any(u => u.Username == "approver"))
        {
            var approverUser = new User { Username = "approver", Role = UserRole.Approver };
            approverUser.PasswordHash = hasher.HashPassword(approverUser, "Approver123!");
            db.Users.Add(approverUser);
        }

        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 這幾行的順序有意義:請求會依序「經過」每一關,前面關卡的結果會影響後面關卡。
// 例如一定要先 UseRouting()(算出這個請求要去哪個 controller/action),
// UseAuthorization() 才知道「這個 action 有沒有貼 [Authorize]、要不要擋」。
// 順序顛倒的話,後面的關卡會拿不到前面該準備好的資訊。
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
