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
    public class TiposEquipoService : ITiposEquipoService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public TiposEquipoService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<TipoEquipoDto>> ListAsync(string? q)
        {
            var qry = _uow.TiposEquipo.Query();
            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.DescripcionTipoEquipo.Contains(q) || (x.CodigoTipoEquipo ?? "").Contains(q));

            return await qry.OrderBy(x => x.DescripcionTipoEquipo)
                .Select(x => new TipoEquipoDto
                {
                    IdTipoEquipo = x.IdTipoEquipo,
                    DescripcionTipoEquipo = x.DescripcionTipoEquipo,
                    CodigoTipoEquipo = x.CodigoTipoEquipo
                }).ToListAsync();
        }

        public async Task<(bool ok, string? error)> CreateAsync(string descripcion, string? codigo, string user)
        {
            if (string.IsNullOrWhiteSpace(descripcion)) return (false, "Descripción requerida.");
            var desc = descripcion.Trim();
            var dup = await _uow.TiposEquipo.ExistsAsync(x =>
                x.DescripcionTipoEquipo.ToLower() == desc.ToLower() && (x.CodigoTipoEquipo ?? "") == (codigo ?? "")
            );
            if (dup) return (false, "Duplicado (Descripción + Código).");

            await _uow.TiposEquipo.AddAsync(new CAT_TIPOS_EQUIPO
            {
                DescripcionTipoEquipo = desc,
                CodigoTipoEquipo = codigo,
                FechaCreacion = DateTime.Now,
                UsuarioCreacion = user
            });
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(int id, string descripcion, string? codigo, string user)
        {
            var e = await _uow.TiposEquipo.GetAsync(id); if (e == null) return (false, "No encontrado.");
            var desc = (descripcion ?? "").Trim(); if (string.IsNullOrWhiteSpace(desc)) return (false, "Descripción requerida.");

            var dup = await _uow.TiposEquipo.ExistsAsync(x =>
                x.DescripcionTipoEquipo.ToLower() == desc.ToLower() &&
                (x.CodigoTipoEquipo ?? "") == (codigo ?? "") &&
                x.IdTipoEquipo != id
            );
            if (dup) return (false, "Duplicado.");

            e.DescripcionTipoEquipo = desc; e.CodigoTipoEquipo = codigo;
            e.FechaModificacion = DateTime.Now; e.UsuarioModificacion = user;
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.TiposEquipo.GetAsync(id); if (e == null) return (false, "No encontrado.");
            _uow.TiposEquipo.Remove(e); await _uow.SaveAsync(); return (true, null);
        }
    }

}
