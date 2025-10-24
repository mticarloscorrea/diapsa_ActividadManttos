using GestionIntegralPBMI.Core.DTOs.Catalogos.CatFrecuencia;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    //[Authorize]
    public class CatFrecuenciaController : Controller
    {
        private readonly ICatFrecuenciaService _service;

        public CatFrecuenciaController(ICatFrecuenciaService service)
        {
            _service = service;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            var data = await _service.ConsultarAsync();
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarPorId(int id)
        {
            var result = await _service.ConsultarPorIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] CatFrecuenciaRequest request)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var result = await _service.AgregarAsync(request, usuario);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CatFrecuenciaRequest request)
        {
            var usuario = User.Identity?.Name ?? "sistema";
            var result = await _service.ActualizarAsync(id, request, usuario);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await _service.EliminarAsync(id);
            return StatusCode(int.Parse(result.StatusCode), result);
        }
    }
}
