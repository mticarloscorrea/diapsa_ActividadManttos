using GestionIntegralPBMI.Core.Interfaces.Relaciones;
using GestionIntegralPBMI.WebApp.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class RelActividadInstalacionController : Controller
    {
        private readonly IRelActividadInstalacionService _service;

        public RelActividadInstalacionController(
            IRelActividadInstalacionService service)
        {
            _service = service;
        }

        public IActionResult Index() => View();


        [HttpPost]
        public async Task<IActionResult> CargarArchivoActividadInstalacion(
            IFormFile file,
            [FromForm] bool chkSipom,
            [FromForm] int tipoPrograma,
            [FromForm] List<string> permisos,
            [FromForm] string programar,
            [FromForm] int? numAniosMulti,
            [FromForm] int programaFinanciero
        )
        {
            if (file == null || file.Length == 0) return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.RelActidadInstalacionValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _service.ProcesarData(
                        stream, file.FileName, chkSipom, tipoPrograma, permisos, programar, numAniosMulti, programaFinanciero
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
                var guardado = await _service.Guardar(resultado?.ActividadesInstalacion, 0, 0, 0, "");
                switch (programar)
                {
                    case "SoloAnioBase":
                    case "AnioBaseMulti":
                        
                        break;
                }
                return Json(new { success = guardado, errores = new List<string>() });
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _service.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ErroresPronostico.xlsx");
            }
        }

        [HttpGet]
        public async Task<IActionResult> DescargarErrores([FromQuery] int tipoCargaId, [FromQuery] int subdireccionId, [FromQuery] int activoId, [FromQuery] string anio)
        {
            var errores = await _service.ObtenerErrores(tipoCargaId, subdireccionId, activoId, anio);
            // Aquí deberías generar el archivo Excel y devolverlo como FileResult
            return Json(errores); // Placeholder
        }
    }
}
