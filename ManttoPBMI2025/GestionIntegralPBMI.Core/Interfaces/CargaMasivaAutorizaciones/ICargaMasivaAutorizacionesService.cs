using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.pbmi.Autorizaciones;
using GestionIntegralPBMI.Infraestructure;


namespace GestionIntegralPBMI.Core.Interfaces.CargaMasivaAutorizaciones
{
    public interface ICargaMasivaAutorizacionesService
    {
        //Los service se fueron generando por prioridad de llamada
        Task<ActividadPBMIValidation> ProcesarData(Stream fileStream, string filename, int filtroActivo, int filtroSubdireccion, int filtroAnio);
        Task<bool> Guardar(List<ACTIVIDADES_PBMI> datos, int tipoCargaId, int subdireccionId, int activoId, string anio);
        byte[] GenerarExcelErrores(List<ActividadPBMIValidationFile> errores);
        Task<List<ActividadPBMIValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio);
        Task<List<AutorizacionesResponse>> ObtenerData(int filtroActivo, int filtroSubdireccion, int filtroAnio);
        byte[] GenerarExcelAutorizaciones(List<AutorizacionesResponse> actividades);
    }
}