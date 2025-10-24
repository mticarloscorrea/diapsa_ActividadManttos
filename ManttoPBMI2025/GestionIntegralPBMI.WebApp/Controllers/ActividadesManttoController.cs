using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Core.Interfaces.ActividadMantto;
using Microsoft.AspNetCore.Mvc;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class ActividadesManttoController : Controller
    {
        private readonly IActividadMantenimientoRepository _repo;

        public ActividadesManttoController(IActividadMantenimientoRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> ConsultarActividad(int id, CancellationToken ct)
        {
            var data = await _repo.GetActividadByIdAsync(id, ct); // implementa en repo si no existe
            if (data == null) return NotFound();
            return Ok(new
            {
                data.ActividadID,
                data.CategoriaID,
                data.ClaseActividadID,
                data.Descripcion,
                data.IdTipoMantenimiento,
                data.UnidadMedidaActividadID
            });
        }
        // Tabs dinámicos por Categoría
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var categorias = await _repo.GetCategoriasAsync(ct); // (Id, Nombre)
            var tiposActivos = await _repo.GetTiposActivosAsync(ct); // para headers de columnas dinámicas

            var vm = new ActividadesMatrizVm
            {
                Categorias = categorias.Select(c => new IdNameVm { Id = c.Id, Nombre = c.Nombre }).ToList(),
                TiposActivos = tiposActivos.Select(t => new IdNameVm { Id = t.Id, Nombre = t.Nombre }).ToList()
            };
            return View(vm);
        }
        // ActividadesManttoController.cs
        [HttpGet]
        public async Task<IActionResult> ObtenerTiposActivos(int categoriaId, CancellationToken ct)
        {
            var data = await _repo.GetTiposActivosByCategoriaAsync(categoriaId, ct);
            return Ok(data.Select(x => new { id = x.Id, nombre = x.Nombre }));
        }
        // Data para la matriz (una fila por Actividad-Frecuencia)
        [HttpGet]
        public async Task<IActionResult> MatrizPorCategoria(int categoriaId, CancellationToken ct)
        {
            var data = await _repo.GetMatrizPorCategoriaAsync(categoriaId, ct);
            return Ok(data);
        }
        [HttpGet]
        public async Task<IActionResult> ObtenerClases(CancellationToken ct)
        {
            var data = await _repo.GetClasesAsync(ct);
            return Ok(data.Select(x => new { id = x.Id, nombre = x.Nombre }));
        }
        // Toggle de celda (checkbox)
        [HttpPost]
        public async Task<IActionResult> ToggleAplicacion(int afId, int tipoActivoId, bool aplica, CancellationToken ct)
        {
            var user = User?.Identity?.Name ?? "webapp";
            var ok = await _repo.ToggleAplicacionAsync(afId, tipoActivoId, aplica, user, ct);
            return Ok(new { success = ok });
        }

        // Data API: filtra por Categoría + Clase; sin TipoEquipo
        [HttpGet]
        public async Task<IActionResult> Consultar(int claseId, int categoriaId, CancellationToken ct)
        {
            var data = await _repo.GetMatrizAsync(categoriaId, 0, claseId, ct);
            return Ok(data);
        }

      

        [HttpGet]
        public async Task<IActionResult> ObtenerFrecuencias(CancellationToken ct)
        {
            var data = await _repo.GetFrecuenciasAsync(ct);
            return Ok(data.Select(x => new { id = x.Id, nombre = x.Nombre }));
        }

        [HttpPost]
        public async Task<IActionResult> Agregar([FromBody] ActividadUpsertRequest request, CancellationToken ct)
        {
            if (request.FrecuenciasIds is null || request.FrecuenciasIds.Count == 0)
                return Ok(new { success = false, message = "Selecciona al menos una frecuencia." });

            var user = User?.Identity?.Name ?? "webapp";
            var id = await _repo.UpsertActividadAsync(request, user, ct);
            return Ok(new { success = id > 0, id, message = id > 0 ? "Registrado" : "No se pudo registrar" });
        }

        [HttpPost]
        public async Task<IActionResult> Actualizar(int id, [FromBody] ActividadUpsertRequest request, CancellationToken ct)
        {
            if (request.FrecuenciasIds is null || request.FrecuenciasIds.Count == 0)
                return Ok(new { success = false, message = "Selecciona al menos una frecuencia." });

            request.ActividadID = id;
            var user = User?.Identity?.Name ?? "webapp";
            var resId = await _repo.UpsertActividadAsync(request, user, ct);
            return Ok(new { success = resId > 0, message = resId > 0 ? "Actualizado" : "No se pudo actualizar" });
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
        {
            var res = await _repo.DeleteActividadAsync(id, ct);
            var status = res.Ok ? 200 : 400;
            return StatusCode(status, new { success = res.Ok, message = res.Message?.Length > 0 ? res.Message : (res.Ok ? "Eliminado" : "No se pudo eliminar"), StatusCode = status.ToString() });
        }
    }

    // ViewModels
    // ViewModels
    public sealed class ActividadesMatrizVm
    {
        public List<IdNameVm> Categorias { get; set; } = new();
        public List<IdNameVm> TiposActivos { get; set; } = new();
    }

    public sealed class IdNameVm
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
    }
}
