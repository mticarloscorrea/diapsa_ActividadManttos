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
    public interface ICatDuctoService
    {
        Task<DuctosDTO> ObtenerCatalogosDuctosAsync();
        Task<List<CatDuctoResponse>> ConsultarAsync();
        Task<CatDuctoResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatDuctoRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatDuctoRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
        Task<CatDuctoValidation> ProcesarData(Stream fileStream, string fileName);
        Task<bool> Guardar(List<CAT_INSTALACIONE> datos);
        byte[] GenerarExcelErrores(List<CatInstalacionValidationFile> errores);

    }
}
