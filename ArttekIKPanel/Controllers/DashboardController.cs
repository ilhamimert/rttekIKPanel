using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ArttekIKPanel.Services;

namespace ArttekIKPanel.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var ozet = await _dashboardService.GetOzetAsync();
            return View(ozet);
        }
    }
}
