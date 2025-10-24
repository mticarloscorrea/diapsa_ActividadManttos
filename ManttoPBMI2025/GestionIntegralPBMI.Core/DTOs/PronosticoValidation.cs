using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class PronosticoValidation
    {
        public List<PRONOSTICO> Pronostico {  get; set; }
        public List<ValidationFile> ValidationFiles { get; set; }
    }
}
