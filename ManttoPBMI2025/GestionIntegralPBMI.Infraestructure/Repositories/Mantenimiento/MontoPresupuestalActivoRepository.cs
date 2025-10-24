using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Interfaces.Mantenimiento;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Mantenimiento
{
    public class MontoPresupuestalActivoRepository: IMontoPresupuestalActivoRepository
    {
        private readonly AppDbContext _context;

        public MontoPresupuestalActivoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MontoPresupuestalActivoDto>> ConsultarAsync()
        {
            return await _context.MontoPresupuestalActivos
        .Include(x => x.IdActivoProduccionNavigation)
        .Select(x => new MontoPresupuestalActivoDto
        {
            IdMontoPresupuestal = (int)x.IdMontoPresupuestal, // o cambia a long en el DTO si prefieres
            Anio = x.anio ?? 0,
            Montopresupuestal = x.montopresupuestal ?? 0,
            ActivoDescripcion = x.IdActivoProduccionNavigation != null
                ? x.IdActivoProduccionNavigation.DescripcionActivo
                : ""
        })
        .ToListAsync();
        }

        public async Task<MontoPresupuestalActivoDto?> ConsultarPorIdAsync(long id)
        {
            return await _context.MontoPresupuestalActivos
                .Include(x => x.IdActivoProduccionNavigation)
                .Where(x => x.IdMontoPresupuestal == id)
                .Select(x => new MontoPresupuestalActivoDto
                {
                    IdMontoPresupuestal = (int)x.IdMontoPresupuestal,
                    Anio = x.anio ?? 0,
                    Montopresupuestal = x.montopresupuestal ?? 0,
                    IdActivoProduccion = x.IdActivoProduccionNavigation != null
                        ? x.IdActivoProduccionNavigation.IdActivoProduccion
                        : 0,
                    ActivoDescripcion = x.IdActivoProduccionNavigation != null
                        ? x.IdActivoProduccionNavigation.DescripcionActivo
                        : "",
                    DescripcionActivo = x.IdActivoProduccionNavigation != null
                        ? x.IdActivoProduccionNavigation.DescripcionActivo
                        : ""
                })
                .FirstOrDefaultAsync();
        }
    

        public async Task<BaseResponse<string>> AgregarAsync(MontoPresupuestalActivo entidad)
        {
            try
            {
                _context.MontoPresupuestalActivos.Add(entidad);
                await _context.SaveChangesAsync();
                return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.Error("Error al agregar: " + ex.Message);
            }
        }

        public async Task<BaseResponse<string>> ActualizarAsync(long id, MontoPresupuestalActivo entidad)
        {
            try
            {
                var existente = await _context.MontoPresupuestalActivos
                    .AsNoTracking() // <- Desactiva el seguimiento para evitar conflicto de tracking
                    .FirstOrDefaultAsync(x => x.IdMontoPresupuestal == id);

                if (existente == null)
                    return BaseResponse<string>.Error("No se encontró el registro a actualizar.");

                entidad.IdMontoPresupuestal = id;
                _context.MontoPresupuestalActivos.Update(entidad);
                await _context.SaveChangesAsync();

                return BaseResponse<string>.SuccessMessage("Actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return BaseResponse<string>.Error("Error al actualizar: " + ex.Message);
            }
        }


        public async Task<BaseResponse<string>> EliminarAsync(long id)
        {
            var entidad = await _context.MontoPresupuestalActivos.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el registro.");

            _context.MontoPresupuestalActivos.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Registro eliminado correctamente.");
        }
    }
}
