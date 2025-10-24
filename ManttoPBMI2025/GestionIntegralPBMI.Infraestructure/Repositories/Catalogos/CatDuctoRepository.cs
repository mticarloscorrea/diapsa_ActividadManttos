using Azure.Core;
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
    public class CatDuctoRepository : ICatDuctoService
    {
        private readonly AppDbContext _context;

        public CatDuctoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<DuctosDTO> ObtenerCatalogosDuctosAsync()
        {

            var subdirecciones = await _context.CAT_SUBDIRECCIONs
                .Select(x => new CatalogoDuctoDto { Id = x.IdSubdireccion, Texto = x.DescripcionSubdireccion })
                .ToListAsync();

            var activos = await _context.CAT_ACTIVO_PRODUCCIONs
                .Select(x => new CatalogoDuctoDto { Id = x.IdActivoProduccion, Texto = x.DescripcionActivo })
                .ToListAsync();

            var entidades = await _context.CAT_ENTIDAD_FEDERATIVAs
                .Where(x => x.IdEstatus == 1)
                .Select(x => new CatalogoDuctoDto { Id = x.IdEntidad, Texto = x.NombreEntidad })
                .ToListAsync();

            var condiciones = new List<string> { "F/O Temporal", "Operando", "No aplica" };
            var clase = new List<string> { "PM DUCTO", "PM DERECHO DE VIA" };
            var ducDDV = new List<string> { "DUC", "DDV" };
            var tipoZonas = new List<string> { "Lacustre", "Terrestre", "No aplica" };
            var servicio = new List<string> { "Acueducto", "Acumulador de liquidos", "Gasoducto",
                            "Gasolinoducto", "Linea de bombeo neumatico", "Linea de descarga", "Oleoducto",
                            "Oleogaseoducto", "Saloducto", "No aplica" };
            var tipoDucto = new List<string> { "Producción", "Recolección", "Servicio", "No aplica" };
            var prioridad = new List<string> { "Alta", "Baja", "Media", "Media-Alta", "No aplica" };
            var relevancia = new List<string> { "Baja", "Estratégica", "Estratégica y Operativa", "Operativa", "No aplica" };


            return new DuctosDTO
            {
                Activos = activos,
                Subdirecciones = subdirecciones,
                Condiciones = condiciones,
                Entidades = entidades,
                Clases = clase,
                DuctoDDVs = ducDDV,
                TipoZonas = tipoZonas,
                TipoDuctos = tipoDucto,
                TipoServicios = servicio,
                Prioridades = prioridad,
                Relevancias = relevancia
            };
        }
        public async Task<List<CatDuctoResponse>> ConsultarAsync()
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.idInstalacionEquipo == 2)
                .Select(x => new CatDuctoResponse
                {
                    IdDucto = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    IdSubdireccion = x.IdSubdireccion!.Value,
                    IdActivo = x.IdActivo,
                    NombreActivo = x.IdActivoNavigation.DescripcionActivo,
                    ClaveSAP = x.ClaveSAPDucto,
                    Clase = x.ClaseDucto,
                    DuctoDDV = x.DucDDV,
                    IdEntidadFederativa = x.IdEntidadFederativa!.Value,
                    IdMunicipioEntidad = x.IdMunicipio!.Value,
                    Origen = x.Origen,
                    Destino = x.Destino,
                    NombreInstalacionDucto = x.NombreInstalacionDucto,
                    TipoZona = x.TipoZonaDucto,
                    LongitudKM = x.LongitudKM.ToString(),
                    Diametro = x.DiametroNominalPulgadas.ToString(),
                    LongitudClase = x.LongitudClaseMK.ToString(),
                    EspecificacionTuberia = x.EspecificacionTuberia,
                    TipoServicio = x.TipoServicioDucto,
                    TipoDucto = x.TipoDucto,
                    Prioridad = x.Prioridad,
                    Relevancia = x.Relevancia,
                    CondicionOperativa = x.CondicionOperativa,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).ToListAsync();
        }

        public async Task<CatDuctoResponse?> ConsultarPorIdAsync(int id)
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.IdInstalacion == id)
                .Select(x => new CatDuctoResponse
                {
                    IdDucto = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    IdSubdireccion = x.IdSubdireccion!.Value,
                    IdActivo = x.IdActivo,
                    ClaveSAP = x.ClaveSAPDucto,
                    Clase = x.ClaseDucto,
                    DuctoDDV = x.DucDDV,
                    IdEntidadFederativa = x.IdEntidadFederativa!.Value,
                    IdMunicipioEntidad = x.IdMunicipio!.Value,
                    Origen = x.Origen,
                    Destino = x.Destino,
                    NombreInstalacionDucto = x.NombreInstalacionDucto,
                    TipoZona = x.TipoZonaDucto,
                    LongitudKM = x.LongitudKM.ToString(),
                    Diametro = x.DiametroNominalPulgadas.ToString(),
                    LongitudClase = x.LongitudClaseMK.ToString(),
                    EspecificacionTuberia = x.EspecificacionTuberia,
                    TipoServicio = x.TipoServicioDucto,
                    TipoDucto = x.TipoDucto,
                    Prioridad = x.Prioridad,
                    Relevancia = x.Relevancia,
                    CondicionOperativa = x.CondicionOperativa,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatDuctoRequest request, string usuario)
        {
            var entidad = new CAT_INSTALACIONE
            {
                IdInstalacionUT = request.IdInstalacionUT,
                DescripcionInstalacionSAP = request.DescripcionInstalacionSAP,
                IdSubdireccion = request.IdSubdireccion,
                IdActivo = request.IdActivo,
                ClaveSAPDucto = request.ClaveSAP,
                ClaseDucto = request.Clase,
                DucDDV = request.DuctoDDV,
                IdEntidadFederativa = request.IdEntidadFederativa,
                IdMunicipio = request.IdMunicipioEntidad,
                Origen = request.Origen,
                Destino = request.Destino,
                NombreInstalacionDucto = request.NombreInstalacionDucto,
                TipoZonaDucto = request.TipoZona,
                LongitudKM = double.Parse(request.LongitudKM!),
                DiametroNominalPulgadas = double.Parse(request.Diametro!),
                LongitudClaseMK = double.Parse(request.LongitudClase!),
                EspecificacionTuberia = request.EspecificacionTuberia,
                TipoServicioDucto = request.TipoServicio,
                TipoDucto = request.TipoDucto,
                Prioridad = request.Prioridad,
                Relevancia = request.Relevancia,
                CondicionOperativa = request.CondicionOperativa,
                UsuarioCreacion = usuario,
                FechaCreacion = DateTime.Now,
                idInstalacionEquipo = 2
            };

            _context.CAT_INSTALACIONEs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAllAsync(List<CatDuctoRequest> request, string usuario)
        {
            List<CAT_INSTALACIONE> massAsync = new List<CAT_INSTALACIONE>();

            foreach (var item in request)
            {
                var entidad = new CAT_INSTALACIONE
                {
                    IdInstalacionUT = item.IdInstalacionUT,
                    DescripcionInstalacionSAP = item.DescripcionInstalacionSAP,
                    IdSubdireccion = item.IdSubdireccion,
                    IdActivo = item.IdActivo,
                    ClaveSAPDucto = item.ClaveSAP,
                    ClaseDucto = item.Clase,
                    DucDDV = item.DuctoDDV,
                    IdEntidadFederativa = item.IdEntidadFederativa,
                    IdMunicipio = item.IdMunicipioEntidad,
                    Origen = item.Origen,
                    Destino = item.Destino,
                    NombreInstalacionDucto = item.NombreInstalacionDucto,
                    TipoZonaDucto = item.TipoZona,
                    LongitudKM = double.Parse(item.LongitudKM!),
                    DiametroNominalPulgadas = double.Parse(item.Diametro!),
                    LongitudClaseMK = double.Parse(item.LongitudClase!),
                    EspecificacionTuberia = item.EspecificacionTuberia,
                    TipoServicioDucto = item.TipoServicio,
                    TipoDucto = item.TipoDucto,
                    Prioridad = item.Prioridad,
                    Relevancia = item.Relevancia,
                    CondicionOperativa = item.CondicionOperativa,
                    UsuarioCreacion = usuario,
                    FechaCreacion = DateTime.Now,
                    idInstalacionEquipo = 2
                };

                massAsync.Add(entidad);
            }

            _context.CAT_INSTALACIONEs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Ducto agregado correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatDuctoRequest request, string usuario)
        {
            var entidad = await _context.CAT_INSTALACIONEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el ducto.");

            entidad.IdInstalacionUT = request.IdInstalacionUT;
            entidad.DescripcionInstalacionSAP = request.DescripcionInstalacionSAP;
            entidad.IdSubdireccion = request.IdSubdireccion;
            entidad.IdActivo = request.IdActivo;
            entidad.ClaveSAPDucto = request.ClaveSAP;
            entidad.ClaseDucto = request.Clase;
            entidad.DucDDV = request.DuctoDDV;
            entidad.IdEntidadFederativa = request.IdEntidadFederativa;
            entidad.IdMunicipio = request.IdMunicipioEntidad;
            entidad.Origen = request.Origen;
            entidad.Destino = request.Destino;
            entidad.NombreInstalacionDucto = request.NombreInstalacionDucto;
            entidad.TipoZonaDucto = request.TipoZona;
            entidad.LongitudKM = double.Parse(request.LongitudKM!);
            entidad.DiametroNominalPulgadas = double.Parse(request.Diametro!);
            entidad.LongitudClaseMK = double.Parse(request.LongitudClase!);
            entidad.EspecificacionTuberia = request.EspecificacionTuberia;
            entidad.TipoServicioDucto = request.TipoServicio;
            entidad.TipoDucto = request.TipoDucto;
            entidad.Prioridad = request.Prioridad;
            entidad.Relevancia = request.Relevancia;
            entidad.CondicionOperativa = request.CondicionOperativa;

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

        public async Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName)
        {
            var data = new CatDuctoValidation()
            {
                Ductos = new List<CAT_INSTALACIONE>(),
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

        private async Task<CatDuctoValidation> ProcesarXLSReal(Stream fileStream)
        {
            var CatDuctoValidation = new CatDuctoValidation();

            var ductos = new List<CAT_INSTALACIONE>();
            var errores = new List<CatInstalacionValidationFile>();

            // Obtener listado de catalogos
            var catalogos = await ObtenerCatalogosDuctosAsync();
            var listCatActivoProduccion = catalogos.Activos;
            var listCatSubdireccion = catalogos.Subdirecciones;
            var listCatCondicones = catalogos.Condiciones;
            var listCatEntidades = catalogos.Entidades;
            var listMunicipios = await getMunicipios();
            var listClases = catalogos.Clases;
            var listDuctoDDVs = catalogos.DuctoDDVs;
            var listTipoZonas = catalogos.TipoZonas;
            var listTipoServicios = catalogos.TipoServicios;
            var listTipoDucto = catalogos.TipoDuctos;
            var listPrioridad = catalogos.Prioridades;
            var listRelevancia = catalogos.Relevancias;


            // Obtiene todas las ductos registradas en la BD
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
                        // Obtener catalogo de subdireccion
                        var subdireccion = worksheet.Cells[row, 1].Text;
                        var catSubdireccion = listCatSubdireccion.Where(f => f.Texto == subdireccion).FirstOrDefault();
                        if (null != catSubdireccion)
                        {
                            instalacion.IdSubdireccion = catSubdireccion.Id;
                        }
                        else
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Subdirección",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + subdireccion
                            };

                            errores.Add(dataError);
                        }

                        //Obter catalogo activo produccion
                        var activo = worksheet.Cells[row, 2].Text;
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
                        instalacion.IdInstalacionUT = worksheet.Cells[row, 3].Text;
                        instalacion.DescripcionInstalacionSAP = worksheet.Cells[row, 4].Text;
                        instalacion.ClaveSAPDucto = worksheet.Cells[row, 5].Text;

                        instalacion.ClaseDucto = worksheet.Cells[row, 6].Text;
                        var catClase = listClases.Where(x => x == instalacion.ClaseDucto).FirstOrDefault();
                        if (null == catClase)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Clase Ducto",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + instalacion.ClaseDucto
                            };

                            errores.Add(dataError);
                        }

                        instalacion.DucDDV = worksheet.Cells[row, 7].Text;
                        var catDDV = listDuctoDDVs.Where(x => x == instalacion.DucDDV).FirstOrDefault();
                        if (null == catDDV)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo DDV",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }

                        //Obter catalogo entidades
                        var entidad = worksheet.Cells[row, 8].Text;
                        var catEntidad = listCatEntidades.Where(f => f.Texto == entidad).FirstOrDefault();
                        if (null != catEntidad)
                        {
                            instalacion.IdEntidadFederativa = catEntidad.Id;
                        }
                        else
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Entidades Federativas",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + activo
                            };

                            errores.Add(dataError);
                        }

                        //Obter catalogo entidades
                        var municipio = worksheet.Cells[row, 9].Text;
                        var catMunicipio = listMunicipios.Where(f => f.NombreMunicipio == municipio).FirstOrDefault();
                        if (null != catMunicipio)
                        {
                            instalacion.IdMunicipio = catMunicipio.IdMunicipio;
                        }
                        else
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Municipios",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos: " + municipio
                            };

                            errores.Add(dataError);
                        }

                        instalacion.Origen = worksheet.Cells[row, 10].Text;
                        instalacion.Destino = worksheet.Cells[row, 11].Text;
                        instalacion.NombreInstalacionDucto = worksheet.Cells[row, 12].Text;

                        instalacion.TipoZonaDucto = worksheet.Cells[row, 13].Text;
                        var catZona = listTipoZonas.Where(x => x == instalacion.TipoZonaDucto).FirstOrDefault();
                        if (null == catZona)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Tipos de Zona",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }

                        instalacion.LongitudKM = double.Parse(worksheet.Cells[row, 14].Text);
                        instalacion.DiametroNominalPulgadas = double.Parse(worksheet.Cells[row, 15].Text);
                        instalacion.LongitudClaseMK = double.Parse(worksheet.Cells[row, 16].Text);
                        instalacion.EspecificacionTuberia = worksheet.Cells[row, 17].Text;


                        instalacion.TipoServicioDucto = worksheet.Cells[row, 18].Text;
                        var catTipoServicio = listTipoServicios.Where(x => x == instalacion.TipoServicioDucto).FirstOrDefault();
                        if (null == catTipoServicio)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Tipos Servicios",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }


                        instalacion.TipoDucto = worksheet.Cells[row, 19].Text;
                        var catTipoDucto = listTipoDucto.Where(x => x == instalacion.TipoDucto).FirstOrDefault();
                        if (null == catTipoDucto)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo Tipos Ductos",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }

                        instalacion.Prioridad = worksheet.Cells[row, 20].Text;
                        var catPrioridad = listPrioridad.Where(x => x == instalacion.Prioridad).FirstOrDefault();
                        if (null == catTipoDucto)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo de Prioridades",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }

                        instalacion.Relevancia = worksheet.Cells[row, 21].Text;
                        var catRelevancia = listPrioridad.Where(x => x == instalacion.Relevancia).FirstOrDefault();
                        if (null == catRelevancia)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Catalogo de Relevancias",
                                Mensaje = "Este tipo de catalogo no se encuentra en la Base de Datos"
                            };

                            errores.Add(dataError);
                        }

                        instalacion.CondicionOperativa = worksheet.Cells[row, 22].Text;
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

                        var existenciaInstalacion = listCatInstalaciones.Where(
                            i => i.IdActivo == instalacion.IdActivo
                                && i.IdInstalacionUT == instalacion.IdInstalacionUT
                                && i.DescripcionInstalacionSAP == instalacion.DescripcionInstalacionSAP
                                && i.ClaveSAPDucto == instalacion.ClaveSAPDucto
                                && i.ClaseDucto == instalacion.ClaseDucto
                                && i.DucDDV == instalacion.DucDDV
                                && i.IdEntidadFederativa == instalacion.IdEntidadFederativa
                                && i.IdMunicipio == instalacion.IdMunicipio
                                && i.Origen == instalacion.Origen
                                && i.Destino == instalacion.Destino
                                && i.NombreInstalacionDucto == instalacion.NombreInstalacionDucto
                                && i.TipoZonaDucto == instalacion.TipoZonaDucto
                                && i.LongitudKM == instalacion.LongitudKM
                                && i.DiametroNominalPulgadas == instalacion.DiametroNominalPulgadas
                            ).FirstOrDefault();

                        if (null != existenciaInstalacion)
                        {
                            CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                            {
                                Registro = row,
                                Campo = "Registro de Ductos",
                                Mensaje = "No es posible agregar el registro, ya existe la combinacion en la BD"
                            };

                            errores.Add(dataError);
                        }
                        else
                        {
                            var validarNuevos = ductos.Where(
                               i => i.IdActivo == instalacion.IdActivo
                                    && i.IdInstalacionUT == instalacion.IdInstalacionUT
                                    && i.DescripcionInstalacionSAP == instalacion.DescripcionInstalacionSAP
                                    && i.ClaveSAPDucto == instalacion.ClaveSAPDucto
                                    && i.ClaseDucto == instalacion.ClaseDucto
                                    && i.DucDDV == instalacion.DucDDV
                                    && i.IdEntidadFederativa == instalacion.IdEntidadFederativa
                                    && i.IdMunicipio == instalacion.IdMunicipio
                                    && i.Origen == instalacion.Origen
                                    && i.Destino == instalacion.Destino
                                    && i.NombreInstalacionDucto == instalacion.NombreInstalacionDucto
                                    && i.TipoZonaDucto == instalacion.TipoZonaDucto
                                    && i.LongitudKM == instalacion.LongitudKM
                                    && i.DiametroNominalPulgadas == instalacion.DiametroNominalPulgadas
                            ).FirstOrDefault();

                            if (null != validarNuevos)
                            {
                                CatInstalacionValidationFile dataError = new CatInstalacionValidationFile()
                                {
                                    Registro = row,
                                    Campo = "Registro de Ductos REPETIDO",
                                    Mensaje = "No es posible agregar el registro, ya existe la combinacion en la plantilla de Excel"
                                };

                                errores.Add(dataError);
                            }
                            else
                            {
                                // Agrega correctamente los que si seran agregados
                                ductos.Add(instalacion);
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
                    CatDuctoValidation.Ductos = ductos;
                    CatDuctoValidation.ValidationFiles = errores;
                    return await Task.FromResult(CatDuctoValidation);
                }
            }

            CatDuctoValidation.Ductos = ductos;
            CatDuctoValidation.ValidationFiles = errores;


            return await Task.FromResult(CatDuctoValidation);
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

        public async Task<List<CAT_MUNICIPIO>> getMunicipios()
        {
            return await _context.CAT_MUNICIPIOs
                .Select(x => new CAT_MUNICIPIO
                {
                    IdMunicipio = x.IdMunicipio,
                    NombreMunicipio = x.NombreMunicipio,
                    IdEntidad = x.IdEntidad,

                }).ToListAsync();
        }

        public async Task<List<CAT_INSTALACIONE>> getCatInstalaciones()
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.idInstalacionEquipo == 2)
                .Select(x => new CAT_INSTALACIONE
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    IdSubdireccion = x.IdSubdireccion!.Value,
                    IdActivo = x.IdActivo,
                    ClaveSAPDucto = x.ClaveSAPDucto,
                    ClaseDucto = x.ClaseDucto,
                    DucDDV = x.DucDDV,
                    IdEntidadFederativa = x.IdEntidadFederativa!.Value,
                    IdMunicipio = x.IdMunicipio!.Value,
                    Origen = x.Origen,
                    Destino = x.Destino,
                    NombreInstalacionDucto = x.NombreInstalacionDucto,
                    TipoZonaDucto = x.TipoZonaDucto,
                    LongitudKM = x.LongitudKM,
                    DiametroNominalPulgadas = x.DiametroNominalPulgadas,
                    Longitud = x.LongitudClaseMK.ToString(),
                    EspecificacionTuberia = x.EspecificacionTuberia,
                    TipoServicioDucto = x.TipoServicioDucto,
                    TipoDucto = x.TipoDucto,
                    Prioridad = x.Prioridad,
                    Relevancia = x.Relevancia,
                    CondicionOperativa = x.CondicionOperativa,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).ToListAsync();
        }

        public async Task<bool> Guardar(List<CAT_INSTALACIONE> instalaciones)
        {
            try
            {
                List<CatDuctoRequest> data = new List<CatDuctoRequest>();

                foreach (var ducto in instalaciones)
                {
                    var entidad = new CatDuctoRequest();
                    entidad.IdInstalacionUT = ducto.IdInstalacionUT;
                    entidad.DescripcionInstalacionSAP = ducto.DescripcionInstalacionSAP;
                    entidad.IdSubdireccion = ducto.IdSubdireccion!.Value;
                    entidad.IdActivo = ducto.IdActivo;
                    entidad.ClaveSAP = ducto.ClaveSAPDucto;
                    entidad.Clase = ducto.ClaseDucto;
                    entidad.DuctoDDV = ducto.DucDDV;
                    entidad.IdEntidadFederativa = ducto.IdEntidadFederativa!.Value;
                    entidad.IdMunicipioEntidad = ducto.IdMunicipio!.Value;
                    entidad.Origen = ducto.Origen;
                    entidad.Destino = ducto.Destino;
                    entidad.NombreInstalacionDucto = ducto.NombreInstalacionDucto;
                    entidad.TipoZona = ducto.TipoZonaDucto;
                    entidad.LongitudKM = ducto.LongitudKM.ToString();
                    entidad.Diametro = ducto.DiametroNominalPulgadas.ToString();
                    entidad.LongitudClase = ducto.LongitudClaseMK.ToString();
                    entidad.EspecificacionTuberia = ducto.EspecificacionTuberia;
                    entidad.TipoServicio = ducto.TipoServicioDucto;
                    entidad.TipoDucto = ducto.TipoDucto;
                    entidad.Prioridad = ducto.Prioridad;
                    entidad.Relevancia = ducto.Relevancia;
                    entidad.CondicionOperativa = ducto.CondicionOperativa;

                    data.Add(entidad);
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
