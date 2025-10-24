using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
  
        public class CatCategoriaController : Controller
        {
            private readonly ICategoriasService _service;

            public CatCategoriaController(ICategoriasService service)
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
                var data = await _service.GetAsync(id);
                return Ok(data);
            }

            [HttpPost]
            public async Task<IActionResult> Agregar([FromBody] CategoriaDto request)
            {
                var usuario = User?.Identity?.Name ?? "webapp";
                var (ok, error) = await _service.CreateAsync(request?.Nombre ?? "", usuario);
                return Ok(new { success = ok, message = ok ? "Registrado" : error });
            }

            [HttpPost]
            public async Task<IActionResult> Actualizar(int id, [FromBody] CategoriaDto request)
            {
                var usuario = User?.Identity?.Name ?? "webapp";
                var (ok, error) = await _service.UpdateAsync(id, request?.Nombre ?? "", usuario);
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

