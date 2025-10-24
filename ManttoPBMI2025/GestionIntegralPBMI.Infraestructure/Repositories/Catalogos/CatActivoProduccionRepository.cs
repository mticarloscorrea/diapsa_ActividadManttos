using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion;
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
    public class CatActivoProduccionRepository : ICatActivoProduccionService
    {
        private readonly AppDbContext _context;

        public CatActivoProduccionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CatActivoProduccionResponse>> ConsultarAsync()
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs
                .Include(x => x.Subdireccion)
                .Select(x => new CatActivoProduccionResponse
                {
                    id = x.IdActivoProduccion,
                    Clave = x.Clave,
                    Descripcion = x.DescripcionActivo,
                    ClaveSubdireccion = x.SubdireccionId,
                    NombreSubdireccion = x.Subdireccion.DescripcionSubdireccion,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).ToListAsync();
        }

        public async Task<CatActivoProduccionResponse?> ConsultarPorClaveAsync(int clave)
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs
                .Where(x => x.IdActivoProduccion == clave)
                .Select(x => new CatActivoProduccionResponse
                {id = x.IdActivoProduccion,
                    Clave = x.Clave,
                    Descripcion = x.DescripcionActivo,
                    ClaveSubdireccion = x.SubdireccionId,
                    NombreSubdireccion = x.Subdireccion.DescripcionSubdireccion,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteDuplicadoAsync(string clave, string descripcion)
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs.AnyAsync(x =>
                x.Clave == clave || x.DescripcionActivo.ToLower() == descripcion.ToLower());
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatActivoProduccionRequest request, string usuario)
        {
            if (await ExisteDuplicadoAsync(request.Clave, request.Descripcion))
                return BaseResponse<string>.Error("Ya existe un registro con esa clave o descripción.");

            var entidad = new CAT_ACTIVO_PRODUCCION
            {
                Clave = request.Clave,
                DescripcionActivo = request.Descripcion,
                SubdireccionId = request.ClaveSubdireccion,
                UsuarioCreacion = "usuario",
                FechaCreacion = DateTime.Now
            };

            _context.CAT_ACTIVO_PRODUCCIONs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int clave, CatActivoProduccionRequest request, string usuario)
        {
            var entidad = await _context.CAT_ACTIVO_PRODUCCIONs.FindAsync(clave);

            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            if (await _context.CAT_ACTIVO_PRODUCCIONs
                .AnyAsync(x => x.DescripcionActivo == request.Descripcion && x.IdActivoProduccion != clave))
                return BaseResponse<string>.Error("Ya existe otro registro con esa descripción.");

            entidad.DescripcionActivo = request.Descripcion;
            entidad.SubdireccionId = request.ClaveSubdireccion;
            entidad.UsuarioModificacion = "usuario";
            entidad.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro actualizado correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int clave)
        {
            var entidad = await _context.CAT_ACTIVO_PRODUCCIONs.FindAsync(clave);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            _context.CAT_ACTIVO_PRODUCCIONs.Remove(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro eliminado correctamente.");
        }

    
    }
}
