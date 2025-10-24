using System.Collections.Generic;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.AutorizaActividad;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface IAutorizaActividadRepository
    {
        Task<List<AutorizaActividadResponse>> ObtenerActividadesAsync(AutorizaActividadFiltroRequest filtro);
        Task<List<string>> ObtenerAniosAsync();
        Task GuardarAutorizacionesAsync(List<long> idActividades, string anio);
        Task<List<PotActividadResponse>> ObtenerActividadesPorPotAsync(string anio, int pot);
        Task<PresupuestoActivoResponse> ObtenerPresupuestoAsync(int idActivo, int anio);
        Task<Dictionary<int, decimal>> ObtenerTotalesPorPotAsync(int anio, int idActivoProduccion);
    }
}