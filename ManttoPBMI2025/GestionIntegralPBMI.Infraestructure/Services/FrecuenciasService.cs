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
    public class FrecuenciasService : IFrecuenciasService
    {
        private readonly ICatalogosActividadesUnitOfWork _uow;
        public FrecuenciasService(ICatalogosActividadesUnitOfWork uow) { _uow = uow; }

        public async Task<List<FrecuenciaDto>> ListAsync(string? q)
        {
            var qry = _uow.Frecuencias.Query();
            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => (x.Frecuencia ?? "").Contains(q) || (x.FrecuenciaDescGAM ?? "").Contains(q));

            return await qry.OrderBy(x => x.Prioridad).ThenBy(x => x.Frecuencia)
                .Select(x => new FrecuenciaDto
                {
                    IdFrecuencia = x.IdFrecuencia,
                    Frecuencia = x.Frecuencia,
                    FrecuenciaDecimal = x.FrecuenciaDecimal,
                    FrecuenciaDescGAM = x.FrecuenciaDescGAM,
                    TipoFrecuencia = x.TipoFrecuencia,
                    Prioridad = x.Prioridad
                }).ToListAsync();
        }

        public async Task<(bool ok, string? error)> CreateAsync(FrecuenciaDto dto, string user)
        {
            if (dto.Frecuencia == null && dto.FrecuenciaDecimal == null)
                return (false, "Capture Frecuencia o FrecuenciaDecimal.");

            var dup = await _uow.Frecuencias.ExistsAsync(x =>
                (x.Frecuencia ?? "") == (dto.Frecuencia ?? "") &&
                x.FrecuenciaDecimal == dto.FrecuenciaDecimal &&
                (x.TipoFrecuencia ?? "") == (dto.TipoFrecuencia ?? "")
            );
            if (dup) return (false, "Duplicado (Frecuencia + Decimal + Tipo).");

            await _uow.Frecuencias.AddAsync(new CAT_FRECUENCIum
            {
                Frecuencia = dto.Frecuencia,
                FrecuenciaDecimal = dto.FrecuenciaDecimal,
                FrecuenciaDescGAM = dto.FrecuenciaDescGAM,
                TipoFrecuencia = dto.TipoFrecuencia,
                Prioridad = dto.Prioridad,
                FechaCreacion = DateTime.Now,
                UsuarioCreacion = user
            });
            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> UpdateAsync(FrecuenciaDto dto, string user)
        {
            var e = await _uow.Frecuencias.GetAsync(dto.IdFrecuencia);
            if (e == null) return (false, "No encontrado.");
            if (dto.Frecuencia == null && dto.FrecuenciaDecimal == null)
                return (false, "Capture Frecuencia o FrecuenciaDecimal.");

            var dup = await _uow.Frecuencias.ExistsAsync(x =>
                (x.Frecuencia ?? "") == (dto.Frecuencia ?? "") &&
                x.FrecuenciaDecimal == dto.FrecuenciaDecimal &&
                (x.TipoFrecuencia ?? "") == (dto.TipoFrecuencia ?? "") &&
                x.IdFrecuencia != dto.IdFrecuencia
            );
            if (dup) return (false, "Duplicado.");

            e.Frecuencia = dto.Frecuencia;
            e.FrecuenciaDecimal = dto.FrecuenciaDecimal;
            e.FrecuenciaDescGAM = dto.FrecuenciaDescGAM;
            e.TipoFrecuencia = dto.TipoFrecuencia;
            e.Prioridad = dto.Prioridad;
            e.FechaModificacion = DateTime.Now;
            e.UsuarioModificacion = user;

            await _uow.SaveAsync(); return (true, null);
        }

        public async Task<(bool ok, string? error)> DeleteAsync(int id)
        {
            var e = await _uow.Frecuencias.GetAsync(id);
            if (e == null) return (false, "No encontrado.");
            _uow.Frecuencias.Remove(e);
            await _uow.SaveAsync(); return (true, null);
        }
    }
}
