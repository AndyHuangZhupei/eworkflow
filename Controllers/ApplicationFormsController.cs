using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EWorkflow.Controllers;

// 這個 controller 目前只有一個 action:顯示「申請表單」的選單頁,
// 讓使用者選要填哪一種表單。之後樣本QC單做出來,連結會指到它自己的 Create action。
[Authorize]
public class ApplicationFormsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
