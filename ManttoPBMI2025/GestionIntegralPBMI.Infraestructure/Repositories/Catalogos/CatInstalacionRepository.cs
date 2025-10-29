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
    public class CatInstalacionRepository : ICatInstalacionService
    {
        private readonly AppDbContext _context;

        public CatInstalacionRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<InstalacionCatalogosDto> ObtenerCatalogosInstalacionAsync()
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
        public async Task<List<CatInstalacionResponse>> ConsultarAsync()
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.TipoRegistro == "INSTALACION")
                .Select(x => new CatInstalacionResponse
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    IdActivo = x.IdActivo.Value   ,
                    NombreActivo = x.IdActivoNavigation.DescripcionActivo,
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
                    FechaCreacion = x.FechaCreacion
                }).ToListAsync();
        }

        public async Task<CatInstalacionResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.IdInstalacion == id
                    && x.TipoRegistro == "INSTALACION")
                .Select(x => new CatInstalacionResponse
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    IdActivo = x.IdActivo.Value,
                    NombreActivo = x.IdActivoNavigation.DescripcionActivo,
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
                    FechaCreacion = x.FechaCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatInstalacionRequest request, string usuario)
        {
            var entidad = new CAT_INSTALACIONE
            {
                IdInstalacionUT = request.IdInstalacionUT,
                IdActivo = request.IdActivo,
                DescripcionInstalacionSAP = request.DescripcionInstalacionSAP,
                NombreCortoInstalacion = request.NombreCortoInstalacion,
                Proceso = request.Proceso,
                TipoInstalacion = request.TipoInstalacion,
                CondicionOperativa = request.CondicionOperativa,
                EntidadFederativa = request.EntidadFederativa,
                Latitud = request.Latitud,
                Longitud = request.Longitud,
                QuienAdministra = request.QuienAdministra,
                UsuarioCreacion = usuario,
                FechaCreacion = DateTime.Now,
                TipoRegistro = "INSTALACION"
            };

            _context.CAT_INSTALACIONEs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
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
                };

                massAsync.Add(entidad);
            }

            _context.CAT_INSTALACIONEs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatInstalacionRequest request, string usuario)
        {
            var entidad = await _context.CAT_INSTALACIONEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la instalación.");

            entidad.IdInstalacionUT = request.IdInstalacionUT;
            entidad.IdActivo = request.IdActivo;
            entidad.DescripcionInstalacionSAP = request.DescripcionInstalacionSAP;
            entidad.NombreCortoInstalacion = request.NombreCortoInstalacion;
            entidad.Proceso = request.Proceso;
            entidad.TipoInstalacion = request.TipoInstalacion;
            entidad.CondicionOperativa = request.CondicionOperativa;
            entidad.EntidadFederativa = request.EntidadFederativa;
            entidad.Latitud = request.Latitud;
            entidad.Longitud = request.Longitud;
            entidad.QuienAdministra = request.QuienAdministra;
            entidad.UsuarioModificacion = usuario;
            entidad.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Instalación actualizada correctamente.");
        }

        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_INSTALACIONEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la instalación.");

            _context.CAT_INSTALACIONEs.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Instalación eliminada correctamente.");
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

        public async Task<CatInstalacionValidation> ProcesarData(Stream fileStream, string fileName)
        {
            var data = new CatInstalacionValidation()
            {
                Instalaciones = new List<CAT_INSTALACIONE>(),
                ValidationFiles = new List<CatInstalacionValidationFile>()
            };

            var ext = Path.GetExtension(fileName).ToLower();
            fileStream.Position = 0;

            if (ext == ".xlsx")
            {
                data = await ProcesarXLSReal(fileStream);

            }
            else
            {
                throw new Exception("Tipo de archivo no soportado");
            }

            return data;
        }

        private async Task<CatInstalacionValidation> ProcesarXLSReal(Stream fileStream)
        {
            var CatInstalacionValidation = new CatInstalacionValidation();

            var instalaciones = new List<CAT_INSTALACIONE>();
            var errores = new List<CatInstalacionValidationFile>();

            // Obtener listado de catalogos
            var catalogos = await ObtenerCatalogosInstalacionAsync();
            var listCatActivoProduccion = catalogos.Activos;
            var listCatProcesos = catalogos.Procesos;
            var listCatTiposInstalacion = catalogos.TiposInstalacion;
            var listCatCondicones = catalogos.Condiciones;
            var listCatEntidades = catalogos.Entidades;

            // Obtiene todas las instalaciones registradas en la BD
            var listCatInstalaciones = await getCatInstalaciones();

            // EPPlus 8+: Forzar la carga de la licencia NonCommercial desde archivo
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                //En el primer error que encuentre hacemos el break
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                // row = debe de ser icual a la columa que comienza a leer, comienza en la columna 15
                for (int row = 4; row <= rowCount; row++)
                {
                    var instalacion = new CAT_INSTALACIONE();

                    try
                    {
                        //Obter catalogo activo produccion
                        var activo = worksheet.Cells[row, 1].Text;
                        var catActivoProduccion = listCatActivoProduccion.Where(f => f.Texto == activo).FirstOrDefault();
                        if (null != catActivoProduccion)
                        {
                            instalacion.IdActivo = catActivoProduccion.Id;
                        }
                        else
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Activo",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + activo
                            };

                            errores.Add(dataError);
                        }

                        // Obtiene valores del excel
                        instalacion.IdInstalacionUT = worksheet.Cells[row, 2].Text;
                        instalacion.DescripcionInstalacionSAP = worksheet.Cells[row, 3].Text;
                        instalacion.NombreCortoInstalacion = worksheet.Cells[row, 4].Text;

                        instalacion.Proceso = worksheet.Cells[row, 5].Text;
                        var catProceso = listCatProcesos.Where(x => x == instalacion.Proceso).FirstOrDefault();
                        if (null == catProceso)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Procesos",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + instalacion.Proceso
                            };

                            errores.Add(dataError);
                        }

                        instalacion.TipoInstalacion = worksheet.Cells[row, 6].Text;
                        var catTipoInstalacion = listCatTiposInstalacion.Where(x => x == instalacion.TipoInstalacion).FirstOrDefault();
                        if (null == catTipoInstalacion)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Tipo Instalacion",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + instalacion.TipoInstalacion
                            };

                            errores.Add(dataError);
                        }

                        instalacion.CondicionOperativa = worksheet.Cells[row, 7].Text;
                        var catCondicion = listCatCondicones.Where(x => x == instalacion.CondicionOperativa).FirstOrDefault();
                        if (null == catCondicion)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Condición Operativa",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + instalacion.CondicionOperativa
                            };

                            errores.Add(dataError);
                        }

                        instalacion.EntidadFederativa = worksheet.Cells[row, 8].Text;
                        var catEntidad = listCatEntidades.Where(x => x == instalacion.EntidadFederativa).FirstOrDefault();
                        if (null == catCondicion)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Entidad Federativa",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + instalacion.EntidadFederativa
                            };

                            errores.Add(dataError);
                        }

                        instalacion.Latitud = worksheet.Cells[row, 9].Text;
                        instalacion.Longitud = worksheet.Cells[row, 10].Text;
                        instalacion.QuienAdministra = worksheet.Cells[row, 11].Text;

                        var existenciaInstalacion = listCatInstalaciones.Where(
                            i => i.IdActivo == instalacion.IdActivo
                                && i.IdInstalacionUT == instalacion.IdInstalacionUT
                                && i.DescripcionInstalacionSAP == instalacion.DescripcionInstalacionSAP
                                && i.NombreCortoInstalacion == instalacion.NombreCortoInstalacion
                                && i.Proceso == instalacion.Proceso
                                && i.TipoInstalacion == instalacion.TipoInstalacion
                                && i.CondicionOperativa == instalacion.CondicionOperativa
                                && i.EntidadFederativa == instalacion.EntidadFederativa
                                && i.Latitud == instalacion.Latitud
                                && i.Longitud == instalacion.Longitud
                                && i.QuienAdministra == instalacion.QuienAdministra
                            ).FirstOrDefault();

                        if (null != existenciaInstalacion)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Registro de Instalaciones",
                                Mensaje = "No es posible agregar el registro, ya existe la combinacion en la BD"
                            };

                            errores.Add(dataError);
                        }
                        else
                        {
                            var validarNuevos = instalaciones.Where(
                               i => i.IdActivo == instalacion.IdActivo
                                    && i.IdInstalacionUT == instalacion.IdInstalacionUT
                                    && i.DescripcionInstalacionSAP == instalacion.DescripcionInstalacionSAP
                                    && i.NombreCortoInstalacion == instalacion.NombreCortoInstalacion
                                    && i.Proceso == instalacion.Proceso
                                    && i.TipoInstalacion == instalacion.TipoInstalacion
                                    && i.CondicionOperativa == instalacion.CondicionOperativa
                                    && i.EntidadFederativa == instalacion.EntidadFederativa
                                    && i.Latitud == instalacion.Latitud
                                    && i.Longitud == instalacion.Longitud
                                    && i.QuienAdministra == instalacion.QuienAdministra
                            ).FirstOrDefault();

                            if (null != validarNuevos)
                            {
                                CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                                {
                                    Registro = row,
                                    Campo = "Registro de Instalaciones REPETIDO",
                                    Mensaje = "No es posible agregar el registro, ya existe la combinacion en la plantilla de Excel"
                                };

                                errores.Add(dataError);
                            }
                            else
                            {
                                // Agrega correctamente los que si seran agregados
                                instalaciones.Add(instalacion);
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        throw new Exception("Tipo de archivo no soportado");
                    }
                }
                if (errores.Count > 0)
                {
                    CatInstalacionValidation.Instalaciones = instalaciones;
                    CatInstalacionValidation.ValidationFiles = errores;
                    return await Task.FromResult(CatInstalacionValidation);
                }
            }

            CatInstalacionValidation.Instalaciones = instalaciones;
            CatInstalacionValidation.ValidationFiles = errores;


            return await Task.FromResult(CatInstalacionValidation);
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

        public async Task<bool> Guardar(List<CAT_INSTALACIONE> instalaciones)
        {
            try
            {
                List<CatInstalacionRequest> data = new List<CatInstalacionRequest>();

                foreach (var instalacion in instalaciones)
                {
                    var request = new CatInstalacionRequest();
                    request.IdInstalacionUT = instalacion.IdInstalacionUT;
                    request.IdActivo = instalacion.IdActivo.Value  ;
                    request.DescripcionInstalacionSAP = instalacion.DescripcionInstalacionSAP;
                    request.NombreCortoInstalacion = instalacion.NombreCortoInstalacion;
                    request.Proceso = instalacion.Proceso;
                    request.TipoInstalacion = instalacion.TipoInstalacion;
                    request.CondicionOperativa = instalacion.CondicionOperativa;
                    request.EntidadFederativa = instalacion.EntidadFederativa;
                    request.Latitud = instalacion.Latitud;
                    request.Longitud = instalacion.Longitud;
                    request.QuienAdministra = instalacion.QuienAdministra;

                    data.Add(request);
                }

                await AgregarAllAsync(data, "");

                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar: {ex.Message}", ex);
            }

        }
    }

}
