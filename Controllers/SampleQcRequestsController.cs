using EWorkflow.Data;
using EWorkflow.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EWorkflow.Controllers;

public class SampleQcRequestsController : AuthenticatedController
{
    private readonly AppDbContext _db;

    public SampleQcRequestsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var requesterId = await GetCurrentUserIdOrSignOutAsync();
        if (requesterId == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var requests = await _db.SampleQcRequests
            .Where(r => r.RequesterId == requesterId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return View(requests);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateSampleQcRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSampleQcRequestViewModel model)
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

        // ModelState.IsValid 已經檢查過([Required] 貼在 bool? 上),這幾個一定不是 null,
        // 用 ".Value" 拿出裡面真正的 bool 值。
        var request = new SampleQcRequest
        {
            Title = model.Title,
            RequesterId = requesterId.Value,
            Item1Value = model.Item1Value,
            Item1Passed = model.Item1Passed!.Value,
            Item2Value = model.Item2Value,
            Item2Passed = model.Item2Passed!.Value,
            Item3Value = model.Item3Value,
            Item3Passed = model.Item3Passed!.Value,
            // 整張單最終算合格還是不合格,直接看「最終判定」這個獨立欄位,
            // 不是自動拿 3 項結果做 AND 運算——最終要不要放行是另一個明確的判斷。
            Status = model.FinalPassed!.Value ? RequestStatus.Approved : RequestStatus.Rejected
        };
        _db.SampleQcRequests.Add(request);
        await _db.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}
