using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class CatInstalacionValidation
    {
        public List<CAT_INSTALACIONE> Instalaciones {  get; set; }
        public List<CatInstalacionValidationFile> ValidationFiles { get; set; }
    }
}
