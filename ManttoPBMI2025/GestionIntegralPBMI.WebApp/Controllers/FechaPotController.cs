using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.Interfaces.FechaPot;
using GestionIntegralPBMI.Infraestructure;
using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using System.Globalization;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class FechaPotController : Controller
    {
        private readonly IFechaPotRepository _repository;
        private readonly ICatalogoService _catalogos;

        public FechaPotController(IFechaPotRepository repository, ICatalogoService catalogos)
        {
            _repository = repository;
            _catalogos = catalogos;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ObtenerAnios()
        {
            var anios = _catalogos.ObtenerAnios();
            return Json(anios);
        }

        [HttpPost]
        public IActionResult ObtenerFechas(int tipo, int anio)
        {
            var fechas = _repository.ObtenerFechas(tipo, anio);
            ViewBag.Tipo = tipo;
            ViewBag.Anio = anio;
            return PartialView("_FechasPartial", fechas);
        }

        [HttpPost]
        public IActionResult GuardarFechas([FromBody] List<CAT_FECHAS_POT> fechas)
        {
            _repository.GuardarFechasAsync(fechas);
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Mantenimiento()
        {
            // Aquí puedes agregar lógica para combos si es necesario
            return View();
        }

        [HttpGet]
        public IActionResult Prueba()
        {
            return Content("Funciona");
        }

        [HttpGet]
        public IActionResult GetRegiones()
        {
            // Simulación: reemplaza por consulta real a la base de datos
            var regiones = new[] {
                new { Value = "1", Text = "Región 1" },
                new { Value = "2", Text = "Región 2" }
            };
            return Json(regiones);
        }

        [HttpGet]
        public IActionResult GetActivos(string regionId)
        {
            // Simulación: reemplaza por consulta real a la base de datos
            var activos = new[] {
                new { Value = "A1", Text = "Activo 1" },
                new { Value = "A2", Text = "Activo 2" }
            };
            return Json(activos);
        }

        [HttpGet]
        public IActionResult GetAnios()
        {
            // Simulación: reemplaza por consulta real a la base de datos
            var anios = new[] {
                new { Value = "2024", Text = "2024" },
                new { Value = "2025", Text = "2025" }
            };
            return Json(anios);
        }

        [HttpPost]
        public async Task<IActionResult> ValidarArchivo(IFormFile archivo, string regionId, string activoId, string anio)
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest("No se cargó ningún archivo");

            var extension = Path.GetExtension(archivo.FileName).ToLower();
            if (extension != ".xlsx")
                return BadRequest("Solo se permiten archivos de excel 2007 y posteriores (.xlsx)");

            var lista = new List<dynamic>();
            using (var stream = archivo.OpenReadStream())
            using (var workbook = new XLWorkbook(stream))
            {
                var ws = workbook.Worksheet(1); // Primer hoja
                var range = ws.RangeUsed();
                if (range != null)
                {
                    var rows = range.RowsUsed().Skip(1); // Omitir encabezado
                    foreach (var row in rows)
                    {
                        // Ajusta los índices según tu archivo Excel
                        var ut = row.Cell(1).GetString();
                        var actividad = row.Cell(2).GetString();
                        var anioCell = row.Cell(3).GetString();
                        // Ejemplo de validación
                        var estatus = string.IsNullOrWhiteSpace(ut) || string.IsNullOrWhiteSpace(actividad) ? "Error" : "Correcto";
                        lista.Add(new {
                            Estatus = estatus,
                            UT_INSTALACION = ut,
                            ACTIVIDAD = actividad,
                            ANIO = string.IsNullOrWhiteSpace(anioCell) ? anio : anioCell
                        });
                    }
                }
            }
            return Json(new { exito = true, mensaje = "Archivo validado correctamente.", datos = lista });
        }
    }
}
