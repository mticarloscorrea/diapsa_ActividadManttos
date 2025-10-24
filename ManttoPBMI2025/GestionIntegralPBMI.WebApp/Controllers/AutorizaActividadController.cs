using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Core.DTOs.AutorizaActividad;
using GestionIntegralPBMI.Core.DTOs;

namespace GestionIntegralPBMI.WebApp.Controllers
{
    [Route("AutorizaActividad/[action]")]
    public class AutorizaActividadController : Controller
    {
        private readonly IAutorizaActividadRepository _autorizaActividadRepository;

        public AutorizaActividadController(IAutorizaActividadRepository autorizaActividadRepository)
        {
            _autorizaActividadRepository = autorizaActividadRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerAnios()
        {
            var anios = await _autorizaActividadRepository.ObtenerAniosAsync();
            return Json(anios);
        }

        [HttpPost]
        public async Task<IActionResult> ObtenerActividades([FromBody] AutorizaActividadFiltroRequest filtro)
        {
            var actividades = await _autorizaActividadRepository.ObtenerActividadesAsync(filtro);
            return Json(actividades);
          
        }

        [HttpPost]
        public async Task<IActionResult> GuardarAutorizaciones([FromBody] GuardarAutorizacionRequest request)
        {
            await _autorizaActividadRepository.GuardarAutorizacionesAsync(request.IdActividades, request.Anio);
            return Ok();
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerActividadesPorPot(string anio, int pot)
        {
            var actividades = await _autorizaActividadRepository.ObtenerActividadesPorPotAsync(anio, pot);
            return Json(actividades);
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerPresupuesto(int idActivo, int anio)
        {
            var result = await _autorizaActividadRepository.ObtenerPresupuestoAsync(idActivo, anio);
            return Json(result);
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerTotalesPorPot(int anio, int idActivo)
        {
            var resultado = await _autorizaActividadRepository.ObtenerTotalesPorPotAsync(anio, idActivo);
            return Json(resultado);
        }
    }
}