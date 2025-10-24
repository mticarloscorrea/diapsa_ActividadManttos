
using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatTipoMantenimientoController : Controller
    {
        private readonly ITiposMantenimientoService _service;
        public CatTipoMantenimientoController(ITiposMantenimientoService service) { _service = service; }

        public IActionResult Index() => View();

        [HttpGet] public async Task<IActionResult> Consultar() => Ok(await _service.ListAsync(null));

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var data = (await _service.ListAsync(null)).FirstOrDefault(x => x.IdTipoMantenimiento == id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] TipoMantenimientoDto request)
        {
            var (ok, error) = await _service.CreateAsync(request?.DescripcionTipoMantenimiento ?? "", User?.Identity?.Name ?? "webapp");
            return Ok(new { success = ok, message = ok ? "Registrado" : error });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] TipoMantenimientoDto request)
        {
            var (ok, error) = await _service.UpdateAsync(id, request?.DescripcionTipoMantenimiento ?? "", User?.Identity?.Name ?? "webapp");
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
