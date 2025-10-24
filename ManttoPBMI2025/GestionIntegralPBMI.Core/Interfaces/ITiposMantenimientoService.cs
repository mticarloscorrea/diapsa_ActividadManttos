using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface ITiposMantenimientoService
    {
        Task<List<TipoMantenimientoDto>> ListAsync(string? q);
        Task<(bool ok, string? error)> CreateAsync(string descripcion, string user);
        Task<(bool ok, string? error)> UpdateAsync(int id, string descripcion, string user);
        Task<(bool ok, string? error)> DeleteAsync(int id);
    }
}
