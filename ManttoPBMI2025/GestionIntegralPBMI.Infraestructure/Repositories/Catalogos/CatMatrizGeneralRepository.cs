using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatMatrizGeneral;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Catalogos
{
    public class CatMatrizGeneralRepository : ICatMatrizGeneralService
    {
        private readonly AppDbContext _context;

        public CatMatrizGeneralRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<MatrizGeneralDto> ObtenerCatalogosAsync()
        {
            var tiposMantenimientos = await _context.CAT_TIPOS_MANTENIMIENTOs
                .Select(x => new TipoMantenimientoDto { Id = x.IdTipoMantenimiento, Texto = x.DescripcionTipoMantenimiento })
                .ToListAsync();

            var tipoObjeto = new List<string> { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            var claseActividad = new List<string> { "N/A", "209", "211", "212" };
            var claseOrden = new List<string> { "N/A", "PM01", "PM02", "PM03", "PM04", };


            return new MatrizGeneralDto
            {
                TiposMantenimientos = tiposMantenimientos,
                TipoObjeto = tipoObjeto,
                ClaseActividad = claseActividad,
                ClaseOrden = claseOrden
            };
        }
        public async Task<List<CatMatrizGeneralResponse>> ConsultarAsync()
        {
            return await _context.CAT_MATRIZ_GENERALs
                .Include(x => x.idTipoMantenimientoNavigation)
                .Select(x => new CatMatrizGeneralResponse
                {
                    IdMatrizGeneral = x.idMatrizGeneral,
                    prog = x.prog,
                    claseOrdenPEF = x.claseOrdenPEF,
                    claseActSAP = x.claseActSAP,
                    idTipoMantenimiento = x.idTipoMantenimiento,
                    descripcionTipoMantenimiento = x.idTipoMantenimientoNavigation.DescripcionTipoMantenimiento,
                    tipoObjeto = x.tipoObjeto,

                }).ToListAsync();
        }

        public async Task<CatMatrizGeneralResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_MATRIZ_GENERALs
                .Include(x => x.idTipoMantenimientoNavigation)
                .Where(x => x.idMatrizGeneral == id)
                .Select(x => new CatMatrizGeneralResponse
                {
                    IdMatrizGeneral = x.idMatrizGeneral,
                    prog = x.prog,
                    claseOrdenPEF = x.claseOrdenPEF,
                    claseActSAP = x.claseActSAP,
                    idTipoMantenimiento = x.idTipoMantenimiento,
                    descripcionTipoMantenimiento = x.idTipoMantenimientoNavigation.DescripcionTipoMantenimiento,
                    tipoObjeto = x.tipoObjeto,

                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatMatrizGeneralRequest request, string usuario)
        {
            var entidad = new CAT_MATRIZ_GENERAL
            {
                prog = request.Prog,
                claseActSAP = request.ClaseActividadSAP,
                claseOrdenPEF = request.ClaseOrdenPref,
                tipoObjeto = request.TipoObjeto,
                idTipoMantenimiento = request.IdTipoMantenimiento
            };

            _context.CAT_MATRIZ_GENERALs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Clasificación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatMatrizGeneralRequest request, string usuario)
        {
            var entidad = await _context.CAT_MATRIZ_GENERALs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la anomalia.");

            entidad.prog = request.Prog;
            entidad.tipoObjeto = request.TipoObjeto;
            entidad.claseActSAP = request.ClaseActividadSAP;
            entidad.claseOrdenPEF = request.ClaseOrdenPref;
            entidad.idTipoMantenimiento = request.IdTipoMantenimiento;

            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Anomalia actualizada correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_MATRIZ_GENERALs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la anomalia.");

            _context.CAT_MATRIZ_GENERALs.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Anomalia eliminada correctamente.");
        }



        public async Task<List<CAT_ACTIVO_PRODUCCION>> getCatActivoProduccion()
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs
                .Select(x => new CAT_ACTIVO_PRODUCCION
                {
                    IdActivoProduccion = x.IdActivoProduccion,
                    Clave = x.Clave,
                    DescripcionActivo = x.DescripcionActivo,
                    SubdireccionId = x.SubdireccionId

                }).ToListAsync();
        }

        public async Task<List<CAT_INSTALACIONE>> getCatInstalaciones()
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.TipoRegistro == "INSTALACION")
                .Select(x => new CAT_INSTALACIONE
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    IdActivo = x.IdActivo,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    NombreCortoInstalacion = x.NombreCortoInstalacion,
                    Proceso = x.Proceso,
                    TipoInstalacion = x.TipoInstalacion,
                    CondicionOperativa = x.CondicionOperativa,
                    EntidadFederativa = x.EntidadFederativa,
                    Latitud = x.Latitud,
                    Longitud = x.Longitud,
                    QuienAdministra = x.QuienAdministra,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion,
                }).ToListAsync();
        }
    }

}
