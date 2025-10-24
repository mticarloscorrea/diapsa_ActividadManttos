using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatMatrizGeneral;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    //[Authorize]
    [Route("[controller]")]
    public class CatMatrizGeneralController : Controller
    {
        private readonly ICatMatrizGeneralService _service;

        public CatMatrizGeneralController(ICatMatrizGeneralService service)
        {
            _service = service;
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
        public async Task<IActionResult> Agregar([FromBody] CatMatrizGeneralRequest request)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var result = await _service.AgregarAsync(request, usuario);
            return Ok(result);
        }

        [HttpPost("Actualizar/{id}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CatMatrizGeneralRequest request)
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

        [HttpGet("ObtenerCatalogos")]
        public async Task<IActionResult> ObtenerCatalogos()
        {
            var result = await _service.ObtenerCatalogosAsync();
            return Ok(result);
        }
    }
}
