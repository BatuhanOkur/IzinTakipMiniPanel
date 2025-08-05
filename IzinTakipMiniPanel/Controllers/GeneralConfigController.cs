using IzinTakipMiniPanel.DTOs;
using IzinTakipMiniPanel.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IzinTakipMiniPanel.Controllers
{
    [Authorize(Roles ="Admin")]
    public class GeneralConfigController : Controller
    {
        private readonly IGeneralConfigService generalConfigService;

        public GeneralConfigController(IGeneralConfigService generalConfigService)
        {
            this.generalConfigService = generalConfigService;
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var config = await generalConfigService.GetFirstConfigAsync();
            if (config == null)
            {
                config = new GeneralConfigDto();
            }

            return View(config);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GeneralConfigDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await generalConfigService.SaveOrUpdateAsync(dto);
            TempData["Success"] = "Genel ayarlar başarıyla kaydedildi.";
            return RedirectToAction("Edit");
        }
    }
}
