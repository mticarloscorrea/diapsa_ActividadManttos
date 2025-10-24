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
    public class ClasesActividadService : IClasesActividadService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public ClasesActividadService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<ClaseActividadDto>> ListAsync(string? q)
        {
            var qry = _uow.Clases.Query();
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.Nombre.Contains(q));
            return await qry.OrderBy(x => x.Nombre)
                .Select(x => new ClaseActividadDto { ClaseActividadID = x.ClaseActividadID, Nombre = x.Nombre })
                .ToListAsync();
        }

        public async Task<(bool ok, string? error)> CreateAsync(string nombre, string user)
        {
            var g = Guard.NotEmpty(nombre, "Nombre"); if (!g.ok) return g;
            var val = nombre.Trim();
            var dup = await _uow.Clases.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower());
            if (dup) return (false, "Duplicado.");
            await _uow.Clases.AddAsync(new CatClaseActividad { Nombre = val, FechaCreacion = DateTime.Now, UsuarioCreacion = user });
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(int id, string nombre, string user)
        {
            var g = Guard.NotEmpty(nombre, "Nombre"); if (!g.ok) return g;
            var e = await _uow.Clases.GetAsync(id); if (e == null) return (false, "No encontrado.");
            var val = nombre.Trim();
            var dup = await _uow.Clases.ExistsAsync(x => x.Nombre.ToLower() == val.ToLower() && x.ClaseActividadID != id);
            if (dup) return (false, "Duplicado.");
            e.Nombre = val; e.FechaModificacion = DateTime.Now; e.UsuarioModificacion = user;
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.Clases.GetAsync(id); if (e == null) return (false, "No encontrado.");
            _uow.Clases.Remove(e); await _uow.SaveAsync(); return (true, null);
        }
    }

}
