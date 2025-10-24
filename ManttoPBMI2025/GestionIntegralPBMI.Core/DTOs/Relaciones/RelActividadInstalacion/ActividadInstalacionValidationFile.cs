namespace GestionIntegralPBMI.Core.DTOs
{
    //Creo que deberia ser una clase de exepcion
    public class ActividadInstalacionValidationFile
    {
        public int Registro { get; set; }
        public string Campo { get; set; }
        public string Region { get; set; }
        public string Activo { get; set; }
        public string ANIO { get; set; }
        public string Frecuencia { get; set; }
        public string Mensaje { get; set; }
    }
}
