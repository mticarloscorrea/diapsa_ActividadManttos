using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActividadGAE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatActividadGAEService
    {
        Task<List<CatActividadGAEResponse>> ConsultarAsync();
        Task<CatActividadGAEResponse?> ConsultarPorIdAsync(int id);
        Task<bool> ExisteDuplicadoAsync(string descripcion);
        Task<BaseResponse<string>> AgregarAsync(CatActividadGAERequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int id, CatActividadGAERequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int id);
    }
}
