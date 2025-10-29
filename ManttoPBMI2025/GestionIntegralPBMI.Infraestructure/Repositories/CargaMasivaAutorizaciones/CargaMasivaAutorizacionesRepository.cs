using Azure.Core;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.DTOs.pbmi.actividadPBMI;
using GestionIntegralPBMI.Core.DTOs.pbmi.Autorizaciones;
using GestionIntegralPBMI.Core.Interfaces.CargaMasivaAutorizaciones;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionIntegralPBMI.Infraestructure.Repositories.CargaMasivaAutorizaciones
{
    public class CargaMasivaAutorizacionesReposotiry : ICargaMasivaAutorizacionesService
    {
        private readonly AppDbContext _context;


        public CargaMasivaAutorizacionesReposotiry(AppDbContext context)
        {
            _context = context;
        }


        public async Task<BaseResponse<string>> AgregarAsync(ActividadPBMIRequest request, string usuario)
        {
            try
            {
                var idsAutorizados = request.actividadesPBMI
                    .Where(a => a.autorizacion == 1)
                    .Select(a => a.idActividadPBMI)
                    .ToList();
                if (!idsAutorizados.Any())
                {

                    throw new Exception($"No hay actividades con autorización 1 para actualizar.");
                }

                var actividades = await _context.ACTIVIDADES_PBMIs
                    .Where(a => idsAutorizados.Contains(a.idActividadPBMI))
                    .ToListAsync();

                foreach (var actividad in actividades)
                {
                    actividad.fechaAutorizacion = DateOnly.FromDateTime(DateTime.Now);
                    actividad.autorizacion = 1;

                }

                await _context.SaveChangesAsync();

                return BaseResponse<string>.SuccessMessage("Registro actualizado correctamente.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }
        }


        public async Task<BaseResponse<string>> AgregarAsync(List<ACTIVIDADES_PBMI> request)
        {
            _context.ACTIVIDADES_PBMIs.AddRange(request);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");

        }

        public async Task<bool> Guardar(List<ACTIVIDADES_PBMI> datos, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            try
            {
                // Opcional: Eliminar registros existentes para el mismo contexto
                // var anioInt = int.TryParse(anio, out var a) ? a : (int?)null;
                // var existentes = _context.PRONOSTICO.Where(x => x.TipoCargaArchivoId == tipoCargaId && x.SubdireccionId == subdireccionId && x.ActivoId == activoId && x.ANIO == anioInt);
                // _context.PRONOSTICO.RemoveRange(existentes);
                var request = new ActividadPBMIRequest();
                request.actividadesPBMI = datos;

                await AgregarAsync(request, "");

                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }
        }

        public async Task<ActividadPBMIValidation> ProcesarData(Stream fileStream, string fileName,
            int filtroActivo, int filtroSubdireccion, int filtroAnio)
        {
            var ActividadIPBMIValidacion = new ActividadPBMIValidation()
            {
                ActividadesPBMI = new List<ACTIVIDADES_PBMI>(),
                ValidationFiles = new List<ActividadPBMIValidationFile>()
            };
            var datos = new List<PRONOSTICO>();
            var validation = new List<ActividadPBMIValidationFile>();

            var ext = Path.GetExtension(fileName).ToLower();
            fileStream.Position = 0;
            ActividadIPBMIValidacion = await ProcesarXLSReal(fileStream, filtroActivo, filtroSubdireccion, filtroAnio);
            return ActividadIPBMIValidacion;
        }

        private async Task<ActividadPBMIValidation> ProcesarXLSReal(Stream fileStream,
            int filtroActivo, int filtroSubdireccion, int filtroAnio)
        {
            var ActividadPBMIValidacion = new ActividadPBMIValidation();
            var datos = new List<ACTIVIDADES_PBMI>();
            var validation = new List<ActividadPBMIValidationFile>();

            //Obtener listado de catalogos
            var listCatActivoProduccion = await getCatActivoProduccion(filtroActivo);
            var listCatInstalacion = await getCatInstalacionByIdActivo(filtroActivo);
            var listCatEquipo = await getCatEquipo(filtroActivo);
            var listCatTipoEquipo = await getCatTiposEquipo();
            var listCatTiposMmto = await getTipoMmto();
            var listCatEspecialidadMmto = await getCatEspecialidadMmto();
            var listCatActividadPrincipal = await getCatActividad();
            var listCatSubActividad = await getCatSubActividad();
            var listCatPrograma = await getCatPrograma();
            var listResponsableActividad = await getCatResponsableAct();
            var listResponsableContrato = await getCatResponsableCon();
            var listCatInstalacionK = await getCatInstalacionK();
            var listCatActividadGAE = await getCatActividadGAE();
            var listCatFrecuencia = await getCatFrecuencia();
            var listCatContratos = await getCatContratos();
            // Obtener busqueda personalizada 
            var nomenclaturaMax = await getMaxNomenclatura(filtroAnio, filtroActivo);
            var listPBMI = await getActividadesPBMIbyActivo(filtroActivo);
            var addPDMI = new List<ACTIVIDADES_PBMI>();

            // EPPlus 8+: Forzar la carga de la licencia NonCommercial desde archivo
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                //En el primer error que encuentre hacemos el break
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                // row = debe de ser icual a la columa que comienza a leer, comienza en la columna 2
                for (int row = 2; row <= rowCount; row++)
                {
                    var dataPBMI = new ACTIVIDADES_PBMI();
                    var dataAutorizacion = new ACTIVIDADES_PBMI();

                    try
                    {
                        // Se obtienen del combo principal
                        dataPBMI.anioEjecucion = filtroAnio;

                        //Obter catalogo activo produccion
                        var catActivoProduccion = listCatActivoProduccion.Where(f => f.IdActivoProduccion == filtroActivo).FirstOrDefault();
                        if (null != catActivoProduccion)
                        {

                            dataPBMI.idActivoProduccion = catActivoProduccion!.IdActivoProduccion;
                            dataPBMI.DescripcionActivo = catActivoProduccion!.DescripcionActivo;
                            dataPBMI.idSubdireccion = catActivoProduccion!.SubdireccionId;
                        }

                        //Obter catalogo instalacion
                        dataPBMI.idInstalacionUT = worksheet.Cells[row, 4].Text;
                        var catInstalacion = listCatInstalacion.Where(f => f.IdInstalacionUT == dataPBMI.idInstalacionUT).FirstOrDefault();
                        if (null != catInstalacion)
                        {
                            dataPBMI.descripcionInstalacionSAP = catInstalacion!.DescripcionInstalacionSAP;
                            // La instalacion UT ahora se toma del filtroInstalacion
                            dataPBMI.idInstalacionUT = catInstalacion.IdInstalacionUT;
                            dataPBMI.idInstalacion = catInstalacion.IdInstalacion;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Instalación",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "Esta instalación no se encuentra en la Base de datos " + dataPBMI.idInstalacionUT + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        var idActividadPBMI = ParseHelper.ParseInt(worksheet.Cells[row, 1].Text);
                        var actividadPDMI = listPBMI.Where(x => x.idActividadPBMI == idActividadPBMI).FirstOrDefault();
                        if (null != actividadPDMI)
                        {
                            if (idActividadPBMI.HasValue)
                            {
                                dataPBMI.idActividadPBMI = actividadPDMI.idActividadPBMI;
                            }
                        }
                        else
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Actividad PDBMI",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , el valor ActividadPBMI no existe."
                            };

                            validation.Add(dataError);
                        }

                        var actividadCSU = worksheet.Cells[row, 2].Text;
                        if (actividadCSU.IsNullOrEmpty())
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "CSU",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , el valor del CSU no existe."
                            };

                            validation.Add(dataError);
                        }
                        else
                        {
                            if (idActividadPBMI.HasValue)
                            {
                                dataPBMI.nomenclaturaCSU = actividadCSU;
                            }
                        }

                        var claveActivo = worksheet.Cells[row, 3].Text;
                        if (claveActivo.IsNullOrEmpty())
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Clave Activo",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , el valor del Clave Activo no existe."
                            };

                            validation.Add(dataError);
                        }

                        var instalacionUT = worksheet.Cells[row, 4].Text;
                        if (instalacionUT.IsNullOrEmpty())
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Clave Activo",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , la instalacion UT no Existe."
                            };

                            validation.Add(dataError);
                        }
                        else
                        {
                            dataPBMI.idInstalacionUT = instalacionUT;
                        }

                        var instalacionSAP = worksheet.Cells[row, 5].Text;
                        if (instalacionSAP.IsNullOrEmpty())
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Clave Activo",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , la instalacion sap no Existe."
                            };

                            validation.Add(dataError);
                        }
                        else
                        {
                            dataPBMI.descripcionInstalacionSAP = instalacionSAP;
                        }

                        //Obtener catalogo equipos
                        dataPBMI.numeroSAPEquipo = worksheet.Cells[row, 6].Text;
                        dataPBMI.descripcionEquipo = worksheet.Cells[row, 7].Text;
                        var catEquipo = listCatEquipo.Where(
                            f => f.NumeroSAPEquipo == dataPBMI.numeroSAPEquipo
                            || f.DescripcionEquipo == dataPBMI.descripcionEquipo).FirstOrDefault();

                        if (null != catEquipo)
                        {
                            dataPBMI.idEquipo = catEquipo!.IdEquipo;
                            dataPBMI.descripcionEquipo = catEquipo!.DescripcionEquipo;
                            dataPBMI.condicionOperativa = catEquipo!.CondicionOperativa;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Equipos",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este equipo no se encuentra en la Base de datos " + dataPBMI.tagEquipo + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de actividad principal
                        dataPBMI.descripcionActividadPrincipal = worksheet.Cells[row, 8].Text;
                        var catActividadPrincipal = listCatActividadPrincipal.Where(f => f.DescripcionActividadPrincipal == dataPBMI.descripcionActividadPrincipal).FirstOrDefault();
                        if (null != catActividadPrincipal)
                        {
                            dataPBMI.idActividadPrincipal = catActividadPrincipal.IdActividadPrincipal;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Actividades Pricnipales",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de actividad principal no se encuentra en la Base de datos " + dataPBMI.descripcionActividadPrincipal + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de SUBACTIVIDADES 
                        dataPBMI.descripcionSubActividad = worksheet.Cells[row, 9].Text;
                        var catSubActividad = listCatSubActividad.Where(f => f.DescripcionSubactividad == dataPBMI.descripcionSubActividad).FirstOrDefault();
                        if (null != catSubActividad)
                        {
                            dataPBMI.idSubactividad = catSubActividad!.IdSubactividad;

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Subactividad de Mantenimiento",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de subactividad no se encuentra en la Base de datos " + dataPBMI.descripcionSubActividad + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de frecuencias
                        dataPBMI.frecuenciaDescGAM = worksheet.Cells[row, 10].Text;
                        var catFrecuenia = listCatFrecuencia.Where(f => f.FrecuenciaDescGAM == dataPBMI.frecuenciaDescGAM).FirstOrDefault();
                        if (null != catFrecuenia)
                        {
                            dataPBMI.idFrecuencia = catFrecuenia!.IdFrecuencia;
                        }
                        else
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Frecuencias",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "Esta frecuencia no se encuentra en la Base de Datos " + dataPBMI.frecuenciaDescGAM
                            };

                            validation.Add(dataError);
                        }

                        var autorizacion = ParseHelper.ParseIntAutorizacion(worksheet.Cells[row, 11].Text);
                        if (autorizacion == 1 || autorizacion == 0)
                        {
                            dataPBMI.autorizacion = autorizacion;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Autorización",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "No es posible autorizar esta actividad " + dataPBMI.idActividadPBMI + " , el valor de la autorización debe de ser 1 para SI y 0 para NO."
                            };

                            validation.Add(dataError);
                        }

                        // TODO QUE NO SE REPITA
                        var existenciaPBMI = listPBMI.Where(
                            f => f.idActividadPrincipal == dataPBMI.idActividadPrincipal
                                && f.idSubactividad == dataPBMI.idSubactividad
                                && f.idEquipo == dataPBMI.idEquipo
                                && f.idInstalacionUT == dataPBMI.idInstalacionUT
                                && f.idFrecuencia == dataPBMI.idFrecuencia
                                && f.anioEjecucion == dataPBMI.anioEjecucion
                                && f.idActividadPBMI == dataPBMI.idActividadPBMI
                            ).FirstOrDefault();

                        if (null != existenciaPBMI)
                        {

                            var validarRegistros = addPDMI.Where(
                            f => f.idActividadPrincipal == dataPBMI.idActividadPrincipal
                                && f.idSubactividad == dataPBMI.idSubactividad
                                && f.idEquipo == dataPBMI.idEquipo
                                && f.idInstalacionUT == dataPBMI.idInstalacionUT
                                && f.idFrecuencia == dataPBMI.idFrecuencia
                                && f.idActividadPBMI == dataPBMI.idActividadPBMI
                            ).FirstOrDefault();

                            if (null != validarRegistros)
                            {
                                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                {
                                    Registro = row,
                                    Campo = "Registro de Actividad PBMI REPETIDO",
                                    Activo = dataPBMI.DescripcionActivo,
                                    Region = catActivoProduccion.SubdireccionId.ToString(),
                                    ANIO = dataPBMI.anioEjecucion.ToString()!,
                                    Frecuencia = dataPBMI.frecuenciaDescGAM,
                                    Mensaje = "No es posible registrar la actividad, ya existe la combinacion en la plantilla de excel, "
                                        + dataPBMI.DescripcionActivo + " " + dataPBMI.descripcionActividadPrincipal
                                        + " " + dataPBMI.descripcionInstalacionSAP + " " + dataPBMI.descripcionEquipo
                                        + " " + dataPBMI.frecuenciaDescGAM
                                };

                                validation.Add(dataError);
                            }
                            else
                            {
                                existenciaPBMI.autorizacion = dataPBMI.autorizacion;
                                addPDMI.Add(existenciaPBMI);
                                dataAutorizacion = existenciaPBMI;
                            }
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Registro de Actividad PBMI REPETIDO",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "No es posible registrar la actividad, no existe la combinacion en la BD, "
                                    + dataPBMI.DescripcionActivo + " " + dataPBMI.descripcionActividadPrincipal
                                    + " " + dataPBMI.descripcionInstalacionSAP + " " + dataPBMI.descripcionEquipo
                                    + " " + dataPBMI.frecuenciaDescGAM
                            };

                            validation.Add(dataError);
                        }

                    }
                    catch (Exception e)
                    {
                        throw new Exception("Tipo de archivo no soportado");
                    }

                    // Generar hash dinámicamente a partir del objeto actividadInstalacion
                    var setDataRecordEOF = HashHelper.ToDictionaryFromObject(dataPBMI);
                    string hashEOF = HashHelper.GenerateSha256Hash(setDataRecordEOF);
                    if (hashEOF == "07b5a2a6d9c5cc570efffc72c0a20fd7bed2f1108a33d2c67f739c582ae4d06e")
                    {
                        break;
                    }

                    // Generar hash dinámicamente a partir del objeto pronostico
                    var setDataRecord = HashHelper.ToDictionaryFromObject(dataPBMI);
                    string hash = HashHelper.GenerateSha256Hash(setDataRecord);
                    // Si necesitas guardar el hash en el objeto:
                    //actividadInstalacion.HashCompleta = hash;
                    datos.Add(dataAutorizacion);

                }
                if (validation.Count > 0)
                {
                    ActividadPBMIValidacion.ActividadesPBMI = datos;
                    ActividadPBMIValidacion.ValidationFiles = validation;
                    return await Task.FromResult(ActividadPBMIValidacion);
                }
            }

            ActividadPBMIValidacion.ActividadesPBMI = datos;
            ActividadPBMIValidacion.ValidationFiles = validation;


            return await Task.FromResult(ActividadPBMIValidacion);
        }

        public async Task<List<CAT_ACTIVO_PRODUCCION>> getCatActivoProduccion(int idActivo)
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs
                .Where(x => x.IdActivoProduccion == idActivo)
                .Select(x => new CAT_ACTIVO_PRODUCCION
                {
                    IdActivoProduccion = x.IdActivoProduccion,
                    Clave = x.Clave,
                    DescripcionActivo = x.DescripcionActivo,
                    SubdireccionId = x.SubdireccionId

                }).ToListAsync();
        }

        public async Task<string?> getMaxNomenclatura(int ejercicio, int activo)
        {
            var result = _context.ACTIVIDADES_PBMIs
                 .OrderByDescending(x => x.nomenclaturaCSU)
                 .Where(x => x.idActivoProduccion == activo
                    && x.anioEjecucion == ejercicio)
                 .FirstOrDefault();
            return result != null ? result.nomenclaturaCSU : null;
        }

        public async Task<List<ACTIVIDADES_PBMI>> getPreAutorizaciones(int activo, int subDireccion, int ejercicio)
        {
            // Autorizacion 0, no autorizado
            return await _context.ACTIVIDADES_PBMIs
                .OrderByDescending(x => x.nomenclaturaCSU)
                .Where(x => x.idActivoProduccion == activo
                    && x.idSubdireccion == subDireccion
                    && x.anioEjecucion == ejercicio
                    && x.autorizacion == 0)
                .Select(x => new ACTIVIDADES_PBMI
                {
                    idActividadPBMI = x.idActividadPBMI,
                    nomenclaturaCSU = x.nomenclaturaCSU,
                    idActivoProduccion = x.idActivoProduccion,
                    idInstalacionUT = x.idInstalacionUT,
                    numeroSAPEquipo = x.numeroSAPEquipo,
                    descripcionInstalacionSAP = x.descripcionInstalacionSAP,
                    descripcionEquipo = x.descripcionEquipo,
                    tagEquipo = x.tagEquipo,
                    descripcionActividadPrincipal = x.descripcionActividadPrincipal,
                    descripcionSubActividad = x.descripcionSubActividad,
                    frecuenciaDescGAM = x.frecuenciaDescGAM,
                    autorizacion = x.autorizacion,
                    costosEjecucionAdministracion = x.costosEjecucionAdministracion,
                    costosEjecucionContratos = x.costosEjecucionContratos
                }
                   ).ToListAsync();
        }

        public async Task<List<ACTIVIDADES_PBMI>> getActividadesPBMIbyActivo(int idActivo)
        {
            return await _context.ACTIVIDADES_PBMIs
                .AsNoTracking()
                .Where(x => x.idActivoProduccion == idActivo && x.autorizacion == 0).ToListAsync();
        }

        public async Task<List<CatInstalacionResponse>> getCatInstalacionByIdActivo(int idActivo)
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.IdActivo == idActivo)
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
                }).ToListAsync();
        }

        public async Task<List<EQUIPO>> getCatEquipo(int idActivo)
        {
            return await _context.EQUIPOs
                .Where(x => x.IdActivoProduccion == idActivo)
                .Select(x => new EQUIPO
                {
                    IdInstalacion = x.IdInstalacion,
                    NumeroSAPEquipo = x.NumeroSAPEquipo,
                    DescripcionEquipo = x.DescripcionEquipo,
                    TagEquipo = x.TagEquipo,
                    CondicionOperativa = x.CondicionOperativa,
                    IdEquipo = x.IdEquipo
                }).ToListAsync();
        }

        public async Task<List<CAT_ESPECIALIDAD_MANTENIMIENTO>> getCatEspecialidadMmto()
        {
            return await _context.CAT_ESPECIALIDAD_MANTENIMIENTOs
                .Select(x => new CAT_ESPECIALIDAD_MANTENIMIENTO
                {
                    IdEspecialidad = x.IdEspecialidad,
                    DescripcionEspecialidad = x.DescripcionEspecialidad
                }).ToListAsync();
        }

        public async Task<List<CAT_ACTIVIDADES_PRINCIPALE>> getCatActividad()
        {
            return await _context.CAT_ACTIVIDADES_PRINCIPALEs
                .Select(x => new CAT_ACTIVIDADES_PRINCIPALE
                {
                    IdActividadPrincipal = x.IdActividadPrincipal,
                    DescripcionActividadPrincipal = x.DescripcionActividadPrincipal
                }).ToListAsync();
        }
        public async Task<List<CAT_SUBACTIVIDADE>> getCatSubActividad()
        {
            return await _context.CAT_SUBACTIVIDADEs
                .Select(x => new CAT_SUBACTIVIDADE
                {
                    IdSubactividad = x.IdSubactividad,
                    DescripcionSubactividad = x.DescripcionSubactividad
                }).ToListAsync();
        }

        public async Task<List<CAT_PROGRAMA>> getCatPrograma()
        {
            return await _context.CAT_PROGRAMAs
                .Select(x => new CAT_PROGRAMA
                {
                    IdPrograma = x.IdPrograma,
                    ClavePrograma = x.ClavePrograma,
                }).ToListAsync();
        }

        public async Task<List<CAT_RESPONSABLE_ACTIVIDAD>> getCatResponsableAct()
        {
            return await _context.CAT_RESPONSABLE_ACTIVIDADs
                .Select(x => new CAT_RESPONSABLE_ACTIVIDAD
                {
                    IdResponsableActividad = x.IdResponsableActividad,
                    DescripcionResponsableActividad = x.DescripcionResponsableActividad
                }).ToListAsync();
        }

        public async Task<List<CAT_RESPONSABLE_CONTRATO>> getCatResponsableCon()
        {
            return await _context.CAT_RESPONSABLE_CONTRATOs
                .Select(x => new CAT_RESPONSABLE_CONTRATO
                {
                    IdResponsableContrato = x.IdResponsableContrato,
                    DescripcionResponsableContrato = x.DescripcionResponsableContrato
                }).ToListAsync();
        }

        public async Task<List<CAT_INSTALACION_K>> getCatInstalacionK()
        {
            return await _context.CAT_INSTALACION_Ks
                .Select(x => new CAT_INSTALACION_K
                {
                    IdInstalacionK = x.IdInstalacionK,
                    DescripcionInstalacionK = x.DescripcionInstalacionK
                }).ToListAsync();
        }

        public async Task<List<CAT_ACTIVIDAD_GAE>> getCatActividadGAE()
        {
            return await _context.CAT_ACTIVIDAD_GAEs
                .Select(x => new CAT_ACTIVIDAD_GAE
                {
                    IdActividadGAE = x.IdActividadGAE,
                    DescripcionActividadGAE = x.DescripcionActividadGAE
                }).ToListAsync();
        }

        public async Task<List<CAT_FRECUENCIum>> getCatFrecuencia()
        {
            return await _context.CAT_FRECUENCIAs
                .Select(x => new CAT_FRECUENCIum
                {
                    IdFrecuencia = x.IdFrecuencia,
                    FrecuenciaDescGAM = x.FrecuenciaDescGAM
                }).ToListAsync();
        }

        public async Task<List<CAT_CONTRATO>> getCatContratos()
        {
            return await _context.CAT_CONTRATOs
                .Include(x => x.IdEstatusContratoNavigation)
                .Select(x => new CAT_CONTRATO
                {
                    IdContrato = x.IdContrato,
                    DescripcionContrato = x.DescripcionContrato,
                    FechaTerminoContractual = x.FechaTerminoContractual,
                    IdEstatusContrato = x.IdEstatusContrato,
                }).ToListAsync();
        }

        public async Task<List<CAT_TIPOS_MANTENIMIENTO>> getTipoMmto()
        {
            return await _context.CAT_TIPOS_MANTENIMIENTOs
                .Select(x => new CAT_TIPOS_MANTENIMIENTO
                {
                    IdTipoMantenimiento = x.IdTipoMantenimiento,
                    DescripcionTipoMantenimiento = x.DescripcionTipoMantenimiento
                }).ToListAsync();
        }

        public async Task<List<CAT_TIPOS_EQUIPO>> getCatTiposEquipo()
        {
            return await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new CAT_TIPOS_EQUIPO
                {
                    DescripcionTipoEquipo = x.DescripcionTipoEquipo,
                    IdTipoEquipo = x.IdTipoEquipo
                }).ToListAsync();
        }

        public async Task<int?> GetSubdireccion(string value)
        {
            var result = _context.CAT_SUBDIRECCIONs
                 .Where(x => x.DescripcionSubdireccion == value)
                 .FirstOrDefault();
            return result != null ? result.IdSubdireccion : null;
        }

        public byte[] GenerarExcelErrores(List<ActividadPBMIValidationFile> errores)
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

        public Task<List<ActividadPBMIValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public async Task<List<AutorizacionesResponse>> ObtenerData(int filtroActivo, int filtroSubdireccion, int filtroAnio)
        {
            var autorizacionesResponse = new List<AutorizacionesResponse>();
            // Obtener catalogos
            var listCatActivoProduccion = await getCatActivoProduccion(filtroActivo);
            // Obtener preautorizaciones por los filtros del formulario
            var preAutorizaciones = await getPreAutorizaciones(filtroActivo, filtroSubdireccion, filtroAnio);
            var instalaciones = await getCatInstalacionByIdActivo(filtroActivo);

            foreach (var preAutorizacion in preAutorizaciones)
            {
                AutorizacionesResponse data = new AutorizacionesResponse();

                var activoProduccion = listCatActivoProduccion.Where(x => x.IdActivoProduccion == preAutorizacion.idActivoProduccion).FirstOrDefault();

                data.idActividadPBMI = preAutorizacion.idActividadPBMI;
                data.nomenclaturaCSU = preAutorizacion.nomenclaturaCSU;
                data.ClaveActivoProduccion = activoProduccion!.Clave;
                data.idInstalacionUT = preAutorizacion.idInstalacionUT;
                data.descripcionInstalacionSAP = preAutorizacion.descripcionInstalacionSAP;
                data.numerpSAPEquipo = preAutorizacion.numeroSAPEquipo;
                data.descripcionEquipo = preAutorizacion.descripcionEquipo;
                data.descripcionActividadPrincipal = preAutorizacion.descripcionActividadPrincipal;
                data.descripcionSubActividad = preAutorizacion.descripcionSubActividad;
                data.frecuenciaDescGAM = preAutorizacion.frecuenciaDescGAM;
                data.autorizacion = preAutorizacion.autorizacion;
                data.costosEjecucionAdministracion = preAutorizacion.costosEjecucionAdministracion;
                data.costosEjecucionContratos = preAutorizacion.costosEjecucionContratos;

                autorizacionesResponse.Add(data);
            }


            return await Task.FromResult(autorizacionesResponse);
        }

        public byte[] GenerarExcelAutorizaciones(List<AutorizacionesResponse> actividades)
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Autorizaciones");
                // Encabezados
                ws.Cells[1, 1].Value = "ID Actividad";
                ws.Cells[1, 2].Value = "CSU";
                ws.Cells[1, 3].Value = "Activo";
                ws.Cells[1, 4].Value = "InstalaciónUT";
                ws.Cells[1, 5].Value = "Descripcion Instalación SAP";
                ws.Cells[1, 6].Value = "Clave SAP Equipo";
                ws.Cells[1, 7].Value = "Descripción Equipo";
                ws.Cells[1, 8].Value = "Actividad Principal";
                ws.Cells[1, 9].Value = "SubActividad";
                ws.Cells[1, 10].Value = "Frecuencia";
                ws.Cells[1, 11].Value = "Autorización";
                ws.Cells[1, 12].Value = "Costo Administrativo";
                ws.Cells[1, 13].Value = "Costo UNI TER";

                // Row 2, para comenzar debajo del encabezado
                int row = 2;
                foreach (var err in actividades)
                {
                    ws.Cells[row, 1].Value = err.idActividadPBMI;
                    ws.Cells[row, 2].Value = err.nomenclaturaCSU;
                    ws.Cells[row, 3].Value = err.ClaveActivoProduccion;
                    ws.Cells[row, 4].Value = err.idInstalacionUT;
                    ws.Cells[row, 5].Value = err.descripcionInstalacionSAP;
                    ws.Cells[row, 6].Value = err.numerpSAPEquipo;
                    ws.Cells[row, 7].Value = err.descripcionEquipo;
                    ws.Cells[row, 8].Value = err.descripcionActividadPrincipal;
                    ws.Cells[row, 9].Value = err.descripcionSubActividad;
                    ws.Cells[row, 10].Value = err.frecuenciaDescGAM;
                    ws.Cells[row, 11].Value = err.autorizacion;
                    ws.Cells[row, 12].Value = err.costosEjecucionAdministracion;
                    ws.Cells[row, 13].Value = err.costosEjecucionContratos;

                    row++;
                }


                // Estilo del encabezado
                using (var range = ws.Cells[1, 1, 1, 13]) // Fila 1, columnas 1 a 3
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.DeepSkyBlue); // Cambia el color aquí
                    range.Style.Font.Color.SetColor(Color.White); // Texto blanco
                }
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }
    }
}
