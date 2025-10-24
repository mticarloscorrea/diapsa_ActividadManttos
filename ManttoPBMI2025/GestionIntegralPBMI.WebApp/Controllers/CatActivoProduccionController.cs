using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    //[Authorize]
    public class CatActivoProduccionController : Controller
    {
        private readonly ICatActivoProduccionService _service;
        private readonly ICatSubdireccionService _subdireccionService;

        public CatActivoProduccionController(
            ICatActivoProduccionService service,
            ICatSubdireccionService subdireccionService)
        {
            _service = service;
            _subdireccionService = subdireccionService;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            var data = await _service.ConsultarAsync();
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var result = await _service.ConsultarPorClaveAsync(id);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerSubdirecciones()
        {
            var data = await _subdireccionService.ConsultarAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] CatActivoProduccionRequest request)
        {
            var usuario = User.Identity.Name;
            var result = await _service.AgregarAsync(request, usuario);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CatActivoProduccionRequest request)
        {
            var usuario = User.Identity.Name;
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

