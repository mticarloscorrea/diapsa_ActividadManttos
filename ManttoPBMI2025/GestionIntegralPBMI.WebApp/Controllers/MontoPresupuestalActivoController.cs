using GestionIntegralPBMI.Core.Interfaces.Mantenimiento;
using GestionIntegralPBMI.Infraestructure;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    [Route("MontoPresupuestalActivo")]
    public class MontoPresupuestalActivoController : Controller
    {
        
  
            private readonly IMontoPresupuestalActivoRepository _service;

            public MontoPresupuestalActivoController(IMontoPresupuestalActivoRepository service)
            {
                _service = service;
            }

            public IActionResult Index()
            {
                return View();
            }

            [HttpGet("Consultar")]
            public async Task<IActionResult> Consultar()
            {
                var datos = await _service.ConsultarAsync();
                return Json(datos);
            }

            [HttpGet("ConsultarPorId/{id}")]
            public async Task<IActionResult> ConsultarPorId(long id)
            {
                var item = await _service.ConsultarPorIdAsync(id);
                if (item == null)
                    return NotFound();

                return Json(item);
            }

            [HttpPost("Agregar")]
            public async Task<IActionResult> Agregar([FromBody] MontoPresupuestalActivo model)
        {
            model.IdMontoPresupuestal = 0; //  IMPORTANTE: Forzar insert
            var resultado = await _service.AgregarAsync(model);
                return Json(resultado);
            }

            [HttpPost("Actualizar/{id}")]
            public async Task<IActionResult> Actualizar(long id, [FromBody] MontoPresupuestalActivo model)
            {
                var resultado = await _service.ActualizarAsync(id, model);
                return Json(resultado);
            }

            [HttpDelete("Eliminar/{id}")]
            public async Task<IActionResult> Eliminar(long id)
            {
                var resultado = await _service.EliminarAsync(id);
                return Json(resultado);
            }
        }
    }

