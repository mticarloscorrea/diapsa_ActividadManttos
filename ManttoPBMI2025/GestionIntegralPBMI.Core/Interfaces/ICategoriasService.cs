using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface ICategoriasService
    {
        Task<List<CategoriaDto>> ListAsync(string? q);
        Task<CategoriaDto?> GetAsync(int id);
        Task<(bool ok, string? error)> CreateAsync(string nombre, string user);
        Task<(bool ok, string? error)> UpdateAsync(int id, string nombre, string user);
        Task<(bool ok, string? error)> DeleteAsync(int id);
    }
}
