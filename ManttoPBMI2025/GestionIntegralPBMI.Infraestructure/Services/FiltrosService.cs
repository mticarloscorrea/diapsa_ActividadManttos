using System.Collections.Generic;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;
using GestionIntegralPBMI.Core.DTOs.Combo;
using GestionIntegralPBMI.Core.Interfaces;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public class FiltrosService : IFiltrosService
    {
        private readonly IFiltrosRepository _repo;
        public FiltrosService(IFiltrosRepository repo) { _repo = repo; }

        public Task<List<ComboDTO>> ConsultarSubdireccionesAsync() => _repo.ConsultarSubdireccionesAsync();
        public Task<List<ComboDTO>> ObtenerActivosAsync(int subdireccionId) => _repo.ObtenerActivosAsync(subdireccionId);
        public Task<List<ComboDTO>> ObtenerMunicipiosAsync(int entidadId) => _repo.ObtenerMunicipiosAsync(entidadId);
        public Task<List<ComboDTO>> ObtenerInstalacionesAsync(int activoId) => _repo.ObtenerInstalacionesAsync(activoId);
        public Task<List<ComboDTO>> ObtenerInstalacionesByGrupoAsync(int activoId, int grupoId) => _repo.ObtenerInstalacionesByGrupoAsync(activoId, grupoId);
        public Task<List<ComboDTO>> ObtenerGrupoInstalacionesDuctosAsync() => _repo.ObtenerGrupoInstalacionesDuctosAsync();
        public Task<List<ComboDTO>> ObtenerTiposEquipoAsync() => _repo.ObtenerTiposEquipoAsync();
        public Task<List<ComboDTO>> ObtenerEquiposAsync(int idInstalacion, int idTipoEquipo, int idActivoProduccion) => _repo.ObtenerEquiposAsync(idInstalacion, idTipoEquipo, idActivoProduccion);
        public Task<List<ComboDTO>> ObtenerTiposMantenimientoAsync() => _repo.ObtenerTiposMantenimientoAsync();
        public Task<EquiposDTO> ObtenerCatalogosEquiposAsync() => _repo.ObtenerCatalogosEquiposAsync();
        public Task<List<ComboDTO>> ObtenerCatalogoCategoriaAsync() => _repo.ObterCatalogoCategoriaAsync();
    }
}