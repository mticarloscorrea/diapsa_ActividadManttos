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
    public class CatClasificacionRepository : ICatClasificacionService
    {
        private readonly AppDbContext _context;

        public CatClasificacionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<InstalacionCatalogosDto> ObtenerCatalogosDtoAsync()
        {
            var activos = await _context.CAT_ACTIVO_PRODUCCIONs
                .Select(x => new CatalogoDto { Id = x.IdActivoProduccion, Texto = x.DescripcionActivo })
                .ToListAsync();

            var procesos = new List<string>
            {
                "Inyección", "Compresión", "Separación", "Recolección", "Almacenamiento y bombeo",
                "Deshidratación", "Separación y compresión", "Deshidratación y medición"
            };

            var tiposInstalacion = new List<string>
            {
                "Estación de medición y Planta deshidratadora", "Planta de inyección de agua", "Estación de compresión",
                "Batería de separación", "Estación de recolección", "Central de almacenamiento y bombeo",
                "Planta de tratamiento de agua", "Planta deshidratadora", "Batería de separación y compresoras"
            };

            var condiciones = new List<string> { "Operando" };
            var entidades = new List<string> { "Tabasco", "Chiapas", "Veracruz" };

            return new InstalacionCatalogosDto
            {
                Activos = activos,
                Procesos = procesos,
                TiposInstalacion = tiposInstalacion,
                Condiciones = condiciones,
                Entidades = entidades
            };
        }
        public async Task<List<CatClasificacionResponse>> ConsultarAsync()
        {
            return await _context.CAT_CLASIFICACIONES_ACTIVIDADEs
                .Select(x => new CatClasificacionResponse
                {
                    IdClasificacion = x.idClasificacionActividad,
                    DescripcionClasificacion = x.descripcionClasificacionActividad
                }).ToListAsync();
        }

        public async Task<CatClasificacionResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_CLASIFICACIONES_ACTIVIDADEs
                .Where(x => x.idClasificacionActividad == id)
                .Select(x => new CatClasificacionResponse
                {
                    IdClasificacion = x.idClasificacionActividad,
                    DescripcionClasificacion = x.descripcionClasificacionActividad
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatClasificacionRequest request, string usuario)
        {
            var entidad = new CAT_CLASIFICACIONES_ACTIVIDADE
            {
                descripcionClasificacionActividad = request.DescripcionClasificacion
            };

            _context.CAT_CLASIFICACIONES_ACTIVIDADEs.Add(entidad);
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
                    TipoRegistro = "INSTALACION"
                    // idInstalacionEquipo = 2
                };

                massAsync.Add(entidad);
            }

            _context.CAT_INSTALACIONEs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatClasificacionRequest request, string usuario)
        {
            var entidad = await _context.CAT_CLASIFICACIONES_ACTIVIDADEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la subclasificación.");

            entidad.descripcionClasificacionActividad = request.DescripcionClasificacion;

            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Clasificación actualizada correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_CLASIFICACIONES_ACTIVIDADEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la subclasificación.");

            _context.CAT_CLASIFICACIONES_ACTIVIDADEs.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Clasificación eliminada correctamente.");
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
