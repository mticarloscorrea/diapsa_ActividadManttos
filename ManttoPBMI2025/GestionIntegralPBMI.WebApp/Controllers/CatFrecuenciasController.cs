using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatFrecuenciasController : Controller
    {
        private readonly IFrecuenciasService _service;

        public CatFrecuenciasController(IFrecuenciasService service)
        {
            _service = service;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            var data = await _service.ListAsync(null);
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var m = (await _service.ListAsync(null)).FirstOrDefault(x => x.IdFrecuencia == id);
            return Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] FrecuenciaDto request)
        {
            var usuario = User?.Identity?.Name ?? "webapp";
            var (ok, error) = await _service.CreateAsync(request, usuario);
            return Ok(new { success = ok, message = ok ? "Registrado" : error });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] FrecuenciaDto request)
        {
            var usuario = User?.Identity?.Name ?? "webapp";
            request.IdFrecuencia = id;
            var (ok, error) = await _service.UpdateAsync(request, usuario);
            return Ok(new { success = ok, message = ok ? "Actualizado" : error });
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id)
        {
            var (ok, error) = await _service.DeleteAsync(id);
            var status = ok ? 200 : 400;
            return StatusCode(status, new { success = ok, message = ok ? "Eliminado" : error, StatusCode = status.ToString() });
        }
    }
}
