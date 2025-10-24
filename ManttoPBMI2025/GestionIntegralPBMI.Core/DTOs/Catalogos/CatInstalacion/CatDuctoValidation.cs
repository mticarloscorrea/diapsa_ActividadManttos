using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class CatDuctoValidation
    {
        public List<CAT_INSTALACIONE> Ductos {  get; set; }
        public List<CatInstalacionValidationFile> ValidationFiles { get; set; }
    }
}
