using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Responses.Common;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.ActividadMantto
{
    public interface IActividadMantenimientoRepository
    {
        





        // Catálogos
        Task<IReadOnlyList<(int Id, string Nombre)>> GetClasesAsync(CancellationToken ct);
        Task<IReadOnlyList<(int Id, string Nombre)>> GetCategoriasAsync(CancellationToken ct);
        Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposEquipoByCategoriaAsync(int categoriaId, CancellationToken ct); // (opcional en UI actual)
        Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposActivosAsync(CancellationToken ct);
        Task<IReadOnlyList<(int Id, string Nombre)>> GetFrecuenciasAsync(CancellationToken ct);
        // IActividadMantenimientoRepository.cs
        Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposActivosByCategoriaAsync(int categoriaId, CancellationToken ct);


        // MATRIZ (filas = Actividad–Frecuencia, columnas = Tipos de Activo)
        Task<IReadOnlyList<ActividadMatrizFilaDto>> GetMatrizPorCategoriaAsync(int categoriaId, CancellationToken ct);

        // (Compatibilidad) matriz por clase/tipoEq si aún la usas en otro lugar
        Task<IReadOnlyList<ActividadMatrizDto>> GetMatrizAsync(int categoriaId, int idTipoEquipo, int claseActividadId, CancellationToken ct);

        // CRUD / Sincronización (multi-frecuencia + TA replicados en todas las AF vigentes)
        Task<int> UpsertActividadAsync(ActividadUpsertRequest req, string user, CancellationToken ct);

        // Toggle de una celda (AF × TipoActivo)
        Task<bool> ToggleAplicacionAsync(int actividadFrecuenciaId, int tipoActivoId, bool aplica, string user, CancellationToken ct);

        Task<BaseResponse> DeleteActividadAsync(int actividadId, CancellationToken ct);
        Task<Actividad?> GetActividadByIdAsync(int id, CancellationToken ct);
    }
}
