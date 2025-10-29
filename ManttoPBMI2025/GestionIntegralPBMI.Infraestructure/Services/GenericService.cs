using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericService(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync(string? filter = null)
        {
            if (typeof(T) == typeof(EQUIPO))
            {
                var query = _dbSet as IQueryable<EQUIPO>;
                query = query
                    .Include(e => e.IdInstalacionNavigation)
                    .Include(e => e.IdTipoEquipoNavigation)
                    .Include(e => e.IdActivoProduccionNavigation);
                return (IEnumerable<T>)await query.ToListAsync();
            }
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetItemByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<EquiposDTO> ObtenerCatalogosEquiposAsync()
        {

            var subdirecciones = await _context.CAT_SUBDIRECCIONs
                .Select(x => new CatalogoEquiposDto { Id = x.IdSubdireccion, Texto = x.DescripcionSubdireccion })
                .ToListAsync();

            var activos = await _context.CAT_ACTIVO_PRODUCCIONs
                .Select(x => new CatalogoEquiposDto { Id = x.IdActivoProduccion, Texto = x.DescripcionActivo })
                .ToListAsync();

            var tiposEquipos = await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new CatalogoEquiposDto { Id = x.IdTipoEquipo, Texto = x.DescripcionTipoEquipo })
                .ToListAsync();

            var condiciones = new List<string> { "Nuevo", "Operando", "No aplica" };


            return new EquiposDTO
            {
                Activos = activos,
                Subdirecciones = subdirecciones,
                Condiciones = condiciones,
                TiposEquipos = tiposEquipos
            };
        }

        public async Task<T> PutItemAsync(T entity)
        {
            try
            {
                _dbSet.Add(entity);
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public async Task<T> UpdateItemAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteItemAsync(object id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<InstalacionCatalogosDto> ObtenerPreCatalogosEquiposAsync()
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


        public async Task<List<CAT_TIPOS_EQUIPO>> getCatTipoEquipo()
        {
            return await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new CAT_TIPOS_EQUIPO
                {
                    IdTipoEquipo = x.IdTipoEquipo,
                    DescripcionTipoEquipo = x.DescripcionTipoEquipo,
                    CodigoTipoEquipo = x.CodigoTipoEquipo
                }).ToListAsync();
        }

        public async Task<List<EQUIPO>> getCatEquipos()
        {
            return await _context.EQUIPOs
                .Select(x => new EQUIPO
                {
                    IdInstalacion = x.IdInstalacion,
                    IdActivoProduccion = x.IdActivoProduccion,
                    CondicionOperativa = x.CondicionOperativa,
                    DescripcionEquipo = x.DescripcionEquipo,
                    IdTipoEquipo = x.IdTipoEquipo,
                    NumeroSAPEquipo = x.NumeroSAPEquipo,
                    TagEquipo = x.TagEquipo
                }).ToListAsync();
        }

        public async Task<CatEquipoValidation> ProcesarData(Stream fileStream, string fileName)
        {
            var CatEquipoValidation = new CatEquipoValidation();

            var equipos = new List<EQUIPO>();
            var errores = new List<CatEquipoValidationFile>();

            // Obtener listado de catalogos, por si los tipos de equipos y demas
            var catalogos = await ObtenerPreCatalogosEquiposAsync();
            var listCatActivoProduccion = catalogos.Activos;
            // Obtiene todas las equipos registradas en la BD
            var listCatInstalaciones = await getCatInstalaciones();
            var listTipoEquipo = await getCatTipoEquipo();
            var listCatEquipos = await getCatEquipos();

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
                    var equipo = new EQUIPO();

                    try
                    {
                        //Obter catalogo activo produccion
                        var activo = worksheet.Cells[row, 1].Text;
                        var catActivoProduccion = listCatActivoProduccion.Where(f => f.Texto == activo).FirstOrDefault();
                        if (null != catActivoProduccion)
                        {
                            equipo.IdActivoProduccion = catActivoProduccion.Id;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Activo",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + activo
                            };

                            errores.Add(dataError);
                        }

                        // Obtiene valores del excel
                        var instalacion = worksheet.Cells[row, 2].Text;
                        var catInstalacion = listCatInstalaciones.Where(f => f.DescripcionInstalacionSAP == instalacion).FirstOrDefault();
                        if (null != catInstalacion)
                        {
                            equipo.IdInstalacion = catInstalacion.IdInstalacion;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Instalacion",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + activo
                            };

                            errores.Add(dataError);
                        }

                        var numeroSAP = worksheet.Cells[row, 3].Text;
                        if (!numeroSAP.IsNullOrEmpty())
                        {
                            equipo.NumeroSAPEquipo = numeroSAP;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Número SAP Equipo",
                                Mensaje = "El valor de Número SAP Equipo, no debe de ser vacio"
                            };

                            errores.Add(dataError);
                        }

                        var desEquipo = worksheet.Cells[row, 4].Text;
                        if (!desEquipo.IsNullOrEmpty())
                        {
                            equipo.DescripcionEquipo = desEquipo;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Descripción de Equipo",
                                Mensaje = "El valor de Descripción de Equipo, no debe de ser vacio"
                            };

                            errores.Add(dataError);
                        }

                        var tagEquipo = worksheet.Cells[row, 5].Text;
                        if (!tagEquipo.IsNullOrEmpty())
                        {
                            equipo.TagEquipo = tagEquipo;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Tag de Equipo",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + activo
                            };

                            errores.Add(dataError);
                        }

                        var condicionOperativa = worksheet.Cells[row, 6].Text;
                        if (!condicionOperativa.IsNullOrEmpty())
                        {
                            equipo.CondicionOperativa = condicionOperativa;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Condicion Operativa",
                                Mensaje = "El valor de Condicion Operativa, no debe de ser vacio"
                            };

                            errores.Add(dataError);
                        }

                        var tipoEquipo = worksheet.Cells[row, 7].Text;
                        var catTipoEquipo = listTipoEquipo.Where(x => x.DescripcionTipoEquipo == tipoEquipo).FirstOrDefault();
                        if (null != catTipoEquipo)
                        {
                            equipo.IdTipoEquipo = catTipoEquipo.IdTipoEquipo;
                        }
                        else
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo tipo equipo",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + tipoEquipo
                            };

                            errores.Add(dataError);
                        }

                        var existenciaEquipo = listCatEquipos.Where(
                                i => i.IdActivoProduccion == equipo.IdActivoProduccion
                                    && i.IdInstalacion == equipo.IdInstalacion
                                    && i.IdTipoEquipo == equipo.IdTipoEquipo
                                    && i.TagEquipo == equipo.TagEquipo
                                    ).FirstOrDefault();

                        if (null != existenciaEquipo)
                        {
                            CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                            {
                                Registro = row,
                                Campo = "Registro de Equipos",
                                Mensaje = "No es posible agregar el registro, ya existe la combinacion en la BD"
                            };

                            errores.Add(dataError);
                        }
                        else
                        {
                            var validarNuevos = equipos.Where(
                                i => i.IdActivoProduccion == equipo.IdActivoProduccion
                                    && i.IdInstalacion == equipo.IdInstalacion
                                    && i.IdTipoEquipo == equipo.IdTipoEquipo
                                    && i.TagEquipo == equipo.TagEquipo
                                    ).FirstOrDefault();

                            if (null != validarNuevos)
                            {
                                CatEquipoValidationFile dataError = new CatEquipoValidationFile()
                                {
                                    Registro = row,
                                    Campo = "Registro de Equipo REPETIDO",
                                    Mensaje = "No es posible agregar el registro, ya existe la combinacion en la plantilla de Excel"
                                };

                                errores.Add(dataError);
                            }
                            else
                            {
                                // Agrega correctamente los que si seran agregados
                                equipos.Add(equipo);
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
                    CatEquipoValidation.Equipos = equipos;
                    CatEquipoValidation.ValidationFiles = errores;
                    return await Task.FromResult(CatEquipoValidation);
                }
            }

            CatEquipoValidation.Equipos = equipos;
            CatEquipoValidation.ValidationFiles = errores;


            return await Task.FromResult(CatEquipoValidation);
        }

        public async Task<bool> Guardar(List<EQUIPO> equipos)
        {
            try
            {
                await AgregarAllAsync(equipos, "");

                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar: {ex.Message}", ex);
            }
        }

        public async Task<BaseResponse<string>> AgregarAllAsync(List<EQUIPO> request, string usuario)
        {
            List<EQUIPO> massAsync = new List<EQUIPO>();

            foreach (var item in request)
            {
                var entidad = item;
                entidad.FechaCreacion = DateTime.Now;
                entidad.UsuarioCreacion = usuario;

                massAsync.Add(entidad);
            }

            _context.EQUIPOs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Equipo agregado correctamente.");
        }

        public byte[] GenerarExcelErrores(List<CatEquipoValidationFile> errores)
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
    }
}
