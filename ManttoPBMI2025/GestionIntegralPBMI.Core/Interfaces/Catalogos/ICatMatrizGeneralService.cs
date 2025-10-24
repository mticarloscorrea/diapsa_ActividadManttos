using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatMatrizGeneral;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatMatrizGeneralService
    {
        Task<MatrizGeneralDto> ObtenerCatalogosAsync();
        Task<List<CatMatrizGeneralResponse>> ConsultarAsync();
        Task<CatMatrizGeneralResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatMatrizGeneralRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatMatrizGeneralRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
    }
}
