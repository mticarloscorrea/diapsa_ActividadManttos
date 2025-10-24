using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.ActividadMantto
{
    public interface IActividadManttoRepository
    {
        Task<List<ActividadManttoResponse>> ObtenerActividadesPorAnio(ActividadManttoRequest request);
    }
}

