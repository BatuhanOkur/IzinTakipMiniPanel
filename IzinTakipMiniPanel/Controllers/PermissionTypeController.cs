using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace IzinTakipMiniPanel.Controllers
{
    public class PermissionTypeController : Controller
    {
        private readonly IPermissionTypeService permissionTypeService;

        public PermissionTypeController(IPermissionTypeService permissionTypeService)
        {
            this.permissionTypeService = permissionTypeService;
        }

        public async Task<IActionResult> Index()
        {
            var types = await permissionTypeService.GetPermissionTypesAsync();
            return View(types);
        }

        public async Task<IActionResult> Details(int id)
        {
            var type = await permissionTypeService.GetPermissionTypeAsync(id);
            if (type == null)
                return NotFound();
            return View(type);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PermissionTypeDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await permissionTypeService.AddPermissionTypeAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var type = await permissionTypeService.GetPermissionTypeAsync(id);
            if (type == null)
                return NotFound();
            return View(type);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PermissionTypeDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await permissionTypeService.UpdatePermissionTypeAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await permissionTypeService.DeletePermissionTypeAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
