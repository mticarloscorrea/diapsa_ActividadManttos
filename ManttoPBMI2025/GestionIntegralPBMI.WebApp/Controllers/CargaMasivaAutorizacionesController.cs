using GestionIntegralPBMI.Core.DTOs.pbmi.Autorizaciones;
using GestionIntegralPBMI.Core.Interfaces.CargaMasivaAutorizaciones;
using GestionIntegralPBMI.Infraestructure;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CargaMasivaAutorizacionesController : Controller
    {
        private readonly ICargaMasivaAutorizacionesService _service;


        public CargaMasivaAutorizacionesController(ICargaMasivaAutorizacionesService service)
        {
            _service = service;
        }

        public IActionResult Index() => View();


        [HttpPost]
        public async Task<IActionResult> CargarArchivoActividadInstalacion(
            IFormFile file,
            [FromForm] int filtroActivo,
            [FromForm] int filtroSubdireccion,
            [FromForm] int filtroAnio
        )
        {
            if (file == null || file.Length == 0) return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.ActividadPBMIValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _service.ProcesarData(
                        stream, file.FileName, filtroActivo, filtroSubdireccion, filtroAnio
                    );
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al leer el archivo: {ex.Message}");
            }

            //var resultado = await _service.ValidarIntegridad(datos, 0, 0, 0, "");
            if (resultado == null || !resultado.ValidationFiles.Any())
            {
                var guardado = await _service.Guardar(resultado?.ActividadesPBMI, 0, 0, 0, "");
                return Ok();
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _service.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ErroresPronostico.xlsx");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DescargarFormato(
            [FromForm] int filtroActivo,
            [FromForm] int filtroSubdireccion,
            [FromForm] int filtroAnio
            )
        {
            try
            {
                var preAutorizaciones = new List<AutorizacionesResponse>();

                try
                {
                    preAutorizaciones = await _service.ObtenerData(filtroActivo, filtroSubdireccion, filtroAnio);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Error al generar el información: {ex.Message}");
                }

                var bytesArchivo = _service.GenerarExcelAutorizaciones(preAutorizaciones);
                var nombreArchivo = "Formato Autorizaciones.xlsx";

                // Devuelve el archivo como descarga
                return File(bytesArchivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
            }
            catch (Exception ex) { return BadRequest("Error al generar el archivo" + ex); }
        }

        [HttpGet]
        public IActionResult GetPots()
        {
            // TODO: Se deberia crear POTS en la BD
            var pots = new[] {
                new { Value = "1", Text = "POT # 1" },
                new { Value = "2", Text = "POT # 2" },
                new { Value = "3", Text = "POT # 3" },
                new { Value = "4", Text = "POT # 4" }

            };
            return Json(pots);
        }
    }
}
