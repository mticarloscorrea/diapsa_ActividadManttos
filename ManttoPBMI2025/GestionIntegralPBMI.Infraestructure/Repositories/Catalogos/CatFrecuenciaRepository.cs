using GestionIntegralPBMI.Core.DTOs.Catalogos.CatFrecuencia;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionIntegralPBMI.Infraestructure.Data;
using GestionIntegralPBMI.Core.Entities;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Catalogos
{
    public class CatFrecuenciaRepository : ICatFrecuenciaService
    {
        private readonly AppDbContext _context;

        public CatFrecuenciaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CatFrecuenciaResponse>> ConsultarAsync()
        {
            return await _context.CAT_FRECUENCIAs
                .Select(x => new CatFrecuenciaResponse
                {
                    IdFrecuencia = x.IdFrecuencia,
                    Frecuencia = x.Frecuencia,
                    FrecuenciaDecimal = x.FrecuenciaDecimal,
                    FrecuenciaDescGAM = x.FrecuenciaDescGAM,
                    FechaCreacion = x.FechaCreacion,
                    UsuarioCreacion = x.UsuarioCreacion
                }).ToListAsync();
        }

        public async Task<CatFrecuenciaResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_FRECUENCIAs
                .Where(x => x.IdFrecuencia == id)
                .Select(x => new CatFrecuenciaResponse
                {
                    IdFrecuencia = x.IdFrecuencia,
                    Frecuencia = x.Frecuencia,
                    FrecuenciaDecimal = x.FrecuenciaDecimal,
                    FrecuenciaDescGAM = x.FrecuenciaDescGAM,
                    FechaCreacion = x.FechaCreacion,
                    UsuarioCreacion = x.UsuarioCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatFrecuenciaRequest request, string usuario)
        {
            var entidad = new CAT_FRECUENCIum
            {
                Frecuencia = request.Frecuencia,
                FrecuenciaDecimal = request.FrecuenciaDecimal,
                FrecuenciaDescGAM = request.FrecuenciaDescGAM,
                UsuarioCreacion = usuario,
                FechaCreacion = DateTime.Now
            };

            _context.CAT_FRECUENCIAs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatFrecuenciaRequest request, string usuario)
        {
            var entidad = await _context.CAT_FRECUENCIAs.FindAsync(id);

            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            entidad.Frecuencia = request.Frecuencia;
            entidad.FrecuenciaDecimal = request.FrecuenciaDecimal;
            entidad.FrecuenciaDescGAM = request.FrecuenciaDescGAM;
            entidad.UsuarioModificacion = usuario;
            entidad.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro actualizado correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_FRECUENCIAs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            _context.CAT_FRECUENCIAs.Remove(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro eliminado correctamente.");
        }
    }
}
