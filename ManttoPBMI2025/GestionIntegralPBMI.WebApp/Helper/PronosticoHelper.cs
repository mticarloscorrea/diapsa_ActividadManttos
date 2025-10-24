using System;
using System.Collections.Generic;
using System.Linq;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.WebApp.Helper
{
    public static class PronosticoHelper
    {
        // Orden de prioridad de frecuencia
        private static readonly List<string> FreqOrder = new List<string> { "A", "S", "T", "M", "H" };

        public static List<ACTIVIDADES_DETALLE> CalcularPronostico(
            List<ACTIVIDADES_MANTTO> actividadesMaestro,
            List<CAT_FRECUENCIum> frecuencias,
            int anios = 1)
        {
            var detallesDict = new Dictionary<(long, int), ACTIVIDADES_DETALLE>();
            var yearStart = actividadesMaestro.Min(a => a.FECHA_INICIO?.Year ?? DateTime.Now.Year);
            var yearEnd = yearStart + anios - 1;

            // Encontrar la actividad base (mayor periodo/prioridad: menor número es mayor prioridad)
            var actividadBase = actividadesMaestro
                .Where(a => a.FECHA_INICIO.HasValue && a.IdFrecuencia!=null)
                .Select(a => new {
                    Actividad = a,
                    Freq = frecuencias.FirstOrDefault(f => f.IdFrecuencia == a.IdFrecuencia)
                })
                .Where(x => x.Freq != null)
                .OrderBy(x => x.Freq != null ? x.Freq.Prioridad : int.MaxValue)
                .ThenByDescending(x => x.Freq != null && x.Freq.TipoFrecuencia == "P" ? 1 : 0)
                .Select(x => x.Actividad)
                .FirstOrDefault();
            //&& x.Freq.TipoFrecuencia == "12" ? 1 : 0
            if (actividadBase == null) return new List<ACTIVIDADES_DETALLE>();
            var fechaBase = actividadBase.FECHA_INICIO ?? DateOnly.FromDateTime( DateTime.Now);
            var grupos = actividadesMaestro.GroupBy(a => a.ID_ACTIVIDAD)
                .OrderBy(g => FreqOrder.IndexOf(frecuencias.FirstOrDefault(f => f.IdFrecuencia == g.Min(a => a.IdFrecuencia))?.TipoFrecuencia ?? "M"))
                .ToList();
            int c = 0;
            foreach (var grupo in grupos)
            {
                foreach (var act in grupo.OrderBy(a => FreqOrder.IndexOf(frecuencias.FirstOrDefault(f => f.IdFrecuencia == a.IdFrecuencia)?.TipoFrecuencia ?? "M")))
                {
                    if (act.FECHA_INICIO == null || !act.IdFrecuencia.HasValue) continue;
                    var freq = frecuencias.FirstOrDefault(f => f.IdFrecuencia == act.IdFrecuencia);
                    if (freq == null || freq.FrecuenciaDecimal == null || string.IsNullOrEmpty(freq.TipoFrecuencia)) continue;
                    // Calcular periodo en días
                    int diasPeriodo = 0;
                    //if (freq.TipoFrecuencia == "M")
                    //{
                        diasPeriodo = (int)freq.FrecuenciaDecimal.Value; // ya en días
                    //}
                    //else if (freq.TipoFrecuencia == "H")
                    //{
                    //    // Horas convertidas a días (FrecuenciaDecimal ya es días)
                    //    diasPeriodo = (double)freq.FrecuenciaDecimal.Value;
                    //}
                    //else
                    //{
                    //    // Por defecto, mensual (28 días)
                    //    diasPeriodo = 28;
                    //}
                    for (int y = yearStart; y <= yearEnd; y++)
                    {
                        int[] freqIdxMes = new int[12];
                        for (int i = 0; i < 12; i++) freqIdxMes[i] = int.MaxValue;
                        DateTime?[] fechasMes = new DateTime?[12];
                        decimal?[] costosMes = new decimal?[12];
                        decimal?[] costosUTMes = new decimal?[12];
                        decimal?[] costoscontratoMes = new decimal?[12];
                        var fechas = new List<DateTime>();
                        if (c == 23)
                        {
                            var a = 1;
                        }
                        
                        if(freq.Frecuencia != "U")
                        {
                            if (fechaBase.Year == y) fechas.Add(fechaBase.ToDateTime(TimeOnly.MinValue));
                            for (var f = fechaBase.AddDays(diasPeriodo); f.Year == y; f = f.AddDays(diasPeriodo))
                            {
                                var siguiente = f.AddDays(diasPeriodo);
                                if (f.Year > y)
                                    break;
                                fechas.Add(f.ToDateTime(TimeOnly.MinValue));
                                if (freq.Frecuencia == "U") break;
                            }
                            for (var f = fechaBase.AddDays(-diasPeriodo); f.Year == y; f = f.AddDays(-diasPeriodo)) fechas.Add(f.ToDateTime(TimeOnly.MinValue));
                        } 
                        else
                            fechas.Add((DateTime)act.FECHA_INICIO.Value.ToDateTime(TimeOnly.MinValue));
                
                        int freqIdx = FreqOrder.IndexOf(freq.TipoFrecuencia ?? "M");
                        foreach (var f in fechas)
                        {
                            int mesIdx = f.Month - 1;
                            if (freqIdx < freqIdxMes[mesIdx] || fechasMes[mesIdx] == null)
                            {
                                fechasMes[mesIdx] = f;
                                costosMes[mesIdx] = act.PRECIO_UNIT_ADM;
                                costosUTMes[mesIdx] = act.PRECIO_UNIT_TER;
                                costoscontratoMes[mesIdx] = act.PRECIO_CONTRATO;
                                freqIdxMes[mesIdx] = freqIdx;
                            }
                        }
                        var key = (act.ID_ACTIVIDAD, y);
                        if (!detallesDict.TryGetValue(key, out var detalle))
                        {
                            detalle = new ACTIVIDADES_DETALLE
                            {
                                IdActividadesMaestro = act.ID_ACTIVIDAD,
                                ANIO = y.ToString(),
                                ANIO_CALCULADO = y.ToString(),
                                FECHA_CALCULO = DateTime.Now,
                                PERIODO_CALCULADO = $"{yearStart}-{yearEnd}",
                                UNIDADES = act.UNIDADES,
                                PRECIO_UNIT_ADM = act.PRECIO_UNIT_ADM,
                                PRECIO_UNIT_TER = act.PRECIO_UNIT_TER,
                                NO_VECES = act.NO_VECES
                            };
                            detallesDict[key] = detalle;
                        }
                        detalle.ENE_MANTTO =DateOnly.FromDateTime( fechasMes[0].Value); detalle.ENE_PESOS = costosMes[0]; detalle.ENE_PESOSCONTRATO = costoscontratoMes[0]; 
                        detalle.FEB_MANTTO = DateOnly.FromDateTime(fechasMes[1].Value); detalle.FEB_PESOS = costosMes[1]; detalle.FEB_PESOSCONTRATO = costoscontratoMes[1];
                        detalle.MAR_MANTTO = DateOnly.FromDateTime(fechasMes[2].Value); detalle.MAR_PESOS = costosMes[2]; detalle.MAR_PESOSCONTRATO = costoscontratoMes[2];
                        detalle.ABR_MANTTO = DateOnly.FromDateTime(fechasMes[3].Value); detalle.ABR_PESOS = costosMes[3]; detalle.ABR_PESOSCONTRATO = costoscontratoMes[3];
                        detalle.MAY_MANTTO = DateOnly.FromDateTime(fechasMes[4].Value); detalle.MAY_PESOS = costosMes[4]; detalle.MAY_PESOSCONTRATO = costoscontratoMes[4];
                        detalle.JUN_MANTTO = DateOnly.FromDateTime(fechasMes[5].Value); detalle.JUN_PESOS = costosMes[5]; detalle.JUN_PESOSCONTRATO = costoscontratoMes[5];
                        detalle.JUL_MANTTO = DateOnly.FromDateTime(fechasMes[6].Value); detalle.JUL_PESOS = costosMes[6]; detalle.JUL_PESOSCONTRATO = costoscontratoMes[6];
                        detalle.AGO_MANTTO = DateOnly.FromDateTime(fechasMes[7].Value); detalle.AGO_PESOS = costosMes[7]; detalle.AGO_PESOSCONTRATO = costoscontratoMes[7];
                        detalle.SEP_MANTTO = DateOnly.FromDateTime(fechasMes[8].Value); detalle.SEP_PESOS = costosMes[8]; detalle.SEP_PESOSCONTRATO = costoscontratoMes[8];
                        detalle.OCT_MANTTO = DateOnly.FromDateTime(fechasMes[9].Value); detalle.OCT_PESOS = costosMes[9]; detalle.OCT_PESOSCONTRATO = costoscontratoMes[9];
                        detalle.NOV_MANTTO = DateOnly.FromDateTime(fechasMes[10].Value); detalle.NOV_PESOS = costosMes[10]; detalle.NOV_PESOSCONTRATO = costoscontratoMes[10];
                        detalle.DIC_MANTTO = DateOnly.FromDateTime(fechasMes[11].Value); detalle.DIC_PESOS = costosMes[11]; detalle.DIC_PESOSCONTRATO = costoscontratoMes[11];
                    }
                }
                c++;
            }
            var detalles = detallesDict.Values.ToList();
            detalles = CorrecionFechas(detalles, actividadesMaestro, frecuencias);
            // Ordenar por frecuencia ascendente
            return detalles.OrderBy(d => FreqOrder.IndexOf(
                frecuencias.FirstOrDefault(f => f.IdFrecuencia == actividadesMaestro.FirstOrDefault(a => a.ID_ACTIVIDAD == d.IdActividadesMaestro)?.IdFrecuencia)?.TipoFrecuencia ?? "M")
            ).ToList();
        }

        // Corrección de fechas: elimina fechas repetidas por columna y actualiza FECHA_CORREGIDA
        public static List<ACTIVIDADES_DETALLE> CorrecionFechas(
            List<ACTIVIDADES_DETALLE> detalles,
            List<ACTIVIDADES_MANTTO> actividadesMaestro,
            List<CAT_FRECUENCIum> frecuencias)
        {
            // Columnas de fechas y pesos a limpiar
            string[] meses = { "ENE", "FEB", "MAR", "ABR", "MAY", "JUN", "JUL", "AGO", "SEP", "OCT", "NOV", "DIC" };
            string[] camposFecha = meses.Select(m => m + "_MANTTO").ToArray();
            string[] camposPesos = meses.Select(m => m + "_PESOS").ToArray();
            string[] camposPesosContrato = meses.Select(m => m + "_PESOSCONTRATO").ToArray();

            // JOIN: detalles + maestro + frecuencia, y ordena por prioridad frecuencia ascendente
            var detallesJoin = detalles
                .Join(actividadesMaestro, d => d.IdActividadesMaestro, m => m.ID_ACTIVIDAD, (d, m) => new { d, m })
                .Join(frecuencias, dm => dm.m.IdFrecuencia, f => f.IdFrecuencia, (dm, f) => new { Detalle = dm.d, Maestro = dm.m, Frecuencia = f })
                .OrderBy(x => x.Frecuencia.Prioridad)
                .ThenBy(x => x.Maestro.ID_ACTIVIDAD)
                .ToList();

            // Corrección por grupo de TipoFrecuencia (P, H, U, etc.)
            var gruposTipoFrecuencia = frecuencias
                .Select(f => f.TipoFrecuencia)
                .Distinct()
                .ToList();

            foreach (var tipoGrupo in gruposTipoFrecuencia)
            {
                // Filtra los detallesJoin solo para el grupo actual
                var detallesGrupo = detallesJoin.Where(x => x.Frecuencia.TipoFrecuencia == tipoGrupo).ToList();
                for (int mesIdx = 0; mesIdx < 12; mesIdx++)
                {
                    bool topFound = false;
                    foreach (var x in detallesGrupo)
                    {
                        var d = x.Detalle;
                        var fecha = GetFechaMes(d, camposFecha[mesIdx]);
                        if (fecha != null)
                        {
                            if (!topFound)
                            {
                                topFound = true;
                                // Deja el valor tal cual
                            }
                            else
                            {
                                SetFechaMes(d, camposFecha[mesIdx], null);
                                SetDecimalMes(d, camposPesos[mesIdx], null);
                                SetDecimalMes(d, camposPesosContrato[mesIdx], null);
                            }
                        }
                    }
                }
            }
            // Actualizar FECHA_CORREGIDA: la primera fecha no nula de cada registro
            foreach (var d in detalles)
            {
                DateTime? primera = null;
                foreach (var campo in camposFecha)
                {
                    var f = GetFechaMes(d, campo);
                    if (f != null)
                    {
                        primera = f;
                        break;
                    }
                }
                d.FECHA_CORREGIDA =DateOnly.FromDateTime( primera.Value);
            }
            return detalles;
        }

        // Helpers para reflexión
        private static DateTime? GetFechaMes(ACTIVIDADES_DETALLE d, string prop)
        {
            var pi = typeof(ACTIVIDADES_DETALLE).GetProperty(prop);
            return pi?.GetValue(d) as DateTime?;
        }
        private static void SetFechaMes(ACTIVIDADES_DETALLE d, string prop, DateTime? val)
        {
            var pi = typeof(ACTIVIDADES_DETALLE).GetProperty(prop);
            if (pi != null) pi.SetValue(d, val);
        }
        private static void SetDecimalMes(ACTIVIDADES_DETALLE d, string prop, decimal? val)
        {
            var pi = typeof(ACTIVIDADES_DETALLE).GetProperty(prop);
            if (pi != null) pi.SetValue(d, val);
        }
    }
}
