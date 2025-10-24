using System.Collections.Generic;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;
using GestionIntegralPBMI.Core.DTOs.Combo;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface IFiltrosRepository
    {
        Task<List<ComboDTO>> ConsultarSubdireccionesAsync();
        Task<List<ComboDTO>> ObtenerActivosAsync(int subdireccionId);
        Task<List<ComboDTO>> ObtenerMunicipiosAsync(int entidadId);
        Task<List<ComboDTO>> ObtenerInstalacionesAsync(int activoId);
        Task<List<ComboDTO>> ObtenerInstalacionesByGrupoAsync(int activoId, int grupoId);
        Task<List<ComboDTO>> ObtenerGrupoInstalacionesDuctosAsync();
        Task<List<ComboDTO>> ObtenerTiposEquipoAsync();
        Task<List<ComboDTO>> ObtenerEquiposAsync(int idInstalacion, int idTipoEquipo, int idActivoProduccion);
        Task<List<ComboDTO>> ObtenerTiposMantenimientoAsync();
        Task<EquiposDTO> ObtenerCatalogosEquiposAsync();

        Task<List<ComboDTO>> ObterCatalogoCategoriaAsync();
    }
}