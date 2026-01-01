using ExpenseWise.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseWise.Web.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    public IActionResult Index()
    {
        ViewBag.Start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
        ViewBag.End = DateTime.Today.ToString("yyyy-MM-dd");
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> CategoryBreakdown(DateTime start, DateTime end)
    {
        var data = await _reportService.GetCategoryBreakdownAsync(UserId(), start, end);
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> DailySpending(DateTime start, DateTime end)
    {
        var data = await _reportService.GetDailySpendingAsync(UserId(), start, end);
        return Json(data);
    }

    private string UserId() => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
}
