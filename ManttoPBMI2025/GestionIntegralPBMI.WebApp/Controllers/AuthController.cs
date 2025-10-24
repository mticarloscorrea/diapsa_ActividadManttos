using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using GestionIntegralPBMI.WebApp.Models;
using GestionIntegralPBMI.Core.Entities;
using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;
using System;
using GestionIntegralPBMI.Infraestructure.Data;
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly SignInManager<CustomUser> _signInManager;
        private readonly UserManager<CustomUser> _userManager;
        private readonly AppDbContext _context;

        public AuthController(SignInManager<CustomUser> signInManager, UserManager<CustomUser> userManager, AppDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            LoginViewModel model = new LoginViewModel()
            {
                UserName = "isc.carloseduardo@hotmail.com",
                Email   = "isc.carloseduardo@hotmail.com",
                Password = "Desa2029#"
            };

            //Solo para pruebas
            var result = await _signInManager.PasswordSignInAsync(
                model.UserName ,
                model.Password,
                isPersistent: false,
                lockoutOnFailure:false
                );

            return LocalRedirect(returnUrl?? Url.Action("Index","Home"));
            //return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Error al iniciar sesión, por favor revise sus credenciales");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, isPersistent: false, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                // Buscar el usuario en la tabla Usuario usando AspNetUserId
                var usuario = _context.Usuarios?.FirstOrDefault(u => u.AspNetUserId == user.Id);
                if (usuario != null)
                {
                    // Aquí puedes guardar datos adicionales en sesión o claims si lo necesitas
                }
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl); // Redirige a la URL original
                }
                return RedirectToAction("Index", "Home");
            }

            // Mensaje de error unificado para cualquier motivo de fallo
            ModelState.AddModelError(string.Empty, "Error al iniciar sesión, por favor revise sus credenciales");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Crear el usuario de Identity (AspNetUsers) primero
            var user = new CustomUser
            {
                UserName = model.Email, // Usa Email como UserName
                Email = model.Email
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // 2. Obtener el Id generado (user.Id)
                string aspNetUserId = user.Id;

                // 3. Crear el registro en Usuario y asignar AspNetUserId
                var usuario = new Usuario
                {
                    AspNetUserId = aspNetUserId,
                    Nombre = model.Nombre,
                    PemexId = model.PemexId,
                    Email = model.Email,
                    Cve_Subdireccion = 1, // Ajusta según tu lógica
                    Activo = true,
                    // Asigna otros campos requeridos si es necesario
                };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                await _userManager.AddToRoleAsync(user, "USER");
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ValidateSession()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                // If the user is authenticated, redirect to the current URL or home page
                var referer = Request.Headers["Referer"].ToString();
                var redirectUrl = !string.IsNullOrEmpty(referer) ? referer : Url.Action("Index", "Home");
                return Redirect(redirectUrl ?? "/");
            }

            // If not authenticated, redirect to the login page
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult ListUsers()
        {
            var users = _userManager.Users.Select(u => new { u.Id, u.UserName, u.Email }).ToList();
            return Json(users);
        }

        [HttpGet]
        public IActionResult TestDbUsuarios()
        {
            try
            {
                var usuarios = _context.Usuarios.ToList();
                return Json(new { success = true, count = usuarios.Count, usuarios });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message, inner = ex.InnerException?.Message });
            }
        }
    }
}