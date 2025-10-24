using GestionIntegralPBMI.Core.Interfaces.ActicidadPBMI;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CargaActividadPBMIController : Controller
    {
        private readonly IActividadPBMIService _service;


        private readonly IWebHostEnvironment _env;
        public CargaActividadPBMIController(IActividadPBMIService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            var result = await _service.ConsultarAsync();
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> CargarArchivoActividadInstalacion(
            IFormFile file,
            [FromForm] bool chkSipom,
            [FromForm] int tipoPrograma,
            [FromForm] List<string> permisos,
            [FromForm] string programar,
            [FromForm] int? numAniosMulti,
            [FromForm] int programaFinanciero,
            [FromForm] int filtroActivo,
            [FromForm] int filtroSubdireccion,
            [FromForm] int filtroInstalacion,
            [FromForm] int filtroGrupo,
            [FromForm] int filtroTipoEquipo,
            [FromForm] int filtroAnio,
            [FromForm] int filtroPot

        )
        {
            if (file == null || file.Length == 0) return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.ActividadPBMIValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _service.ProcesarData(
                        stream, file.FileName, chkSipom, tipoPrograma, permisos, programar, numAniosMulti, programaFinanciero,
                        filtroActivo, filtroSubdireccion, filtroInstalacion, filtroAnio, filtroPot, filtroGrupo, filtroTipoEquipo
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
                await _service.Guardar(resultado?.ActividadesPBMI, programar, numAniosMulti.Value!, 0, 0, 0, "");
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
        public async Task<IActionResult> CarcularActividadesPBMI(
            [FromForm] bool chkSipom,
            [FromForm] int tipoPrograma,
            [FromForm] List<string> permisos,
            [FromForm] string programar,
            [FromForm] int? numAniosMulti,
            [FromForm] int programaFinanciero,
            [FromForm] int filtroActivo,
            [FromForm] int filtroSubdireccion,
            [FromForm] int filtroInstalacion,
            [FromForm] int filtroGrupo,
            [FromForm] int filtroTipoEquipo,
            [FromForm] int filtroAnio,
            [FromForm] int filtroPot

        )
        {
            var resultado = new Core.DTOs.ActividadPBMIValidation();

            resultado = await _service.ProcesarData(chkSipom, tipoPrograma, permisos, programar, numAniosMulti, programaFinanciero,
                        filtroActivo, filtroSubdireccion, filtroInstalacion, filtroAnio, filtroPot, filtroGrupo, filtroTipoEquipo);

            //var resultado = await _service.ValidarIntegridad(datos, 0, 0, 0, "");
            if (resultado == null || !resultado.ValidationFiles.Any())
            {
                await _service.GuardarCalculo(resultado?.ActividadesPBMI, programar, numAniosMulti.Value!, 0, 0, 0, "");
                return Ok();
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _service.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ErroresCalculos.xlsx");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DescargarErrores([FromQuery] int tipoCargaId, [FromQuery] int subdireccionId, [FromQuery] int activoId, [FromQuery] string anio)
        {
            var errores = await _service.ObtenerErrores(tipoCargaId, subdireccionId, activoId, anio);
            // Aquí deberías generar el archivo Excel y devolverlo como FileResult
            return Json(errores); // Placeholder
        }

        [HttpPost]
        public async Task<IActionResult> DescargarFormato()
        {
         
            // Ruta correcta dentro de wwwroot/formatos
            var rutaArchivo = Path.Combine(_env.WebRootPath, "formatos", "Formato PBMI 2026 OK.xlsx");

            if (!System.IO.File.Exists(rutaArchivo))
            {
                return NotFound("El archivo no existe.");
            }

            var bytesArchivo = await System.IO.File.ReadAllBytesAsync(rutaArchivo);
            var nombreArchivo = "Formato PBMI 2026.xlsx";

            // Devuelve el archivo como descarga
            return File(bytesArchivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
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
