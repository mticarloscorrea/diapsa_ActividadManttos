using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.Interfaces;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class FiltrosController : Controller
    {
        private readonly IFiltrosService _service;
        public FiltrosController(IFiltrosService service) { _service = service; }

        [HttpGet]
        public async Task<JsonResult> ConsultarSubdirecciones() => Json(await _service.ConsultarSubdireccionesAsync());

        [HttpGet]
        public async Task<JsonResult> ObtenerActivos(int subdireccionId) => Json(await _service.ObtenerActivosAsync(subdireccionId));

        [HttpGet]
        public async Task<JsonResult> ObtenerMunicipios(int entidadId) => Json(await _service.ObtenerMunicipiosAsync(entidadId));

        [HttpGet]
        public async Task<JsonResult> ObtenerInstalaciones(int activoId) => Json(await _service.ObtenerInstalacionesAsync(activoId));

        [HttpGet]
        public async Task<JsonResult> ObtenerUbicacionesTecnicas(int activoId, int grupoId) => Json(await _service.ObtenerInstalacionesByGrupoAsync(activoId, grupoId));

        [HttpGet]
        public async Task<JsonResult> ObtenerGrupoInstalacionesDuctos() => Json(await _service.ObtenerGrupoInstalacionesDuctosAsync());

        [HttpGet]
        public async Task<JsonResult> ObtenerTiposEquipos() => Json(await _service.ObtenerTiposEquipoAsync());

        [HttpGet]
        public async Task<JsonResult> ObtenerTiposEquipo() => Json(await _service.ObtenerTiposEquipoAsync());

        [HttpGet]
        public async Task<JsonResult> ObtenerEquipos(int idInstalacion, int idTipoEquipo, int idActivoProduccion)
            => Json(await _service.ObtenerEquiposAsync(idInstalacion, idTipoEquipo, idActivoProduccion));

        [HttpGet]
        public async Task<JsonResult> ObtenerTiposMantenimiento()
            => Json(await _service.ObtenerTiposMantenimientoAsync());

        [HttpGet]
        public async Task<IActionResult> ObtenerCatalogosEquipos()
        {
            var result = await _service.ObtenerCatalogosEquiposAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerCatalogosCategoria()
        {
            var result = await _service.ObtenerCatalogoCategoriaAsync();
            return Ok(result);
        }


    }
}