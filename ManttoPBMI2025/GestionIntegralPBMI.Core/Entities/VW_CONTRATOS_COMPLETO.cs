using System;
using System.Collections.Generic;

namespace GestionIntegralPBMI.Infraestructure;

public partial class VW_CONTRATOS_COMPLETO
{
    public long? Numero { get; set; }

    public string? Gerencia { get; set; }

    public string? Comentarios { get; set; }

    public string NumeroContrato { get; set; } = null!;

    public string? NumeroSAPConsulta { get; set; }

    public string? NumeroIniciativa { get; set; }

    public string? Compania { get; set; }

    public string? DescripcionContrato { get; set; }

    public string? ResidenciaAdministrativa { get; set; }

    public string? Especialidad { get; set; }

    public string? EstatusContrato { get; set; }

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
}
