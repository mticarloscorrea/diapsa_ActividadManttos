using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class RelActidadInstalacionValidation
    {
        public List<ACTIVIDADES_INSTALACIONE> ActividadesInstalacion {  get; set; }
        public List<ActividadInstalacionValidationFile> ValidationFiles { get; set; }
    }
}
