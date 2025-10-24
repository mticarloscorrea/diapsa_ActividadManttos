using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActividadGAE;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GestionIntegralPBMI.WebApp.Controllers
{
   // [Authorize]
    public class CatActividadGAEController : Controller
    {
        private readonly ICatActividadGAEService _service;

        public CatActividadGAEController(ICatActividadGAEService service)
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
        public async Task<IActionResult> Agregar([FromBody] CatActividadGAERequest request)
        {
            var usuario = User.Identity.Name;
            var result = await _service.AgregarAsync(request, usuario);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CatActividadGAERequest request)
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
