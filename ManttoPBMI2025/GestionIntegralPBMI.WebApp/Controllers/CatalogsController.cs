using Azure.Core;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure; // Para CAT_TIPOS_EQUIPO
using GestionIntegralPBMI.Infraestructure.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    public class CatalogsController : Controller
    {
        private readonly IGenericService<CAT_SUBDIRECCION> _subdirectionService;
        private readonly IGenericService<CAT_TIPOS_EQUIPO> _teamTypeService;
        private readonly IGenericService<EQUIPO> _teamService;
        private readonly IGenericService<CAT_INSTALACIONE> _instalacionService;
        private readonly IGenericService<CAT_ACTIVO_PRODUCCION> _activoProduccionService;
        private readonly IGenericService<CAT_ESPECIALIDAD> _specialtyService;
        private readonly IGenericService<CAT_CONTRATO> _agreementService;
        private readonly IGenericService<CAT_TIPOS_MANTENIMIENTO> _maintenanceTypeService;
        private readonly IGenericService<CAT_ACTIVIDADES_PRINCIPALE> _mainActivitiesService;
        private readonly IWebHostEnvironment _env;

        public CatalogsController(
            IGenericService<CAT_SUBDIRECCION> subdirectionService,
            IGenericService<CAT_TIPOS_EQUIPO> teamTypeService,
            IGenericService<EQUIPO> teamService,
            IGenericService<CAT_INSTALACIONE> instalacionService,
            IGenericService<CAT_ACTIVO_PRODUCCION> activoProduccionService,
            IGenericService<CAT_ESPECIALIDAD> specialtyService,
            IGenericService<CAT_CONTRATO> agreementService,
            IGenericService<CAT_TIPOS_MANTENIMIENTO> maintenanceTypeService,
            IGenericService<CAT_ACTIVIDADES_PRINCIPALE> mainActivitiesService, IWebHostEnvironment env)
        {
            _subdirectionService = subdirectionService;
            _teamTypeService = teamTypeService;
            _teamService = teamService;
            _instalacionService = instalacionService;
            _activoProduccionService = activoProduccionService;
            _specialtyService = specialtyService;
            _agreementService = agreementService;
            _maintenanceTypeService = maintenanceTypeService;
            _mainActivitiesService = mainActivitiesService;
            _env = env;
        }

        public async Task<IActionResult> Subdirection(string? filter = null)
        {
            var items = await _subdirectionService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> SubdirectionItem(int? id)
        {
            if (id == null)
                return View(new CAT_SUBDIRECCION());
            var item = await _subdirectionService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> SubdirectionItem(CAT_SUBDIRECCION model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.IdSubdireccion == 0)
            {
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity.Name ?? "SystemPBMI2025";
                await _subdirectionService.PutItemAsync(model);
            }
            else
            {
                model.FechaModificacion = DateTime.Now;
                model.UsuarioModificacion = User.Identity.Name ?? "SystemPBMI2025";
                await _subdirectionService.UpdateItemAsync(model);
            }

            return RedirectToAction("Subdirection");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarSubdirecciones()
        {
            var items = await _subdirectionService.GetAllAsync();
            var result = items.Select(x => new
            {
                idSubdireccion = x.IdSubdireccion,
                descripcionSubdireccion = x.DescripcionSubdireccion
            });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarSubdireccionPorId(int id)
        {
            var item = await _subdirectionService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return Json(new
            {
                idSubdireccion = item.IdSubdireccion,
                descripcionSubdireccion = item.DescripcionSubdireccion
            });
        }

        [HttpPost]
        public async Task<IActionResult> AgregarSubdireccion([FromBody] CAT_SUBDIRECCION model)
        {
            if (string.IsNullOrWhiteSpace(model.DescripcionSubdireccion))
                return Json(new { success = false, message = "La descripción es obligatoria." });
            model.FechaCreacion = DateTime.Now;
            model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
            await _subdirectionService.PutItemAsync(model);
            return Json(new { success = true, message = "Subdirección agregada correctamente." });
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarSubdireccion(int id, [FromBody] CAT_SUBDIRECCION model)
        {
            var item = await _subdirectionService.GetItemByIdAsync(id);
            if (item == null)
                return Json(new { success = false, message = "No se encontró la subdirección." });
            item.DescripcionSubdireccion = model.DescripcionSubdireccion;
            item.FechaModificacion = DateTime.Now;
            item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
            await _subdirectionService.UpdateItemAsync(item);
            return Json(new { success = true, message = "Subdirección actualizada correctamente." });
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarSubdireccion(int id)
        {
            var item = await _subdirectionService.GetItemByIdAsync(id);
            if (item == null)
                return Json(new { success = false, message = "No se encontró la subdirección." });
            await _subdirectionService.DeleteItemAsync(id);
            return Json(new { success = true, message = "Subdirección eliminada correctamente." });
        }

        public async Task<IActionResult> TeamType(string? filter = null)
        {
            var items = await _teamTypeService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> TeamTypeItem(int? id)
        {
            if (id == null)
                return View(new CAT_TIPOS_EQUIPO());
            var item = await _teamTypeService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> TeamTypeItem(CAT_TIPOS_EQUIPO model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);
            if (model.IdTipoEquipo == 0)
            {
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity.Name ?? "SystemPBMI2025";
                await _teamTypeService.PutItemAsync(model);
            }
            else
            {
                model.FechaModificacion = DateTime.Now;
                model.UsuarioModificacion = User.Identity.Name ?? "SystemPBMI2025";
                await _teamTypeService.UpdateItemAsync(model);
            }
            return RedirectToAction("TeamType");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarTiposEquipo()
        {
            try
            {
                var items = await _teamTypeService.GetAllAsync();
                var result = items.Select(x => new
                {
                    idTipoEquipo = x.IdTipoEquipo,
                    descripcionTipoEquipo = x.DescripcionTipoEquipo,
                    codigoTipoEquipo = x.CodigoTipoEquipo
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar tipos de equipo: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarTipoEquipoPorId(int id)
        {
            try
            {
                var item = await _teamTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return NotFound();
                return Json(new
                {
                    idTipoEquipo = item.IdTipoEquipo,
                    descripcionTipoEquipo = item.DescripcionTipoEquipo,
                    codigoTipoEquipo = item.CodigoTipoEquipo
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar tipo de equipo: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AgregarTipoEquipo([FromBody] CAT_TIPOS_EQUIPO model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.DescripcionTipoEquipo) || string.IsNullOrWhiteSpace(model.CodigoTipoEquipo))
                    return Json(new { success = false, message = "La descripción y el código son obligatorios." });
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _teamTypeService.PutItemAsync(model);
                return Json(new { success = true, message = "Tipo de equipo agregado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al agregar tipo de equipo: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarTipoEquipo(int id, [FromBody] CAT_TIPOS_EQUIPO model)
        {
            try
            {
                var item = await _teamTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el tipo de equipo." });
                item.DescripcionTipoEquipo = model.DescripcionTipoEquipo;
                item.CodigoTipoEquipo = model.CodigoTipoEquipo;
                item.FechaModificacion = DateTime.Now;
                item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _teamTypeService.UpdateItemAsync(item);
                return Json(new { success = true, message = "Tipo de equipo actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar tipo de equipo: " + ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarTipoEquipo(int id)
        {
            try
            {
                var item = await _teamTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el tipo de equipo." });
                await _teamTypeService.DeleteItemAsync(id);
                return Json(new { success = true, message = "Tipo de equipo eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar tipo de equipo: " + ex.Message });
            }
        }

        public async Task<IActionResult> Team(string? filter = null)
        {
            var items = await _teamService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> TeamItem(int? id)
        {
            ViewBag.TeamTypes = await _teamTypeService.GetAllAsync();
            ViewBag.Instalaciones = await _instalacionService.GetAllAsync();
            ViewBag.ActivosProduccion = await _activoProduccionService.GetAllAsync();
            if (id == null)
                return View(new EQUIPO());
            var item = await _teamService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> TeamItem(EQUIPO model)
        {
            //if (!ModelState.IsValid)
            //{
            //    ViewBag.TeamTypes = await _teamTypeService.GetAllAsync();
            //    ViewBag.Instalaciones = await _instalacionService.GetAllAsync();
            //    ViewBag.ActivosProduccion = await _activoProduccionService.GetAllAsync();
            //    return View(model);
            //}
            if (model.IdEquipo == 0)
            {
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity.Name ?? "SystemPBMI2025";
                await _teamService.PutItemAsync(model);
            }
            else
            {
                model.FechaModificacion = DateTime.Now;
                model.UsuarioModificacion = User.Identity.Name ?? "SystemPBMI2025";
                await _teamService.UpdateItemAsync(model);
            }

            return RedirectToAction("Team");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarEquipos()
        {
            try
            {
                var items = await _teamService.GetAllAsync();
                var result = items.Select(x => new
                {
                    idEquipo = x.IdEquipo,
                    numeroSAPEquipo = x.NumeroSAPEquipo,
                    descripcionEquipo = x.DescripcionEquipo,
                    tagEquipo = x.TagEquipo,
                    condicionOperativa = x.CondicionOperativa,
                    idInstalacion = x.IdInstalacion,
                    idTipoEquipo = x.IdTipoEquipo,
                    idActivoProduccion = x.IdActivoProduccion,
                    instalacionNombre = x.IdInstalacionNavigation != null ? x.IdInstalacionNavigation.DescripcionInstalacionSAP : "",
                    tipoEquipoNombre = x.IdTipoEquipoNavigation != null ? x.IdTipoEquipoNavigation.DescripcionTipoEquipo : "",
                    activoProduccionNombre = x.IdActivoProduccionNavigation != null ? x.IdActivoProduccionNavigation.DescripcionActivo : ""
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar equipos: " + ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> ObtenerCatalogosEquipos()
        {
            var result = await _teamService.ObtenerCatalogosEquiposAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarEquipoPorId(int id)
        {
            try
            {
                var item = await _teamService.GetItemByIdAsync(id);
                if (item == null)
                    return NotFound();
                return Json(new
                {
                    idEquipo = item.IdEquipo,
                    numeroSAPEquipo = item.NumeroSAPEquipo,
                    descripcionEquipo = item.DescripcionEquipo,
                    tagEquipo = item.TagEquipo,
                    condicionOperativa = item.CondicionOperativa,
                    idInstalacion = item.IdInstalacion,
                    idTipoEquipo = item.IdTipoEquipo,
                    idActivoProduccion = item.IdActivoProduccion
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar equipo: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AgregarEquipo([FromBody] EQUIPO model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.NumeroSAPEquipo) || string.IsNullOrWhiteSpace(model.DescripcionEquipo))
                    return Json(new { success = false, message = "SAP y Descripción son obligatorios." });
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI202s5";

                EQUIPO entity = new EQUIPO();

                entity.NumeroSAPEquipo = model.NumeroSAPEquipo;
                entity.DescripcionEquipo = model.DescripcionEquipo;
                entity.TagEquipo = model.TagEquipo;
                entity.CondicionOperativa = model.CondicionOperativa;
                entity.IdTipoEquipo = model.IdTipoEquipo;
                entity.IdActivoProduccion = model.IdActivoProduccion;
                entity.IdInstalacion = model.IdInstalacion;
                entity.FechaCreacion = model.FechaCreacion;
                entity.UsuarioCreacion = model.UsuarioCreacion;

                await _teamService.PutItemAsync(model);
                return Json(new { success = true, message = "Equipo agregado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al agregar equipo: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarEquipo(int id, [FromBody] EQUIPO model)
        {
            try
            {
                var item = await _teamService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el equipo." });
                item.NumeroSAPEquipo = model.NumeroSAPEquipo;
                item.DescripcionEquipo = model.DescripcionEquipo;
                item.TagEquipo = model.TagEquipo;
                item.CondicionOperativa = model.CondicionOperativa;
                item.IdInstalacion = model.IdInstalacion;
                item.IdTipoEquipo = model.IdTipoEquipo;
                item.IdActivoProduccion = model.IdActivoProduccion;
                item.FechaModificacion = DateTime.Now;
                item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _teamService.UpdateItemAsync(item);
                return Json(new { success = true, message = "Equipo actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar equipo: " + ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarEquipo(int id)
        {
            try
            {
                var item = await _teamService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el equipo." });
                await _teamService.DeleteItemAsync(id);
                return Json(new { success = true, message = "Equipo eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar equipo: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CargarArchivo(
            IFormFile file
        )
        {
            if (file == null || file.Length == 0) return BadRequest("No se recibió archivo");

            var resultado = new Core.DTOs.CatEquipoValidation();
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    resultado = await _teamService.ProcesarData(stream, file.FileName);
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al leer el archivo: {ex.Message}");
            }

            //var resultado = await _service.ValidarIntegridad(datos, 0, 0, 0, "");
            if (resultado == null || !resultado.ValidationFiles.Any())
            {
                await _teamService.Guardar(resultado?.Equipos!);
                return Ok();
            }
            else
            {
                // Si hay errores, generar y descargar el Excel
                var excelBytes = _teamService.GenerarExcelErrores(resultado.ValidationFiles);
                return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Errores ductos.xlsx");
            }
        }

        [HttpPost]
        public async Task<IActionResult> DescargarFormato()
        {


            // Ruta correcta dentro de wwwroot/formatos
            var rutaArchivo = Path.Combine(_env.WebRootPath, "formatos", "Carga Masiva Equipos.xlsx");

            if (!System.IO.File.Exists(rutaArchivo))
            {
                return NotFound("El archivo no existe.");
            }

            var bytesArchivo = await System.IO.File.ReadAllBytesAsync(rutaArchivo);
            var nombreArchivo = "Carga Masiva Equipos.xlsx";

            // Devuelve el archivo como descarga
            return File(bytesArchivo, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
        }

        public async Task<IActionResult> Specialties(string? filter = null)
        {
            var items = await _specialtyService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> SpecialtiesItem(int? id)
        {
            if (id == null)
                return View(new CAT_ESPECIALIDAD());
            var item = await _specialtyService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> SpecialtiesItem(CAT_ESPECIALIDAD model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (model.IdEspecialidad == 0)
            {
                await _specialtyService.PutItemAsync(model);
            }
            else
            {
                await _specialtyService.UpdateItemAsync(model);
            }
            return RedirectToAction("Specialties");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarEspecialidades()
        {
            try
            {
                var items = await _specialtyService.GetAllAsync();
                var result = items.Select(x => new
                {
                    idEspecialidad = x.IdEspecialidad,
                    especialidad = x.Especialidad
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar especialidades: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarEspecialidadPorId(int id)
        {
            try
            {
                var item = await _specialtyService.GetItemByIdAsync(id);
                if (item == null)
                    return NotFound();
                return Json(new
                {
                    idEspecialidad = item.IdEspecialidad,
                    especialidad = item.Especialidad
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar especialidad: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AgregarEspecialidad([FromBody] CAT_ESPECIALIDAD model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Especialidad))
                    return Json(new { success = false, message = "La especialidad es obligatoria." });
                await _specialtyService.PutItemAsync(model);
                return Json(new { success = true, message = "Especialidad agregada correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al agregar especialidad: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarEspecialidad(int id, [FromBody] CAT_ESPECIALIDAD model)
        {
            try
            {
                var item = await _specialtyService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró la especialidad." });
                item.Especialidad = model.Especialidad;
                await _specialtyService.UpdateItemAsync(item);
                return Json(new { success = true, message = "Especialidad actualizada correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar especialidad: " + ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarEspecialidad(int id)
        {
            try
            {
                var item = await _specialtyService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró la especialidad." });
                await _specialtyService.DeleteItemAsync(id);
                return Json(new { success = true, message = "Especialidad eliminada correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar especialidad: " + ex.Message });
            }
        }

        public async Task<IActionResult> Agreements(string? filter = null)
        {
            var items = await _agreementService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> AgreementsItem(int? id)
        {
            if (id == null)
                return View(new CAT_CONTRATO());
            var item = await _agreementService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> AgreementsItem(CAT_CONTRATO model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (model.IdContrato == 0)
            {
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _agreementService.PutItemAsync(model);
            }
            else
            {
                model.FechaModificacion = DateTime.Now;
                model.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _agreementService.UpdateItemAsync(model);
            }
            return RedirectToAction("Agreements");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarContratos()
        {
            try
            {
                var items = await _agreementService.GetAllAsync();
                var result = items.ToList();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar contratos: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarContratoPorId(int id)
        {
            try
            {
                var item = await _agreementService.GetItemByIdAsync(id);
                if (item == null)
                    return NotFound();
                return Json(new
                {
                    idContrato = item.IdContrato,
                    numeroContrato = item.NumeroContrato,
                    descripcionContrato = item.DescripcionContrato,
                    idEspecialidad = item.IdEspecialidad
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar contrato: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AgregarContrato([FromBody] CAT_CONTRATO model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.NumeroContrato) || string.IsNullOrWhiteSpace(model.DescripcionContrato))
                    return Json(new { success = false, message = "Todos los campos son obligatorios." });
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _agreementService.PutItemAsync(model);
                return Json(new { success = true, message = "Contrato agregado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al agregar contrato: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarContrato(int id, [FromBody] CAT_CONTRATO model)
        {
            try
            {
                var item = await _agreementService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el contrato." });
                item.NumeroContrato = model.NumeroContrato;
                item.DescripcionContrato = model.DescripcionContrato;
                item.IdEspecialidad = model.IdEspecialidad;
                item.FechaModificacion = DateTime.Now;
                item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _agreementService.UpdateItemAsync(item);
                return Json(new { success = true, message = "Contrato actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar contrato: " + ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarContrato(int id)
        {
            try
            {
                var item = await _agreementService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el contrato." });
                await _agreementService.DeleteItemAsync(id);
                return Json(new { success = true, message = "Contrato eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar contrato: " + ex.Message });
            }
        }

        public async Task<IActionResult> MaintenanceType(string? filter = null)
        {
            var items = await _maintenanceTypeService.GetAllAsync(filter);
            return View(items);
        }

        public async Task<IActionResult> MaintenanceTypeItem(int? id)
        {
            if (id == null)
                return View(new CAT_TIPOS_MANTENIMIENTO());
            var item = await _maintenanceTypeService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> MaintenanceTypeItem(CAT_TIPOS_MANTENIMIENTO model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (model.IdTipoMantenimiento == 0)
            {
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _maintenanceTypeService.PutItemAsync(model);
            }
            else
            {
                model.FechaModificacion = DateTime.Now;
                model.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _maintenanceTypeService.UpdateItemAsync(model);
            }
            return RedirectToAction("MaintenanceType");
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarTiposMantenimiento()
        {
            try
            {
                var items = await _maintenanceTypeService.GetAllAsync();
                var result = items.Select(x => new
                {
                    idTipoMantenimiento = x.IdTipoMantenimiento,
                    descripcionTipoMantenimiento = x.DescripcionTipoMantenimiento
                });
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar tipos de mantenimiento: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarTipoMantenimientoPorId(int id)
        {
            try
            {
                var item = await _maintenanceTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return NotFound();
                return Json(new
                {
                    idTipoMantenimiento = item.IdTipoMantenimiento,
                    descripcionTipoMantenimiento = item.DescripcionTipoMantenimiento
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al consultar tipo de mantenimiento: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AgregarTipoMantenimiento([FromBody] CAT_TIPOS_MANTENIMIENTO model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.DescripcionTipoMantenimiento))
                    return Json(new { success = false, message = "La descripción es obligatoria." });
                model.FechaCreacion = DateTime.Now;
                model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _maintenanceTypeService.PutItemAsync(model);
                return Json(new { success = true, message = "Tipo de mantenimiento agregado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al agregar tipo de mantenimiento: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarTipoMantenimiento(int id, [FromBody] CAT_TIPOS_MANTENIMIENTO model)
        {
            try
            {
                var item = await _maintenanceTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el tipo de mantenimiento." });
                item.DescripcionTipoMantenimiento = model.DescripcionTipoMantenimiento;
                item.FechaModificacion = DateTime.Now;
                item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
                await _maintenanceTypeService.UpdateItemAsync(item);
                return Json(new { success = true, message = "Tipo de mantenimiento actualizado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar tipo de mantenimiento: " + ex.Message });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarTipoMantenimiento(int id)
        {
            try
            {
                var item = await _maintenanceTypeService.GetItemByIdAsync(id);
                if (item == null)
                    return Json(new { success = false, message = "No se encontró el tipo de mantenimiento." });
                await _maintenanceTypeService.DeleteItemAsync(id);
                return Json(new { success = true, message = "Tipo de mantenimiento eliminado correctamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al eliminar tipo de mantenimiento: " + ex.Message });
            }
        }

        public async Task<IActionResult> MainActivities(string? filter = null)
        {
            var items = await _mainActivitiesService.GetAllAsync(filter);
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarActividadesPrincipales()
        {
            var items = await _mainActivitiesService.GetAllAsync();
            var result = items.Select(x => new
            {
                idActividadPrincipal = x.IdActividadPrincipal,
                descripcionActividadPrincipal = x.DescripcionActividadPrincipal
            });
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> ConsultarActividadPrincipalPorId(int id)
        {
            var item = await _mainActivitiesService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return Json(new
            {
                idActividadPrincipal = item.IdActividadPrincipal,
                descripcionActividadPrincipal = item.DescripcionActividadPrincipal
            });
        }

        [HttpPost]
        public async Task<IActionResult> AgregarActividadPrincipal([FromBody] CAT_ACTIVIDADES_PRINCIPALE model)
        {
            if (string.IsNullOrWhiteSpace(model.DescripcionActividadPrincipal))
                return Json(new { success = false, message = "La descripción es obligatoria." });
            model.FechaCreacion = DateTime.Now;
            model.UsuarioCreacion = User.Identity?.Name ?? "SystemPBMI2025";
            await _mainActivitiesService.PutItemAsync(model);
            return Json(new { success = true, message = "Actividad principal agregada correctamente." });
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarActividadPrincipal(int id, [FromBody] CAT_ACTIVIDADES_PRINCIPALE model)
        {
            var item = await _mainActivitiesService.GetItemByIdAsync(id);
            if (item == null)
                return Json(new { success = false, message = "No se encontró la actividad principal." });
            item.DescripcionActividadPrincipal = model.DescripcionActividadPrincipal;
            item.FechaModificacion = DateTime.Now;
            item.UsuarioModificacion = User.Identity?.Name ?? "SystemPBMI2025";
            await _mainActivitiesService.UpdateItemAsync(item);
            return Json(new { success = true, message = "Actividad principal actualizada correctamente." });
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarActividadPrincipal(int id)
        {
            var item = await _mainActivitiesService.GetItemByIdAsync(id);
            if (item == null)
                return Json(new { success = false, message = "No se encontró la actividad principal." });
            await _mainActivitiesService.DeleteItemAsync(id);
            return Json(new { success = true, message = "Actividad principal eliminada correctamente." });
        }
    }
}
