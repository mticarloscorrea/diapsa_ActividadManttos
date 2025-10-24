using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatUnidadActividadController : Controller
    {
        private readonly IUnidadesActividadService _service;
        public CatUnidadActividadController(IUnidadesActividadService service) { _service = service; }

        public IActionResult Index() => View();

        [HttpGet] public async Task<IActionResult> Consultar() => Ok(await _service.ListAsync(null));

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var data = (await _service.ListAsync(null)).FirstOrDefault(x => x.UnidadMedidaActividadID == id);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] UnidadActividadDto request)
        {
            var (ok, error) = await _service.CreateAsync(request?.Nombre ?? "", User?.Identity?.Name ?? "webapp");
            return Ok(new { success = ok, message = ok ? "Registrado" : error });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] UnidadActividadDto request)
        {
            var (ok, error) = await _service.UpdateAsync(id, request?.Nombre ?? "", User?.Identity?.Name ?? "webapp");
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
