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
    public interface ICatInstalacionService
    {
        Task<InstalacionCatalogosDto> ObtenerCatalogosInstalacionAsync();
        Task<List<CatInstalacionResponse>> ConsultarAsync();
        Task<CatInstalacionResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatInstalacionRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatInstalacionRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
        Task<CatInstalacionValidation> ProcesarData(Stream fileStream, string fileName);
        Task<bool> Guardar(List<CAT_INSTALACIONE> datos);
        byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores);

    }
}
