using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestionIntegralPBMI.Core.DTOs.AutorizaActividad;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.DTOs;

namespace GestionIntegralPBMI.Infraestructure.Repositories
{
    public class AutorizaActividadRepository : IAutorizaActividadRepository
    {
        private readonly AppDbContext _context;

        public AutorizaActividadRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> ObtenerAniosAsync()
        {
            var anios = await _context.ACTIVIDADES_MANTTOs
                .Where(a => !string.IsNullOrEmpty(a.ANIO))
                .Select(a => a.ANIO)
                .Distinct()
                .OrderByDescending(a => a)
                .ToListAsync();

            return anios ?? new List<string>();
        }


        public async Task<List<AutorizaActividadResponse>> ObtenerActividadesAsync(AutorizaActividadFiltroRequest filtro)
        {
            try
            {


                var query = from mantto in _context.ACTIVIDADES_INSTALACIONEs
                            where (mantto.AUTORIZADO ?? false) == false

                            join activo in _context.CAT_ACTIVO_PRODUCCIONs
                                on mantto.ID_ACTIVO_PRODUCCION equals activo.IdActivoProduccion into activoJoin
                            from activo in activoJoin.DefaultIfEmpty()

                            join instalacion in _context.CAT_INSTALACIONEs
                                on mantto.ID_ACTIVO_INSTALACION equals instalacion.IdInstalacion into instalacionJoin
                            from instalacion in instalacionJoin.DefaultIfEmpty()

                            join tipoEquipo in _context.CAT_TIPOS_EQUIPOs
                                on mantto.ID_TIPO_MANTENIMIENTO equals tipoEquipo.IdTipoEquipo into tipoEquipoJoin
                            from tipoEquipo in tipoEquipoJoin.DefaultIfEmpty()

                            join equipo in _context.EQUIPOs
                                on mantto.ID_EQUIPO equals equipo.IdEquipo into equipoJoin
                            from equipo in equipoJoin.DefaultIfEmpty()

                            where
                                (!filtro.SubdireccionId.HasValue || (activo != null && activo.SubdireccionId == filtro.SubdireccionId.Value)) &&
                                (!filtro.ActivoId.HasValue || (activo != null && activo.IdActivoProduccion == filtro.ActivoId.Value)) &&
                                      (!filtro.InstalacionId.HasValue || (instalacion != null && instalacion.IdInstalacion == filtro.InstalacionId.Value)) &&
                                (string.IsNullOrEmpty(filtro.Anio) || mantto.ANIO.ToString() == filtro.Anio)

                            select new AutorizaActividadResponse
                            {
                                IdActividad = mantto.ID_ACTIVIDAD_INSTALACION,
                                Activo = activo != null ? activo.DescripcionActivo : "(Sin activo)",
                                Instalacion = instalacion != null ? instalacion.DescripcionInstalacionSAP : "(Sin instalación)",
                                TipoEquipo = tipoEquipo != null ? tipoEquipo.DescripcionTipoEquipo : "(Sin tipo equipo)",
                                Equipo = equipo != null ? equipo.DescripcionEquipo : "(Sin equipo)",
                                Anio = mantto.ANIO!=null ? mantto.ANIO.Value.ToString(): "0000",
                                DescripcionActividad = mantto.DENOMINACION_ACTIVIDAD ?? "",
                                PrecioAdmin = mantto.PRECIO_ADMIN ?? 0,
                                PrecioPriv = mantto.PRECIO_PRIV ?? 0,
                                AUTORIZADO = mantto.AUTORIZADO ?? false,
                            };


                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }



        public async Task GuardarAutorizacionesAsync(List<long> idActividades, string anio)
        {
            // 1. Actualizar campo AUTORIZADO = true en ACTIVIDADES_INSTALACIONEs
            var actividadesInstalacion = await _context.ACTIVIDADES_INSTALACIONEs
                .Where(a => idActividades.Contains(a.ID_ACTIVIDAD_INSTALACION))
                .ToListAsync();

            foreach (var act in actividadesInstalacion)
            {
                act.AUTORIZADO = true;
                _context.ACTIVIDADES_INSTALACIONEs.Update(act);
            }

          

            await _context.SaveChangesAsync();
        }


        public async Task<List<PotActividadResponse>> ObtenerActividadesPorPotAsync(string anio, int pot)
        {
            var query = from autorizacion in _context.Autorizacions
                        join mantto in _context.ACTIVIDADES_MANTTOs on autorizacion.IdActividad equals mantto.ID_ACTIVIDAD
                        join principal in _context.CAT_ACTIVIDADES_PRINCIPALEs on mantto.IdActividadPrincipal equals principal.IdActividadPrincipal
                        where autorizacion.Anio == anio && autorizacion.Pot == pot
                        select new PotActividadResponse
                        {
                            DescripcionActividadPrincipal = principal.DescripcionActividadPrincipal,
                            Anio = autorizacion.Anio,
                            Pot = "POT" + autorizacion.Pot
                        };

            return await query.ToListAsync();
        }
        public async Task<Dictionary<int, decimal>> ObtenerTotalesPorPotAsync(int anio, int idActivoProduccion)
        {
            var actividades = await _context.ACTIVIDADES_INSTALACIONEs
                .Where(x => x.ANIO == anio && x.ID_ACTIVO_PRODUCCION == idActivoProduccion && x.AUTORIZADO == true)
                .ToListAsync();

            var potTotales = new Dictionary<int, decimal> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 } };

