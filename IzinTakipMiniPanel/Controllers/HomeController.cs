using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IzinTakipMiniPanel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService userService;
        private readonly IPermissionService permissionService;
        private readonly IDepartmentService departmentService;

        public HomeController(ILogger<HomeController> logger, IUserService userService, IPermissionService permissionService, IDepartmentService departmentService)
        {
            _logger = logger;
            this.userService = userService;
            this.permissionService = permissionService;
            this.departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await userService.GetUsersAsync();

            var permissions = await permissionService.GetPermissionsAsync();

            var confirmedPermissions = await permissionService.GetPermissionsAsync(true);

            var departments = await departmentService.GetDepartmentsAsync();

            ViewBag.UserCount = users.Count();
            ViewBag.PermissionCount = permissions.Count();
            ViewBag.ConfirmedPermissionCount = confirmedPermissions.Count();
            ViewBag.DepartmentCount = departments.Count();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
