using GestionIntegralPBMI.Core.DTOs.Catalogos.CatSubdireccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces.Catalogos
{
    public interface ICatSubdireccionService
    {
        Task<List<CatSubdireccionResponse>> ConsultarAsync();
        Task<int?> GetSubdireccion(string value);
    }
}
