using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class ActividadPBMIValidation
    {
        public List<ACTIVIDADES_PBMI> ActividadesPBMI {  get; set; }
        public List<ActividadPBMIValidationFile> ValidationFiles { get; set; }
    }
}
