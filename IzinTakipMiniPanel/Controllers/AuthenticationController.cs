using IzinTakipMiniPanel.Business;
using IzinTakipMiniPanel.DTOs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using IzinTakipMiniPanel.Interfaces.Services;
using IzinTakipMiniPanel.Models;

namespace IzinTakipMiniPanel.Controllers
{
    public class AuthenticationController : Controller
    {
        private readonly IUserService userService;

        public AuthenticationController(IUserService userService)
        {
            this.userService = userService;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterDto userDto)
        {
            if (ModelState.IsValid)
            {
                var user = await userService.GetUserAsync(userDto.Mail);
                if(user != null)
                {
                    ModelState.AddModelError("Mail", "Bu mail zaten kayıtlı.");
                    return View(userDto);
                }

                await userService.Register(userDto);
                return RedirectToAction("Login");
            }
            return View(userDto);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await userService.Login(dto.Mail, dto.Password);

            if (user == null)
            {
                ModelState.AddModelError("Mail", "Email veya şifre hatalı.");
                ModelState.AddModelError("Password", "Email veya şifre hatalı.");
                return View(dto);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Mail),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.UserType.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Surname, user.Surname)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home"); 
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Authentication");
        }
    }
}
