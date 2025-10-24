using Microsoft.AspNetCore.Mvc;
using GestionIntegralPBMI.Infraestructure.Data;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.WebApp.Helper;
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CargaPronosticoPotController : Controller
    {
        private readonly AppDbContext _dbContext;
        // Inyecta el servicio CargaPronosticoPOT
        private readonly ICargaPronosticoPotService _cargaPronosticoPotService;

        public CargaPronosticoPotController(AppDbContext dbContext, ICargaPronosticoPotService cargaPronosticoPotService)
        {
            _dbContext = dbContext;
            _cargaPronosticoPotService = cargaPronosticoPotService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetTipoCarga()
        {
            var tipos = _dbContext.CAT_TipoCargaArchivos
                .Select(x => new { value = x.ID_TipoCargaArchivo, text = x.TipoCargaNombre })
                .ToList();
            return Json(tipos);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubdirecciones()
        {
            var subdirs = _dbContext.CAT_SUBDIRECCIONs
                .Select(x => new { value = x.IdSubdireccion, text = x.DescripcionSubdireccion })
                .ToList();
            return Json(subdirs);
        }

        [HttpGet]
        public async Task<IActionResult> GetActivosBySubdireccion(int idSubdireccion)
        {
            var activos = _dbContext.CAT_ACTIVO_PRODUCCIONs
                .Where(x => x.SubdireccionId == idSubdireccion)
                .Select(x => new { value = x.IdActivoProduccion, text = x.DescripcionActivo })
                .ToList();
            return Json(activos);
        }

        [HttpPost]
        public async Task<IActionResult> CargarArchivoPronosticoPot(
            IFormFile file,
            [FromForm] bool chkSipom,
            [FromForm] int tipoPrograma,
            [FromForm] List<string> permisos,
            [FromForm] string programar,
            [FromForm] int? numAniosMulti,
            [FromForm] int programaFinanciero
        )
        {
            if (file == null || file.Length == 0)
                return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.PronosticoValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _cargaPronosticoPotService.ProcesarData(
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
                var guardado = await _cargaPronosticoPotService.Guardar(resultado?.Pronostico, 0, 0, 0, "");
                switch (programar)
                {
                    case "SoloAnioBase":
                    case "AnioBaseMulti":
                        var frecuencias = _dbContext.CAT_FRECUENCIAs.ToList();
                        var detalles = PronosticoCargaPrograma.CalcularPronostico(resultado.Pronostico, frecuencias, numAniosMulti ?? 1);
                        if (detalles.Any())
                        {
                           // _dbContext.PRONOSTICO_DETALLES.AddRange(detalles);
                            await _dbContext.SaveChangesAsync();
                        }
                        break;
                }
                return Json(new { success = guardado, errores = new List<string>() });
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _cargaPronosticoPotService.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ErroresPronostico.xlsx");
            }
        }

        [HttpPost]
        public async Task<IActionResult> GuardarPronosticoPot([FromBody] List<PRONOSTICO> datos, [FromQuery] int tipoCargaId, [FromQuery] int subdireccionId, [FromQuery] int activoId, [FromQuery] string anio)
        {
            var guardado = await _cargaPronosticoPotService.Guardar(datos, tipoCargaId, subdireccionId, activoId, anio);
            return Json(new { success = guardado });
        }

        [HttpGet]
        public async Task<IActionResult> DescargarErrores([FromQuery] int tipoCargaId, [FromQuery] int subdireccionId, [FromQuery] int activoId, [FromQuery] string anio)
        {
            var errores = await _cargaPronosticoPotService.ObtenerErrores(tipoCargaId, subdireccionId, activoId, anio);
            // Aquí deberías generar el archivo Excel y devolverlo como FileResult
            return Json(errores); // Placeholder
        }

        // Helpers para CSV
        private static string GetCsvValue(string[] headers, string[] values, string colName)
        {
            int idx = Array.FindIndex(headers, h => h.Trim().Equals(colName, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && idx < values.Length)
                return values[idx].Trim();
            return null;
        }
        private static decimal? ParseDecimal(string val)
        {
            if (decimal.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d))
                return d;
            return null;
        }
        private static int? ParseInt(string val)
        {
            if (int.TryParse(val, out var i))
                return i;
            return null;
        }
        private static DateTime? ParseDate(string val)
        {
            if (DateTime.TryParse(val, out var dt))
                return dt;
            return null;
        }
    }
}
