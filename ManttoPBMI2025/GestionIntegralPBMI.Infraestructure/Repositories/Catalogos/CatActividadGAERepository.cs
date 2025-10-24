using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActividadGAE;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestionIntegralPBMI.Core.Entities;


namespace GestionIntegralPBMI.Infraestructure.Repositories.Catalogos
{
    public class CatActividadGAERepository : ICatActividadGAEService
    {
        private readonly AppDbContext _context;

        public CatActividadGAERepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<List<CatActividadGAEResponse>> ConsultarAsync()
        {
            return await _context.CAT_ACTIVIDAD_GAEs
                .Select(x => new CatActividadGAEResponse
                {
                    IdActividadGAE = x.IdActividadGAE,
                    DescripcionActividadGAE = x.DescripcionActividadGAE,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).ToListAsync();
        }

        public async Task<CatActividadGAEResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_ACTIVIDAD_GAEs
                .Where(x => x.IdActividadGAE == id)
                .Select(x => new CatActividadGAEResponse
                {
                    IdActividadGAE = x.IdActividadGAE,
                    DescripcionActividadGAE = x.DescripcionActividadGAE,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteDuplicadoAsync(string descripcion)
        {
            return await _context.CAT_ACTIVIDAD_GAEs.AnyAsync(x =>
                x.DescripcionActividadGAE.ToLower() == descripcion.ToLower());
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatActividadGAERequest request, string usuario)
        {
            if (await ExisteDuplicadoAsync(request.DescripcionActividadGAE))
                return BaseResponse<string>.Error("La descripción ya existe.");

            var entidad = new CAT_ACTIVIDAD_GAE
            {
                DescripcionActividadGAE = request.DescripcionActividadGAE,
                UsuarioCreacion = "usuario",
                FechaCreacion = DateTime.Now
            };

            _context.CAT_ACTIVIDAD_GAEs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatActividadGAERequest request, string usuario)
        {
            var entidad = await _context.CAT_ACTIVIDAD_GAEs.FindAsync(id);

            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            if (await _context.CAT_ACTIVIDAD_GAEs
                .AnyAsync(x => x.DescripcionActividadGAE == request.DescripcionActividadGAE && x.IdActividadGAE != id))
                return BaseResponse<string>.Error("Ya existe otra actividad con la misma descripción.");

            entidad.DescripcionActividadGAE = request.DescripcionActividadGAE;
            entidad.UsuarioModificacion = usuario;
            entidad.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro actualizado correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_ACTIVIDAD_GAEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            _context.CAT_ACTIVIDAD_GAEs.Remove(entidad); // o entidad.Activo = false para eliminación lógica
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro eliminado correctamente.");
        }
    }
}
