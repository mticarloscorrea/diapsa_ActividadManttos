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
    public interface ICatClasificacionService
    {
        Task<InstalacionCatalogosDto> ObtenerCatalogosDtoAsync();
        Task<List<CatClasificacionResponse>> ConsultarAsync();
        Task<CatClasificacionResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatClasificacionRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatClasificacionRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
        Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName);
        Task<bool> Guardar(List<CAT_SUBCLASIFICACIONES_ACTIVIDADE> datos);
        byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores);

    }
}
