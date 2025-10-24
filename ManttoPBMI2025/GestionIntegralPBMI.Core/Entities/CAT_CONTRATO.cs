using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class CAT_CONTRATO
{
    public int IdContrato { get; set; }

    public int IdGerencia { get; set; }

    public string? Comentarios { get; set; }

    public string NumeroContrato { get; set; } = null!;

    public string? NumeroSAPConsulta { get; set; }

    public string? NumeroIniciativa { get; set; }

    public int? IdCompania { get; set; }

    public string? DescripcionContrato { get; set; }

    public int? IdResidenciaAdministrativa { get; set; }

    public int? IdEspecialidad { get; set; }

    public int? IdEstatusContrato { get; set; }

    public DateOnly? FechaInicioContractual { get; set; }

    public DateOnly? FechaTerminoContractual { get; set; }

    public DateOnly? FechaTerminoActual { get; set; }

    public decimal? MontoMaximoContratadoMN { get; set; }

    public decimal? MontoMaximoContratadoUSD { get; set; }

    public decimal? MontoMinimoContratadoMN { get; set; }

    public decimal? MontoMinimoContratadoUSD { get; set; }

    public decimal? MontoMaximoActualMN { get; set; }

    public decimal? MontoMaximoActualUSD { get; set; }

    public decimal? MontoEjercidoMN { get; set; }

    public decimal? MontoEjercidoUSD { get; set; }

    public int? PlazoDias { get; set; }

    public decimal? DisponibleMN { get; set; }

    public decimal? DisponibleUSD { get; set; }

    public decimal? DisponiblePorcentaje { get; set; }

    public DateTime FechaCreacion { get; set; }

    public string UsuarioCreacion { get; set; } = null!;

    public DateTime? FechaModificacion { get; set; }

    public string? UsuarioModificacion { get; set; }

    public virtual CAT_COMPANIum? IdCompaniaNavigation { get; set; }

    public virtual CAT_ESPECIALIDAD? IdEspecialidadNavigation { get; set; }

    public virtual CAT_ESTATUS_CONTRATO? IdEstatusContratoNavigation { get; set; }

    public virtual CAT_GERENCIum IdGerenciaNavigation { get; set; } = null!;

    public virtual CAT_RESIDENCIA_ADMINISTRATIVA? IdResidenciaAdministrativaNavigation { get; set; }
}
