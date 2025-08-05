using IzinTakipMiniPanel.Business;
using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IzinTakipMiniPanel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService userService;
        private readonly IDepartmentService departmentService;

        public UserController(IUserService userService, IDepartmentService departmentService)
        {
            this.userService = userService;
            this.departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await userService.GetUsersAsync();

            var departments = await departmentService.GetDepartmentsAsync();
            ViewBag.Departments = departments.ToDictionary(x => x.Id, x => x.DepartmentName);

            return View(users);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = new SelectList(await departmentService.GetDepartmentsAsync(), "Id", "DepartmentName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = new SelectList(await departmentService.GetDepartmentsAsync(), "Id", "DepartmentName");
                return View(dto);
            }

            var user = await userService.GetUserAsync(dto.Mail);
            if (user != null)
            {
                ModelState.AddModelError("Mail", "Bu mail zaten kayıtlı.");
                return View(dto);
            }

            await userService.AddUserAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await userService.GetUserAsync(id);
            if (user == null)
                return NotFound();

            var departments = await departmentService.GetDepartmentsAsync();

            ViewBag.Departments = new SelectList(departments, "Id", "DepartmentName");

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserDto dto)
        {          
            if (!ModelState.IsValid)
            {
                var departments = await departmentService.GetDepartmentsAsync();

                ViewBag.Departments = new SelectList(departments, "Id", "DepartmentName");

                return View(dto);
            }

            var user = await userService.GetUserAsync(dto.Mail);
            if (user != null && user.Id != dto.Id)
            {
                ModelState.AddModelError("Mail", "Bu mail zaten kayıtlı.");
                return View(dto);
            }

            await userService.UpdateUserAsync(dto);
            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Details(int id)
        {
            var user = await userService.GetUserAsync(id);
            if (user == null)
                return NotFound();

            var departments = await departmentService.GetDepartmentsAsync();
            ViewBag.Departments = departments.ToDictionary(x => x.Id, x => x.DepartmentName);

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await userService.DeleteUserAsync(id);
            return RedirectToAction("Index");
        }
    }
}
