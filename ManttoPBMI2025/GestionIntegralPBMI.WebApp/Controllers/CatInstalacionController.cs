using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    //[Authorize]
    [Route("[controller]")]
    public class CatInstalacionController : Controller
    {
        private readonly ICatInstalacionService _service;

        private readonly IWebHostEnvironment _env;
        public CatInstalacionController(ICatInstalacionService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }
      

        public IActionResult Index() => View();

        [HttpGet("Consultar")]
        public async Task<IActionResult> Consultar()
        {
            var result = await _service.ConsultarAsync();
            return Ok(result);
        }

        [HttpGet("ConsultarPorId/{id}")]
        public async Task<IActionResult> ConsultarPorId(int id)
        {
            var result = await _service.ConsultarPorIdAsync(id);
            return Ok(result);
        }

        [HttpPost("Agregar")]
        public async Task<IActionResult> Agregar([FromBody] CatInstalacionRequest request)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var result = await _service.AgregarAsync(request, usuario);
            return Ok(result);
        }

        [HttpPost("Actualizar/{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CatInstalacionRequest request)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var result = await _service.ActualizarAsync(id, request, usuario);
            return Ok(result);
        }

        [HttpDelete("Eliminar/{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await _service.EliminarAsync(id);
            return Ok(result);
        }

        [HttpGet("ObtenerCatalogosInstalacion")]
        public async Task<IActionResult> ObtenerCatalogosInstalacion()
        {
            var result = await _service.ObtenerCatalogosInstalacionAsync();
            return Ok(result);
        }


        [HttpPost("CargarArchivo")]
        public async Task<IActionResult> CargarArchivo(
            IFormFile file
        )
        {
            if (file == null || file.Length == 0) return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.CatInstalacionValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _service.ProcesarData(stream, file.FileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al leer el archivo: {ex.Message}");
            }

            //var resultado = await _service.ValidarIntegridad(datos, 0, 0, 0, "");
            if (resultado == null || !resultado.ValidationFiles.Any())
            {
                await _service.Guardar(resultado?.Instalaciones!);
                return Ok();
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _service.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Errores instalaciones.xlsx");
            }
        }

        [HttpPost("DescargarFormato")]
        public async Task<IActionResult> DescargarFormato()
        {
            


            // Ruta correcta dentro de wwwroot/formatos
            var rutaArchivo = Path.Combine(_env.WebRootPath, "formatos", "Carga Masiva Instalaciones.xlsx");

            if (!System.IO.File.Exists(rutaArchivo))
            {
                return NotFound("El archivo no existe.");
            }

            var bytesArchivo = await System.IO.File.ReadAllBytesAsync(rutaArchivo);
            var nombreArchivo = "Carga Masiva Instalaciones.xlsx";

            // Devuelve el archivo como descarga
            return File(bytesArchivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
        }
    }
}
