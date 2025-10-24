using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public class CategoriasService : ICategoriasService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public CategoriasService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<CategoriaDto>> ListAsync(string? q)
        {
            var qry = _uow.Categorias.Query();
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.Nombre.Contains(q));
            return await qry.OrderBy(x => x.Nombre)
                .Select(x => new CategoriaDto { CategoriaID = x.CategoriaID, Nombre = x.Nombre })
                .ToListAsync();
        }

        public Task<CategoriaDto?> GetAsync(int id) =>
            _uow.Categorias.Query().Where(x => x.CategoriaID == id)
                .Select(x => new CategoriaDto { CategoriaID = x.CategoriaID, Nombre = x.Nombre })
                .FirstOrDefaultAsync();

        public async Task<(bool ok, string? error)> CreateAsync(string nombre, string user)
        {
            var g = Guard.NotEmpty(nombre, "Nombre"); if (!g.ok) return g;
            var val = nombre.Trim();
            var dup = await _uow.Categorias.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower());
            if (dup) return (false, "Duplicado: ya existe una Categoría con ese nombre.");
            await _uow.Categorias.AddAsync(new CatCategorium { Nombre = val, FechaCreacion = DateTime.Now, UsuarioCreacion = user });
            await _uow.SaveAsync();
            return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(int id, string nombre, string user)
        {
            var g = Guard.NotEmpty(nombre, "Nombre"); if (!g.ok) return g;
            var e = await _uow.Categorias.GetAsync(id); if (e == null) return (false, "No encontrado.");
            var val = nombre.Trim();
            var dup = await _uow.Categorias.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower() && x.CategoriaID != id);
            if (dup) return (false, "Duplicado: ya existe una Categoría con ese nombre.");
            e.Nombre = val; e.FechaModificacion = DateTime.Now; e.UsuarioModificacion = user;
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.Categorias.GetAsync(id); if (e == null) return (false, "No encontrado.");
            _uow.Categorias.Remove(e); await _uow.SaveAsync(); return (true, null);
        }
    }

}
