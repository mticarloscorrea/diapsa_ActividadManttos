using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion;
using GestionIntegralPBMI.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatActivoProduccionService
    {
        Task<List<CatActivoProduccionResponse>> ConsultarAsync();
        Task<CatActivoProduccionResponse?> ConsultarPorClaveAsync(int clave);
        Task<bool> ExisteDuplicadoAsync(string clave, string descripcion);
        Task<BaseResponse<string>> AgregarAsync(CatActivoProduccionRequest request, string usuario);
        Task<BaseResponse<string>> ActualizarAsync(int clave, CatActivoProduccionRequest request, string usuario);
        Task<BaseResponse<string>> EliminarAsync(int clave);
    }
}
