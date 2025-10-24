using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Mantenimiento
{
    public interface IMontoPresupuestalActivoRepository
    {
        Task<IEnumerable<MontoPresupuestalActivoDto>> ConsultarAsync();
        Task<MontoPresupuestalActivoDto?> ConsultarPorIdAsync(long id);
        Task<BaseResponse<string>> AgregarAsync(MontoPresupuestalActivo entidad);
        Task<BaseResponse<string>> ActualizarAsync(long id, MontoPresupuestalActivo entidad);
        Task<BaseResponse<string>> EliminarAsync(long id);
    }
}
