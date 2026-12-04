using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.BLL.Services;

namespace ProductInventory.PL.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;

    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET: /  (the dashboard)
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var model = await _dashboardService.GetDashboardAsync();
        return View(model);
    }

    public IActionResult Error()
    {
        ViewBag.Code = 500;
        ViewBag.Message = "Something went wrong while processing your request.";
        return View();
    }

    public IActionResult HttpStatus(int code)
    {
        ViewBag.Code = code;
        ViewBag.Message = code == 404
            ? "The page or product you are looking for does not exist."
            : "The request could not be completed.";
        return View("Error");
    }
}
