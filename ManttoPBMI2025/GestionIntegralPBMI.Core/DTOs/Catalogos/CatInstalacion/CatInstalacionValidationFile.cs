namespace GestionIntegralPBMI.Core.DTOs
{
    //Creo que deberia ser una clase de exepcion
    public class CatInstalacionValidationFile
    {
        public int Registro { get; set; }
        public string Campo { get; set; }
        public string Mensaje { get; set; }
    }
}
