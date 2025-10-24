using System.Collections.Generic;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IO;
using OfficeOpenXml;
using System.Linq;
using System;
using GestionIntegralPBMI.Infraestructure.Data;
using System.IO.Pipes;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    public class CargaPronosticoPotService : ICargaPronosticoPotService
    {
        private readonly AppDbContext _context;
        public CargaPronosticoPotService(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<List<ValidationFile>> ValidarIntegridad(PRONOSTICO dato, List<PRONOSTICO> carga, int registro)
        //{
        //    var validationErrors = new List<ValidationFile>();

        //    var existHashCompleta = _context.PRONOSTICO
        //        .Where(x => x.HashCompleta == dato.HashCompleta)
        //        .Select(x => new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Todos los registros",
        //            Mensaje = "Registro duplicado en base de datos"
        //        }).FirstOrDefault();
        //    if (existHashCompleta != null)
        //        validationErrors.Add(existHashCompleta);

        //    var existHash = _context.PRONOSTICO
        //        .Where(x => x.HashFrecuencia == dato.HashFrecuencia)
        //        .Select(x => new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Frecuencia repetida",
        //            Mensaje = $"Registro con frecuencia {dato.FRECUENCIA} duplicada en base de datos"
        //        }).FirstOrDefault();
        //    if (existHash != null)
        //        validationErrors.Add(existHash);

        //    existHashCompleta = carga
        //       .Where(x => x.HashCompleta == dato.HashCompleta)
        //       .Select(x => new ValidationFile
        //       {
        //           Registro = registro,
        //           Campo = "Todos los registros",
        //           Mensaje = "Registro duplicado en archivo excel"
        //       }).FirstOrDefault();
        //    if (existHashCompleta != null)
        //        validationErrors.Add(existHashCompleta);

        //    existHash = carga
        //       .Where(x => x.HashFrecuencia == dato.HashFrecuencia)
        //       .Select(x => new ValidationFile
        //       {
        //           Registro = registro,
        //           Campo = "Frecuencia repetida",
        //           Mensaje = $"Registro con frecuencia {dato.FRECUENCIA} archivo excel"
        //       }).FirstOrDefault();
        //    if (existHash != null)
        //        validationErrors.Add(existHash);

        //    if (dato.ActividadId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Actividad",
        //            Mensaje = $"La Actividad {dato.ACTIVIDAD} no se encuentra registrada, está mal escrita o está nula"
        //        });
        //    }
        //    if (dato.EquipoId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Equipo",
        //            Mensaje = $"El Equipo {dato.EQUIPO} no se encuentra registrado, está mal escrito o está nulo"
        //        });
        //    }
        //    if (dato.FrecuenciaId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Frecuencia",
        //            Mensaje = $"La Frecuencia {dato.FRECUENCIA} no se encuentra registrada, está mal escrita o está nula"
        //        });
        //    }
        //    if (dato.InstalacionId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Instalación",
        //            Mensaje = $"La Instalación {dato.INSTALACION} no se encuentra registrada, está mal escrita o está nula"
        //        });
        //    }
        //    if (dato.SubdireccionId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Subdirección",
        //            Mensaje = $"La Subdirección {dato.DES_SUBDIRECCION} no se encuentra registrada, está mal escrita o está nula"
        //        });
        //    }
        //    if (dato.TipoEquipoId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Tipo de equipo",
        //            Mensaje = $"El Tipo de equipo {dato.TIPO_EQUIPO} no se encuentra registrado, está mal escrito o está nulo"
        //        });
        //    }
        //    if (dato.TipoMantenimientoId == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Tipo de mantenimiento",
        //            Mensaje = $"El Tipo de mantenimiento {dato.TIPO_MANTENIMIENTO} no se encuentra registrado, está mal escrito o está nulo"
        //        });
        //    }
        //    if (dato.CLAVE_SAP == null)
        //    {
        //        validationErrors.Add(new ValidationFile
        //        {
        //            Registro = registro,
        //            Campo = "Clave SAP",
        //            Mensaje = $"La Clave SAP {dato.CLAVE_SAP} no se encuentra registrada, está mal escrita o está nula"
        //        });
        //    }
        //    await Task.CompletedTask;
        //    return validationErrors;
        //}

        //public async Task<bool> Guardar(List<PRONOSTICO> datos, int tipoCargaId, int subdireccionId, int activoId, string anio)
        //{
        //    try
        //    {
        //        // Opcional: Eliminar registros existentes para el mismo contexto
        //        // var anioInt = int.TryParse(anio, out var a) ? a : (int?)null;
        //        // var existentes = _context.PRONOSTICO.Where(x => x.TipoCargaArchivoId == tipoCargaId && x.SubdireccionId == subdireccionId && x.ActivoId == activoId && x.ANIO == anioInt);
        //        // _context.PRONOSTICO.RemoveRange(existentes);

        //        // Asignar contexto a cada pronóstico si aplica
        //        foreach (var p in datos)
        //        {
        //            if (int.TryParse(anio, out var anioInt))
        //                p.ANIO = anioInt;
        //        }
        //        // Guardar en lotes para evitar errores de batch size
        //        const int batchSize = 200;
        //        for (int i = 0; i < datos.Count; i += batchSize)
        //        {
        //            var batch = datos.Skip(i).Take(batchSize).ToList();
        //         //   await _context.PRONOSTICO.AddRangeAsync(batch);
        //            await _context.SaveChangesAsync();
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Puedes loguear el error aquí si tienes un logger
        //        throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
        //    }
        //}

        public async Task<List<ValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            // Lógica para obtener errores pendiente
            await Task.CompletedTask;
            return new List<ValidationFile>();
        }

        public async Task<PronosticoValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero)
        {
            var PronosticoValidation = new PronosticoValidation()
            {
                Pronostico = new List<PRONOSTICO>(),
                ValidationFiles = new List<ValidationFile>()
            };
            var datos = new List<PRONOSTICO>();
            var validation = new List<ValidationFile>();

            var ext = Path.GetExtension(fileName).ToLower();
            fileStream.Position = 0;
            if (ext == ".csv")
            {
                switch (tipoPrograma)
                {
                    case 1: // Programa de mantenimiento
                        await ProcesarCSVPrograma(fileStream, datos);
                        break;
                    case 2: // Programa real
                        // Procesar CSV para programa de inversión
                        break;
                    default:
                        throw new Exception("Tipo de programa no válido para archivos CSV");
                }

            }
            else if (ext == ".xlsx")
            {
                switch (tipoPrograma)
                {
                    case 1: // Programa de mantenimiento
                        PronosticoValidation = await ProcesarXLSReal(fileStream, chkSipom, tipoPrograma, permisos, programar, numAniosMulti, programaFinanciero);
                        break;
                    case 2: // Programa real
                        // Procesar CSV para programa de inversión
                        break;
                    default:
                        throw new Exception("Tipo de programa no implementado");
                }

            }
            else
            {
                throw new Exception("Tipo de archivo no soportado");
            }
            return PronosticoValidation;
        }

        private async Task<PronosticoValidation> ProcesarXLSReal(Stream fileStream, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero)
        {
            var PronosticoValidation = new PronosticoValidation() { Pronostico = new List<PRONOSTICO>(), ValidationFiles = new List<ValidationFile>() };
            var datos = new List<PRONOSTICO>();
            var validation = new List<ValidationFile>();
            // EPPlus 8+: Forzar la carga de la licencia NonCommercial desde archivo
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                //En el primer error que encuentre hacemos el break
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                for (int row = 2; row <= rowCount; row++)
                {
                    var pronostico = new PRONOSTICO
                    {
                        TipoCalculoId = 1,
                        Programado = programar,
                        ProgramadoAnios = numAniosMulti,
                        ProgramaFinanciero = programaFinanciero,
                        //TipoCargaArchivoId=1,
                        PlantillaSIPOM = chkSipom,
                        TipoProgramaId = tipoPrograma,
                        UT_INSTALACION = worksheet.Cells[row, 1].Text,
                        INSTALACION = worksheet.Cells[row, 2].Text,
                        TIPO_EQUIPO = worksheet.Cells[row, 3].Text,
                        NO_EQUIPO = worksheet.Cells[row, 4].Text,
                        EQUIPO = worksheet.Cells[row, 5].Text,
                        TIPO_MANTENIMIENTO = worksheet.Cells[row, 6].Text,
                        CLAVE_SAP = worksheet.Cells[row, 7].Text,
                        CLASE_ACTIVIDAD = worksheet.Cells[row, 8].Text,
                        ACTIVIDAD = worksheet.Cells[row, 9].Text,
                        UNIDADES = worksheet.Cells[row, 10].Text,
                        DESCRIPCION_PRECIO = worksheet.Cells[row, 11].Text,
                        PRECIO = ParseDecimal(worksheet.Cells[row, 12].Text),
                        FRECUENCIA = worksheet.Cells[row, 13].Text,
                        FECHA_INICIO = DateOnly.FromDateTime(ParseDate(worksheet.Cells[row, 14].Text).Value),
                        ANIO = ParseInt(worksheet.Cells[row, 15].Text),
                        FIS_ENE_PROG = permisos.Contains("Ene") ? ParseDecimal(worksheet.Cells[row, 16].Text) : null,
                        FIS_ENE_REAL = permisos.Contains("Ene") ? ParseDecimal(worksheet.Cells[row, 17].Text) : null,
                        FIS_FEB_PROG = permisos.Contains("Feb") ? ParseDecimal(worksheet.Cells[row, 18].Text) : null,
                        FIS_FEB_REAL = permisos.Contains("Feb") ? ParseDecimal(worksheet.Cells[row, 19].Text) : null,
                        FIS_MAR_PROG = permisos.Contains("Mar") ? ParseDecimal(worksheet.Cells[row, 20].Text) : null,
                        FIS_MAR_REAL = permisos.Contains("Mar") ? ParseDecimal(worksheet.Cells[row, 21].Text) : null,
                        FIS_ABR_PROG = permisos.Contains("Abr") ? ParseDecimal(worksheet.Cells[row, 22].Text) : null,
                        FIS_ABR_REAL = permisos.Contains("Abr") ? ParseDecimal(worksheet.Cells[row, 23].Text) : null,
                        FIS_MAY_PROG = permisos.Contains("May") ? ParseDecimal(worksheet.Cells[row, 24].Text) : null,
                        FIS_MAY_REAL = permisos.Contains("May") ? ParseDecimal(worksheet.Cells[row, 25].Text) : null,
                        FIS_JUN_PROG = permisos.Contains("Jun") ? ParseDecimal(worksheet.Cells[row, 26].Text) : null,
                        FIS_JUN_REAL = permisos.Contains("Jun") ? ParseDecimal(worksheet.Cells[row, 27].Text) : null,
                        FIS_JUL_PROG = permisos.Contains("Jul") ? ParseDecimal(worksheet.Cells[row, 28].Text) : null,
                        FIS_JUL_REAL = permisos.Contains("Jul") ? ParseDecimal(worksheet.Cells[row, 29].Text) : null,
                        FIS_AGO_PROG = permisos.Contains("Ago") ? ParseDecimal(worksheet.Cells[row, 30].Text) : null,
                        FIS_AGO_REAL = permisos.Contains("Ago") ? ParseDecimal(worksheet.Cells[row, 31].Text) : null,
                        FIS_SEP_PROG = permisos.Contains("Sep") ? ParseDecimal(worksheet.Cells[row, 32].Text) : null,
                        FIS_SEP_REAL = permisos.Contains("Sep") ? ParseDecimal(worksheet.Cells[row, 33].Text) : null,
                        FIS_OCT_PROG = permisos.Contains("Oct") ? ParseDecimal(worksheet.Cells[row, 34].Text) : null,
                        FIS_OCT_REAL = permisos.Contains("Oct") ? ParseDecimal(worksheet.Cells[row, 35].Text) : null,
                        FIS_NOV_PROG = permisos.Contains("Nov") ? ParseDecimal(worksheet.Cells[row, 36].Text) : null,
                        FIS_NOV_REAL = permisos.Contains("Nov") ? ParseDecimal(worksheet.Cells[row, 37].Text) : null,
                        FIS_DIC_PROG = permisos.Contains("Dic") ? ParseDecimal(worksheet.Cells[row, 38].Text) : null,
                        FIS_DIC_REAL = permisos.Contains("Dic") ? ParseDecimal(worksheet.Cells[row, 39].Text) : null,
                        TOTAL_FIS_PROG = ParseDecimal(worksheet.Cells[row, 40].Text),
                        TOTAL_FIS_REAL = ParseDecimal(worksheet.Cells[row, 41].Text),
                        FIN_ENE_PROG = permisos.Contains("Ene") ? ParseDecimal(worksheet.Cells[row, 42].Text) : null,
                        FIN_ENE_REAL = permisos.Contains("Ene") ? ParseDecimal(worksheet.Cells[row, 43].Text) : null,
                        FIN_FEB_PROG = permisos.Contains("Feb") ? ParseDecimal(worksheet.Cells[row, 44].Text) : null,
                        FIN_FEB_REAL = permisos.Contains("Feb") ? ParseDecimal(worksheet.Cells[row, 45].Text) : null,
                        FIN_MAR_PROG = permisos.Contains("Mar") ? ParseDecimal(worksheet.Cells[row, 46].Text) : null,
                        FIN_MAR_REAL = permisos.Contains("Mar") ? ParseDecimal(worksheet.Cells[row, 47].Text) : null,
                        FIN_ABR_PROG = permisos.Contains("Abr") ? ParseDecimal(worksheet.Cells[row, 48].Text) : null,
                        FIN_ABR_REAL = permisos.Contains("Abr") ? ParseDecimal(worksheet.Cells[row, 49].Text) : null,
                        FIN_MAY_PROG = permisos.Contains("May") ? ParseDecimal(worksheet.Cells[row, 50].Text) : null,
                        FIN_MAY_REAL = permisos.Contains("May") ? ParseDecimal(worksheet.Cells[row, 51].Text) : null,
                        FIN_JUN_PROG = permisos.Contains("Jun") ? ParseDecimal(worksheet.Cells[row, 52].Text) : null,
                        FIN_JUN_REAL = permisos.Contains("Jun") ? ParseDecimal(worksheet.Cells[row, 53].Text) : null,
                        FIN_JUL_PROG = permisos.Contains("Jul") ? ParseDecimal(worksheet.Cells[row, 54].Text) : null,
                        FIN_JUL_REAL = permisos.Contains("Jul") ? ParseDecimal(worksheet.Cells[row, 55].Text) : null,
                        FIN_AGO_PROG = permisos.Contains("Ago") ? ParseDecimal(worksheet.Cells[row, 56].Text) : null,
                        FIN_AGO_REAL = permisos.Contains("Ago") ? ParseDecimal(worksheet.Cells[row, 57].Text) : null,
                        FIN_SEP_PROG = permisos.Contains("Sep") ? ParseDecimal(worksheet.Cells[row, 58].Text) : null,
                        FIN_SEP_REAL = permisos.Contains("Sep") ? ParseDecimal(worksheet.Cells[row, 59].Text) : null,
                        FIN_OCT_PROG = permisos.Contains("Oct") ? ParseDecimal(worksheet.Cells[row, 60].Text) : null,
                        FIN_OCT_REAL = permisos.Contains("Oct") ? ParseDecimal(worksheet.Cells[row, 61].Text) : null,
                        FIN_NOV_PROG = permisos.Contains("Nov") ? ParseDecimal(worksheet.Cells[row, 62].Text) : null,
                        FIN_NOV_REAL = permisos.Contains("Nov") ? ParseDecimal(worksheet.Cells[row, 63].Text) : null,
                        FIN_DIC_PROG = permisos.Contains("Dic") ? ParseDecimal(worksheet.Cells[row, 64].Text) : null,
                        FIN_DIC_REAL = permisos.Contains("Dic") ? ParseDecimal(worksheet.Cells[row, 65].Text) : null,
                        TOTAL_FIN_PROG = ParseDecimal(worksheet.Cells[row, 66].Text),
                        TOTAL_FIN_REAL = ParseDecimal(worksheet.Cells[row, 67].Text),
                        AREA_EJECUTORA = worksheet.Cells[row, 68].Text,
                        DESCRIPCION_DE_ACTIVIDAD = worksheet.Cells[row, 69].Text,
                        OBSERVACIONES = worksheet.Cells[row, 70].Text,
                        NUM_DE_CONTRATO = worksheet.Cells[row, 71].Text,
                        ANOMALIA_HALLAZGO = worksheet.Cells[row, 72].Text,
                        TIPO = worksheet.Cells[row, 73].Text,
                        AGRUPADOR = worksheet.Cells[row, 74].Text,
                        ANIO_HALLAZGO = ParseInt(worksheet.Cells[row, 75].Text),
                        FOLIO_HALLAZGO = worksheet.Cells[row, 76].Text,
                        NUM_DE_CONTRATO_REAL = worksheet.Cells[row, 77].Text,
                        DES_REGION = worksheet.Cells[row, 78].Text,
                        ACTIVO = worksheet.Cells[row, 79].Text,
                        DES_SUBDIRECCION = worksheet.Cells[row, 80].Text,

                        ADMINISTRADOR_POR = worksheet.Cells[row, 81].Text,
                        OBSERVACIONES_REAL = worksheet.Cells[row, 82].Text,
                        EVALUAR = worksheet.Cells[row, 83].Text,
                        PRIORIDAD = worksheet.Cells[row, 84].Text,
                        DESCRIPCION_HALLAZGO = worksheet.Cells[row, 85].Text,
                        GRUPO = worksheet.Cells[row, 86].Text,
                        TIPO_HALLAZGO = worksheet.Cells[row, 87].Text,
                        CATEGORIAL = worksheet.Cells[row, 88].Text,
                        INSTALACION_DESINCORPORADA = worksheet.Cells[row, 89].Text,
                        INSTALACION_ANIO_DESIN = ParseInt(worksheet.Cells[row, 90].Text),
                        EQUIPO_DESINCORPORADO = worksheet.Cells[row, 91].Text,
                        EQUIPO_ANIO_DESIN = ParseInt(worksheet.Cells[row, 92].Text),
                        BDI = worksheet.Cells[row, 93].Text,
                        ESCENARIO = worksheet.Cells[row, 94].Text
                    };

                    //verificar fin de archivo
                    // Generar hash dinámicamente a partir del objeto pronostico
                    var setDataRecordEOF = HashHelper.ToDictionaryFromObject(pronostico);
                    string hashEOF = HashHelper.GenerateSha256Hash(setDataRecordEOF);
                    if (hashEOF == "07b5a2a6d9c5cc570efffc72c0a20fd7bed2f1108a33d2c67f739c582ae4d06e")
                    {
                        break;
                    }

                    var tipo = GetTypeFolio(pronostico);
                    pronostico.Folio = $"{tipo}-{row - 1}{pronostico.FRECUENCIA}";

                    pronostico.ActividadId = GetActividadId(pronostico.ACTIVIDAD); // Asignar ID de actividad si se obtiene de otro lugar
                    pronostico.EquipoId = GetEquipoId(pronostico.EQUIPO); // Asignar ID de equipo si se obtiene de otro lugar
                    pronostico.FrecuenciaId = GetFrecuenciaId(pronostico.FRECUENCIA); // Asignar ID de frecuencia si se obtiene de otro lugar
                    pronostico.InstalacionId = GetInstalacionId(pronostico.INSTALACION); // Asignar ID de instalación si se obtiene de otro lugar
                    pronostico.SubdireccionId = GetSubdireccion(pronostico.DES_SUBDIRECCION); // Asignar ID de subdirección
                    pronostico.TipoMantenimientoId = GetTipoMantenimientoId(pronostico.TIPO_MANTENIMIENTO); // Asignar ID de tipo de mantenimiento si se obtiene de otro lugar
                    pronostico.TipoEquipoId = GetTipoEquipoId(pronostico.TIPO_EQUIPO); // Asignar ID de tipo de equipo si se obtiene de otro lugar
                    pronostico.ActivoId = GetActivoId(pronostico.ACTIVO);



                    // Se tuiene que recalcular esta sección por el tema de los permisos
                    if (permisos.Count < 12)
                    {
                        pronostico.TOTAL_FIS_PROG = GetTotalFisProg(pronostico);
                        pronostico.TOTAL_FIS_REAL = GetTotalFisReal(pronostico);
                        pronostico.TOTAL_FIN_PROG = GetTotalFINProg(pronostico);
                        pronostico.TOTAL_FIN_REAL = GetTotalFINReal(pronostico);
                    }


                    // Generar hash dinámicamente a partir del objeto pronostico
                    var setDataRecord = HashHelper.ToDictionaryFromObject(pronostico);
                    string hash = HashHelper.GenerateSha256Hash(setDataRecord);
                    // Si necesitas guardar el hash en el objeto:
                    pronostico.HashCompleta = hash;

                    setDataRecord = new Dictionary<string, object>
                            {
                                { "ANIO", pronostico.ANIO },
                                { "FRECUENCIA", pronostico.FRECUENCIA },
                                { "ACTIVO", pronostico.ACTIVO },
                                { "DES_SUBDIRECCION", pronostico.DES_SUBDIRECCION }
                            };
                    hash = HashHelper.GenerateSha256Hash(setDataRecord);
                    pronostico.HashFrecuencia = hash;
                    //validation = await ValidarIntegridad(pronostico, datos, row);
                    datos.Add(pronostico);
                    if (validation.Any())
                        break;
                }
                if (validation.Count > 0)
                {
                    PronosticoValidation.Pronostico = datos;
                    PronosticoValidation.ValidationFiles = validation;
                    return PronosticoValidation;
                }
            }

            PronosticoValidation.Pronostico = datos;
            PronosticoValidation.ValidationFiles = validation;

            return PronosticoValidation;
        }

        private static async Task ProcesarCSVPrograma(Stream fileStream, List<PRONOSTICO> datos)
        {
            using (var reader = new StreamReader(fileStream))
            {
                string? headerLine = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(headerLine))
                    throw new Exception("El archivo CSV no tiene encabezado");
                var headers = headerLine.Split('\t');
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var values = line.Split('\t');
                    var p = new PRONOSTICO();
                    // Aquí puedes asignar los parámetros recibidos a cada PRONOSTICO si aplica
                    // Por ejemplo:
                    // p.ChkSipom = chkSipom;
                    // p.TipoPrograma = tipoPrograma;
                    // p.Permisos = string.Join(",", permisos);
                    // p.Programar = programar;
                    // p.NumAniosMulti = numAniosMulti;
                    // p.ProgramaFinanciero = programaFinanciero;
                    p.INSTALACION = GetCsvValue(headers, values, "INSTALACION");
                    p.TIPO_EQUIPO = GetCsvValue(headers, values, "TIPO EQUIPO");
                    p.NO_EQUIPO = GetCsvValue(headers, values, "NO EQUIPO");
                    p.EQUIPO = GetCsvValue(headers, values, "EQUIPO");
                    p.TIPO_MANTENIMIENTO = GetCsvValue(headers, values, "TIPO MANTENIMIENTO");
                    p.CLAVE_SAP = GetCsvValue(headers, values, "CLAVE SAP");
                    p.CLASE_ACTIVIDAD = GetCsvValue(headers, values, "CLASE ACTIVIDAD");
                    p.ACTIVIDAD = GetCsvValue(headers, values, "ACTIVIDAD");
                    p.UNIDADES = GetCsvValue(headers, values, "UNIDADES");
                    p.DESCRIPCION_PRECIO = GetCsvValue(headers, values, "DESCRIPCION PRECIO");
                    p.PRECIO = ParseDecimal(GetCsvValue(headers, values, "PRECIO"));
                    p.FRECUENCIA = GetCsvValue(headers, values, "FRECUENCIA");
                    p.FECHA_INICIO = DateOnly.FromDateTime(ParseDate(GetCsvValue(headers, values, "FECHA INICIO")).Value);
                    p.ANIO = ParseInt(GetCsvValue(headers, values, "AÑO"));
                    p.FIS_ENE_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS ENE PROG"));
                    p.FIS_FEB_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS FEB PROG"));
                    p.FIS_MAR_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS MAR PROG"));
                    p.FIS_ABR_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS ABR PROG"));
                    p.FIS_MAY_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS MAY PROG"));
                    p.FIS_JUN_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS JUN PROG"));
                    p.FIS_JUL_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS JUL PROG"));
                    p.FIS_AGO_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS AGO PROG"));
                    p.FIS_SEP_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS SEP PROG"));
                    p.FIS_OCT_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS OCT PROG"));
                    p.FIS_NOV_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS NOV PROG"));
                    p.FIS_DIC_PROG = ParseDecimal(GetCsvValue(headers, values, "FIS DIC PROG"));
                    p.TOTAL_FIS_PROG = ParseDecimal(GetCsvValue(headers, values, "TOTAL FIS PROG"));
                    datos.Add(p);
                }
            }
        }

        private string GetTypeFolio(PRONOSTICO pronostico)
        {
            return pronostico.DUCTO == null && pronostico.INSTALACION != null ? $"{pronostico.ACTIVO}-EST" : $"{pronostico.DUCTO}-DIN";
        }

        public byte[] GenerarExcelErrores(List<ValidationFile> errores)
        {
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
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }

        private int? GetSubdireccion(string value)
        {
            var result = _context.CAT_SUBDIRECCIONs
                .Where(x => x.DescripcionSubdireccion == value)
                .FirstOrDefault();
            return result != null ? result.IdSubdireccion : null;
        }

        private int? GetInstalacionId(string value)
        {
            var result = _context.CAT_INSTALACIONEs
                 .Where(x => x.DescripcionInstalacionSAP == value)
                 .FirstOrDefault();
            return result != null ? result.IdInstalacion : null;
        }

        private int? GetFrecuenciaId(string value)
        {
            var result = _context.CAT_FRECUENCIAs
                 .Where(x => x.FrecuenciaDescGAM.ToUpper() == value)
                 .FirstOrDefault();
            return result != null ? result.IdFrecuencia : null;
        }

        private int? GetEquipoId(string value)
        {
            var result = _context.EQUIPOs
                 .Where(x => x.DescripcionEquipo == value)
                 .FirstOrDefault();
            return result != null ? result.IdEquipo : null;
        }

        private int? GetActividadId(string value)
        {
            var result = _context.CAT_ACTIVIDADES_PRINCIPALEs
                .Where(x => x.DescripcionActividadPrincipal == value)
                .FirstOrDefault();
            return result != null ? result.IdActividadPrincipal : null;
        }

        private int? GetTipoMantenimientoId(string value)
        {
            var result = _context.CAT_TIPOS_MANTENIMIENTOs
                 .Where(x => x.DescripcionTipoMantenimiento == value)
                 .FirstOrDefault();
            return result != null ? result.IdTipoMantenimiento : null;
        }

        private int? GetTipoEquipoId(string value)
        {
            var result = _context.CAT_TIPOS_EQUIPOs
                 .Where(x => x.DescripcionTipoEquipo == value)
                 .FirstOrDefault();
            return result != null ? result.IdTipoEquipo : null;
        }

        private int? GetActivoId(string value)
        {
            var result = _context.CAT_ACTIVO_PRODUCCIONs
                 .Where(x => x.DescripcionActivo == value)
                 .FirstOrDefault();
            return result != null ? result.IdActivoProduccion : null;
        }

        private static decimal? GetTotalFisProg(PRONOSTICO pronostico)
        {
            return (pronostico.FIS_ENE_PROG ?? 0m) + (pronostico.FIS_FEB_PROG ?? 0m) + (pronostico.FIS_MAR_PROG ?? 0m) +
                   (pronostico.FIS_ABR_PROG ?? 0m) + (pronostico.FIS_MAY_PROG ?? 0m) + (pronostico.FIS_JUN_PROG ?? 0m) +
                   (pronostico.FIS_JUL_PROG ?? 0m) + (pronostico.FIS_AGO_PROG ?? 0m) + (pronostico.FIS_SEP_PROG ?? 0m) +
                   (pronostico.FIS_OCT_PROG ?? 0m) + (pronostico.FIS_NOV_PROG ?? 0m) + (pronostico.FIS_DIC_PROG ?? 0m);
        }

        private static decimal? GetTotalFisReal(PRONOSTICO pronostico)
        {
            return (pronostico.FIS_ENE_REAL ?? 0m) + (pronostico.FIS_FEB_REAL ?? 0m) + (pronostico.FIS_MAR_REAL ?? 0m) +
                   (pronostico.FIS_ABR_REAL ?? 0m) + (pronostico.FIS_MAY_REAL ?? 0m) + (pronostico.FIS_JUN_REAL ?? 0m) +
                   (pronostico.FIS_JUL_REAL ?? 0m) + (pronostico.FIS_AGO_REAL ?? 0m) + (pronostico.FIS_SEP_REAL ?? 0m) +
                   (pronostico.FIS_OCT_REAL ?? 0m) + (pronostico.FIS_NOV_REAL ?? 0m) + (pronostico.FIS_DIC_REAL ?? 0m);
        }
        private static decimal? GetTotalFINProg(PRONOSTICO pronostico)
        {
            return (pronostico.FIN_ENE_PROG ?? 0m) + (pronostico.FIN_FEB_PROG ?? 0m) + (pronostico.FIN_MAR_PROG ?? 0m) +
                   (pronostico.FIN_ABR_PROG ?? 0m) + (pronostico.FIN_MAY_PROG ?? 0m) + (pronostico.FIN_JUN_PROG ?? 0m) +
                   (pronostico.FIN_JUL_PROG ?? 0m) + (pronostico.FIN_AGO_PROG ?? 0m) + (pronostico.FIN_SEP_PROG ?? 0m) +
                   (pronostico.FIN_OCT_PROG ?? 0m) + (pronostico.FIN_NOV_PROG ?? 0m) + (pronostico.FIN_DIC_PROG ?? 0m);
        }

        private static decimal? GetTotalFINReal(PRONOSTICO pronostico)
        {
            return (pronostico.FIN_ENE_REAL ?? 0m) + (pronostico.FIN_FEB_REAL ?? 0m) + (pronostico.FIN_MAR_REAL ?? 0m) +
                   (pronostico.FIN_ABR_REAL ?? 0m) + (pronostico.FIN_MAY_REAL ?? 0m) + (pronostico.FIN_JUN_REAL ?? 0m) +
                   (pronostico.FIN_JUL_REAL ?? 0m) + (pronostico.FIN_AGO_REAL ?? 0m) + (pronostico.FIN_SEP_REAL ?? 0m) +
                   (pronostico.FIN_OCT_REAL ?? 0m) + (pronostico.FIN_NOV_REAL ?? 0m) + (pronostico.FIN_DIC_REAL ?? 0m);
        }

        private static string GetCsvValue(string[] headers, string[] values, string colName)
        {
            int idx = Array.FindIndex(headers, h => h.Trim().Equals(colName, StringComparison.OrdinalIgnoreCase));
            if (idx >= 0 && idx < values.Length)
                return values[idx].Trim();
            return string.Empty;
        }
        private static decimal? ParseDecimal(string val)
        {
            if (decimal.TryParse(val, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d))
                return d;
            return null;
        }
        private static int? ParseInt(string val)
        {
            if (int.TryParse(val, out var i))
                return i;
            return null;
        }
        private static DateTime? ParseDate(string val)
        {
            if (DateTime.TryParse(val, out var dt))
                return dt;
            return null;
        }

        public Task<bool> Guardar(List<PRONOSTICO> datos, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }
    }
}
