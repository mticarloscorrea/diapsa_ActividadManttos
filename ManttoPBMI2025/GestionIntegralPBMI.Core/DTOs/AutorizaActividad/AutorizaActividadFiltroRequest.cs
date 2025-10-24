using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Core.DTOs.AutorizaActividad
{
    public class AutorizaActividadFiltroRequest
    {
        public int? SubdireccionId { get; set; }
        public int? ActivoId { get; set; }
        public int? InstalacionId { get; set; }
        public int? TipoEquipoId { get; set; }
        public int? EquipoId { get; set; }
        public string? Anio { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
    }

    public class GuardarAutorizacionRequest
    {
        public List<long> IdActividades { get; set; }
        public string Anio { get; set; }
    }
}