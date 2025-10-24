using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public class TiposMantenimientoService : ITiposMantenimientoService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public TiposMantenimientoService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<TipoMantenimientoDto>> ListAsync(string? q)
        {
            var qry = _uow.TiposMantto.Query();
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.DescripcionTipoMantenimiento.Contains(q));
            return await qry.OrderBy(x => x.DescripcionTipoMantenimiento)
                .Select(x => new TipoMantenimientoDto
                {
                    IdTipoMantenimiento = x.IdTipoMantenimiento,
                    DescripcionTipoMantenimiento = x.DescripcionTipoMantenimiento
                }).ToListAsync();
        }

        public async Task<(bool ok, string? error)> CreateAsync(string descripcion, string user)
        {
            if (string.IsNullOrWhiteSpace(descripcion)) return (false, "Descripción requerida.");
            var val = descripcion.Trim();
            var dup = await _uow.TiposMantto.ExistsAsync(x => x.DescripcionTipoMantenimiento.ToLower() == val.ToLower());
            if (dup) return (false, "Duplicado.");

            await _uow.TiposMantto.AddAsync(new CAT_TIPOS_MANTENIMIENTO
            {
                DescripcionTipoMantenimiento = val,
                FechaCreacion = DateTime.Now,
                UsuarioCreacion = user
            });
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(int id, string descripcion, string user)
        {
            var e = await _uow.TiposMantto.GetAsync(id); if (e == null) return (false, "No encontrado.");
            var val = (descripcion ?? "").Trim(); if (string.IsNullOrWhiteSpace(val)) return (false, "Descripción requerida.");

            var dup = await _uow.TiposMantto.ExistsAsync(x => x.DescripcionTipoMantenimiento.ToLower() == val.ToLower() && x.IdTipoMantenimiento != id);
            if (dup) return (false, "Duplicado.");

            e.DescripcionTipoMantenimiento = val;
            e.FechaModificacion = DateTime.Now; e.UsuarioModificacion = user;
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.TiposMantto.GetAsync(id); if (e == null) return (false, "No encontrado.");
            _uow.TiposMantto.Remove(e); await _uow.SaveAsync(); return (true, null);
        }
    }
}
