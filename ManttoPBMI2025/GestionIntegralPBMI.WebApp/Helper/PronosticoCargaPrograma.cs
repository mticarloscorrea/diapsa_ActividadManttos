using System;
using System.Collections.Generic;
using System.Linq;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;

namespace GestionIntegralPBMI.WebApp.Helper
{
    public static class PronosticoCargaPrograma
    {
        // Orden de prioridad de frecuencia (ajustar si aplica para PRONOSTICO)
        private static readonly List<string> FreqOrder = new List<string> { "A", "S", "T", "M", "H" };

        public static List<PRONOSTICO_DETALLE> CalcularPronostico(
            List<PRONOSTICO> pronosticosMaestro,
            List<CAT_FRECUENCIum> frecuencias,
            int anios = 1)
        {
            var detallesDict = new Dictionary<(int, int), PRONOSTICO_DETALLE>();
            var yearStart = pronosticosMaestro.Min(a => a.FECHA_INICIO?.Year ?? DateTime.Now.Year);
            var yearEnd = yearStart + anios - 1;

            var pronosticoBase = pronosticosMaestro
                .Where(a => a.FECHA_INICIO.HasValue && a.FrecuenciaId != null)
                .Select(a => new {
                    Pronostico = a,
                    Freq = frecuencias.FirstOrDefault(f => f.IdFrecuencia == a.FrecuenciaId)
                })
                .Where(x => x.Freq != null)
                .OrderBy(x => x.Freq != null ? x.Freq.Prioridad : int.MaxValue)
                .ThenByDescending(x => x.Freq != null && x.Freq.TipoFrecuencia == "P" ? 1 : 0)
                .Select(x => x.Pronostico)
                .FirstOrDefault();
            //revisar como sacar el dia 1 si no hay nada
            if (pronosticoBase == null)
            {
                pronosticoBase = pronosticosMaestro
                                    .Where(a => !a.FECHA_INICIO.HasValue && a.FrecuenciaId != null)
                                    .Select(a => new {
                                        Pronostico = a,
                                        Freq = frecuencias.FirstOrDefault(f => f.IdFrecuencia == a.FrecuenciaId)
                                    })
                                    .Where(x => x.Freq != null)
                                    .OrderBy(x => x.Freq.Prioridad) // Prioridad más baja = más alta prioridad
                                    .ThenByDescending(x => x.Freq.TipoFrecuencia == "P" ? 1 : 0)
                                    .Select(x => x.Pronostico)
                                    .FirstOrDefault();
            }
            if (pronosticoBase == null) return new List<PRONOSTICO_DETALLE>();
            var fechaBase = pronosticoBase.FECHA_INICIO.Value.ToDateTime(TimeOnly.MinValue) ;
            var grupos = pronosticosMaestro.GroupBy(a => a.ID_Pronostico)
                .OrderBy(g => FreqOrder.IndexOf(frecuencias.FirstOrDefault(f => f.IdFrecuencia == g.Min(a => a.FrecuenciaId))?.TipoFrecuencia ?? "M"))
                .ToList();
            int c = 0;
            foreach (var grupo in grupos)
            {
                foreach (var act in grupo.OrderBy(a => FreqOrder.IndexOf(frecuencias.FirstOrDefault(f => f.IdFrecuencia == a.FrecuenciaId)?.TipoFrecuencia ?? "M")))
                {
                    if (act.FECHA_INICIO == null || !act.FrecuenciaId.HasValue) continue;
                    var freq = frecuencias.FirstOrDefault(f => f.IdFrecuencia == act.FrecuenciaId);
                    if (freq == null || freq.FrecuenciaDecimal == null || string.IsNullOrEmpty(freq.TipoFrecuencia)) continue;
                    double diasPeriodo = (double)freq.FrecuenciaDecimal.Value;
                    for (int y = yearStart; y <= yearEnd; y++)
                    {
                        int[] freqIdxMes = new int[12];
                        for (int i = 0; i < 12; i++) freqIdxMes[i] = int.MaxValue;
                        DateTime?[] fechasMes = new DateTime?[12];
                        decimal?[] valoresMes = new decimal?[12];
                        var fechas = new List<DateTime>();
                        if(freq.Frecuencia != "U")
                        {
                            if (fechaBase.Year == y) fechas.Add(fechaBase);
                            for (var f = fechaBase.AddDays(diasPeriodo); f.Year == y; f = f.AddDays(diasPeriodo))
                            {
                                var siguiente = f.AddDays(diasPeriodo);
                                if (f.Year > y)
                                    break;
                                fechas.Add(f);
                                if (freq.Frecuencia == "U") break;
                            }
                            for (var f = fechaBase.AddDays(-diasPeriodo); f.Year == y; f = f.AddDays(-diasPeriodo)) fechas.Add(f);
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
                                valoresMes[mesIdx] = act.PRECIO;
                                freqIdxMes[mesIdx] = freqIdx;
                            }
                        }
                        var key = (act.ID_Pronostico, y);
                        if (!detallesDict.TryGetValue(key, out var detalle))
                        {
                            detalle = new PRONOSTICO_DETALLE
                            {
                                IdPronosticosMaestro = act.ID_Pronostico,
                                ANIO = y.ToString(),
                                FECHA_CALCULO = DateTime.Now,
                                UNIDADES = act.UNIDADES,
                                PRECIO_UNIT_ADM = act.PRECIO
                            };
                            detallesDict[key] = detalle;
                        }
                        // Asignar valores por mes
                        detalle.ENE_PESOS = valoresMes[0];
                        detalle.FEB_PESOS = valoresMes[1];
                        detalle.MAR_PESOS = valoresMes[2];
                        detalle.ABR_PESOS = valoresMes[3];
                        detalle.MAY_PESOS = valoresMes[4];
                        detalle.JUN_PESOS = valoresMes[5];
                        detalle.JUL_PESOS = valoresMes[6];
                        detalle.AGO_PESOS = valoresMes[7];
                        detalle.SEP_PESOS = valoresMes[8];
                        detalle.OCT_PESOS = valoresMes[9];
                        detalle.NOV_PESOS = valoresMes[10];
                        detalle.DIC_PESOS = valoresMes[11];
                    }
                }
                c++;
            }
            var detalles = detallesDict.Values.ToList();
            return detalles;
        }
    }
}
