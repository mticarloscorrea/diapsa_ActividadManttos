using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatTipoEquipoController : Controller
    {
        private readonly ITiposEquipoService _service;
        public CatTipoEquipoController(ITiposEquipoService service) { _service = service; }

        public IActionResult Index() => View();

        [HttpGet] public async Task<IActionResult> Consultar() => Ok(await _service.ListAsync(null));

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var m = (await _service.ListAsync(null)).FirstOrDefault(x => x.IdTipoEquipo == id);
            return Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] TipoEquipoDto request)
        {
            var (ok, error) = await _service.CreateAsync(request?.DescripcionTipoEquipo ?? "", request?.CodigoTipoEquipo, User?.Identity?.Name ?? "webapp");
            return Ok(new { success = ok, message = ok ? "Registrado" : error });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] TipoEquipoDto request)
        {
            var (ok, error) = await _service.UpdateAsync(id, request?.DescripcionTipoEquipo ?? "", request?.CodigoTipoEquipo, User?.Identity?.Name ?? "webapp");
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
