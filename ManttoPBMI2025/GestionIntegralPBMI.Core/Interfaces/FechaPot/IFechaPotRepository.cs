using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.FechaPot
{
    public interface IFechaPotRepository
    {
        List<CAT_FECHAS_POT> ObtenerFechas(int tipoAsignacion, int anio);
        void GuardarFechasAsync(List<CAT_FECHAS_POT> fechas);
    }

    public interface ICatalogoService
    {
        List<ComboItem> ObtenerAnios();
    }
}
