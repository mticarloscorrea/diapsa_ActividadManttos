using GestionIntegralPBMI.Core.DTOs.Catalogos.CatFrecuencia;
using GestionIntegralPBMI.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatFrecuenciaService
    {
        Task<List<CatFrecuenciaResponse>> ConsultarAsync();
        Task<CatFrecuenciaResponse?> ConsultarPorIdAsync(int id);
        Task<BaseResponse<string>> AgregarAsync(CatFrecuenciaRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatFrecuenciaRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
    }
}
