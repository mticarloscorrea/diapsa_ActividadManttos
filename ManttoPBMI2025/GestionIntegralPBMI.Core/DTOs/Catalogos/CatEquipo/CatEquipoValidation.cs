using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class CatEquipoValidation
    {
        public List<EQUIPO> Equipos {  get; set; }
        public List<CatEquipoValidationFile> ValidationFiles { get; set; }
    }
}
