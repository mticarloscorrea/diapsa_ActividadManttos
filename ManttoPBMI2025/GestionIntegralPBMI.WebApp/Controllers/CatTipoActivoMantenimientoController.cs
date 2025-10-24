using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatTipoActivoMantenimientoController : Controller
    {
        private readonly ITipoActivoMantenimientoService _service;
        private readonly ICategoriasService _catService;

        public CatTipoActivoMantenimientoController(
            ITipoActivoMantenimientoService service,
            ICategoriasService catService)
        {
            _service = service;
            _catService = catService;
        }

        public IActionResult Index() => View();

        [HttpGet]
        public async Task<IActionResult> Consultar(string? q, int? categoriaId)
        {
            var data = await _service.ListAsync(q);
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarPorClave(int id)
        {
            var data = (await _service.ListAsync(null)).FirstOrDefault(x => x.TipoActivoID == id);
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCategorias()
        {
            var data = await _catService.ListAsync(null);
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] TipoActivoMantenimientoDto request)
        {
            var usuario = User?.Identity?.Name ?? "webapp";
            var (ok, error) = await _service.CreateAsync(request?.Nombre ?? "", request!.CategoriaID, usuario);
            return Ok(new { success = ok, message = ok ? "Registrado" : error });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] TipoActivoMantenimientoDto request)
        {
            var usuario = User?.Identity?.Name ?? "webapp";
            var (ok, error) = await _service.UpdateAsync(id, request?.Nombre ?? "", request!.CategoriaID, usuario);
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
