using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Infraestructure;


namespace GestionIntegralPBMI.Core.Interfaces.CargaMasiva.Actividades
{
    public interface ICargaMasivaActividadService
    {
        //Los service se fueron generando por prioridad de llamada
        Task<ActividadPBMIValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero, int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo);
        Task<bool> Guardar(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio);
        byte[] GenerarExcelErrores(List<ActividadPBMIValidationFile> errores);
        Task<List<ActividadPBMIValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio);

        Task<ActividadPBMIValidation> ProcesarData(bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero, int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo);

        Task<bool> GuardarCalculo(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio);

        Task<List<CargaMasivaActividadResponse>> ConsultarAsync();

    }
}