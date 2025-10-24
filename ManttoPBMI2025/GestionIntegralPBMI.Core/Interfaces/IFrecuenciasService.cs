using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface IFrecuenciasService
    {
        Task<List<FrecuenciaDto>> ListAsync(string? q);
        Task<(bool ok, string? error)> CreateAsync(FrecuenciaDto dto, string user);
        Task<(bool ok, string? error)> UpdateAsync(FrecuenciaDto dto, string user);
        Task<(bool ok, string? error)> DeleteAsync(int id);
    }
}
