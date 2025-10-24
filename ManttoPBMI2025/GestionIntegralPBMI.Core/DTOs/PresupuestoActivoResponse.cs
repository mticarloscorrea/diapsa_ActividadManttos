namespace GestionIntegralPBMI.Core.DTOs
{
    public class PresupuestoActivoResponse
    {
     

        public decimal MontoPresupuestal { get; set; }     // Disponible
        public decimal TotalPresupuesto { get; set; }      // Presupuesto registrado
        public decimal TotalAutorizado { get; set; }       // Ya autorizado
    }
}