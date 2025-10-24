using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GestionIntegralPBMI.WebApp.Models;
using GestionIntegralPBMI.Core.Entities;
using Microsoft.AspNetCore.Identity;
using GestionIntegralPBMI.Infraestructure.Data;

namespace GestionIntegralPBMI.WebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;
    private readonly UserManager<CustomUser> _userManager;

    public HomeController(ILogger<HomeController> logger, AppDbContext context, UserManager<CustomUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }

    public IActionResult Index()
    {
        var model = new BaseViewModel();
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var userId = _userManager.GetUserId(User);
            var usuario = _context.Usuarios.FirstOrDefault(u => u.AspNetUserId == userId);
            if (usuario != null && !string.IsNullOrEmpty(usuario.Nombre))
                model.NombreUsuario = usuario.Nombre;
            else
                model.NombreUsuario = User.Identity.Name;
        }
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult CatalogsMenu()
    {
        var menu = new List<(string Titulo, string Descripcion, string Url)>
        {
            ("Subdirecciones", "Catálogo de subdirecciones", "/Catalogs/Subdirection"),
            ("Actividad GAE", "Catálogo de actividades GAE", "/CatActividadGAE/index"),
            ("Tipos de equipo", "Catálogo de tipos de equipo", "/Catalogs/TeamType"),
            ("Equipos", "Catálogo de equipos", "/Catalogs/Team"),
            ("Activos/Gerencias", "Catálogo de activos y gerencias", "/CatActivoProduccion/index"),
            ("Frecuencias", "Catálogo de frecuencias", "/CatFrecuencia/index"),
            ("Especialidades", "Catálogo de especialidades", "/Catalogs/Specialties"),
            ("Instalaciones", "Catálogo de instalaciones", "/CatInstalacion/"),
            ("Ductos", "Catálogo de ductos", "/CatDucto/"),
            ("Contratos", "Catálogo de contratos", "/Catalogs/Agreements"),
            ("Tipos de Mantenimiento", "Catálogo de tipos de mantenimiento", "/Catalogs/MaintenanceType"),
            ("Actividades de mantenimiento", "Catálogo de actividades de mantenimiento", "#"),
            ("Matriz general de mantenimiento BQ", "Matriz general de mantenimiento BQ", "/CatMatrizGeneral/"),
            ("Programas presupuestales", "Catálogo de programas presupuestales", "/MontoPresupuestalActivo/"),
            //("Iniciativas", "Catálogo de iniciativas", "#"),
            ("FechaPot", "Asignación fecha pot", "/FechaPot/index"),
            ("Tipos anomalias", "Catálogo de Tipos anomalias", "/CatTipoAnomalia/"),
            ("Clasificaciones de Actividades", "Catálogo de clasificaciones", "/CatClasificacion/"),
            ("Subclasificaciones de Actividades", "Catálogo de subclasificaciones", "/CatSubclasificacion/")
        };
        ViewBag.CatalogsMenu = menu;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
