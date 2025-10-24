using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces.ActividadMantto;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories.ActividadMantto
{
    public class ActividadManttoRepository : IActividadManttoRepository
    {
        private readonly AppDbContext _context;

        public ActividadManttoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ActividadManttoResponse>> ObtenerActividadesPorAnio(ActividadManttoRequest request)
        {
            var resultado =await (from mantto in _context.ACTIVIDADES_MANTTOs
                             join detalle in _context.ACTIVIDADES_DETALLEs on mantto.ID_ACTIVIDAD equals detalle.IdActividadesMaestro
                             join activo in _context.CAT_ACTIVO_PRODUCCIONs on mantto.IdActivoProduccion equals activo.IdActivoProduccion
                             join instalacion in _context.CAT_INSTALACIONEs on mantto.IdInstalacion equals instalacion.IdInstalacion
                             join equipo in _context.EQUIPOs on mantto.IdEquipo equals equipo.IdEquipo
                             join tipoEquipo in _context.CAT_TIPOS_EQUIPOs on equipo.IdTipoEquipo equals tipoEquipo.IdTipoEquipo
                             join subactividad in _context.CAT_SUBACTIVIDADEs on mantto.IdSubactividad equals subactividad.IdSubactividad
                             join tipoMantto in _context.CAT_TIPOS_MANTENIMIENTOs on mantto.IdTipoMantenimiento equals tipoMantto.IdTipoMantenimiento into tipoManttoJoin
                             from tipoMantto in tipoManttoJoin.DefaultIfEmpty()
                             join actividadPrincipal in _context.CAT_ACTIVIDADES_PRINCIPALEs on mantto.IdActividadPrincipal equals actividadPrincipal.IdActividadPrincipal into actividadPrincipalJoin
                             from actividadPrincipal in actividadPrincipalJoin.DefaultIfEmpty()
                             where mantto.ANIO == request.Anio.ToString()
                             orderby activo.Clave, activo.DescripcionActivo, instalacion.IdInstalacionUT, instalacion.DescripcionInstalacionSAP,
                                     equipo.NumeroSAPEquipo, tipoEquipo.DescripcionTipoEquipo, equipo.DescripcionEquipo,
                                     tipoMantto.DescripcionTipoMantenimiento, actividadPrincipal.DescripcionActividadPrincipal,
                                     subactividad.DescripcionSubactividad, mantto.FRECUENCIA
                             select new ActividadManttoResponse
                             {
                                 ClaveActivo = activo.Clave,
                                 DescripcionActivo = activo.DescripcionActivo,
                                 IdInstalacionUT = instalacion.IdInstalacionUT,
                                 DescripcionInstalacionSAP = instalacion.DescripcionInstalacionSAP,
                                 NumeroSAPEquipo = equipo.NumeroSAPEquipo,
                                 DescripcionTipoEquipo = tipoEquipo.DescripcionTipoEquipo,
                                 DescripcionEquipo = equipo.DescripcionEquipo,
                                 DescripcionTipoMantenimiento = tipoMantto.DescripcionTipoMantenimiento,
                                 DescripcionActividadPrincipal = actividadPrincipal.DescripcionActividadPrincipal,
                                 DescripcionSubactividad = subactividad.DescripcionSubactividad,
                                 ANIO = mantto.ANIO,
                                 PRECIO_UNIT_ADM = mantto.PRECIO_UNIT_ADM,
                                 FRECUENCIA = mantto.FRECUENCIA,
                                 FECHA_INICIO = mantto.FECHA_INICIO.Value.ToDateTime(TimeOnly.MinValue),
                                 FechaCorregido = mantto.FechaCorregido.Value.ToDateTime(TimeOnly.MinValue),
                                 FECHA_CALCULO = detalle.FECHA_CALCULO,
                                 PERIODO_CALCULADO = detalle.PERIODO_CALCULADO,
                                 ENE_PESOS = detalle.ENE_PESOS,
                                 FEB_PESOS = detalle.FEB_PESOS,
                                 MAR_PESOS = detalle.MAR_PESOS,
                                 ABR_PESOS = detalle.ABR_PESOS,
                                 MAY_PESOS = detalle.MAY_PESOS,
                                 JUN_PESOS = detalle.JUN_PESOS,
                                 JUL_PESOS = detalle.JUL_PESOS,
                                 AGO_PESOS = detalle.AGO_PESOS,
                                 SEP_PESOS = detalle.SEP_PESOS,
                                 OCT_PESOS = detalle.OCT_PESOS,
                                 NOV_PESOS = detalle.NOV_PESOS,
                                 DIC_PESOS = detalle.DIC_PESOS,
                                 ENE_MANTTO = detalle.ENE_MANTTO==null?"": detalle.ENE_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 FEB_MANTTO = detalle.FEB_MANTTO == null ? "" : detalle.FEB_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 MAR_MANTTO = detalle.MAR_MANTTO == null ? "" : detalle.MAR_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 ABR_MANTTO = detalle.ABR_MANTTO == null ? "" : detalle.ABR_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 MAY_MANTTO = detalle.MAY_MANTTO == null ? "" : detalle.MAY_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 JUN_MANTTO = detalle.JUN_MANTTO == null ? "" : detalle.JUN_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 JUL_MANTTO = detalle.JUL_MANTTO == null ? "" : detalle.JUL_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 AGO_MANTTO = detalle.AGO_MANTTO == null ? "" : detalle.AGO_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 SEP_MANTTO = detalle.SEP_MANTTO == null ? "" : detalle.SEP_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 OCT_MANTTO = detalle.OCT_MANTTO == null ? "" : detalle.OCT_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 NOV_MANTTO = detalle.NOV_MANTTO == null ? "" : detalle.NOV_MANTTO.Value.ToString("dd/MM/yyyy"),
                                 DIC_MANTTO = detalle.DIC_MANTTO == null ? "" : detalle.DIC_MANTTO.Value.ToString("dd/MM/yyyy")
                             }).ToListAsync(); ;
            return resultado;
        }
    }
}
