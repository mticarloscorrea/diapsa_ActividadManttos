using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class STG_EQUIPO
{
    public int StgId { get; set; }

    public Guid LoadBatchId { get; set; }

    public DateTime LoadDatetime { get; set; }

    public string? SourceFile { get; set; }

    public string? SourceSheet { get; set; }

    public int? SourceRowNum { get; set; }

    public string? Niveles { get; set; }

    public string? NumeroSAPEquipo { get; set; }

    public string? TipoEquipoNombre { get; set; }

    public string? DescripcionEquipo { get; set; }

    public string? StatusSistema { get; set; }

    public string? CondicionOperativa { get; set; }

    public string? AgrupadorDenominacion { get; set; }

    public string? Fabricante { get; set; }

    public string? NumeroSerie { get; set; }

    public string? DenominacionTipo { get; set; }

    public string? NumeroIdentificacionTecnica { get; set; }

    public string? Emplazamiento { get; set; }

    public string? IndicadorABC { get; set; }

    public string? CentroCosto { get; set; }

    public string? CentroPlanificacion { get; set; }

    public string? PerfilCatalogo { get; set; }

    public string? DenominacionPerfilCatalogo { get; set; }

    public string? ClaseEquipo { get; set; }

    public string? EquipoSuperior { get; set; }

    public string? UbicacionTecnicaSistema { get; set; }

    public string? DenominacionSistema { get; set; }

    public string? UTInstalacion { get; set; }

    public string? InstalacionNombre { get; set; }

    public string? IdActivoProduccionTxt { get; set; }

    public string? CampoClasif { get; set; }

    public string? ActivoFijo { get; set; }

    public bool? IsValid { get; set; }

    public byte[]? RowHash { get; set; }

    public string? Tipo_de_equipo { get; set; }

    public string? Status_sistema { get; set; }

    public string? AGRUPADOR_DENOMINACIÓN { get; set; }

    public string? Fabr__Nº_serie { get; set; }

    public string? Denomin_tipo { get; set; }

    public string? NºIdentif_técn_ { get; set; }

    public string? Indicador_ABC { get; set; }

    public int? Centro_coste { get; set; }

    public int? Centro_planif_ { get; set; }

    public string? Perfil_catálogo { get; set; }

    public string? Denominación_Perfil_de_Catálogo { get; set; }

    public string? Clase_de_Equipo { get; set; }

    public int? Equipo_superior { get; set; }

    public string? Ubicac_técnica_sistema { get; set; }

    public string? Denominación_sistema { get; set; }

    public string? UT_instalacion { get; set; }

    public string? INSTALACIÓN { get; set; }

    public int? IdActivoProduccion { get; set; }

    public string? Campo_clasif_ { get; set; }

    public int? Activo_fijo { get; set; }

    public string? Column27 { get; set; }
}
