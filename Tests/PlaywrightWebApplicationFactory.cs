using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace EWorkflow.Tests;

// WebApplicationFactory<TEntryPoint> 平常是在記憶體裡模擬一個「假的」伺服器,
// 不會真的監聽某個 port——這對用 HttpClient 直接呼叫 API 的測試沒差,但 Playwright
// 要開一個真的瀏覽器連過去,一定要有真的網址可以連。.NET 10 新加的 UseKestrel(),
// 讓這個 factory 改成真的用 Kestrel(ASP.NET Core 預設的伺服器)監聽本機一個
// 隨機 port(下面傳 0 就是「系統幫我選一個沒被佔用的 port」,不用自己猜一個
// 固定 port 號、還要擔心跟別的服務(例如你本機開著的 dotnet run)撞在一起)。
//
// <Program>:Program.cs 用的是「頂層陳述式」(top-level statements,檔案裡沒有
// `class Program { ... }`,直接從第一行開始寫執行邏輯)。編譯器會在背後自動幫你
// 生一個 public 的 partial class Program 把這些陳述式包起來——這個測試專案才有
// 辦法透過 ProjectReference 拿到這個型別當泛型參數用。如果哪天 Program.cs 被改成
// 明確寫出 class(例如加上存取範圍修飾詞),要記得保留 public,不然這裡會編譯失敗
// (CS0122:'Program' 無法存取)。
//
// IAsyncLifetime:xUnit 看到 IClassFixture<PlaywrightWebApplicationFactory> 时,
// 整個測試類別只會建立「一個」這個 factory 實例,類別裡所有 [Fact] 共用。把開瀏覽器
// 的邏輯放在這裡(而不是放在個別測試類別裡),Chromium 就只會為整個類別開一次、
// 關一次,不會每個測試方法各自重開一次。
// 這裡用「明確介面實作」(IAsyncLifetime.XxxAsync,而不是直接寫 public Task XxxAsync())
// 是因為 WebApplicationFactory<T> 自己已經有一個 public ValueTask DisposeAsync()
// (參數一样、只有回傳型別不同,一般寫法會跟它衝突),明確實作可以讓兩邊各自獨立運作。
public class PlaywrightWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private IPlaywright _playwright = null!;

    public IBrowser Browser { get; private set; } = null!;

    public PlaywrightWebApplicationFactory()
    {
        UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
    }

    async Task IAsyncLifetime.InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        // Headless = true:不用真的跳出一個瀏覽器視窗(這台機器也沒有畫面可以顯示),
        // Chromium 在背景執行、把結果回報給測試,跟你自己在桌機上開瀏覽器手動點
        // 是同一套引擎、同一套渲染邏輯,只是沒有視窗而已。
        Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await Browser.CloseAsync();
        _playwright.Dispose();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // 明確指定用 Development 環境(讀 appsettings.Development.json、連到
        // docker compose 起的 mssql)。Program.cs 裡「假帳號 seed」那段邏輯
        // 只有在 IsDevelopment() 才會跑,測試要登入用的 test/Test123! 帳號
        // 才會存在——不寫這行的話,環境到底是哪個要看框架的預設值,不夠明確。
        builder.UseEnvironment("Development");
    }

    // StartServer() 之後 Kestrel 才真的綁好 port。IServerAddressesFeature
    // 是 ASP.NET Core 本來就有的機制:伺服器啟動後會把「自己實際監聽在哪個網址」
    // 登記在這裡,用隨機 port(上面傳 0)的時候,只能透過這個方式回頭問
    // 「剛剛系統幫我選了幾號」,不能自己憑空猜。
    public string GetServerAddress()
    {
        StartServer();
        var server = Services.GetRequiredService<IServer>();
        var addressesFeature = server.Features.Get<IServerAddressesFeature>();
        if (addressesFeature == null || addressesFeature.Addresses.Count == 0)
        {
            throw new InvalidOperationException("Kestrel 沒有回報任何監聽網址,檢查 UseKestrel() 的設定是否還在。");
        }

        return addressesFeature.Addresses.First();
    }
}
