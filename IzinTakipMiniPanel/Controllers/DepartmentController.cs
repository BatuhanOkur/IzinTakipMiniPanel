using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using Microsoft.AspNetCore.Mvc;

namespace IzinTakipMiniPanel.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var departments = await departmentService.GetDepartmentsAsync();
            return View(departments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await departmentService.GetDepartmentAsync(id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentDto department)
        {
            if (!ModelState.IsValid)
                return View(department);

            bool exists = await departmentService.IsDepartmentNameExistsAsync(department.DepartmentName);
            if (exists)
            {
                ModelState.AddModelError("DepartmentName", "Bu isimde bir departman zaten mevcut.");
                return View(department);
            }

            await departmentService.AddDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var department = await departmentService.GetDepartmentAsync(id);
            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DepartmentDto department)
        {
            if (!ModelState.IsValid)
                return View(department);

            await departmentService.UpdateDepartmentAsync(department);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await departmentService.DeleteDepartmentAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
