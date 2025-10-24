namespace GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo
{

    public class EquiposDTO
    {
        public List<CatalogoEquiposDto> Activos { get; set; } = new();
        public List<CatalogoEquiposDto> Subdirecciones { get; set; } = new();
        public List<CatalogoEquiposDto> TiposEquipos { get; set; } = new();
        public List<string> Condiciones { get; set; } = new();
    }

    public class CatalogoEquiposDto
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
    }
}
