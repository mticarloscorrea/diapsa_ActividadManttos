using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.DTOs.pbmi.actividadPBMI;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Catalogos
{
    public class CatTipoAnomaliaRepository : ICatTipoAnomaliaService
    {
        private readonly AppDbContext _context;

        public CatTipoAnomaliaRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<TiposAnomaliasDto> ObtenerCatalogosAsync()
        {
            var clasificaciones = await _context.CAT_CLASIFICACIONES_ACTIVIDADEs
                .Select(x => new ClasificacionesDto { Id = x.idClasificacionActividad, Texto = x.descripcionClasificacionActividad })
                .ToListAsync();

            return new TiposAnomaliasDto
            {
                Clasificaciones = clasificaciones,

            };
        }
        public async Task<List<CatTipoAnomaliaResponse>> ConsultarAsync()
        {
            return await _context.CAT_TIPOS_ANOMALIASes
                .Include(x => x.idClasificacionActividadNavigation)
                .Select(x => new CatTipoAnomaliaResponse
                {
                    IdTipoAnomalia = x.idTipoAnomalia,
                    DescripcionAnomalia = x.descripcionTiposAnomalias,
                    IdClasificacion = x.idClasificacionActividad,
                    DescripcionClasificacion = x.idClasificacionActividadNavigation.descripcionClasificacionActividad
                }).ToListAsync();
        }

        public async Task<CatTipoAnomaliaResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_TIPOS_ANOMALIASes
                .Include(x => x.idClasificacionActividadNavigation)
                .Where(x => x.idTipoAnomalia == id)
                .Select(x => new CatTipoAnomaliaResponse
                {
                    IdTipoAnomalia = x.idTipoAnomalia,
                    DescripcionAnomalia = x.descripcionTiposAnomalias,
                    IdClasificacion = x.idClasificacionActividad,
                    DescripcionClasificacion = x.idClasificacionActividadNavigation.descripcionClasificacionActividad
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatTipoAnomaliaRequest request, string usuario)
        {
            var entidad = new CAT_TIPOS_ANOMALIAS
            {
                descripcionTiposAnomalias = request.DescripcionTipoAnomalia,
                idClasificacionActividad = request.IdClasificacion
            };

            _context.CAT_TIPOS_ANOMALIASes.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Clasificación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAllAsync(List<CatInstalacionRequest> request, string usuario)
        {
            List<CAT_INSTALACIONE> massAsync = new List<CAT_INSTALACIONE>();

            foreach (var item in request)
            {
                var entidad = new CAT_INSTALACIONE
                {
                    IdInstalacionUT = item.IdInstalacionUT,
                    IdActivo = item.IdActivo,
                    DescripcionInstalacionSAP = item.DescripcionInstalacionSAP,
                    NombreCortoInstalacion = item.NombreCortoInstalacion,
                    Proceso = item.Proceso,
                    TipoInstalacion = item.TipoInstalacion,
                    CondicionOperativa = item.CondicionOperativa,
                    EntidadFederativa = item.EntidadFederativa,
                    Latitud = item.Latitud,
                    Longitud = item.Longitud,
                    QuienAdministra = item.QuienAdministra,
                    UsuarioCreacion = usuario,
                    FechaCreacion = DateTime.Now,
                   // idInstalacionEquipo = 2
                };

                massAsync.Add(entidad);
            }

            _context.CAT_INSTALACIONEs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatTipoAnomaliaRequest request, string usuario)
        {
            var entidad = await _context.CAT_TIPOS_ANOMALIASes.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la anomalia.");

            entidad.descripcionTiposAnomalias = request.DescripcionTipoAnomalia;
            entidad.idClasificacionActividad = request.IdClasificacion;

            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Anomalia actualizada correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_TIPOS_ANOMALIASes.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la anomalia.");

            _context.CAT_TIPOS_ANOMALIASes.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Anomalia eliminada correctamente.");
        }

        public byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores)
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Errores");
                // Encabezados
                ws.Cells[1, 1].Value = "Registro";
                ws.Cells[1, 2].Value = "Campo";
                ws.Cells[1, 3].Value = "Mensaje";
                int row = 2;
                foreach (var err in errores)
                {
                    ws.Cells[row, 1].Value = err.Registro;
                    ws.Cells[row, 2].Value = err.Campo;
                    ws.Cells[row, 3].Value = err.Mensaje;
                    row++;
                }

                // Estilo del encabezado
                using (var range = ws.Cells[1, 1, 1, 3]) // Fila 1, columnas 1 a 3
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.IndianRed); // Cambia el color aquí
                    range.Style.Font.Color.SetColor(Color.White); // Texto blanco
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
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

        public async Task<bool> Guardar(List<CAT_SUBCLASIFICACIONES_ACTIVIDADE> instalaciones)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar: {ex.Message}", ex);
            }

        }

        public Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName)
        {
            throw new NotImplementedException();
        }
    }

}
