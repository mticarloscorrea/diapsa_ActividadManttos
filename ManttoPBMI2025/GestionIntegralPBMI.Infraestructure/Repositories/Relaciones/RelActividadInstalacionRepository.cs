using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Relaciones.RelActividadInstalacion;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Core.Interfaces.Relaciones;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Relaciones
{
    public class RelActividadInstalacionRepository : IRelActividadInstalacionService
    {
        private readonly AppDbContext _context;

        public RelActividadInstalacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int clave, RelActividadInstalacionRequest request, string usuario)
        {
            throw new NotImplementedException();
        }

        public async Task<BaseResponse<string>> AgregarAsync(RelActividadInstalacionRequest request, string usuario)
        {
            try
            {
                foreach (var p in request.instalaciones!)
                {
                    p.ID_ACTIVIDAD_INSTALACION = 0;
                    _context.ACTIVIDADES_INSTALACIONEs.Add(p);
                    await _context.SaveChangesAsync();
                }
            }catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAsync(List<ACTIVIDADES_INSTALACIONE> request)
        {
            _context.ACTIVIDADES_INSTALACIONEs.AddRange(request);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");

        }

        public async Task<List<RelActividadInstalacionResponse>> ConsultarAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<RelActividadInstalacionResponse?> ConsultarPorClaveAsync(int clave)
        {
            throw new NotImplementedException();
        }

        public async Task<BaseResponse<string>> EliminarAsync(int clave)
        {
            throw new NotImplementedException();
        }

        public byte[] GenerarExcelErrores(List<ActividadInstalacionValidationFile> errores)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Guardar(List<ACTIVIDADES_INSTALACIONE> datos, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            try
            {
                // Opcional: Eliminar registros existentes para el mismo contexto
                // var anioInt = int.TryParse(anio, out var a) ? a : (int?)null;
                // var existentes = _context.PRONOSTICO.Where(x => x.TipoCargaArchivoId == tipoCargaId && x.SubdireccionId == subdireccionId && x.ActivoId == activoId && x.ANIO == anioInt);
                // _context.PRONOSTICO.RemoveRange(existentes);
                var request = new RelActividadInstalacionRequest();
                request.instalaciones = datos;

                await AgregarAsync(request, "");

                /*
                // Asignar contexto a cada pronóstico si aplica
                foreach (var p in request.instalaciones)
                {
                    if (int.TryParse(anio, out var anioInt))
                        p.ANIO = anioInt;
                }
                // Guardar en lotes para evitar errores de batch size
                const int batchSize = 200;
                for (int i = 0; i < datos.Count; i += batchSize)
                {
                    var batch = datos.Skip(i).Take(batchSize).ToList();
                    AgregarAsync(batch);
                }*/
                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }
        }

        public Task<List<ActividadInstalacionValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public async Task<RelActidadInstalacionValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero)
        {
            var ActividadInstalacionValidacion = new RelActidadInstalacionValidation()
            {
                ActividadesInstalacion = new List<ACTIVIDADES_INSTALACIONE>(),
                ValidationFiles = new List<ActividadInstalacionValidationFile>()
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
                        //await ProcesarCSVPrograma(fileStream, datos);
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
                        ActividadInstalacionValidacion = await ProcesarXLSReal(fileStream, chkSipom, tipoPrograma, permisos, programar, numAniosMulti, programaFinanciero);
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
            return ActividadInstalacionValidacion;
        }

        private async Task<RelActidadInstalacionValidation> ProcesarXLSReal(Stream fileStream, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero)
        {
            var ActividadInstalacionValidacion = new RelActidadInstalacionValidation();
            var datos = new List<ACTIVIDADES_INSTALACIONE>();
            var validation = new List<ActividadInstalacionValidationFile>();

            // EPPlus 8+: Forzar la carga de la licencia NonCommercial desde archivo
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                //En el primer error que encuentre hacemos el break
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                // row = debe de ser icual a la columa que comienza a leer, comienza en la columna 15
                for (int row = 15; row <= rowCount; row++)
                {
                    var actividadInstalacion = new ACTIVIDADES_INSTALACIONE();
                    actividadInstalacion.ID_ACTIVIDAD_INSTALACION = row;
                    actividadInstalacion.DENOMINACION_ACTIVO_PRODUCCION = "";
                    actividadInstalacion.DENOMINACION_SUBDIRECCION = "";
                    actividadInstalacion.AREA_EJECUTORA = "";
                    actividadInstalacion.DESCRIPCION_ACTIVIDAD = "";
                    actividadInstalacion.ID_ACTIVO_INSTALACION = 1;
                    actividadInstalacion.ID_FRECUENCIA = 1;
                    actividadInstalacion.NOMENCLATURA = "nepe";
                    actividadInstalacion.PRECIO_PRIV = 0;
                    actividadInstalacion.PROGRAMA_PRESUPUESTAL = "";
                    actividadInstalacion.ID_ACTIVIDAD_INSTALACION = row;
                    actividadInstalacion.UT_INSTALACION = worksheet.Cells[row, 1].Text;
                    actividadInstalacion.DENOMINACION_INSTALACION = worksheet.Cells[row, 2].Text;
                    actividadInstalacion.TIPO_EQUIPO = worksheet.Cells[row, 3].Text;
                    actividadInstalacion.CLAVE_EQUIPO = worksheet.Cells[row, 4].Text;
                    actividadInstalacion.DENOMINACION_EQUIPO = worksheet.Cells[row, 5].Text;
                    actividadInstalacion.TIPO_MANTENIMIENTO = worksheet.Cells[row, 6].Text;
                    actividadInstalacion.CLAVE_SAP = worksheet.Cells[row, 7].Text;
                    actividadInstalacion.CLASE_ACTIVIDAD = worksheet.Cells[row, 8].Text;
                    actividadInstalacion.DENOMINACION_ACTIVIDAD = worksheet.Cells[row, 9].Text;
                    actividadInstalacion.DENOMINACION_UNIDADES = worksheet.Cells[row, 10].Text;
                    actividadInstalacion.DESCRIPCION_PRECIO = worksheet.Cells[row, 11].Text;
                    actividadInstalacion.PRECIO_ADMIN = ParseHelper.ParseDecimal(worksheet.Cells[row, 12].Text);
                    actividadInstalacion.DENOMINACION_FRECUENCIA = worksheet.Cells[row, 13].Text;
                    actividadInstalacion.FECHA_INICIO_MANTENIMIENTO = DateOnly.FromDateTime(ParseHelper.ParseDate(worksheet.Cells[row, 14].Text).Value);
                    actividadInstalacion.ANIO = ParseHelper.ParseInt(worksheet.Cells[row, 15].Text);
                    actividadInstalacion.FIS_ENE_PROG = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 16].Text) : 0;
                    actividadInstalacion.FIS_ENE_REAL = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 17].Text) : 0;
                    actividadInstalacion.FIS_FEB_PROG = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 18].Text) : 0;
                    actividadInstalacion.FIS_FEB_REAL = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 19].Text) : 0;
                    actividadInstalacion.FIS_MAR_PROG = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 20].Text) : 0;
                    actividadInstalacion.FIS_MAR_REAL = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 21].Text) : 0;
                    actividadInstalacion.FIS_ABR_PROG = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 22].Text) : 0;
                    actividadInstalacion.FIS_ABR_REAL = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 23].Text) : 0;
                    actividadInstalacion.FIS_MAY_PROG = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 24].Text) : 0;
                    actividadInstalacion.FIS_MAY_REAL = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 25].Text) : 0;
                    actividadInstalacion.FIS_JUN_PROG = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 26].Text) : 0;
                    actividadInstalacion.FIS_JUN_REAL = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 27].Text) : 0;
                    actividadInstalacion.FIS_JUL_PROG = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 28].Text) : 0;
                    actividadInstalacion.FIS_JUL_REAL = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 29].Text) : 0;
                    actividadInstalacion.FIS_AGO_PROG = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 30].Text) : 0;
                    actividadInstalacion.FIS_AGO_REAL = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 31].Text) : 0;
                    actividadInstalacion.FIS_SEP_PROG = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 32].Text) : 0;
                    actividadInstalacion.FIS_SEP_REAL = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 33].Text) : 0;
                    actividadInstalacion.FIS_OCT_PROG = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 34].Text) : 0;
                    actividadInstalacion.FIS_OCT_REAL = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 35].Text) : 0;
                    actividadInstalacion.FIS_NOV_PROG = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 36].Text) : 0;
                    actividadInstalacion.FIS_NOV_REAL = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 37].Text) : 0;
                    actividadInstalacion.FIS_DIC_PROG = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 38].Text) : 0;
                    actividadInstalacion.FIS_DIC_REAL = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 39].Text) : 0;
                    actividadInstalacion.FIS_TOTAL_PROG = ParseHelper.ParseDecimal(worksheet.Cells[row, 40].Text);
                    actividadInstalacion.FIS_TOTAL_REAL = ParseHelper.ParseDecimal(worksheet.Cells[row, 41].Text);
                    actividadInstalacion.FIN_ENE_PROG = permisos.Contains("Ene") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 42].Text) : 0;
                    actividadInstalacion.FIN_ENE_REAL = permisos.Contains("Ene") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 43].Text) : 0;
                    actividadInstalacion.FIN_FEB_PROG = permisos.Contains("Feb") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 44].Text) : 0;
                    actividadInstalacion.FIN_FEB_REAL = permisos.Contains("Feb") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 45].Text) : 0;
                    actividadInstalacion.FIN_MAR_PROG = permisos.Contains("Mar") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 46].Text) : 0;
                    actividadInstalacion.FIN_MAR_REAL = permisos.Contains("Mar") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 47].Text) : 0;
                    actividadInstalacion.FIN_ABR_PROG = permisos.Contains("Abr") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 48].Text) : 0;
                    actividadInstalacion.FIN_ABR_REAL = permisos.Contains("Abr") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 49].Text) : 0;
                    actividadInstalacion.FIN_MAY_PROG = permisos.Contains("May") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 50].Text) : 0;
                    actividadInstalacion.FIN_MAY_REAL = permisos.Contains("May") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 51].Text) : 0;
                    actividadInstalacion.FIN_JUN_PROG = permisos.Contains("Jun") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 52].Text) : 0;
                    actividadInstalacion.FIN_JUN_REAL = permisos.Contains("Jun") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 53].Text) : 0;
                    actividadInstalacion.FIN_JUL_PROG = permisos.Contains("Jul") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 54].Text) : 0;
                    actividadInstalacion.FIN_JUL_REAL = permisos.Contains("Jul") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 55].Text) : 0;
                    actividadInstalacion.FIN_AGO_PROG = permisos.Contains("Ago") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 56].Text) : 0;
                    actividadInstalacion.FIN_AGO_REAL = permisos.Contains("Ago") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 57].Text) : 0;
                    actividadInstalacion.FIN_SEP_PROG = permisos.Contains("Sep") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 58].Text) : 0;
                    actividadInstalacion.FIN_SEP_REAL = permisos.Contains("Sep") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 59].Text) : 0;
                    actividadInstalacion.FIN_OCT_PROG = permisos.Contains("Oct") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 60].Text) : 0;
                    actividadInstalacion.FIN_OCT_REAL = permisos.Contains("Oct") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 61].Text) : 0;
                    actividadInstalacion.FIN_NOV_PROG = permisos.Contains("Nov") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 62].Text) : 0;
                    actividadInstalacion.FIN_NOV_REAL = permisos.Contains("Nov") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 63].Text) : 0;
                    actividadInstalacion.FIN_DIC_PROG = permisos.Contains("Dic") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 64].Text) : 0;
                    actividadInstalacion.FIN_DIC_REAL = permisos.Contains("Dic") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 65].Text) : 0;
                    actividadInstalacion.FIN_TOTAL_PROG = ParseHelper.ParseDecimal(worksheet.Cells[row, 66].Text);
                    actividadInstalacion.FIN_TOTAL_REAL = ParseHelper.ParseDecimal(worksheet.Cells[row, 67].Text);


                    actividadInstalacion.DENOMINACION_ACTIVO_PRODUCCION = worksheet.Cells[row, 79].Text;
                    actividadInstalacion.DENOMINACION_SUBDIRECCION = worksheet.Cells[row, 80].Text;

                    //verificar fin de archivo
                    // Generar hash dinámicamente a partir del objeto actividadInstalacion
                    var setDataRecordEOF = HashHelper.ToDictionaryFromObject(actividadInstalacion);
                    string hashEOF = HashHelper.GenerateSha256Hash(setDataRecordEOF);
                    if (hashEOF == "07b5a2a6d9c5cc570efffc72c0a20fd7bed2f1108a33d2c67f739c582ae4d06e")
                    {
                        break;
                    }

                    var tipo = ParseHelper.GetTypeFolio(actividadInstalacion);
                    actividadInstalacion.NOMENCLATURA = $"{tipo}-{row - 1}";

                    actividadInstalacion.ID_SUBDIRECCION = await GetSubdireccion(actividadInstalacion.DENOMINACION_SUBDIRECCION);
                    actividadInstalacion.ID_ACTIVO_PRODUCCION = GetActivoId(actividadInstalacion.DENOMINACION_ACTIVO_PRODUCCION);
                    actividadInstalacion.ID_TIPO_MANTENIMIENTO = GetTipoMantenimientoId(actividadInstalacion.TIPO_MANTENIMIENTO);
                    //actividadInstalacion.ID_ACTIVO_INSTALACION = GetActividadId(actividadInstalacion.DENOMINACION_ACTIVIDAD); // Asignar ID de actividad si se obtiene de otro lugar


                    //actividadInstalacion.ID_TIPO_EQUIPO = GetTipoEquipoId(actividadInstalacion.TIPO_EQUIPO); // Asignar ID de tipo de equipo si se obtiene de otro lugar


                    /*
                    actividadInstalacion.ActividadId = GetActividadId(pronostico.ACTIVIDAD); // Asignar ID de actividad si se obtiene de otro lugar
                    actividadInstalacion.EquipoId = GetEquipoId(pronostico.EQUIPO); // Asignar ID de equipo si se obtiene de otro lugar
                    actividadInstalacion.FrecuenciaId = GetFrecuenciaId(pronostico.FRECUENCIA); // Asignar ID de frecuencia si se obtiene de otro lugar
                    actividadInstalacion.InstalacionId = GetInstalacionId(pronostico.INSTALACION); // Asignar ID de instalación si se obtiene de otro lugar
                    actividadInstalacion.TipoMantenimientoId = GetTipoMantenimientoId(pronostico.TIPO_MANTENIMIENTO); // Asignar ID de tipo de mantenimiento si se obtiene de otro lugar
                    */

                    // Generar hash dinámicamente a partir del objeto pronostico
                    var setDataRecord = HashHelper.ToDictionaryFromObject(actividadInstalacion);
                    string hash = HashHelper.GenerateSha256Hash(setDataRecord);
                    // Si necesitas guardar el hash en el objeto:
                    //actividadInstalacion.HashCompleta = hash;

                    /* setDataRecord = new Dictionary<string, object>
                             {
                                 { "ANIO", pronostico.ANIO },
                                 { "FRECUENCIA", pronostico.FRECUENCIA },
                                 { "ACTIVO", pronostico.ACTIVO },
                                 { "DES_SUBDIRECCION", pronostico.DES_SUBDIRECCION }
                             };
                     hash = HashHelper.GenerateSha256Hash(setDataRecord);
                     pronostico.HashFrecuencia = hash;
                     validation = await ValidarIntegridad(pronostico, datos, row);
                     datos.Add(actividadInstalacion);
                     if (validation.Any())
                         break;*/

                    datos.Add(actividadInstalacion);

                }
                if (validation.Count > 0)
                {
                    ActividadInstalacionValidacion.ActividadesInstalacion = datos;
                    ActividadInstalacionValidacion.ValidationFiles = validation;
                    return await Task.FromResult(ActividadInstalacionValidacion);
                }
            }

            ActividadInstalacionValidacion.ActividadesInstalacion = datos;
            ActividadInstalacionValidacion.ValidationFiles = validation;


            return await Task.FromResult(ActividadInstalacionValidacion);
        }

        public async Task<int?> GetSubdireccion(string value)
        {
            var result = _context.CAT_SUBDIRECCIONs
                 .Where(x => x.DescripcionSubdireccion == value)
                 .FirstOrDefault();
            return result != null ? result.IdSubdireccion : null;
        }

        private int? GetActivoId(string value)
        {
            var result = _context.CAT_ACTIVO_PRODUCCIONs
                 .Where(x => x.DescripcionActivo == value)
                 .FirstOrDefault();
            return result != null ? result.IdActivoProduccion : null;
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
    }
}
