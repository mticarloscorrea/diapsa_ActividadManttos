using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatSubclasificacionService
    {
        Task<InstalacionCatalogosDto> ObtenerCatalogosDuctosAsync();
        Task<List<CatSubclasificacionResponse>> ConsultarAsync();
        Task<CatSubclasificacionResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatSubclasificacionRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatSubclasificacionRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
        Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName);
        Task<bool> Guardar(List<CAT_SUBCLASIFICACIONES_ACTIVIDADE> datos);
        byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores);

    }
}
