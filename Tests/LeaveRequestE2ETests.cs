using Microsoft.Playwright;

namespace EWorkflow.Tests;

// IClassFixture<PlaywrightWebApplicationFactory>:xUnit 看到這個介面,同一個
// factory(等於同一個啟動好的 app + 資料庫連線,現在也包含同一個瀏覽器)會在這個
// test class 裡所有的測試方法之間共用,不用每個測試方法都重新啟動一次整個 app
// 或重開一次瀏覽器。
public class LeaveRequestE2ETests : IClassFixture<PlaywrightWebApplicationFactory>
{
    private readonly PlaywrightWebApplicationFactory _factory;

    public LeaveRequestE2ETests(PlaywrightWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Employee_can_submit_a_leave_request_and_see_it_in_the_list()
    {
        var baseAddress = _factory.GetServerAddress();
        var page = await _factory.Browser.NewPageAsync();

        await page.GotoAsync($"{baseAddress}/Account/Login");
        await page.FillAsync("input[name='Username']", "test");
        await page.FillAsync("input[name='Password']", "Test123!");
        await page.ClickAsync("button[type='submit']");

        // 登入成功會被導回首頁,這裡先等到看得見側邊欄的「申請表單」連結,
        // 確定真的登入成功了才繼續往下,不然接下來去點導覽連結會撲空。
        await page.WaitForSelectorAsync("text=申請表單");

        await page.GotoAsync($"{baseAddress}/ApprovalRequests/Create");
        var content = $"E2E測試內容-{Guid.NewGuid():N}";
        // <select> 的 <option value="..."> 是 Html.GetEnumSelectList 用 enum
        // 底層的整數值(例如 Sick = 2)產生的,不是畫面上看到的中文字或
        // C# 裡的成員名稱,所以這裡要選 "2",不是 "Sick" 或「病假」。
        await page.SelectOptionAsync("select[name='LeaveType']", "2");
        await page.FillAsync("input[name='StartDate']", "2026-09-01");
        await page.FillAsync("input[name='EndDate']", "2026-09-02");
        await page.FillAsync("textarea[name='Content']", content);
        // 登入後每一頁的 topbar 都有一個「登出」按鈕,它也是 button[type='submit']
        // (在另一個 <form> 裡)。與其在每一頁自己的表單上手動加 id 才能跟登出按鈕
        // 分開,不如反過來:登出按鈕本身只有一個、在共用的 _Layout.cshtml 裡,只要
        // 給它一個固定的 id="logout-btn",往後任何新表單頁面的送出按鈕都可以直接用
        // 「不是登出按鈕的 submit」選到自己,不用每加一個新頁面就手動處理一次。
        await page.ClickAsync("button[type='submit']:not(#logout-btn)");

        await page.WaitForURLAsync($"{baseAddress}/ApprovalRequests");
        var pageContent = await page.ContentAsync();
        Assert.Contains(content, pageContent);
    }

    [Fact]
    public async Task Employee_can_submit_a_sample_qc_request_and_see_it_in_the_list()
    {
        var baseAddress = _factory.GetServerAddress();
        var page = await _factory.Browser.NewPageAsync();

        await page.GotoAsync($"{baseAddress}/Account/Login");
        await page.FillAsync("input[name='Username']", "test");
        await page.FillAsync("input[name='Password']", "Test123!");
        await page.ClickAsync("button[type='submit']");

        await page.WaitForSelectorAsync("text=申請表單");

        await page.GotoAsync($"{baseAddress}/SampleQcRequests/Create");
        var title = $"E2E測試QC單-{Guid.NewGuid():N}";
        await page.FillAsync("input[name='Title']", title);

        // 合格/不合格是 radio,畫面上看到的按鈕其實是 <label>,底下真正的
        // <input type="radio"> 被 Bootstrap 的 btn-check 樣式藏起來(不是使用者
        // 看得到、點得到的元素)。跟真人操作一樣,測試也要點那顆看得見的 <label>,
        // 不能直接點藏起來的 <input>,不然 Playwright 會說「這個元素看不見」。
        await page.FillAsync("input[name='Item1Value']", "10.2");
        await page.ClickAsync("label[for='Item1Passed_pass']");
        await page.FillAsync("input[name='Item2Value']", "9.8");
        await page.ClickAsync("label[for='Item2Passed_pass']");
        await page.FillAsync("input[name='Item3Value']", "10.0");
        await page.ClickAsync("label[for='Item3Passed_pass']");
        await page.ClickAsync("label[for='FinalPassed_pass']");

        await page.ClickAsync("button[type='submit']:not(#logout-btn)");

        await page.WaitForURLAsync($"{baseAddress}/SampleQcRequests");
        var pageContent = await page.ContentAsync();
        Assert.Contains(title, pageContent);
    }
}
