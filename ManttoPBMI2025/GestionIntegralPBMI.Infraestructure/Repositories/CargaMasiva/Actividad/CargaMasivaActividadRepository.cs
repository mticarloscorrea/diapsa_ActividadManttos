using Azure.Core;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.DTOs.pbmi.actividadPBMI;
using GestionIntegralPBMI.Core.DTOs.PBMI.Detalles;
using GestionIntegralPBMI.Core.Interfaces.ActicidadPBMI;
using GestionIntegralPBMI.Core.Interfaces.CargaMasiva.Actividades;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionIntegralPBMI.Infraestructure.Repositories.ActividadPBMI
{
    public class CargaMasivaActividadReposotiry : ICargaMasivaActividadService
    {
        private readonly AppDbContext _context;


        public CargaMasivaActividadReposotiry(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CargaMasivaActividadResponse>> ConsultarAsync()
        {
             return await _context.Actividads
                .Include(a => a.Categoria)
                .Include(a => a.IdTipoEquipoNavigation)
                .Include(a => a.IdTipoMantenimientoNavigation)
                .Include(a => a.ClaseActividad)
                .Include(a => a.UnidadMedidaActividad)
                .Select(a => new CargaMasivaActividadResponse
                {
                    ActividadID = a.ActividadID,
                    CategoriaID = a.CategoriaID,
                    NombreCategoria = a.Categoria != null ? a.Categoria.Nombre : null,
                    IdTipoEquipo = a.IdTipoEquipo,
                    NombreTipoEquipo = a.IdTipoEquipoNavigation.DescripcionTipoEquipo!,
                    IdTipoMantenimiento = a.IdTipoMantenimiento,
                    NombreTipoMantenimiento = a.IdTipoMantenimientoNavigation.DescripcionTipoMantenimiento!,
                    ClaseActividadID = a.ClaseActividadID,
                    NombreClaseActividad = a.ClaseActividad != null ? a.ClaseActividad.Nombre : null,
                    Descripcion = a.Descripcion,
                    UnidadMedidaActividadID = a.UnidadMedidaActividadID,
                    NombreUnidadMedidaActividad = a.UnidadMedidaActividad != null ? a.UnidadMedidaActividad.Nombre : null
                })
                .ToListAsync();
        }

        public byte[] GenerarExcelErrores(List<ActividadPBMIValidationFile> errores)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Guardar(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public Task<bool> GuardarCalculo(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public Task<List<ActividadPBMIValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public Task<ActividadPBMIValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero, int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            throw new NotImplementedException();
        }

        public Task<ActividadPBMIValidation> ProcesarData(bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero, int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            throw new NotImplementedException();
        }
    }
}
