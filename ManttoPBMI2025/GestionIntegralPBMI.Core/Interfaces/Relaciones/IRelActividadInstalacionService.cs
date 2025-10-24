using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Relaciones.RelActividadInstalacion;
using GestionIntegralPBMI.Infraestructure;
using Microsoft.AspNetCore.Http;

namespace GestionIntegralPBMI.Core.Interfaces.Relaciones
{
    public interface IRelActividadInstalacionService
    {
        Task<List<RelActividadInstalacionResponse>> ConsultarAsync();
        Task<RelActividadInstalacionResponse?> ConsultarPorClaveAsync(int clave);
        Task<BaseResponse<string>> AgregarAsync(RelActividadInstalacionRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int clave, RelActividadInstalacionRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int clave);
        Task<RelActidadInstalacionValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma, List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero);
        Task<bool> Guardar(List<ACTIVIDADES_INSTALACIONE> datos, int tipoCargaId, int subdireccionId, int activoId, string anio);
        byte[] GenerarExcelErrores(List<ActividadInstalacionValidationFile> errores);
        Task<List<ActividadInstalacionValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio);



    }
}