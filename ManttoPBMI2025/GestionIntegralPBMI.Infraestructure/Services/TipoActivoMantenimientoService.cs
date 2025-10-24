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
    public class TipoActivoMantenimientoService : ITipoActivoMantenimientoService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public TipoActivoMantenimientoService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<TipoActivoMantenimientoDto>> ListAsync(string? q)
        {
            var qry = _uow.TiposActivo.Query().Include(x => x.Categoria);
            if (!string.IsNullOrWhiteSpace(q)) qry = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<CatTipoActivoMantenimiento, CatCategorium>)qry.Where(x => x.Nombre.Contains(q));
           // if (categoriaId.HasValue) qry = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<CatTipoActivoMantenimiento, CatCategorium>)qry.Where(x => x.CategoriaID == categoriaId.Value);

            return await qry.OrderBy(x => x.Nombre)
                .Select(x => new TipoActivoMantenimientoDto
                {
                    TipoActivoID = x.TipoActivoID,
                    Nombre = x.Nombre,
                    CategoriaID = x.CategoriaID,
                    Categoria = x.Categoria!.Nombre
                }).ToListAsync();
        }

        public async Task<(bool ok, string? error)> CreateAsync(string nombre, int categoriaId, string user)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return (false, "Nombre requerido.");
            if (categoriaId <= 0) return (false, "Categoría requerida.");
            var val = nombre.Trim();

            var dup = await _uow.TiposActivo.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower() && x.CategoriaID == categoriaId);
            if (dup) return (false, "Duplicado (Nombre + Categoría).");

            await _uow.TiposActivo.AddAsync(new CatTipoActivoMantenimiento
            {
                Nombre = val,
                CategoriaID = categoriaId,
                FechaCreacion = DateTime.Now,
                UsuarioCreacion = user
            });
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(int id, string nombre, int categoriaId, string user)
        {
            var e = await _uow.TiposActivo.GetAsync(id); if (e == null) return (false, "No encontrado.");
            var val = (nombre ?? "").Trim(); if (string.IsNullOrWhiteSpace(val)) return (false, "Nombre requerido.");
            if (categoriaId <= 0) return (false, "Categoría requerida.");
            var dup = await _uow.TiposActivo.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower() && x.CategoriaID == categoriaId && x.TipoActivoID != id);
            if (dup) return (false, "Duplicado.");

            e.Nombre = val; e.CategoriaID = categoriaId; e.FechaModificacion = DateTime.Now; e.UsuarioModificacion = user;
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.TiposActivo.GetAsync(id); if (e == null) return (false, "No encontrado.");
            _uow.TiposActivo.Remove(e); await _uow.SaveAsync(); return (true, null);
        }
    }
}
