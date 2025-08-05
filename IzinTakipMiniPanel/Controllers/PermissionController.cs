using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Security.Claims;

namespace IzinTakipMiniPanel.Controllers
{
    [Authorize]
    public class PermissionController : Controller
    {
        private readonly IPermissionService permissionService;
        private readonly IPermissionTypeService permissionTypeService;
        private readonly IUserService userService;
        private readonly IGeneralConfigService generalConfigService;
        private readonly IDepartmentService departmentService;

        public PermissionController(IPermissionService permissionService, IPermissionTypeService permissionTypeService, IUserService userService, IGeneralConfigService generalConfigService, IDepartmentService departmentService)
        {
            this.permissionService = permissionService;
            this.permissionTypeService = permissionTypeService;
            this.userService = userService;
            this.generalConfigService = generalConfigService;
            this.departmentService = departmentService;
        }

        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            var permissions = await permissionService.GetPermissionsAsync(userId);

            var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
            ViewBag.PermissionTypes = permissionTypes.ToDictionary(x => x.Id, x => x.TypeName);

            return View(permissions);
        }

        public async Task<IActionResult> Create()
        {
            var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
            ViewBag.PermissionTypes = new SelectList(permissionTypes, "Id", "TypeName");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(PermissionDto dto)
        {
            if (dto.PermissionTypeId == 0)
            {
                ModelState.AddModelError("PermissionTypeId", "İzin türü seçilmesi zorunludur.");
            }            

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            if(dto.StartDate.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("StartDate", $"Başlangıç tarihi bugünün tarihinden küçük olamaz.");
            }

            if (dto.EndDate.Date < DateTime.Now.Date)
            {
                ModelState.AddModelError("EndDate", $"Bitiş tarihi bugünün tarihinden küçük olamaz.");
            }

            if (dto.EndDate.Date < dto.StartDate.Date)
            {
                ModelState.AddModelError("EndDate", $"Bitiş tarihi başlangıç tarihinden küçük olamaz.");
            }

            if(dto.PermissionTypeId != 0)
            {
                var permissionType = await permissionTypeService.GetPermissionTypeAsync(dto.PermissionTypeId);

                if (permissionType.WillBeDayCheck)
                {
                    int totalPermissionTime = permissionService.CalculateWorkDay(dto.StartDate, dto.EndDate);
                    int confirmedPermissions = await permissionService.GetTotalPermissionDaysByUserIdAsync(userId, DateTime.Now.Year);

                    var config = await generalConfigService.GetFirstConfigAsync();
                    int configTotalPermission = config.MaxPermissionDayPerYear;

                    if (totalPermissionTime + confirmedPermissions > configTotalPermission)
                    {
                        ModelState.AddModelError("StartDate", $"{totalPermissionTime} gün {permissionType.TypeName} izni alamazsınız çünkü {configTotalPermission -  confirmedPermissions} gün hakkınız kaldı.");
                        ModelState.AddModelError("EndDate", $"{totalPermissionTime} gün {permissionType.TypeName} izni alamazsınız çünkü {configTotalPermission -  confirmedPermissions} gün hakkınız kaldı.");
                        var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
                        ViewBag.PermissionTypes = new SelectList(permissionTypes, "Id", "TypeName");
                        return View(dto);
                    }
                }
            }

            dto.UserId = userId;
            dto.isConfirmed = false;

            if (!ModelState.IsValid)
            {
                var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
                ViewBag.PermissionTypes = new SelectList(permissionTypes, "Id", "TypeName");
                return View(dto);
            }

            await permissionService.AddPermissionAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var permission = await permissionService.GetPermissionAsync(id);
            if (permission == null)
                return NotFound();

            var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
            ViewBag.PermissionTypes = permissionTypes.ToDictionary(x => x.Id, x => x.TypeName);

            return View(permission);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var permission = await permissionService.GetPermissionAsync(id);
            if (permission == null)
                return NotFound();

            var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
            ViewBag.PermissionTypes = new SelectList(permissionTypes, "Id", "TypeName");            
            return View(permission);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(PermissionDto dto)
        {
            if (!ModelState.IsValid)
            {
                var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
                ViewBag.PermissionTypes = new SelectList(permissionTypes, "Id", "TypeName");
                return View(dto);
            }

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out int userId))
                return Unauthorized();

            dto.UserId = userId;
            dto.isConfirmed = false;

            await permissionService.UpdatePermissionAsync(dto);
            return RedirectToAction("Index");
        }

        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> ConfirmIndex()
        //{            

        //    var permissions = await permissionService.GetPermissionsAsync(false);

        //    var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
        //    ViewBag.PermissionTypes = permissionTypes.ToDictionary(x => x.Id, x => x.TypeName);
        //    var users = await userService.GetUsersAsync();
        //    ViewBag.Users = users.ToDictionary(x => x.Id, x => x.Name + " " + x.Surname);

        //    var departments = await departmentService.GetDepartmentsAsync();
        //    var departmentDict = departments.ToDictionary(d => d.Id, d => d.DepartmentName);


        //    ViewBag.UsersDepartments = users.ToDictionary(x => x.Id,
        //        x => departmentDict.ContainsKey((int)x.DepartmentId) ? departmentDict[(int)x.DepartmentId] : "Bilinmiyor"
        //        );

        //    return View(permissions);
        //}

        [HttpPost]
        public async Task<IActionResult> Confirm(int id)
        {
            var permission = await permissionService.GetPermissionAsync(id);
            permission.isConfirmed = true;

            await permissionService.UpdatePermissionAsync(permission);
            return RedirectToAction("ConfirmIndex");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await permissionService.DeletePermissionAsync(id);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ConfirmIndex(string filterField, string searchTerm)
        {           
            var filteredPermissions = await permissionService.GetFilteredPermissionsAsync(filterField, searchTerm);

            var permissionTypes = await permissionTypeService.GetPermissionTypesAsync();
            ViewBag.PermissionTypes = permissionTypes.ToDictionary(x => x.Id, x => x.TypeName);
            var users = await userService.GetUsersAsync();
            ViewBag.Users = users.ToDictionary(x => x.Id, x => x.Name + " " + x.Surname);

            var departments = await departmentService.GetDepartmentsAsync();
            var departmentDict = departments.ToDictionary(d => d.Id, d => d.DepartmentName);


            ViewBag.UsersDepartments = users.ToDictionary(x => x.Id,
                x => departmentDict.ContainsKey((int)x.DepartmentId) ? departmentDict[(int)x.DepartmentId] : "Bilinmiyor"
                );

            return View(filteredPermissions);
        }

    }
}
