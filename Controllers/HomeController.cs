using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EWorkflow.Models;

namespace EWorkflow.Controllers;

public class HomeController : Controller
{
    // 這是目前系統裡第一個真正要求登入的頁面:沒帶登入 cookie 進來,
    // [Authorize] 會讓框架自動轉去 Program.cs 設定的 options.LoginPath("/Account/Login")。
    [Authorize]
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
