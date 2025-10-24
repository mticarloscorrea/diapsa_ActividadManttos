using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Services
{
    static class Guard
    {
        public static (bool ok, string? error) NotEmpty(string? val, string field) =>
            string.IsNullOrWhiteSpace(val) ? (false, $"{field} requerido.") : (true, null);
    }
}