            foreach (var act in actividades)
            {
                decimal total = (act.PRECIO_ADMIN ?? 0) + (act.PRECIO_PRIV ?? 0);
                int pot = 0;

                if ((act.FIS_ENE_PROG ?? 0) == 1 || (act.FIS_FEB_PROG ?? 0) == 1 || (act.FIS_MAR_PROG ?? 0) == 1) pot = 1;
                else if ((act.FIS_ABR_PROG ?? 0) == 1 || (act.FIS_MAY_PROG ?? 0) == 1 || (act.FIS_JUN_PROG ?? 0) == 1) pot = 2;
                else if ((act.FIS_JUL_PROG ?? 0) == 1 || (act.FIS_AGO_PROG ?? 0) == 1 || (act.FIS_SEP_PROG ?? 0) == 1) pot = 3;
                else if ((act.FIS_OCT_PROG ?? 0) == 1 || (act.FIS_NOV_PROG ?? 0) == 1 || (act.FIS_DIC_PROG ?? 0) == 1) pot = 4;

                if (pot > 0)
                    potTotales[pot] += total;
            }

            return potTotales;
        }

        //public async Task<PresupuestoActivoResponse> ObtenerPresupuestoAsync(int idActivo, int anio)
        //{
        //    var monto = await _context.MontoPresupuestalActivos
        //        .Where(x => x.IdActivoProduccion == idActivo && x.anio == anio)
        //        .SumAsync(x => (decimal?)x.montopresupuestal) ?? 0;

        //    return new PresupuestoActivoResponse { MontoPresupuestal = monto };
        //}
        public async Task<PresupuestoActivoResponse> ObtenerPresupuestoAsync(int idActivo, int anio)
        {
            // Paso 1: Obtener presupuesto total registrado
            var presupuestoTotal = await _context.MontoPresupuestalActivos
                .Where(x => x.IdActivoProduccion == idActivo && x.anio == anio)
                .SumAsync(x => (decimal?)x.montopresupuestal) ?? 0;

            // Paso 2: Obtener total ya autorizado (PRECIO_ADMIN + PRECIO_PRIV)
            var actividadesAutorizadas = await _context.ACTIVIDADES_INSTALACIONEs
                    .Where(x => x.AUTORIZADO==true
                            && x.ID_ACTIVO_PRODUCCION == idActivo
                            && x.ANIO == anio)
                .Select(a => a.ID_ACTIVIDAD_INSTALACION)
                .ToListAsync();

            var totalAutorizado = await _context.ACTIVIDADES_INSTALACIONEs
                .Where(x => actividadesAutorizadas.Contains(x.ID_ACTIVIDAD_INSTALACION)
                            && x.ID_ACTIVO_PRODUCCION == idActivo
                            && x.ANIO == anio)
                .SumAsync(x => (x.PRECIO_ADMIN ?? 0) + (x.PRECIO_PRIV ?? 0));

            // Paso 3: Calcular disponible
            var disponible = presupuestoTotal - totalAutorizado;

            return new PresupuestoActivoResponse
            {
                MontoPresupuestal = disponible,
                TotalPresupuesto = presupuestoTotal,
                TotalAutorizado = totalAutorizado
            };
        }

    }
}