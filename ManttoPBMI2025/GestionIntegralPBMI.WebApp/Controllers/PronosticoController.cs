using Microsoft.AspNetCore.Mvc;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Infraestructure.Services;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;
using GestionIntegralPBMI.Infraestructure.Data;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces.ActividadMantto;
using GestionIntegralPBMI.Infraestructure.Repositories.ActividadMantto;
using GestionIntegralPBMI.WebApp.Models;
using GestionIntegralPBMI.WebApp.util;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class PronosticoController : Controller
    {
        private readonly ICatActivoProduccionService _activoService;
        private readonly ICatInstalacionService _instalacionService;
        private readonly IGenericService<CAT_TIPOS_EQUIPO> _tiposEquipoService;
        private readonly IGenericService<EQUIPO> _equipoService;
        private readonly IGenericService<CAT_TIPOS_MANTENIMIENTO> _tiposMantenimientoService;
        private readonly IGenericService<CAT_PROGRAMA> _programasService;
        private readonly IGenericService<CAT_TIPOS_OBJETO> _tiposObjetoService;
        private readonly IGenericService<CAT_SUBACTIVIDADE> _subactividadesService;
        private readonly IGenericService<CAT_SUBDIRECCION> _subdireccionService;
        private readonly IGenericService<CAT_FRECUENCIum> _frecuenciaService;
        private readonly IGenericService<ACTIVIDADES_MANTTO> _actividadesManttoService;
        private readonly IGenericService<CAT_ACTIVIDADES_PRINCIPALE> _mainActivitiesService;
        private readonly IGenericService<CAT_TipoCalculo> _mainTipoCalculoService;
        private readonly ILogger<PronosticoController> _logger;
        private readonly AppDbContext _dbContext;
    
              private readonly IActividadManttoRepository _ActividadManttoRepository;
        public PronosticoController(
            ICatActivoProduccionService activoService,
            ICatInstalacionService instalacionService,
            IGenericService<CAT_TIPOS_EQUIPO> tiposEquipoService,
            IGenericService<EQUIPO> equipoService,
            IGenericService<CAT_TIPOS_MANTENIMIENTO> tiposMantenimientoService,
            IGenericService<CAT_PROGRAMA> programasService,
            IGenericService<CAT_TIPOS_OBJETO> tiposObjetoService,
            IGenericService<CAT_SUBACTIVIDADE> subactividadesService,
            IGenericService<CAT_SUBDIRECCION> subdireccionService,
            IGenericService<CAT_FRECUENCIum> frecuenciaService,
            IGenericService<ACTIVIDADES_MANTTO> actividadesManttoService,
            IGenericService<CAT_ACTIVIDADES_PRINCIPALE> mainActivitiesService,
            IGenericService<CAT_TipoCalculo> mainTipoCalculoService,
            ILogger<PronosticoController> logger,
            AppDbContext dbContext, IActividadManttoRepository ActividadManttoRepository)
        {
            _activoService = activoService;
            _instalacionService = instalacionService;
            _tiposEquipoService = tiposEquipoService;
            _equipoService = equipoService;
            _tiposMantenimientoService = tiposMantenimientoService;
            _programasService = programasService;
            _tiposObjetoService = tiposObjetoService;
            _subactividadesService = subactividadesService;
            _subdireccionService = subdireccionService;
            _frecuenciaService = frecuenciaService;
            _actividadesManttoService = actividadesManttoService;
            _mainActivitiesService = mainActivitiesService;
            _ActividadManttoRepository = ActividadManttoRepository;
            _mainTipoCalculoService = mainTipoCalculoService;
            _logger = logger;
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Mantenimiento()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetComboActivos(int? idSubdireccion)
        {
            var activos = await _activoService.ConsultarAsync();
            if (idSubdireccion.HasValue)
            {
                activos = activos.Where(x => x.ClaveSubdireccion == idSubdireccion.Value).ToList();
            }
            var result = activos.Select(x => new { value = x.id, text = x.Descripcion });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboInstalaciones()
        {
            var instalaciones = await _instalacionService.ConsultarAsync();
            var result = instalaciones.Select(x => new { value = x.IdInstalacion, text = x.DescripcionInstalacionSAP });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboTiposEquipo()
        {
            var tipos = await _tiposEquipoService.GetAllAsync();
            var result = tipos.Select(x => new { value = x.IdTipoEquipo, text = x.DescripcionTipoEquipo });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboEquipos()
        {
            var equipos = await _equipoService.GetAllAsync();
            var result = equipos.Select(x => new { value = x.IdEquipo, text = x.DescripcionEquipo });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboTiposMantenimiento()
        {
            var tipos = await _tiposMantenimientoService.GetAllAsync();
            var result = tipos.Select(x => new { value = x.IdTipoMantenimiento, text = x.DescripcionTipoMantenimiento });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboProgramas()
        {
            var programas = await _programasService.GetAllAsync();
            // Log temporal para depuración
            System.Diagnostics.Debug.WriteLine($"[GetComboProgramas] Registros encontrados: {programas.Count()}");
            var result = programas.Select(x => new { value = x.IdPrograma, text = x.DescripcionPrograma });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboTiposObjeto()
        {
            var tipos = await _tiposObjetoService.GetAllAsync();
            System.Diagnostics.Debug.WriteLine($"[GetComboTiposObjeto] Registros encontrados: {tipos.Count()}");
            var result = tipos.Select(x => new { value = x.IdTipoObjeto, text = x.DescripcionTipoObjeto });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboSubactividades(int? idActividadPrincipal = null)
        {
            try
            {
                var subactividades = await _subactividadesService.GetAllAsync();
                var result = subactividades.Select(x => new { value = x.IdSubactividad, text = x.DescripcionSubactividad });
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener subactividades");
                return StatusCode(500, new { success = false, message = "Error al obtener subactividades: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetComboFrecuencia()
        {
            var frecuencias = await _frecuenciaService.GetAllAsync();
            var result = frecuencias.Select(x => new { value = x.IdFrecuencia, text = x.Frecuencia });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboSubdirecciones()
        {
            var subdirecciones = await _subdireccionService.GetAllAsync();
            var result = subdirecciones.Select(x => new { value = x.IdSubdireccion, text = x.DescripcionSubdireccion });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboInstalacionesByActivo(int idActivo)
        {
            var instalaciones = await _instalacionService.ConsultarAsync();
            var filtradas = instalaciones.Where(x => x.IdActivo == idActivo);
            var result = filtradas.Select(x => new { value = x.IdInstalacion, text = x.DescripcionInstalacionSAP });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboTiposEquipoByInstalacion(int idInstalacion)
        {
            var equipos = await _equipoService.GetAllAsync();
            var tiposEquipoIds = equipos.Where(x => x.IdInstalacion == idInstalacion).Select(x => x.IdTipoEquipo).Distinct();
            var tiposEquipo = await _tiposEquipoService.GetAllAsync();
            var filtrados = tiposEquipo.Where(x => tiposEquipoIds.Contains(x.IdTipoEquipo));
            var result = filtrados.Select(x => new { value = x.IdTipoEquipo, text = x.DescripcionTipoEquipo });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboEquiposByTipoEquipo(int idTipoEquipo, int? idInstalacion)
        {
            var equipos = await _equipoService.GetAllAsync();
            var filtrados = equipos.Where(x => x.IdTipoEquipo == idTipoEquipo && (!idInstalacion.HasValue || x.IdInstalacion == idInstalacion));
            var result = filtrados.Select(x => new { value = x.IdEquipo, text = x.DescripcionEquipo });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboActividadesPrincipales()
        {
            var actividades = await _mainActivitiesService.GetAllAsync();
            var result = actividades.Select(x => new { value = x.IdActividadPrincipal, text = x.DescripcionActividadPrincipal });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetComboTipoCalculo()
        {
            var tipos = await _mainTipoCalculoService.GetAllAsync();
            var result = tipos.Select(x => new { value = x.TipoCalculoId, text = x.TipoCalculoNombre });
            return Json(result);
        }

        [HttpGet]
        public IActionResult GetComboContratos()
        {
            var contratos = _dbContext.CAT_CONTRATOs.ToList();
            var result = contratos.Select(x => new { value = x.IdContrato, text = x.NumeroContrato + " - " + (x.DescripcionContrato ?? "") });
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarActividad([FromBody] ACTIVIDADES_MANTTO model)
        {
            try
            {
                // Lógica para limpiar campos según tipo de cálculo
                var tipoCalculo = model.idTipoCalculo;
                if (tipoCalculo == 2) // Contrato
                {
                    model.IdTipoMantenimiento = null;
                    model.PRECIO_UNIT_ADM = null;
                    model.PRECIO_UNIT_TER = null;
                }
                else // Mantenimiento
                {
                    model.IdContrato = null;
                    model.PRECIO_CONTRATO = null;
                }
                if (model.IdSubactividad.HasValue)
                {
                    var subactividad = await _subactividadesService.GetItemByIdAsync(model.IdSubactividad.Value);
                    model.UNIDADES = subactividad.Unidad;
                }
                
                await _actividadesManttoService.PutItemAsync(model);
                return Json(new { success = true, message = "Guardado exitoso" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al guardar ACTIVIDADES_MANTTO");
                return Json(new { success = false, message = "Error al guardar: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EliminarActividad([FromBody] dynamic data)
        {
            try
            {
                long id = (long)data.id;
                var actividades = await _actividadesManttoService.GetAllAsync();
                var actividad = actividades.FirstOrDefault(x => x.ID_ACTIVIDAD == id);
                if (actividad == null)
                {
                    return Json(new { success = false, message = "No se encontró la actividad." });
                }
                await _actividadesManttoService.DeleteItemAsync(actividad);
                return Json(new { success = true, message = "Actividad eliminada correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar ACTIVIDADES_MANTTO");
                return Json(new { success = false, message = "Error al eliminar: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetActividadesDetalles()
        {
            try
            {
                _logger.LogInformation("[Pronostico] Iniciando GetActividadesDetalles (DETALLES)");
                var detalles = _dbContext.ACTIVIDADES_DETALLEs.ToList();
                var actividades = await _actividadesManttoService.GetAllAsync();
                var activos = (await _activoService.ConsultarAsync()).ToDictionary(x => x.id, x => x.Descripcion);
                var instalaciones = (await _instalacionService.ConsultarAsync()).ToDictionary(x => x.IdInstalacion, x => x.DescripcionInstalacionSAP);
                var tiposEquipo = (await _tiposEquipoService.GetAllAsync()).ToDictionary(x => x.IdTipoEquipo, x => x.DescripcionTipoEquipo);
                var equipos = (await _equipoService.GetAllAsync()).ToDictionary(x => x.IdEquipo, x => x.DescripcionEquipo);
                var tiposMantenimiento = (await _tiposMantenimientoService.GetAllAsync()).ToDictionary(x => x.IdTipoMantenimiento, x => x.DescripcionTipoMantenimiento);
                var programas = (await _programasService.GetAllAsync()).ToDictionary(x => x.IdPrograma, x => x.DescripcionPrograma);
                var tiposObjeto = (await _tiposObjetoService.GetAllAsync()).ToDictionary(x => x.IdTipoObjeto, x => x.DescripcionTipoObjeto);
                var subactividades = (await _subactividadesService.GetAllAsync()).ToDictionary(x => x.IdSubactividad, x => x.DescripcionSubactividad);
                var frecuencias = (await _frecuenciaService.GetAllAsync()).ToDictionary(x => x.IdFrecuencia, x => x.Frecuencia);
                var actividadesPrincipales = (await _mainActivitiesService.GetAllAsync()).ToDictionary(x => x.IdActividadPrincipal, x => x.DescripcionActividadPrincipal);
                var subdirecciones = (await _subdireccionService.GetAllAsync()).ToDictionary(x => x.IdSubdireccion, x => x.DescripcionSubdireccion);
                var activosFull = await _activoService.ConsultarAsync();
                var tipoCalculoDict = (await _mainTipoCalculoService.GetAllAsync()).ToDictionary(x => x.TipoCalculoId, x => x);

                // Agrupar por actividad maestro y año para obtener el primer detalle de cada combinación
                var primerDetallePorActividadAnio = detalles
                    .GroupBy(x => new { x.IdActividadesMaestro, x.ANIO })
                    .ToDictionary(g => g.Key, g => g.OrderBy(x => x.ID_ACTIVIDADDETALLE).FirstOrDefault());

                var result = actividades.Select(act => {
                    var key = new { IdActividadesMaestro = act.ID_ACTIVIDAD, ANIO = act.ANIO };
                    var primerDetalle = primerDetallePorActividadAnio.ContainsKey(key) ? primerDetallePorActividadAnio[key] : null;
                    bool tieneCalculo = primerDetalle != null;
                    bool estaBloqueado = primerDetalle != null && primerDetalle.BLOQUEADO == true;
                    var activo = activosFull.FirstOrDefault(a => a.id == act.IdActivoProduccion);
                    var subdireccionDesc = activo != null && subdirecciones.TryGetValue(activo.ClaveSubdireccion, out var subdirDesc) ? subdirDesc : null;
                    return new
                    {
                        subdireccion = subdireccionDesc,
                        activo = activo?.Descripcion,
                        tipoCalculo = act != null && tipoCalculoDict.TryGetValue(act.idTipoCalculo, out var tipoCalDesc) ? tipoCalDesc.TipoCalculoNombre : null,
                        instalacion = act != null && act.IdInstalacion.HasValue && instalaciones.TryGetValue(act.IdInstalacion.Value, out var instDesc) ? instDesc : null,
                        equipo = act != null && act.IdEquipo.HasValue && equipos.TryGetValue(act.IdEquipo.Value, out var eqDesc) ? eqDesc : null,
                        tipoEquipo = act != null && act.IdTipoEquipo.HasValue && tiposEquipo.TryGetValue(act.IdTipoEquipo.Value, out var tipoEqDesc) ? tipoEqDesc : null,
                        tipoMantenimiento = act != null && act.IdTipoMantenimiento.HasValue && tiposMantenimiento.TryGetValue(act.IdTipoMantenimiento.Value, out var tipoMantDesc) ? tipoMantDesc : null,
                        programa = act != null && act.IdPrograma.HasValue && programas.TryGetValue(act.IdPrograma.Value, out var progDesc) ? progDesc : null,
                        tipoObjeto = act != null && act.IdTipoObjeto.HasValue && tiposObjeto.TryGetValue(act.IdTipoObjeto.Value, out var tipoObjDesc) ? tipoObjDesc : null,
                        actividadPrincipal = act != null && act.IdActividadPrincipal.HasValue && actividadesPrincipales.TryGetValue(act.IdActividadPrincipal.Value, out var actPrinDesc) ? actPrinDesc : null,
                        subactividad = act != null && act.IdSubactividad.HasValue && subactividades.TryGetValue(act.IdSubactividad.Value, out var subactDesc) ? subactDesc : null,
                        frecuencia = act != null && act.IdFrecuencia.HasValue && frecuencias.TryGetValue(act.IdFrecuencia.Value, out var freqDesc) ? freqDesc : null,
                        fechaInicio = act?.FECHA_INICIO,
                        precioUnitario = act?.PRECIO_UNIT_ADM,
                        anio = act?.ANIO,
                        id = act?.ID_ACTIVIDAD,
                        tieneCalculo = tieneCalculo,
                        estaBloqueado = estaBloqueado
                    };
                });
                return Json(result);
            }
            catch (Exception e)
            {
                _logger.LogInformation($"[Pronostico] subdireccionService OK: {e.Message}");
                return StatusCode(500, new { success = false, message = "Error al obtener actividades: " + e.Message });
            }
        }

        [HttpGet]
        [Route("Pronostico/ObtenerReporteActividadMantto")]
        public async Task<IActionResult> ObtenerReporteActividadMantto([FromQuery] ActividadManttoRequest contratorequest)
        {
            try
            {
                var result = await _ActividadManttoRepository.ObtenerActividadesPorAnio(contratorequest);
                var rr = new ReportRequest
                {
                    ReportName = "ActividadMantto.rdlc",
                    Parameters = new Dictionary<string, string>
                    {
                        { "Fecha", DateTime.Now.ToString("dd/MM/yyyy") },
                        { "Hora", DateTime.Now.ToString("HH:mm:ss") }
                    },
                    Format = contratorequest.tipo_reporte,
                    RPTDatasets = new List<ReportDataset>
                    {
                        new ReportDataset
                        {
                            Name = "DataSet1",
                            Data = result
                        }
                    }
                };
                byte[] reportBytes = ReportUtils.GenerateReport(rr, out string mimeType, out string fileNameExtension);
                string fileName = $"ReporteObtenerReporteActividadMantto_{DateTime.Now:yyyyMMddHHmmss}.{fileNameExtension}";
                return File(reportBytes, mimeType, fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error al generar el reporte.", detail = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAniosActividades()
        {
            try
            {
                var actividades = await _actividadesManttoService.GetAllAsync();
                var anios = actividades
                    .Where(x => !string.IsNullOrEmpty(x.ANIO))
                    .Select(x => x.ANIO)
                    .Distinct()
                    .OrderByDescending(x => x)
                    .ToList();
                return Json(anios);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener años de ACTIVIDADES_MANTTO");
                return StatusCode(500, new { success = false, message = "Error al obtener años: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportarPronosticoExcel()
        {
            try
            {
                // Obtener el año actualmente filtrado en el grid (primer año del grid de Pronóstico)
                var actividades = await _actividadesManttoService.GetAllAsync();
                // Buscar el año actualmente visible en el grid de Pronóstico
                var primerAnio = actividades
                    .Where(x => !string.IsNullOrEmpty(x.ANIO))
                    .OrderByDescending(x => x.ANIO)
                    .Select(x => x.ANIO)
                    .FirstOrDefault();
                if (string.IsNullOrEmpty(primerAnio))
                    return StatusCode(400, new { success = false, message = "No hay datos para exportar." });
                var filtered = actividades.Where(x => x.ANIO == primerAnio).ToList();
                // Catálogos para descripciones
                var activos = (await _activoService.ConsultarAsync()).ToDictionary(x => x.id, x => x.Descripcion);
                var instalaciones = (await _instalacionService.ConsultarAsync()).ToDictionary(x => x.IdInstalacion, x => x.DescripcionInstalacionSAP);
                var tiposEquipo = (await _tiposEquipoService.GetAllAsync()).ToDictionary(x => x.IdTipoEquipo, x => x.DescripcionTipoEquipo);
                var equipos = (await _equipoService.GetAllAsync()).ToDictionary(x => x.IdEquipo, x => x.DescripcionEquipo);
                var tiposMantenimiento = (await _tiposMantenimientoService.GetAllAsync()).ToDictionary(x => x.IdTipoMantenimiento, x => x.DescripcionTipoMantenimiento);
                var programas = (await _programasService.GetAllAsync()).ToDictionary(x => x.IdPrograma, x => x.DescripcionPrograma);
                var tiposObjeto = (await _tiposObjetoService.GetAllAsync()).ToDictionary(x => x.IdTipoObjeto, x => x.DescripcionTipoObjeto);
                var subactividades = (await _subactividadesService.GetAllAsync()).ToDictionary(x => x.IdSubactividad, x => x.DescripcionSubactividad);
                var frecuencias = (await _frecuenciaService.GetAllAsync()).ToDictionary(x => x.IdFrecuencia, x => x.Frecuencia);
                var actividadesPrincipales = (await _mainActivitiesService.GetAllAsync()).ToDictionary(x => x.IdActividadPrincipal, x => x.DescripcionActividadPrincipal);
                var subdirecciones = (await _subdireccionService.GetAllAsync()).ToDictionary(x => x.IdSubdireccion, x => x.DescripcionSubdireccion);
                var activosFull = await _activoService.ConsultarAsync();

                using (var package = new OfficeOpenXml.ExcelPackage())
                {
                    var ws = package.Workbook.Worksheets.Add($"Pronostico_{primerAnio}");
                    // Encabezados
                    var headers = new[] {
                "Subdirección", "Activo", "Instalación", "Equipo", "Tipo Equipo", "Tipo Mantenimiento", "Programa", "Tipo Objeto", "Actividad Principal", "Subactividad", "Frecuencia", "Fecha Inicio", "Costo",
                "ENE","FEB","MAR","ABR","MAY","JUN","JUL","AGO","SEP","OCT","NOV","DIC"
            };
                    for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
                    int row = 2;
                    foreach (var x in filtered)
                    {
                        var activo = activosFull.FirstOrDefault(a => a.id == x.IdActivoProduccion);
                        var subdireccionDesc = activo != null && subdirecciones.TryGetValue(activo.ClaveSubdireccion, out var subdirDesc) ? subdirDesc : null;
                        ws.Cells[row, 1].Value = subdireccionDesc;
                        ws.Cells[row, 2].Value = activo?.Descripcion;
                        ws.Cells[row, 3].Value = instalaciones.TryGetValue(x.IdInstalacion.Value, out var instDesc) ? instDesc : null;
                        ws.Cells[row, 4].Value = x.IdEquipo.HasValue && equipos.TryGetValue(x.IdEquipo.Value, out var eqDesc) ? eqDesc : null;
                        ws.Cells[row, 5].Value = x.IdTipoEquipo.HasValue && tiposEquipo.TryGetValue(x.IdTipoEquipo.Value, out var tipoEqDesc) ? tipoEqDesc : null;
                        ws.Cells[row, 6].Value = x.IdTipoMantenimiento.HasValue && tiposMantenimiento.TryGetValue(x.IdTipoMantenimiento.Value, out var tipoMantDesc) ? tipoMantDesc : null;
                        ws.Cells[row, 7].Value = x.IdPrograma.HasValue && programas.TryGetValue(x.IdPrograma.Value, out var progDesc) ? progDesc : null;
                        ws.Cells[row, 8].Value = x.IdTipoObjeto.HasValue && tiposObjeto.TryGetValue(x.IdTipoObjeto.Value, out var tipoObjDesc) ? tipoObjDesc : null;
                        ws.Cells[row, 9].Value = x.IdActividadPrincipal.HasValue && actividadesPrincipales.TryGetValue(x.IdActividadPrincipal.Value, out var actPrinDesc) ? actPrinDesc : null;
                        ws.Cells[row, 10].Value = x.IdSubactividad.HasValue && subactividades.TryGetValue(x.IdSubactividad.Value, out var subactDesc) ? subactDesc : null;
                        ws.Cells[row, 11].Value = x.IdFrecuencia.HasValue && frecuencias.TryGetValue(x.IdFrecuencia.Value, out var freqDesc) ? freqDesc : null;
                        ws.Cells[row, 12].Value = x.FECHA_INICIO?.ToString("yyyy-MM-dd");
                        ws.Cells[row, 13].Value = x.PRECIO_UNIT_ADM;
                        //ws.Cells[row, 14].Value = x.ENE;
                        //ws.Cells[row, 15].Value = x.FEB;
                        //ws.Cells[row, 16].Value = x.MAR;
                        //ws.Cells[row, 17].Value = x.ABR;
                        //ws.Cells[row, 18].Value = x.MAY;
                        //ws.Cells[row, 19].Value = x.JUN;
                        //ws.Cells[row, 20].Value = x.JUL;
                        //ws.Cells[row, 21].Value = x.AGO;
                        //ws.Cells[row, 22].Value = x.SEP;
                        //ws.Cells[row, 23].Value = x.OCT;
                        //ws.Cells[row, 24].Value = x.NOV;
                        //ws.Cells[row, 25].Value = x.DIC;
                        row++;
                    }
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                    var bytes = package.GetAsByteArray();
                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Pronostico_{primerAnio}.xlsx");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al exportar Excel de Pronóstico");
                return StatusCode(500, new { success = false, message = "Error al exportar: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CalcularPronostico([FromBody] CalcularPronosticoRequest request)
        {
            try
            {
                var ids = request.IdsActividadesMaestro ?? new List<long>();
                var anioInicio = request.AnioInicio;
                var anios = request.Anios;
                var aniosList = Enumerable.Range(anioInicio, anios).Select(x => x.ToString()).ToList();
                var bloqueados = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids.Contains(d.IdActividadesMaestro) && d.ANIO != null && aniosList.Contains(d.ANIO) && d.BLOQUEADO == true)
                    .Any();
                if (bloqueados)
                    return Json(new { success = false, message = "No se puede calcular: cálculo bloqueado para alguna de las actividades/años seleccionados." });
                // 1. Obtener actividades maestro
                var actividades = (await _actividadesManttoService.GetAllAsync())
                    .Where(a => request.IdsActividadesMaestro != null && request.IdsActividadesMaestro.Contains(a.ID_ACTIVIDAD))
                    .ToList();
                if (!actividades.Any())
                    return Json(new { success = false, message = "No se encontraron actividades para calcular." });
                var frecuencias = await _frecuenciaService.GetAllAsync();
                // 2. Calcular pronóstico usando el año de inicio proporcionado
                foreach (var act in actividades)
                {
                    // No asignar FRECUENCIA aquí, se usará IdFrecuencia y la tabla CAT_FRECUENCIA
                    if (request.AnioInicio > 0 && act.FECHA_INICIO != null)
                    {
                        act.FECHA_INICIO =DateOnly.FromDateTime( new DateTime(request.AnioInicio, act.FECHA_INICIO.Value.Month, act.FECHA_INICIO.Value.Day));
                    }
                }
                var detalles = Helper.PronosticoHelper.CalcularPronostico(actividades, frecuencias.ToList(), request.Anios);

                // 3. Eliminar detalles existentes para esos Ids y años
                var ids2 = request.IdsActividadesMaestro ?? new List<long>();
                var anios2 = detalles.Select(d => d.ANIO).Distinct().ToList();
                var existentes = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids2.Contains(d.IdActividadesMaestro) && d.ANIO != null && anios2.Contains(d.ANIO))
                    .ToList();
                if (existentes.Any())
                {
                    _dbContext.ACTIVIDADES_DETALLEs.RemoveRange(existentes);
                    _dbContext.SaveChanges();
                }
                // 4. Insertar nuevos detalles
                _dbContext.ACTIVIDADES_DETALLEs.AddRange(detalles);
                _dbContext.SaveChanges();
                return Json(new { success = true, message = "Pronóstico calculado y guardado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular y guardar el pronóstico");
                return Json(new { success = false, message = "Error al calcular y guardar el pronóstico: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult EliminarCalculo([FromBody] CalcularPronosticoRequest request)
        {
            try
            {
                var ids = request.IdsActividadesMaestro ?? new List<long>();
                var anioInicio = request.AnioInicio;
                var anios = request.Anios;
                var aniosList = Enumerable.Range(anioInicio, anios).Select(x => x.ToString()).ToList();
                var bloqueados = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids.Contains(d.IdActividadesMaestro) && d.ANIO != null && aniosList.Contains(d.ANIO) && d.BLOQUEADO == true)
                    .Any();
                if (bloqueados)
                    return Json(new { success = false, message = "No se puede eliminar: cálculo bloqueado para alguna de las actividades/años seleccionados." });
                var existentes = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids.Contains(d.IdActividadesMaestro) && d.ANIO != null && aniosList.Contains(d.ANIO))
                    .ToList();
                if (existentes.Any())
                {
                    _dbContext.ACTIVIDADES_DETALLEs.RemoveRange(existentes);
                    _dbContext.SaveChanges();
                }
                return Json(new { success = true, message = "Cálculo eliminado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el cálculo");
                return Json(new { success = false, message = "Error al eliminar el cálculo: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult BloquearCalculo([FromBody] CalcularPronosticoRequest request)
        {
            try
            {
                var ids = request.IdsActividadesMaestro ?? new List<long>();
                var anioInicio = request.AnioInicio;
                var anios = request.Anios;
                var aniosList = Enumerable.Range(anioInicio, anios).Select(x => x).ToList(); // Fix: Ensure 'aniosList' contains integers instead of strings  
                var detalles = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids.Contains(d.IdActividadesMaestro) && anioInicio.ToString()==d.ANIO) // Fix: Convert 'd.ANIO' to integer using 'int.Parse'  
                    .ToList();
                if (!detalles.Any())
                    return Json(new { success = false, message = "No existen detalles para bloquear." });
                foreach (var det in detalles)
                {
                    det.BLOQUEADO = true;
                }
                _dbContext.SaveChanges();
                return Json(new { success = true, message = "Cálculo bloqueado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al bloquear el cálculo");
                return Json(new { success = false, message = "Error al bloquear el cálculo: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DesbloquearCalculo([FromBody] CalcularPronosticoRequest request)
        {
            try
            {
                var ids = request.IdsActividadesMaestro ?? new List<long>();
                var anioInicio = request.AnioInicio;
                var anios = request.Anios;
                var aniosList = Enumerable.Range(anioInicio, anios).Select(x => x).ToList();
                var detalles = _dbContext.ACTIVIDADES_DETALLEs
                    .Where(d => ids.Contains(d.IdActividadesMaestro) && d.ANIO != null && anioInicio.ToString() == d.ANIO)
                    .ToList();
                if (!detalles.Any())
                    return Json(new { success = false, message = "No existen detalles para desbloquear." });
                foreach (var det in detalles)
                {
                    det.BLOQUEADO = false;
                }
                _dbContext.SaveChanges();
                return Json(new { success = true, message = "Cálculo desbloqueado correctamente." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al desbloquear el cálculo");
                return Json(new { success = false, message = "Error al desbloquear el cálculo: " + ex.Message });
            }
        }

        // Clase de request para el cálculo de pronóstico
        public class CalcularPronosticoRequest
        {
            public List<long> IdsActividadesMaestro { get; set; } = new List<long>();
            public int Anios { get; set; } = 1;
            public int AnioInicio { get; set; } = 0; // Año base para el cálculo
        }
    }
}
