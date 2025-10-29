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
using System.Globalization;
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
                .Where(x => x.TipoRegistro == "DUCTO")
                .Select(x => new CatDuctoResponse
                {
                    IdDucto = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,

                    // La entidad no tiene IdSubdireccion, lo tomamos del activo (si existe)
                    IdSubdireccion = (int)(x.IdActivoNavigation != null ? x.IdActivoNavigation.SubdireccionId : (int?)null),

                    IdActivo = x.IdActivo.Value,
                    NombreActivo = x.IdActivoNavigation != null ? x.IdActivoNavigation.DescripcionActivo : null,

                    ClaveSAP = x.ClaveSapDucto,            // <- nombre real en entidad
                    Clase = null,                           // <- no hay columna ClaseDucto en tu POCO
                    DuctoDDV = null,                        // <- no hay columna DucDDV en tu POCO

                   

                    Origen = x.Origen,
                    Destino = x.Destino,

                    // No existe NombreInstalacionDucto: usamos NombreCortoInstalacion
                    NombreInstalacionDucto = x.NombreCortoInstalacion,


                    // Numéricos existentes en tu POCO
                    LongitudKM = (x.LongitudKm ?? 0M).ToString(CultureInfo.InvariantCulture),
                    Diametro = (x.DiametroPulg ?? 0M).ToString(CultureInfo.InvariantCulture),
                    LongitudClase = (x.LongitudClase12Km ?? 0M).ToString(CultureInfo.InvariantCulture),

                  

                    TipoServicio = x.ServicioNavigation.Nombre,
                    TipoDucto = x.DuctoTipo,

                    // Prioridad / Relevancia reales en tu POCO
                    Prioridad = x.PrioridadAtencionTecEcon,
                    Relevancia = x.RelevanciaEstrategica,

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
                    IdSubdireccion = x.IdActivoNavigation.SubdireccionId,
                    IdActivo = x.IdActivoNavigation.IdActivoProduccion,
                    ClaveSAP = x.ClaveSapDucto,
                  
                    Origen = x.Origen,
                    Destino = x.Destino,
                    NombreInstalacionDucto = x.NombreCortoInstalacion,
                   
                    LongitudKM = x.LongitudKm.ToString(),
                    Diametro = x.DiametroPulg.ToString(),
                    LongitudClase = x.LongitudClase12Km.ToString(),
                   
                    TipoServicio = x.TipoRegistro,
                    TipoDucto = x.DuctoTipo,
                    Prioridad = x.PrioridadAtencionTecEcon,
                    Relevancia = x.RelevanciaEstrategica,
                    CondicionOperativa = x.CondicionOperativa,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                }).FirstOrDefaultAsync();
        }

        public async Task<BaseResponse<string>> AgregarAsync(CatDuctoRequest request, string usuario)
        {
            decimal? TryDec(string? s) =>
                decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;

            var entidad = new CAT_INSTALACIONE
            {
                IdInstalacionUT = request.IdInstalacionUT,
                DescripcionInstalacionSAP = request.DescripcionInstalacionSAP,
                IdActivo = request.IdActivo,

                ClaveSapDucto = request.ClaveSAP,
    

                Origen = request.Origen,
                Destino = request.Destino,
                NombreCortoInstalacion = request.NombreInstalacionDucto,

                LongitudKm = TryDec(request.LongitudKM),
                DiametroPulg = TryDec(request.Diametro),
                LongitudClase12Km = TryDec(request.LongitudClase),

                // Servicio (int?) ← si tu request trae string, mapear a int según catálogo
                // Por ahora lo dejamos null:
                Servicio = null,

                DuctoTipo = request.TipoDucto,
                PrioridadAtencionTecEcon = request.Prioridad,
                RelevanciaEstrategica = request.Relevancia,
                CondicionOperativa = request.CondicionOperativa,

                UsuarioCreacion = usuario,
                FechaCreacion = DateTime.Now,
                TipoRegistro = "DUCTO"
            };

            _context.CAT_INSTALACIONEs.Add(entidad);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Instalación agregada correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAllAsync(List<CatDuctoRequest> request, string usuario)
        {
            List<CAT_INSTALACIONE> massAsync = new List<CAT_INSTALACIONE>();
            decimal? TryDec(string? s) =>
      decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
            foreach (var item in request)
            {
                var entidad = new CAT_INSTALACIONE
                {
                    IdInstalacionUT = item.IdInstalacionUT,
                    DescripcionInstalacionSAP = item.DescripcionInstalacionSAP,
                    IdActivo = item.IdActivo,
                    ClaveSapDucto = item.ClaveSAP,
                    Origen = item.Origen,
                    Destino = item.Destino,
                    NombreCortoInstalacion = item.NombreInstalacionDucto,

                    LongitudKm = TryDec(item.LongitudKM),
                    DiametroPulg = TryDec(item.Diametro),
                    LongitudClase12Km = TryDec(item.LongitudClase),

                    DuctoTipo = item.TipoDucto,
                    PrioridadAtencionTecEcon = item.Prioridad,
                    RelevanciaEstrategica = item.Relevancia,
                    CondicionOperativa = item.CondicionOperativa,

                    UsuarioCreacion = usuario,
                    FechaCreacion = DateTime.Now,
                    TipoRegistro = "DUCTO"
                };

                massAsync.Add(entidad);
            }

            _context.CAT_INSTALACIONEs.AddRange(massAsync);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Ducto agregado correctamente.");
        }

        public async Task<BaseResponse<string>> ActualizarAsync(int id, CatDuctoRequest request, string usuario)
        {
            decimal? TryDec(string? s) =>
                           decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;

            var entidad = await _context.CAT_INSTALACIONEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró el ducto.");

            entidad.IdInstalacionUT = request.IdInstalacionUT;
            entidad.DescripcionInstalacionSAP = request.DescripcionInstalacionSAP;
            entidad.IdActivo = request.IdActivo;
            entidad.ClaveSapDucto = request.ClaveSAP;
            entidad.Origen = request.Origen;
            entidad.Destino = request.Destino;
            entidad.NombreCortoInstalacion = request.NombreInstalacionDucto;

            entidad.LongitudKm = TryDec(request.LongitudKM);
            entidad.DiametroPulg = TryDec(request.Diametro);
            entidad.LongitudClase12Km = TryDec(request.LongitudClase);

            entidad.DuctoTipo = request.TipoDucto;
            entidad.PrioridadAtencionTecEcon = request.Prioridad;
            entidad.RelevanciaEstrategica = request.Relevancia;
            entidad.CondicionOperativa = request.CondicionOperativa;

            // Mantengo UsuarioCreacion y FechaCreacion; si quieres auditoría, setea aquí Modificación
            entidad.UsuarioModificacion = usuario;
            entidad.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Instalación actualizada correctamente.");
        }
        // --- Eliminar ----------------------------------------------------------------
        public async Task<BaseResponse<string>> EliminarAsync(int id)
        {
            var entidad = await _context.CAT_INSTALACIONEs.FindAsync(id);
            if (entidad == null)
                return BaseResponse<string>.Error("No se encontró la instalación.");

            _context.CAT_INSTALACIONEs.Remove(entidad);
            await _context.SaveChangesAsync();
            return BaseResponse<string>.SuccessMessage("Instalación eliminada correctamente.");
        }

        // --- Excel de errores (igual) ------------------------------------------------
        public byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Errores");
            ws.Cells[1, 1].Value = "Registro";
            ws.Cells[1, 2].Value = "Campo";
            ws.Cells[1, 3].Value = "Mensaje";

            var row = 2;
            foreach (var err in errores)
            {
                ws.Cells[row, 1].Value = err.Registro;
                ws.Cells[row, 2].Value = err.Campo;
                ws.Cells[row, 3].Value = err.Mensaje;
                row++;
            }

            using (var range = ws.Cells[1, 1, 1, 3])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.IndianRed);
                range.Style.Font.Color.SetColor(Color.White);
            }

            ws.Cells[ws.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        // --- Procesamiento de Excel (versión mínima alineada a tu entidad) ----------
        public async Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName)
        {
            if (Path.GetExtension(fileName).ToLower() != ".xlsx")
                throw new Exception("Tipo de archivo no soportado");

            return await ProcesarXLSReal(fileStream);
        }

        private async Task<CatDuctoValidation> ProcesarXLSReal(Stream fileStream)
        {
            var result = new CatDuctoValidation
            {
                Ductos = new List<CAT_INSTALACIONE>(),
                ValidationFiles = new List<CatInstalacionValidationFile>()
            };

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(fileStream);
            var ws = package.Workbook.Worksheets[0];
            var rowCount = ws.Dimension.Rows;

            // Ajusta las columnas según tu layout real del Excel
            for (int row = 4; row <= rowCount; row++)
            {
                try
                {
                    var item = new CAT_INSTALACIONE
                    {
                        // [1] Subdirección (no existe columna en entidad) -> ignoramos, o úsalo para validar contra Activo

                        // [2] Activo (texto): si deseas resolver IdActivo por nombre, haz lookup aquí
                        // Por ahora, no resolvemos y lo dejamos null (o crea un mapa nombre->Id).

                        IdInstalacionUT = ws.Cells[row, 3].Text,
                        DescripcionInstalacionSAP = ws.Cells[row, 4].Text,
                        ClaveSapDucto = ws.Cells[row, 5].Text,

                        NombreCortoInstalacion = ws.Cells[row, 12].Text,
                        Origen = ws.Cells[row, 10].Text,
                        Destino = ws.Cells[row, 11].Text,

                        LongitudKm = decimal.TryParse(ws.Cells[row, 14].Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var v1) ? v1 : null,
                        DiametroPulg = decimal.TryParse(ws.Cells[row, 15].Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var v2) ? v2 : null,
                        LongitudClase12Km = decimal.TryParse(ws.Cells[row, 16].Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var v3) ? v3 : null,

                        // TipoServicio y TipoDucto no existen tal cual: usamos Servicio (int?) y DuctoTipo (string?)
                        DuctoTipo = ws.Cells[row, 19].Text, // si lo tuvieses en el archivo
                        PrioridadAtencionTecEcon = ws.Cells[row, 20].Text,
                        RelevanciaEstrategica = ws.Cells[row, 21].Text,
                        CondicionOperativa = ws.Cells[row, 22].Text,

                        FechaCreacion = DateTime.Now,
                        UsuarioCreacion = "import",
                        TipoRegistro = "DUCTO"
                    };

                    result.Ductos.Add(item);
                }
                catch (Exception ex)
                {
                    result.ValidationFiles.Add(new CatInstalacionValidationFile
                    {
                        Registro = row,
                        Campo = "General",
                        Mensaje = $"Error en fila {row}: {ex.Message}"
                    });
                }
            }

            return await Task.FromResult(result);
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
            // Quité el filtro idInstalacionEquipo == 2 (no existe en tu entidad actual)
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Select(x => new CAT_INSTALACIONE
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    IdActivo = x.IdActivo,
                    ClaveSapDucto = x.ClaveSapDucto,
                    Origen = x.Origen,
                    Destino = x.Destino,
                    NombreCortoInstalacion = x.NombreCortoInstalacion,
                    LongitudKm = x.LongitudKm,
                    DiametroPulg = x.DiametroPulg,
                    LongitudClase12Km = x.LongitudClase12Km,
                    DuctoTipo = x.DuctoTipo,
                    PrioridadAtencionTecEcon = x.PrioridadAtencionTecEcon,
                    RelevanciaEstrategica = x.RelevanciaEstrategica,
                    CondicionOperativa = x.CondicionOperativa,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion
                })
                .ToListAsync();
        }
        public async Task<bool> Guardar(List<CAT_INSTALACIONE> instalaciones)
        {
            try
            {
                // Reutiliza AgregarAllAsync convirtiendo a requests mínimos
                var data = instalaciones.Select(ducto => new CatDuctoRequest
                {
                    IdInstalacionUT = ducto.IdInstalacionUT,
                    DescripcionInstalacionSAP = ducto.DescripcionInstalacionSAP,
                    IdActivo = ducto.IdActivo.Value,
                    ClaveSAP = ducto.ClaveSapDucto,
                    Origen = ducto.Origen,
                    Destino = ducto.Destino,
                    NombreInstalacionDucto = ducto.NombreCortoInstalacion,
                    LongitudKM = ducto.LongitudKm?.ToString(CultureInfo.InvariantCulture),
                    Diametro = ducto.DiametroPulg?.ToString(CultureInfo.InvariantCulture),
                    LongitudClase = ducto.LongitudClase12Km?.ToString(CultureInfo.InvariantCulture),
                    TipoDucto = ducto.DuctoTipo,
                    Prioridad = ducto.PrioridadAtencionTecEcon,
                    Relevancia = ducto.RelevanciaEstrategica,
                    CondicionOperativa = ducto.CondicionOperativa
                }).ToList();

                await AgregarAllAsync(data, "bulk");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al guardar: {ex.Message}", ex);
            }
        }
    }

}
