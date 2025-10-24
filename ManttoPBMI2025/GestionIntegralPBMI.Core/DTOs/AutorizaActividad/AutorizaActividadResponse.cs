namespace GestionIntegralPBMI.Core.DTOs.AutorizaActividad
{
    public class AutorizaActividadResponse
    {
        public long IdActividad { get; set; }
        public string Activo { get; set; }
        public string Instalacion { get; set; }
        public string TipoEquipo { get; set; }
        public string Equipo { get; set; }
        public string Anio { get; set; }
        public string DescripcionActividad { get; set; }
        public decimal PrecioAdmin { get; set; }
        public decimal PrecioPriv { get; set; }
        public bool AUTORIZADO {  get; set; }   


    }

    public class PotActividadResponse
    {
        public string DescripcionActividadPrincipal { get; set; }
        public string Anio { get; set; }
        public string Pot { get; set; }
    }
}