using Azure.Core;
using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatInstalacion;
using GestionIntegralPBMI.Core.DTOs.pbmi.actividadPBMI;
using GestionIntegralPBMI.Core.DTOs.PBMI.Detalles;
using GestionIntegralPBMI.Core.Interfaces.ActicidadPBMI;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GestionIntegralPBMI.Infraestructure.Repositories.ActividadPBMI
{
    public class ActividadPBMIReposotiry : IActividadPBMIService
    {
        private readonly AppDbContext _context;


        public ActividadPBMIReposotiry(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BaseResponse<string>> AgregarAsync(ActividadPBMIRequest request, string usuario)
        {
            try
            {
                foreach (var p in request.actividadesPBMI!)
                {
                    p.idActividadPBMI = 0;
                    _context.ACTIVIDADES_PBMIs.Add(p);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAsyncDetalles(List<MasterKeyDatas> datas, string usuario)
        {
            try
            {
                // Intera las master keys agrupadas
                foreach (var masterKey in datas)
                {
                    // PARCHE: SE QUITARA CUANDO SE COMPLETE EL CICLO
                    if (masterKey.masterKeyDetalles.IsNullOrEmpty())
                    {
                        continue;
                    }

                    // Itera los detalles agrupados por año
                    foreach (var detalles in masterKey.masterKeyDetalles)
                    {
                        // Por cada detalle itera su actividad
                        foreach (var actividad in detalles.detallesActividades)
                        {
                            actividad.idDetalle = 0;
                            _context.ACTIVIDADES_PBMI_DETALLEs.Add(actividad);
                            await _context.SaveChangesAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");
        }

        public async Task<BaseResponse<string>> AgregarAsync(List<ACTIVIDADES_PBMI> request)
        {
            _context.ACTIVIDADES_PBMIs.AddRange(request);
            await _context.SaveChangesAsync();

            return BaseResponse<string>.SuccessMessage("Registro agregado correctamente.");

        }

        public async Task<bool> Guardar(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            try
            {
                var request = new ActividadPBMIRequest();
                request.actividadesPBMI = datos;
                await AgregarAsync(request, "");

                switch (programar)
                {
                    case "SoloAnioBase":
                    case "AnioBaseMulti":

                        // Obtiene en memoria las actividades que ya fueron validadas
                        var nomenclaturas = request.actividadesPBMI.Select(a => a.nomenclaturaCSU).ToList();
                        // Obtiene las actividades guardas por las nomenclaturas obtenidas en memoria
                        var actividades = await getActividadesPBMIbyCSU(nomenclaturas!);
                        await generarCalculoPBMI(actividades, multiAnual);
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }
        }

        public async Task<bool> GuardarCalculo(List<ACTIVIDADES_PBMI> datos, string programar, int multiAnual, int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            try
            {
                var request = new ActividadPBMIRequest();
                request.actividadesPBMI = datos;

                // Obtiene en memoria las actividades que ya fueron validadas
                var nomenclaturas = request.actividadesPBMI.Select(a => a.nomenclaturaCSU).ToList();
                // Obtiene las actividades guardas por las nomenclaturas obtenidas en memoria
                var actividades = await getActividadesPBMIbyCSU(nomenclaturas!);
                await generarCalculoPBMI(actividades, multiAnual);

                return true;
            }
            catch (Exception ex)
            {
                // Puedes loguear el error aquí si tienes un logger
                throw new Exception($"Error al guardar pronósticos: {ex.Message}", ex);
            }
        }

        public async Task<bool> generarCalculoPBMI(List<ACTIVIDADES_PBMI> actividades, int multiAnual)
        {
            // Procedimiento para calcular las fechas mediante una masterkey
            var masterKeys = CalcularFechas(actividades, multiAnual);
            //Guarda el calculo final
            await AgregarAsyncDetalles(masterKeys, "");

            return true;
        }

        public List<MasterKeyDatas> CalcularFechas(List<ACTIVIDADES_PBMI> actividades, int multiAnual)
        {
            List<MasterKeyDatas> masterKeys = new List<MasterKeyDatas>();

            foreach (var actividad in actividades)
            {
                var fechaCalculable = true;
                DateOnly fechaInicio = actividad.fechaInicioActividadReal!.Value;

                while (fechaCalculable)
                {
                    // Si existe en masterKeys quiere decir que ya viene un padre por prioridad
                    var masterKey = masterKeys.Where(x => x.masterKey == actividad.masterKey).FirstOrDefault();
                    if (masterKey != null)
                    {
                        // Obtiene la masterkey junto a todo el seguimiento previo
                        MasterKeyDatas mk = masterKey;
                        string tipoFrecuencia = actividad.tipoFrecuencia!;

                        if (mk.masterKeyDetalles == null)
                        {
                            fechaCalculable = false;
                            continue;
                        }

                        int iEjercicio = mk.ejercicioInicial;
                        int xEjercicio = 0;
                        do
                        {
                            // Obtiene los detalles guardados
                            var mkDetalle = mk.masterKeyDetalles.Where(x => x.ejercicioCalculo == iEjercicio).FirstOrDefault();
                            // Obtiene las actividades anteriores
                            var mkActAnteriores = mkDetalle!.detallesActividades;

                            // Inicializamos la nueva actividad
                            ACTIVIDADES_PBMI_DETALLE mkActividad = new ACTIVIDADES_PBMI_DETALLE();

                            mkActividad.idActividadPBMI = actividad.idActividadPBMI;
                            mkActividad.anioEjecucion = mkDetalle.ejercicioCalculo;
                            mkActividad.periodoCalculado = actividad.anioEjecucion;
                            mkActividad.precioUnit = actividad.costosTotalMX;
                            mkActividad.idFrecuencia = actividad.idFrecuencia;
                            mkActividad.frecuenciaDescGAM = actividad.frecuenciaDescGAM;
                            mkActividad.tipoFrecuencia = actividad.tipoFrecuencia;
                            mkActividad.prioridadFrecuencia = actividad.prioridadFrecuencia;
                            mkActividad.valorFrecuencia = actividad.valorFrecuencia;
                            mkActividad.fechaActividadReal = actividad.fechaInicioActividadReal;

                            // Obtiene variables a utilizar en los calculos
                            decimal valorFrecuencia = decimal.Parse(actividad.valorFrecuencia.ToString()!);
                            DateOnly fechaCalculo = (xEjercicio == 0) ? mk.masterDate : mkDetalle.fechaBase;

                            List<DateOnly> fechasCandidatas = new List<DateOnly>();

                            // Buscar todas las fechas validas hacia adelante
                            while (true)
                            {
                                fechaCalculo = fechaCalculo.AddDays(((int)valorFrecuencia));
                                // Valida que la fecha pertenesca al año calculado
                                if (!ParseHelper.validarRangoFecha(fechaCalculo, mkActividad.anioEjecucion.Value, mkActividad.anioEjecucion.Value)) break;
                                fechasCandidatas.Add(fechaCalculo);
                            }

                            // Solo entra en año base
                            if (xEjercicio == 0)
                            {
                                // Inicializa la fecha de calculo nuevamente
                                fechaCalculo = mk.masterDate;
                                // Buscar todas las fechas validas hacia atras
                                while (true)
                                {
                                    fechaCalculo = fechaCalculo.AddDays(((int)-valorFrecuencia));
                                    // Valida que la fecha pertenesca al año calculado
                                    if (!ParseHelper.validarRangoFecha(fechaCalculo, mkActividad.anioEjecucion.Value, mkActividad.anioEjecucion.Value)) break;
                                    fechasCandidatas.Add(fechaCalculo);
                                }
                            }

                            bool primeraFecha = true;
                            foreach (var fecha in fechasCandidatas.OrderDescending())
                            {
                                switch (fecha.Month)
                                {
                                    case 1:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_ENE_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_ENE_PROG = fecha.ToString();
                                            mkActividad.FIS_ENE_PROG = fecha.ToString();

                                            mkDetalle.FIN_ENE_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_ENE_PROG = actividad.costosTotalMX;

                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 2:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_FEB_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_FEB_PROG = fecha.ToString();
                                            mkActividad.FIS_FEB_PROG = fecha.ToString();

                                            mkDetalle.FIN_FEB_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_FEB_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 3:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_MAR_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_MAR_PROG = fecha.ToString();
                                            mkActividad.FIS_MAR_PROG = fecha.ToString();

                                            mkDetalle.FIN_MAR_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_MAR_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 4:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_ABR_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_ABR_PROG = fecha.ToString();
                                            mkActividad.FIS_ABR_PROG = fecha.ToString();

                                            mkDetalle.FIN_ABR_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_ABR_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 5:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_MAY_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_MAY_PROG = fecha.ToString();
                                            mkActividad.FIS_MAY_PROG = fecha.ToString();

                                            mkDetalle.FIN_MAY_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_MAY_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 6:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_JUN_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_JUN_PROG = fecha.ToString();
                                            mkActividad.FIS_JUN_PROG = fecha.ToString();

                                            mkDetalle.FIN_JUN_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_JUN_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 7:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_JUL_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_JUL_PROG = fecha.ToString();
                                            mkActividad.FIS_JUL_PROG = fecha.ToString();

                                            mkDetalle.FIN_JUL_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_JUL_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 8:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_AGO_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_AGO_PROG = fecha.ToString();
                                            mkActividad.FIS_AGO_PROG = fecha.ToString();

                                            mkDetalle.FIN_AGO_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_AGO_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 9:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_SEP_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_SEP_PROG = fecha.ToString();
                                            mkActividad.FIS_SEP_PROG = fecha.ToString();

                                            mkDetalle.FIN_SEP_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_SEP_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 10:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_OCT_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_OCT_PROG = fecha.ToString();
                                            mkActividad.FIS_OCT_PROG = fecha.ToString();

                                            mkDetalle.FIN_OCT_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_OCT_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 11:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_NOV_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_NOV_PROG = fecha.ToString();
                                            mkActividad.FIS_NOV_PROG = fecha.ToString();

                                            mkDetalle.FIN_NOV_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_NOV_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                    case 12:
                                        // Validar que la fecha no esta ocupada en la master
                                        if (mkDetalle.FIS_DIC_PROG.IsNullOrEmpty())
                                        {
                                            mkDetalle.FIS_DIC_PROG = fecha.ToString();
                                            mkActividad.FIS_DIC_PROG = fecha.ToString();

                                            mkDetalle.FIN_DIC_PROG = actividad.costosTotalMX;
                                            mkActividad.FIN_DIC_PROG = actividad.costosTotalMX;
                                            if (primeraFecha)
                                            {
                                                mkActividad.fechaActividadCorregida = fecha;
                                                primeraFecha = false;
                                            }
                                        }
                                        break;
                                }
                            }

                            mkActAnteriores.Add(mkActividad);
                            iEjercicio++; // Incrementar i
                            xEjercicio++;
                        } while (iEjercicio <= mk.ejercicioFinal);


                        fechaCalculable = false;
                    }
                    else
                    {
                        // Crea la masterkey para buscar los agrupados
                        MasterKeyDatas mk = new MasterKeyDatas();

                        mk.masterKey = actividad.masterKey!;
                        mk.masterDate = fechaInicio;
                        // Obtiene las actividades totales para ver cuantas iteraciones se deben realizar
                        mk.actividadesTotales = actividades.Where(x => x.masterKey == actividad.masterKey).Count();
                        mk.ejercicioInicial = actividad.anioEjecucion!.Value;
                        mk.ejercicioFinal = actividad.anioEjecucion!.Value + multiAnual;

                        List<int> mkEjercicios = new List<int>();

                        int iEjercicio = mk.ejercicioInicial;
                        // 28 * 12 un año en pemex
                        int xEjercicio = 0;
                        do
                        {
                            // Inicializamos el primer detalle de los calendarios
                            List<MasterKeyDetalles> masterKeyDetalles = new List<MasterKeyDetalles>();

                            // Aqui no se calcula fecha por ser la primera
                            MasterKeyDetalles mkDetalle = new MasterKeyDetalles();
                            mkDetalle.ejercicioCalculo = iEjercicio;

                            if (iEjercicio != mk.ejercicioInicial)
                            {
                                DateOnly ejercicioPemex = mk!.masterDate;
                                mkDetalle.fechaBase = ejercicioPemex.AddDays(28 * xEjercicio);
                            }
                            else
                            {
                                mkDetalle.fechaBase = mk!.masterDate;
                            }


                            decimal valorFrecuencia = decimal.Parse(actividad.valorFrecuencia.ToString());
                            string tipoFrecuencia = actividad.tipoFrecuencia!;

                            int month = mkDetalle.fechaBase.Month;
                            // Asigna la fecha correspondiente al mes en la master
                            mkDetalle.FIS_ENE_PROG = (month != 1) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_FEB_PROG = (month != 2) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_MAR_PROG = (month != 3) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_ABR_PROG = (month != 4) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_MAY_PROG = (month != 5) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_JUN_PROG = (month != 6) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_JUL_PROG = (month != 7) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_AGO_PROG = (month != 8) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_SEP_PROG = (month != 9) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_OCT_PROG = (month != 10) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_NOV_PROG = (month != 11) ? null : mkDetalle.fechaBase.ToString();
                            mkDetalle.FIS_DIC_PROG = (month != 12) ? null : mkDetalle.fechaBase.ToString();

                            mkDetalle.FIN_ENE_PROG = (month != 1) ? mkDetalle.FIN_ENE_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_FEB_PROG = (month != 2) ? mkDetalle.FIN_FEB_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_MAR_PROG = (month != 3) ? mkDetalle.FIN_MAR_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_ABR_PROG = (month != 4) ? mkDetalle.FIN_ABR_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_MAY_PROG = (month != 5) ? mkDetalle.FIN_MAY_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_JUN_PROG = (month != 6) ? mkDetalle.FIN_JUN_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_JUL_PROG = (month != 7) ? mkDetalle.FIN_JUL_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_AGO_PROG = (month != 8) ? mkDetalle.FIN_AGO_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_SEP_PROG = (month != 9) ? mkDetalle.FIN_SEP_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_OCT_PROG = (month != 10) ? mkDetalle.FIN_OCT_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_NOV_PROG = (month != 11) ? mkDetalle.FIN_NOV_PROG : actividad.costosTotalMX;
                            mkDetalle.FIN_DIC_PROG = (month != 12) ? mkDetalle.FIN_DIC_PROG : actividad.costosTotalMX;

                            // Luego se debe asignar al actividad iterada
                            // Creamos la lista de las actividades ques e guardaran en ACTIVIDADES_PBMI_DETALLE
                            List<ACTIVIDADES_PBMI_DETALLE> mkdActividades = new List<ACTIVIDADES_PBMI_DETALLE>();

                            ACTIVIDADES_PBMI_DETALLE mkActividad = new ACTIVIDADES_PBMI_DETALLE();

                            mkActividad.idActividadPBMI = actividad.idActividadPBMI;
                            mkActividad.anioEjecucion = mkDetalle.ejercicioCalculo;
                            mkActividad.periodoCalculado = actividad.anioEjecucion;
                            mkActividad.precioUnit = actividad.costosTotalMX;
                            mkActividad.idFrecuencia = actividad.idFrecuencia;
                            mkActividad.frecuenciaDescGAM = actividad.frecuenciaDescGAM;
                            mkActividad.tipoFrecuencia = actividad.tipoFrecuencia;
                            mkActividad.prioridadFrecuencia = actividad.prioridadFrecuencia;
                            mkActividad.valorFrecuencia = actividad.valorFrecuencia;
                            mkActividad.fechaActividadReal = actividad.fechaInicioActividadReal;
                            mkActividad.fechaActividadCorregida = mkDetalle.fechaBase;

                            // Asigna la fecha correspondiente al mes en la actividad
                            mkActividad.FIS_ENE_PROG = (month != 1) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_FEB_PROG = (month != 2) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_MAR_PROG = (month != 3) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_ABR_PROG = (month != 4) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_MAY_PROG = (month != 5) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_JUN_PROG = (month != 6) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_JUL_PROG = (month != 7) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_AGO_PROG = (month != 8) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_SEP_PROG = (month != 9) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_OCT_PROG = (month != 10) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_NOV_PROG = (month != 11) ? null : mkDetalle.fechaBase.ToString();
                            mkActividad.FIS_DIC_PROG = (month != 12) ? null : mkDetalle.fechaBase.ToString();

                            mkActividad.FIN_ENE_PROG = (month != 1) ? mkActividad.FIN_ENE_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_FEB_PROG = (month != 2) ? mkActividad.FIN_FEB_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_MAR_PROG = (month != 3) ? mkActividad.FIN_MAR_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_ABR_PROG = (month != 4) ? mkActividad.FIN_ABR_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_MAY_PROG = (month != 5) ? mkActividad.FIN_MAY_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_JUN_PROG = (month != 6) ? mkActividad.FIN_JUN_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_JUL_PROG = (month != 7) ? mkActividad.FIN_JUL_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_AGO_PROG = (month != 8) ? mkActividad.FIN_AGO_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_SEP_PROG = (month != 9) ? mkActividad.FIN_SEP_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_OCT_PROG = (month != 10) ? mkActividad.FIN_OCT_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_NOV_PROG = (month != 11) ? mkActividad.FIN_NOV_PROG : actividad.costosTotalMX;
                            mkActividad.FIN_DIC_PROG = (month != 12) ? mkActividad.FIN_DIC_PROG : actividad.costosTotalMX;

                            // Asignamos los valores de la actividad para agregar a ls lista de detalles
                            mkdActividades.Add(mkActividad);
                            mkDetalle.detallesActividades = mkdActividades;
                            // Asignamos los valores del detalle a la lista
                            masterKeyDetalles.Add(mkDetalle);
                            // Asignamos la lista de detalle a la master
                            if (mk.masterKeyDetalles.IsNullOrEmpty())
                            {
                                mk.masterKeyDetalles = masterKeyDetalles;

                            }
                            else
                            {
                                mk.masterKeyDetalles.AddRange(masterKeyDetalles);
                            }

                            iEjercicio++; // Incrementar i
                            xEjercicio = xEjercicio + 12; // Incremetar en 12 por cada año transcurrido
                        }
                        while (iEjercicio <= mk.ejercicioFinal);

                        // Termiando se cancela el while
                        fechaCalculable = false;
                        masterKeys.Add(mk);
                    }

                }
            }

            return masterKeys;
        }

        //TODO METODO FINAL DEL GUARDAdo

        public async Task<ActividadPBMIValidation> ProcesarData(Stream fileStream, string fileName, bool chkSipom, int tipoPrograma,
            List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero,
            int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            var ActividadIPBMIValidacion = new ActividadPBMIValidation()
            {
                ActividadesPBMI = new List<ACTIVIDADES_PBMI>(),
                ValidationFiles = new List<ActividadPBMIValidationFile>()
            };
            var datos = new List<PRONOSTICO>();
            var validation = new List<ActividadPBMIValidationFile>();

            var ext = Path.GetExtension(fileName).ToLower();
            fileStream.Position = 0;
            if (ext == ".csv")
            {
                switch (tipoPrograma)
                {
                    case 1: // Programa de mantenimiento
                        //await ProcesarCSVPrograma(fileStream, datos);
                        break;
                    case 2: // Programa real
                        // Procesar CSV para programa de inversión
                        break;
                    default:
                        throw new Exception("Tipo de programa no válido para archivos CSV");
                }

            }
            else if (ext == ".xlsx")
            {
                switch (tipoPrograma)
                {
                    case 1: // Programa de mantenimiento
                        ActividadIPBMIValidacion = await ProcesarXLSReal(fileStream, chkSipom, tipoPrograma, permisos,
                            programar, numAniosMulti, programaFinanciero,
                            filtroActivo, filtroSubdireccion, filtroInstalacion, filtroAnio, filtroPot, filtroGrupo, filtroTipoEquipo);
                        break;
                    case 2: // Programa real
                        // Procesar CSV para programa de inversión
                        break;
                    default:
                        throw new Exception("Tipo de programa no implementado");
                }

            }
            else
            {
                throw new Exception("Tipo de archivo no soportado");
            }
            return ActividadIPBMIValidacion;
        }

        public async Task<ActividadPBMIValidation> ProcesarData(bool chkSipom, int tipoPrograma,
          List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero,
          int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            var ActividadIPBMIValidacion = new ActividadPBMIValidation()
            {
                ActividadesPBMI = new List<ACTIVIDADES_PBMI>(),
                ValidationFiles = new List<ActividadPBMIValidationFile>()
            };
            var datos = new List<PRONOSTICO>();
            var validation = new List<ActividadPBMIValidationFile>();

            ActividadIPBMIValidacion = await ProcesarActividades(chkSipom, tipoPrograma, permisos,
                            programar, numAniosMulti, programaFinanciero,
                            filtroActivo, filtroSubdireccion, filtroInstalacion, filtroAnio, filtroPot, filtroGrupo, filtroTipoEquipo);


            return ActividadIPBMIValidacion;
        }

        private async Task<ActividadPBMIValidation> ProcesarXLSReal(Stream fileStream, bool chkSipom, int tipoPrograma,
            List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero,
            int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            var ActividadPBMIValidacion = new ActividadPBMIValidation();
            var datos = new List<ACTIVIDADES_PBMI>();
            var validation = new List<ActividadPBMIValidationFile>();

            //Obtener listado de catalogos
            var listCatActivoProduccion = await getCatActivoProduccion(filtroActivo);
            var listCatInstalacion = await getCatInstalacionByIdActivo(filtroActivo);
            var listGrupoInstalacion = await getCatGrupoInstalacion();
            var listCatEquipo = await getCatEquipo(filtroActivo);
            var listCatTipoEquipo = await getCatTiposEquipo();
            var listCatTiposMmto = await getTipoMmto();
            var listCatEspecialidadMmto = await getCatEspecialidadMmto();
            var listCatClaActividades = await getCatClasificacionesActividades();
            var listTipoAnomalia = await getCatTiposAnomalias();
            var listCatSubActividades = await getCatSubclasificacionActividades();
            var listCatActividadPrincipal = await getCatActividad();
            var listCatSubActividad = await getCatSubActividad();
            var listCatPrograma = await getCatPrograma();
            var listResponsableActividad = await getCatResponsableAct();
            var listResponsableContrato = await getCatResponsableCon();
            var listCatInstalacionK = await getCatInstalacionK();
            var listCatActividadGAE = await getCatActividadGAE();
            var listCatFrecuencia = await getCatFrecuencia();
            var listCatContratos = await getCatContratos();
            // Obtener busqueda personalizada 
            var nomenclaturaMax = await getMaxNomenclatura(filtroAnio, filtroActivo);
            var listPBMI = await getActividadesPBMIbyActivo(filtroActivo);
            var addPDMI = new List<ACTIVIDADES_PBMI>();

            // EPPlus 8+: Forzar la carga de la licencia NonCommercial desde archivo
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                //En el primer error que encuentre hacemos el break
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;
                // row = debe de ser icual a la columa que comienza a leer, comienza en la columna 15
                for (int row = 15; row <= rowCount; row++)
                {
                    var dataPBMI = new ACTIVIDADES_PBMI();

                    try
                    {
                        // Autorización incial siempre en 0
                        dataPBMI.autorizacion = 0;
                        // Se obtienen del combo principal
                        dataPBMI.anioEjecucion = filtroAnio;
                        // Se obtiene del filtro POT
                        dataPBMI.idPot = filtroPot;
                        dataPBMI.descripcionPot = ParseHelper.ParsePot(filtroPot);

                        //Obter catalogo activo produccion
                        var catActivoProduccion = listCatActivoProduccion.Where(f => f.IdActivoProduccion == filtroActivo).FirstOrDefault();
                        if (null != catActivoProduccion)
                        {

                            // Obtener catalogo tipo equipo
                            dataPBMI.descripcionTipoEquipo = worksheet.Cells[row, 10].Text;
                            string siglasEquipo = "";
                            var catTipoEquipo = listCatTipoEquipo.Where(f => f.DescripcionTipoEquipo == dataPBMI.descripcionTipoEquipo).FirstOrDefault();
                            if (null != catTipoEquipo)
                            {

                                if (filtroTipoEquipo == catTipoEquipo.IdTipoEquipo)
                                {
                                    dataPBMI.idTipoEquipo = catTipoEquipo!.IdTipoEquipo;
                                    siglasEquipo = catTipoEquipo.CodigoTipoEquipo!;
                                }
                                else
                                {
                                    ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                    {
                                        Registro = row,
                                        Campo = "Catalogo Tipo Equipo",
                                        Activo = dataPBMI.DescripcionActivo,
                                        Region = catActivoProduccion.SubdireccionId.ToString(),
                                        ANIO = dataPBMI.anioEjecucion.ToString()!,
                                        Frecuencia = dataPBMI.frecuenciaDescGAM,
                                        Mensaje = "Este tipo de equipo no concuerda con el seleccionado " + dataPBMI.descripcionTipoEquipo + " dentro del activo " + dataPBMI.DescripcionActivo
                                    };

                                    validation.Add(dataError);
                                }
                            }
                            else
                            {
                                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                {
                                    Registro = row,
                                    Campo = "Catalogo Tipo Equipo",
                                    Activo = dataPBMI.DescripcionActivo,
                                    Region = catActivoProduccion.SubdireccionId.ToString(),
                                    ANIO = dataPBMI.anioEjecucion.ToString()!,
                                    Frecuencia = dataPBMI.frecuenciaDescGAM,
                                    Mensaje = "Este tipo de equipo no se encuentra en la base de datos " + dataPBMI.descripcionTipoEquipo + " dentro del activo " + dataPBMI.DescripcionActivo
                                };

                                validation.Add(dataError);
                            }

                            /*
                             * Se debe de validar si la seleccion es instalacion o docto, si es instalacion la nomenclatura de adjunta al tipo de equipo 
                             * EJMPLO:
                             * APBJDIN - Dinamico
                             * APBJEST - Estatico
                             * APBJELC - Electrico
                             * En caso contrario, de ser ducto se debe adjuntar la nomenclatura DUC
                             * APBJDUC -
                             */

                            string grupoCSU = (filtroGrupo == 1) ? siglasEquipo : "DUC";
                            /* 
                             * Obtencion de la nomenclatura
                             * La nomenclatura se obtiene buscando el numero mayor de la combinacion de activo y año 
                             * #1 si la nomenclatura es null o vacaio se debe crear una nueva
                             * Ejmplo: APBJ2025-0001 (clave activo,año,-,4 digitos)
                             * 
                             */
                            string nomenclaturaCSU = catActivoProduccion!.Clave + grupoCSU + dataPBMI.anioEjecucion + "-";
                            if (string.IsNullOrEmpty(nomenclaturaMax))
                            {
                                //Si no existe nomenclatura se comienza el conteo en 0
                                //APBJ2025 - 0001
                                nomenclaturaCSU = nomenclaturaCSU + string.Format("{0:D4}", 1);
                                nomenclaturaMax = new string(nomenclaturaCSU);
                            }
                            else
                            {
                                // Obtiene el ultimo consecutivo
                                // APBJDUC2025-0001 
                                // APBJDIN2025-0002
                                string lastCount = nomenclaturaMax.Split('-').ElementAt(1);
                                // parseamos a int para el siguiente consegutivo
                                int nextCount = int.Parse(lastCount) + 1;
                                nomenclaturaCSU = nomenclaturaCSU + string.Format("{0:D4}", nextCount);
                                nomenclaturaMax = new string(nomenclaturaCSU);
                            }

                            dataPBMI.nomenclaturaCSU = nomenclaturaCSU;
                            dataPBMI.idActivoProduccion = catActivoProduccion!.IdActivoProduccion;
                            dataPBMI.claveActivo = catActivoProduccion!.Clave;
                            dataPBMI.DescripcionActivo = catActivoProduccion!.DescripcionActivo;
                            dataPBMI.idSubdireccion = catActivoProduccion!.SubdireccionId;
                        }

                        if (filtroGrupo == 2)
                        {
                            //Obter catalogo de ductos por ser tipo filtro #1
                            dataPBMI.descripcionInstalacionSAP = worksheet.Cells[row, 3].Text;
                            var catInstalacion = listCatInstalacion.Where(f => f.DescripcionInstalacionSAP == dataPBMI.descripcionInstalacionSAP).FirstOrDefault();
                            if (null != catInstalacion)
                            {
                                dataPBMI.descripcionInstalacionSAP = catInstalacion!.DescripcionInstalacionSAP;
                                // La instalacion UT ahora se toma del filtroInstalacion
                                // anteriormente era worksheet.Cells[row, 3].Text;
                                dataPBMI.idInstalacionUT = catInstalacion.IdInstalacionUT;
                                dataPBMI.idInstalacion = catInstalacion.IdInstalacion;
                                var grupoInstalacion = listGrupoInstalacion.Where(f => f.idGrupoInstalacionEquipo == catInstalacion.IdGrupoInstalacion).FirstOrDefault();
                                dataPBMI.idGrupoInstalacion = catInstalacion.IdGrupoInstalacion;
                               // dataPBMI.descripcionGrupoInstalacion = grupoInstalacion!.descripcionGrupoInstalacionEquipo;
                            }
                            else
                            {

                                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                {
                                    Registro = row,
                                    Campo = "Catalogo Ductos",
                                    Activo = dataPBMI.DescripcionActivo,
                                    Region = catActivoProduccion.SubdireccionId.ToString(),
                                    ANIO = dataPBMI.anioEjecucion.ToString()!,
                                    Frecuencia = "Aun no se obtiene la frecuencia",
                                    Mensaje = "Este ducto no se encuentra en la Base de datos " + dataPBMI.descripcionInstalacionSAP + " dentro del activo " + dataPBMI.DescripcionActivo
                                };

                                validation.Add(dataError);
                            }
                        }
                        else
                        {
                            //Obter catalogo instalacion
                            var catInstalacion = listCatInstalacion.Where(f => f.IdInstalacion == filtroInstalacion).FirstOrDefault();
                            if (null != catInstalacion)
                            {
                                dataPBMI.descripcionInstalacionSAP = catInstalacion!.DescripcionInstalacionSAP;
                                // La instalacion UT ahora se toma del filtroInstalacion
                                // anteriormente era worksheet.Cells[row, 3].Text;
                                dataPBMI.idInstalacionUT = catInstalacion.IdInstalacionUT;
                                dataPBMI.idInstalacion = catInstalacion.IdInstalacion;
                                var grupoInstalacion = listGrupoInstalacion.Where(f => f.idGrupoInstalacionEquipo == catInstalacion.IdGrupoInstalacion).FirstOrDefault();
                                dataPBMI.idGrupoInstalacion = catInstalacion.IdGrupoInstalacion;
                              //  dataPBMI.descripcionGrupoInstalacion = grupoInstalacion!.descripcionGrupoInstalacionEquipo;
                            }
                            else
                            {

                                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                {
                                    Registro = row,
                                    Campo = "Catalogo Instalación",
                                    Activo = dataPBMI.DescripcionActivo,
                                    Region = catActivoProduccion.SubdireccionId.ToString(),
                                    ANIO = dataPBMI.anioEjecucion.ToString()!,
                                    Frecuencia = "Aun no se obtiene la frecuencia",
                                    Mensaje = "Esta instalación no se encuentra en la Base de datos " + dataPBMI.idInstalacionUT + " dentro del activo " + dataPBMI.DescripcionActivo
                                };

                                validation.Add(dataError);
                            }
                        }

                        // Obtener catalogo de frecuencias
                        dataPBMI.frecuenciaDescGAM = worksheet.Cells[row, 33].Text;
                        var catFrecuenia = listCatFrecuencia.Where(f => f.FrecuenciaDescGAM == dataPBMI.frecuenciaDescGAM).FirstOrDefault();
                        if (null != catFrecuenia)
                        {
                            dataPBMI.idFrecuencia = catFrecuenia!.IdFrecuencia;
                            dataPBMI.tipoFrecuencia = catFrecuenia.TipoFrecuencia;
                            dataPBMI.prioridadFrecuencia = catFrecuenia.Prioridad;
                            dataPBMI.valorFrecuencia = double.Parse(catFrecuenia.FrecuenciaDecimal.ToString());
                        }
                        else
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Frecuencias",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = "Aun no se obtiene la frecuencia",
                                Mensaje = "Esta frecuencia no se encuentra en la Base de Datos " + dataPBMI.frecuenciaDescGAM
                            };

                            validation.Add(dataError);
                        }

                        //Obtener catalogo equipos
                        dataPBMI.numeroSAPEquipo = worksheet.Cells[row, 4].Text;
                        dataPBMI.tagEquipo = worksheet.Cells[row, 6].Text;
                        var catEquipo = listCatEquipo.Where(
                            f => f.NumeroSAPEquipo == dataPBMI.numeroSAPEquipo
                            || f.TagEquipo == dataPBMI.tagEquipo).FirstOrDefault();

                        if (null != catEquipo)
                        {
                            dataPBMI.idEquipo = catEquipo!.IdEquipo;
                            dataPBMI.descripcionEquipo = catEquipo!.DescripcionEquipo;
                            dataPBMI.condicionOperativa = catEquipo!.CondicionOperativa;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Equipos",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este equipo no se encuentra en la Base de datos " + dataPBMI.tagEquipo + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo SAP inferior (No tiene catalogo OFICIALMENTE)
                        dataPBMI.numeroSAPinferior = worksheet.Cells[row, 8].Text;
                        dataPBMI.descripcionEquipoInferior = worksheet.Cells[row, 9].Text;

                        // Obtener catalogo tipo mantenimiento
                        dataPBMI.descripcionTipoMantenimiento = worksheet.Cells[row, 11].Text;
                        var catTipoMmto = listCatTiposMmto.Where(f => f.DescripcionTipoMantenimiento == dataPBMI.descripcionTipoMantenimiento).FirstOrDefault();
                        if (null != catTipoMmto)
                        {
                            dataPBMI.idTipoMantenimiento = catTipoMmto!.IdTipoMantenimiento;

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Tipo Mantenimiento",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de mantenimiento no se encuentra en la Base de datos " + dataPBMI.descripcionTipoMantenimiento + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo especialidad mantenimiento
                        dataPBMI.descripcionEspecialidad = worksheet.Cells[row, 12].Text;
                        var catEspecialidadMmto = listCatEspecialidadMmto.Where(f => f.DescripcionEspecialidad == dataPBMI.descripcionEspecialidad).FirstOrDefault();
                        if (null != catEspecialidadMmto)
                        {
                            dataPBMI.idEspecialidad = catEspecialidadMmto!.IdEspecialidad;

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Especialidad del Mantenimiento",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de especialidad del mantenimiento no se encuentra en la Base de datos " + dataPBMI.descripcionEspecialidad + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo Plan SAP (No tiene catalogo OFICIALMENTE)
                        dataPBMI.planSAP = worksheet.Cells[row, 13].Text;

                        // Obtener catalogo tipo anomalia
                        try
                        {

                     
                        dataPBMI.descripcionTipoAnomaria = worksheet.Cells[row, 15].Text;
                        var catTipoAnomalia = listTipoAnomalia.Where(f => f.descripcionTiposAnomalias == dataPBMI.descripcionTipoAnomaria).FirstOrDefault();
                        if (null != catTipoAnomalia)
                        {
                            dataPBMI.idTipoAnomalia = catTipoAnomalia.idTipoAnomalia;
                        }
                        }
                        catch (Exception ex)
                        {

                        }
                        // Obtener catalogo clasificacion actividad
                        dataPBMI.descripcionClasificacionActividad = worksheet.Cells[row, 14].Text;
                        var catClaActividad = listCatClaActividades.Where(f => f.descripcionClasificacionActividad == dataPBMI.descripcionClasificacionActividad).FirstOrDefault();
                        if (null != catClaActividad)
                        {
                            dataPBMI.idClasificacionActividad = catClaActividad.idClasificacionActividad;

                            if (catClaActividad.tieneAnomalia == 1)
                            {
                                //if (catTipoAnomalia.idClasificacionActividad != dataPBMI.idClasificacionActividad)
                                //{
                                //    ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                //    {
                                //        Registro = row,
                                //        Campo = "Catalogo Tipo Anomalia",
                                //        Activo = dataPBMI.DescripcionActivo,
                                //        Region = catActivoProduccion.SubdireccionId.ToString(),
                                //        ANIO = dataPBMI.anioEjecucion.ToString()!,
                                //        Frecuencia = dataPBMI.frecuenciaDescGAM,
                                //        Mensaje = "Este tipo de anomalia no corresponde a la clasificacion de la actividad " + dataPBMI.descripcionTipoAnomaria
                                //    };

                                //    validation.Add(dataError);

                                //}
                            }

                        }
                        else
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Tipo Clasificacion Acitividad",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de clasificacion no se encuentra en la Base de datos" + dataPBMI.descripcionClasificacionActividad
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo subclasificacion actividad
                        dataPBMI.descripcionSubclasificacionActividad = worksheet.Cells[row, 16].Text;
                        var catSubActividades = listCatSubActividades.Where(f => f.descripcionSubclasificacionActividad == dataPBMI.descripcionSubclasificacionActividad).FirstOrDefault();
                        if (catSubActividades != null)
                        {
                            dataPBMI.idSubclasificacionActividad = catSubActividades.idSubClasificacionActividad;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Subclasificacion Actividades",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de subclasifiacion de actividades no se encuentra en la Base de datos " + dataPBMI.descripcionSubclasificacionActividad + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        dataPBMI.colorCriticicad = worksheet.Cells[row, 17].Text;
                        dataPBMI.actividadMeta = worksheet.Cells[row, 18].Text;
                        dataPBMI.supervisorActividad = worksheet.Cells[row, 19].Text;

                        // Obtener catalogo de actividad principal
                        dataPBMI.descripcionActividadPrincipal = worksheet.Cells[row, 20].Text;
                        var catActividadPrincipal = listCatActividadPrincipal.Where(f => f.DescripcionActividadPrincipal == dataPBMI.descripcionActividadPrincipal).FirstOrDefault();
                        if (null != catActividadPrincipal)
                        {
                            dataPBMI.idActividadPrincipal = catActividadPrincipal.IdActividadPrincipal;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Actividades Pricnipales",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de actividad principal no se encuentra en la Base de datos " + dataPBMI.descripcionActividadPrincipal + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de SUBACTIVIDADES 
                        dataPBMI.descripcionSubActividad = worksheet.Cells[row, 21].Text;
                        var catSubActividad = listCatSubActividad.Where(f => f.DescripcionSubactividad == dataPBMI.descripcionSubActividad).FirstOrDefault();
                        if (null != catSubActividad)
                        {
                            dataPBMI.idSubactividad = catSubActividad!.IdSubactividad;

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo Subactividad de Mantenimiento",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo de subactividad no se encuentra en la Base de datos " + dataPBMI.descripcionSubActividad + " dentro del activo " + dataPBMI.DescripcionActivo
                            };

                            validation.Add(dataError);
                        }

                        // Obtener descripcion ampliada no se valida (OFICIALMENTE)
                        dataPBMI.descripcionAmpliada = worksheet.Cells[row, 22].Text;

                        // Obtener catalogo de programas
                        dataPBMI.clavePrograma = worksheet.Cells[row, 23].Text;
                        var catPrograma = listCatPrograma.Where(f => f.ClavePrograma == dataPBMI.clavePrograma).FirstOrDefault();
                        if (null != catPrograma)
                        {
                            dataPBMI.idPrograma = catPrograma!.IdPrograma;

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Programas",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este tipo programa no se encuentra en la Base de datos " + dataPBMI.clavePrograma
                            };

                            validation.Add(dataError);
                        }

                        // Obtener programa presupuestario no se valida (OFICIALMENTE)
                        dataPBMI.programaPresupuestario = worksheet.Cells[row, 24].Text;

                        // Obtener catalogo de responsable actividad
                        dataPBMI.descripcionResponsableActividad = worksheet.Cells[row, 25].Text;
                        var catResponsableAct = listResponsableActividad.Where(f => f.DescripcionResponsableActividad == dataPBMI.descripcionResponsableActividad).FirstOrDefault();
                        //TODO: Falta agregar ID responsable actividad
                        if (null != catResponsableAct)
                        {

                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Responsables",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Este responsable no se encuentra en la Base de datos " + dataPBMI.descripcionResponsableActividad
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de responsable contrato
                        dataPBMI.DescripcionResponsableContrato = worksheet.Cells[row, 26].Text;
                        var catResponsableCon = listResponsableContrato.Where(f => f.DescripcionResponsableContrato == dataPBMI.DescripcionResponsableContrato).FirstOrDefault();
                        if (null != catResponsableCon)
                        {
                            dataPBMI.idResponsableContrato = catResponsableCon!.IdResponsableContrato;
                        }

                        // Obtener catalogo de instalacion K
                        dataPBMI.descripcionInstalacionK = worksheet.Cells[row, 27].Text;
                        var catInstalacionK = listCatInstalacionK.Where(f => f.DescripcionInstalacionK == dataPBMI.descripcionInstalacionK).FirstOrDefault();
                        if (null != catInstalacionK)
                        {
                            dataPBMI.idInstralacionK = catInstalacionK!.IdInstalacionK;
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Instalacion K",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Esta instalacion k no se encuentra en la Base de datos " + dataPBMI.descripcionInstalacionK
                            };

                            validation.Add(dataError);
                        }

                        // Obtener catalogo de actividad GAE
                        dataPBMI.descripcionActividadGAE = worksheet.Cells[row, 28].Text;
                        var catActividaadGAE = listCatActividadGAE.Where(f => f.DescripcionActividadGAE == dataPBMI.descripcionActividadGAE).FirstOrDefault();
                        if (null != catActividaadGAE)
                        {
                            //TODO: MODIFICAR A INT
                            dataPBMI.idActividadGAE = catActividaadGAE!.IdActividadGAE.ToString();
                        }
                        else
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Catalogo de Actividad GAE",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Esta actividad GAE no se encuentra en la Base de datos " + dataPBMI.descripcionActividadGAE
                            };

                            validation.Add(dataError);
                        }

                        // No se validan horas hombre
                        dataPBMI.horasHombreActividad = ParseHelper.ParseInt(worksheet.Cells[row, 29].Text);
                        if (dataPBMI.horasHombreActividad <= 0)
                        {

                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Horas Hombre Actividad",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "Las horas no son validas"
                            };

                            validation.Add(dataError);
                        }

                        var fechaUltimoMmto = ParseHelper.ParseDate(worksheet.Cells[row, 30].Text)!;
                        if (null != fechaUltimoMmto)
                        {
                            dataPBMI.fechaUltimoMantenimientoRealizado = DateOnly.FromDateTime(fechaUltimoMmto.Value);

                        }


                        var fechaInicio = ParseHelper.ParseDate(worksheet.Cells[row, 31].Text)!;
                        if (null != fechaInicio)
                        {
                            dataPBMI.fechaInicioActividadReal = DateOnly.FromDateTime(fechaInicio.Value);
                        }
                        else
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Fecha de inicio",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "No es una fecha valida " + fechaInicio
                            };

                            validation.Add(dataError);
                        }

                        var fechaTermino = ParseHelper.ParseDate(worksheet.Cells[row, 32].Text)!;
                        if (null != fechaTermino)
                        {
                            dataPBMI.fechaTerminoActividad = DateOnly.FromDateTime(fechaTermino.Value);
                        }

                        // Obtener catalogo de contratos
                        //Si tiene numero de contrato validar exista en el catalogo, si no es de pemex
                        dataPBMI.numeroContrato = worksheet.Cells[row, 34].Text;
                        var catContratos = listCatContratos.Where(f => f.NumeroContrato == dataPBMI.numeroContrato).FirstOrDefault();
                        if (null != catContratos)
                        {
                            dataPBMI.idContrato = catContratos!.IdContrato;
                            dataPBMI.fechaTerminoContractual = catContratos.FechaTerminoContractual;
                            dataPBMI.idEstatusContrato = catContratos.IdEstatusContrato;
                            dataPBMI.estatusContrato = catContratos.IdEstatusContratoNavigation!.EstatusContrato;
                        }


                        dataPBMI.numeroIniciativa = worksheet.Cells[row, 37].Text;
                        dataPBMI.descripcionFaseObra = worksheet.Cells[row, 39].Text;
                        dataPBMI.tipoObra = worksheet.Cells[row, 40].Text;
                        dataPBMI.intervencionPozo = worksheet.Cells[row, 41].Text;

                        // Captura de costos
                        dataPBMI.costoUnidatioActividad = ParseHelper.ParseDecimal(worksheet.Cells[row, 42].Text);

                        if (dataPBMI.costoUnidatioActividad == 0)
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Costo unitario de la obra",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "El costo unitario de la obra debe de ser mayor a $ " + dataPBMI.costoUnidatioActividad
                            };

                            validation.Add(dataError);
                        }

                        dataPBMI.costoMaterialesRefacciones = ParseHelper.ParseDecimal(worksheet.Cells[row, 43].Text);
                        dataPBMI.costosMaterialesHerramientas = ParseHelper.ParseDecimal(worksheet.Cells[row, 44].Text);
                        dataPBMI.costosMaterialesEquipos = ParseHelper.ParseDecimal(worksheet.Cells[row, 45].Text);
                        dataPBMI.costosMateriaesOtos = ParseHelper.ParseDecimal(worksheet.Cells[row, 46].Text);
                        dataPBMI.costosEjecucionAdministracion = ParseHelper.ParseDecimal(worksheet.Cells[row, 47].Text);
                        dataPBMI.costosEjecucionContratos = ParseHelper.ParseDecimal(worksheet.Cells[row, 48].Text);
                        dataPBMI.costosEjecucionOtros = ParseHelper.ParseDecimal(worksheet.Cells[row, 49].Text);
                        dataPBMI.costosIndirectos = ParseHelper.ParseDecimal(worksheet.Cells[row, 50].Text);
                        dataPBMI.costosTotalMX = ParseHelper.ParseDecimal(worksheet.Cells[row, 51].Text);

                        // Validar si tiene contrato, si no tiene contrato el precio es precio adm osea pemex
                        dataPBMI.precioUnitAdm = (null != dataPBMI.idContrato) ? 0.0 : dataPBMI.costosTotalMX;
                        dataPBMI.precioUnitTer = (null != dataPBMI.idContrato) ? dataPBMI.costosTotalMX : 0.0;

                        // Valores de unidad y volumen
                        dataPBMI.claveUnidad = worksheet.Cells[row, 52].Text;
                        dataPBMI.volumenUnidad = ParseHelper.ParseDecimal(worksheet.Cells[row, 53].Text);

                        dataPBMI.FIS_ENE_VOL_PROG = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 54].Text) : 0;
                        dataPBMI.FIS_ENE_VOL_REAL = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 54].Text) : 0;
                        dataPBMI.FIS_FEB_VOL_PROG = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 55].Text) : 0;
                        dataPBMI.FIS_FEB_VOL_REAL = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 55].Text) : 0;
                        dataPBMI.FIS_MAR_VOL_PROG = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 56].Text) : 0;
                        dataPBMI.FIS_MAR_VOL_REAL = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 56].Text) : 0;
                        dataPBMI.FIS_ABR_VOL_PROG = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 57].Text) : 0;
                        dataPBMI.FIS_ABR_VOL_REAL = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 57].Text) : 0;
                        dataPBMI.FIS_MAY_VOL_PROG = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 58].Text) : 0;
                        dataPBMI.FIS_MAY_VOL_REAL = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 58].Text) : 0;
                        dataPBMI.FIS_JUN_VOL_PROG = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 59].Text) : 0;
                        dataPBMI.FIS_JUN_VOL_REAL = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 59].Text) : 0;
                        dataPBMI.FIS_JUL_VOL_PROG = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 60].Text) : 0;
                        dataPBMI.FIS_JUL_VOL_REAL = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 60].Text) : 0;
                        dataPBMI.FIS_AGO_VOL_PROG = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 61].Text) : 0;
                        dataPBMI.FIS_AGO_VOL_REAL = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 61].Text) : 0;
                        dataPBMI.FIS_SEP_VOL_PROG = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 62].Text) : 0;
                        dataPBMI.FIS_SEP_VOL_REAL = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 62].Text) : 0;
                        dataPBMI.FIS_OCT_VOL_PROG = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 63].Text) : 0;
                        dataPBMI.FIS_OCT_VOL_REAL = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 63].Text) : 0;
                        dataPBMI.FIS_NOV_VOL_PROG = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 64].Text) : 0;
                        dataPBMI.FIS_NOV_VOL_REAL = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 64].Text) : 0;
                        dataPBMI.FIS_DIC_VOL_PROG = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 65].Text) : 0;
                        dataPBMI.FIS_DIC_VOL_REAL = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 65].Text) : 0;


                        dataPBMI.FIS_ENE_PROG = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 66].Text) : 0;
                        dataPBMI.FIS_ENE_REAL = permisos.Contains("Ene") ? ParseHelper.ParseInt(worksheet.Cells[row, 66].Text) : 0;
                        dataPBMI.FIS_FEB_PROG = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 67].Text) : 0;
                        dataPBMI.FIS_FEB_REAL = permisos.Contains("Feb") ? ParseHelper.ParseInt(worksheet.Cells[row, 67].Text) : 0;
                        dataPBMI.FIS_MAR_PROG = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 68].Text) : 0;
                        dataPBMI.FIS_MAR_REAL = permisos.Contains("Mar") ? ParseHelper.ParseInt(worksheet.Cells[row, 68].Text) : 0;
                        dataPBMI.FIS_ABR_PROG = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 69].Text) : 0;
                        dataPBMI.FIS_ABR_REAL = permisos.Contains("Abr") ? ParseHelper.ParseInt(worksheet.Cells[row, 69].Text) : 0;
                        dataPBMI.FIS_MAY_PROG = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 70].Text) : 0;
                        dataPBMI.FIS_MAY_REAL = permisos.Contains("May") ? ParseHelper.ParseInt(worksheet.Cells[row, 70].Text) : 0;
                        dataPBMI.FIS_JUN_PROG = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 71].Text) : 0;
                        dataPBMI.FIS_JUN_REAL = permisos.Contains("Jun") ? ParseHelper.ParseInt(worksheet.Cells[row, 71].Text) : 0;
                        dataPBMI.FIS_JUL_PROG = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 72].Text) : 0;
                        dataPBMI.FIS_JUL_REAL = permisos.Contains("Jul") ? ParseHelper.ParseInt(worksheet.Cells[row, 72].Text) : 0;
                        dataPBMI.FIS_AGO_PROG = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 73].Text) : 0;
                        dataPBMI.FIS_AGO_REAL = permisos.Contains("Ago") ? ParseHelper.ParseInt(worksheet.Cells[row, 73].Text) : 0;
                        dataPBMI.FIS_SEP_PROG = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 74].Text) : 0;
                        dataPBMI.FIS_SEP_REAL = permisos.Contains("Sep") ? ParseHelper.ParseInt(worksheet.Cells[row, 74].Text) : 0;
                        dataPBMI.FIS_OCT_PROG = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 75].Text) : 0;
                        dataPBMI.FIS_OCT_REAL = permisos.Contains("Oct") ? ParseHelper.ParseInt(worksheet.Cells[row, 75].Text) : 0;
                        dataPBMI.FIS_NOV_PROG = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 76].Text) : 0;
                        dataPBMI.FIS_NOV_REAL = permisos.Contains("Nov") ? ParseHelper.ParseInt(worksheet.Cells[row, 76].Text) : 0;
                        dataPBMI.FIS_DIC_PROG = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 77].Text) : 0;
                        dataPBMI.FIS_DIC_REAL = permisos.Contains("Dic") ? ParseHelper.ParseInt(worksheet.Cells[row, 77].Text) : 0;
                        //Obtiene todales de FIS 
                        dataPBMI.FIS_TOTAL_PROG = ParseHelper.ParseDecimal(worksheet.Cells[row, 78].Text);
                        dataPBMI.FIS_TOTAL_REAL = ParseHelper.ParseDecimal(worksheet.Cells[row, 78].Text);

                        if (dataPBMI.FIS_TOTAL_PROG == 0)
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Cantidades anuales de mantenimiento",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "No existe una cantidad anual establecida de mantnimiento " + dataPBMI.FIS_TOTAL_PROG
                            };

                            validation.Add(dataError);
                        }

                        dataPBMI.FIN_ENE_PROG = permisos.Contains("Ene") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 79].Text) : 0;
                        dataPBMI.FIN_ENE_REAL = permisos.Contains("Ene") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 79].Text) : 0;
                        dataPBMI.FIN_FEB_PROG = permisos.Contains("Feb") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 80].Text) : 0;
                        dataPBMI.FIN_FEB_REAL = permisos.Contains("Feb") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 80].Text) : 0;
                        dataPBMI.FIN_MAR_PROG = permisos.Contains("Mar") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 81].Text) : 0;
                        dataPBMI.FIN_MAR_REAL = permisos.Contains("Mar") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 81].Text) : 0;
                        dataPBMI.FIN_ABR_PROG = permisos.Contains("Abr") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 82].Text) : 0;
                        dataPBMI.FIN_ABR_REAL = permisos.Contains("Abr") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 82].Text) : 0;
                        dataPBMI.FIN_MAY_PROG = permisos.Contains("May") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 83].Text) : 0;
                        dataPBMI.FIN_MAY_REAL = permisos.Contains("May") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 83].Text) : 0;
                        dataPBMI.FIN_JUN_PROG = permisos.Contains("Jun") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 84].Text) : 0;
                        dataPBMI.FIN_JUN_REAL = permisos.Contains("Jun") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 84].Text) : 0;
                        dataPBMI.FIN_JUL_PROG = permisos.Contains("Jul") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 85].Text) : 0;
                        dataPBMI.FIN_JUL_REAL = permisos.Contains("Jul") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 85].Text) : 0;
                        dataPBMI.FIN_AGO_PROG = permisos.Contains("Ago") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 86].Text) : 0;
                        dataPBMI.FIN_AGO_REAL = permisos.Contains("Ago") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 86].Text) : 0;
                        dataPBMI.FIN_SEP_PROG = permisos.Contains("Sep") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 87].Text) : 0;
                        dataPBMI.FIN_SEP_REAL = permisos.Contains("Sep") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 87].Text) : 0;
                        dataPBMI.FIN_OCT_PROG = permisos.Contains("Oct") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 88].Text) : 0;
                        dataPBMI.FIN_OCT_REAL = permisos.Contains("Oct") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 88].Text) : 0;
                        dataPBMI.FIN_NOV_PROG = permisos.Contains("Nov") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 89].Text) : 0;
                        dataPBMI.FIN_NOV_REAL = permisos.Contains("Nov") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 89].Text) : 0;
                        dataPBMI.FIN_DIC_PROG = permisos.Contains("Dic") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 90].Text) : 0;
                        dataPBMI.FIN_DIC_REAL = permisos.Contains("Dic") ? ParseHelper.ParseDecimal(worksheet.Cells[row, 90].Text) : 0;
                        //Obtiene todales de FIN 
                        dataPBMI.FIN_TOTAL_PROG = ParseHelper.ParseDecimal(worksheet.Cells[row, 91].Text);
                        dataPBMI.FIN_TOTAL_REAL = ParseHelper.ParseDecimal(worksheet.Cells[row, 91].Text);

                        if (dataPBMI.FIN_TOTAL_PROG == 0)
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Costo Total de la tarea al año",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "No existe una cantidad anual establecida de mantnimiento " + dataPBMI.FIN_TOTAL_PROG
                            };

                            validation.Add(dataError);
                        }

                        dataPBMI.DescripcionResponsableContratoAdecuado = worksheet.Cells[row, 92].Text;
                        dataPBMI.numeroContratoAdecuado = worksheet.Cells[row, 93].Text;
                        dataPBMI.estatusContratoAdecuado = worksheet.Cells[row, 94].Text;
                        //dataPBMI.fechaTerminoContractualAdecuado = worksheet.Cells[row, 85].Text;
                        dataPBMI.numeroIniciativaAdecuado = worksheet.Cells[row, 94].Text;
                        dataPBMI.costoUnidatioActividadAdecuado = ParseHelper.ParseDecimal(worksheet.Cells[row, 99].Text);

                        var existenciaPBMI = listPBMI.Where(
                            f => f.idActividadPrincipal == dataPBMI.idActividadPrincipal
                                && f.idSubactividad == dataPBMI.idSubactividad
                                && f.idEquipo == dataPBMI.idEquipo
                                && f.idInstalacionUT == dataPBMI.idInstalacionUT
                                && f.idFrecuencia == dataPBMI.idFrecuencia
                                && f.anioEjecucion == dataPBMI.anioEjecucion
                            ).FirstOrDefault();

                        if (null != existenciaPBMI)
                        {
                            ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                            {
                                Registro = row,
                                Campo = "Registro de Actividad PBMI REPETIDO",
                                Activo = dataPBMI.DescripcionActivo,
                                Region = catActivoProduccion.SubdireccionId.ToString(),
                                ANIO = dataPBMI.anioEjecucion.ToString()!,
                                Frecuencia = dataPBMI.frecuenciaDescGAM,
                                Mensaje = "No es posible registrar la actividad, ya existe la combinacion en la BD, "
                                    + dataPBMI.DescripcionActivo + " " + dataPBMI.descripcionActividadPrincipal
                                    + " " + dataPBMI.descripcionInstalacionSAP + " " + dataPBMI.descripcionEquipo
                                    + " " + dataPBMI.frecuenciaDescGAM
                            };

                            validation.Add(dataError);
                        }
                        else
                        {
                            var validarRegistros = addPDMI.Where(
                            f => f.idActividadPrincipal == dataPBMI.idActividadPrincipal
                                && f.idSubactividad == dataPBMI.idSubactividad
                                && f.idEquipo == dataPBMI.idEquipo
                                && f.idInstalacionUT == dataPBMI.idInstalacionUT
                                && f.idFrecuencia == dataPBMI.idFrecuencia
                            ).FirstOrDefault();

                            if (null != validarRegistros)
                            {
                                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                {
                                    Registro = row,
                                    Campo = "Registro de Actividad PBMI REPETIDO",
                                    Activo = dataPBMI.DescripcionActivo,
                                    Region = catActivoProduccion.SubdireccionId.ToString(),
                                    ANIO = dataPBMI.anioEjecucion.ToString()!,
                                    Frecuencia = dataPBMI.frecuenciaDescGAM,
                                    Mensaje = "No es posible registrar la actividad, ya existe la combinacion en la plantilla de excel, "
                                        + dataPBMI.DescripcionActivo + " " + dataPBMI.descripcionActividadPrincipal
                                        + " " + dataPBMI.descripcionInstalacionSAP + " " + dataPBMI.descripcionEquipo
                                        + " " + dataPBMI.frecuenciaDescGAM
                                };

                                validation.Add(dataError);
                            }
                            else
                            {
                                //Busca nuevamente si existe agrupado previo
                                var validaFrecuenciasFinales = addPDMI.Where(
                                    f => f.idActividadPrincipal == dataPBMI.idActividadPrincipal
                                        && f.idSubactividad == dataPBMI.idSubactividad
                                        && f.idEquipo == dataPBMI.idEquipo
                                            && f.idInstalacionUT == dataPBMI.idInstalacionUT
                                ).ToList();

                                bool hayError = false;
                                foreach (var dataFrecuencia in validaFrecuenciasFinales)
                                {
                                    if (dataFrecuencia.tipoFrecuencia != dataPBMI.tipoFrecuencia)
                                    {
                                        ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                                        {
                                            Registro = row,
                                            Campo = "Registro de Actividad Frecuencia Grupo",
                                            Activo = dataPBMI.DescripcionActivo,
                                            Region = catActivoProduccion.SubdireccionId.ToString(),
                                            ANIO = dataPBMI.anioEjecucion.ToString()!,
                                            Frecuencia = dataPBMI.frecuenciaDescGAM,
                                            Mensaje = "No es posible registrar la actividad, ya existe la combinacion en la plantilla de excel, para este grupo de frecuencias, el cual debe de ser unico "
                                                                               + dataPBMI.DescripcionActivo + " " + dataPBMI.descripcionActividadPrincipal
                                                                               + " " + dataPBMI.descripcionInstalacionSAP + " " + dataPBMI.descripcionEquipo
                                                                               + " " + dataPBMI.frecuenciaDescGAM
                                        };

                                        validation.Add(dataError);
                                        break;
                                    }
                                }


                                if (!hayError)
                                {
                                    dataPBMI.masterKey = dataPBMI.claveActivo + dataPBMI.anioEjecucion +
                                  ".AP-" + dataPBMI.idActividadPrincipal +
                                  ".AS-" + dataPBMI.idSubactividad +
                                  ".IN-" + dataPBMI.idInstalacion +
                                  ".EQ-" + dataPBMI.idEquipo +
                                  ".TF-" + dataPBMI.tipoFrecuencia;

                                    addPDMI.Add(dataPBMI);
                                }
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        throw new Exception("Tipo de archivo no soportado");
                    }

                    // Generar hash dinámicamente a partir del objeto actividadInstalacion
                    var setDataRecordEOF = HashHelper.ToDictionaryFromObject(dataPBMI);
                    string hashEOF = HashHelper.GenerateSha256Hash(setDataRecordEOF);
                    if (hashEOF == "07b5a2a6d9c5cc570efffc72c0a20fd7bed2f1108a33d2c67f739c582ae4d06e")
                    {
                        break;
                    }

                    // Generar hash dinámicamente a partir del objeto pronostico
                    var setDataRecord = HashHelper.ToDictionaryFromObject(dataPBMI);
                    string hash = HashHelper.GenerateSha256Hash(setDataRecord);
                    // Si necesitas guardar el hash en el objeto:
                    //actividadInstalacion.HashCompleta = hash;
                    datos.Add(dataPBMI);

                }
                if (validation.Count > 0)
                {
                    ActividadPBMIValidacion.ActividadesPBMI = datos;
                    ActividadPBMIValidacion.ValidationFiles = validation;
                    return await Task.FromResult(ActividadPBMIValidacion);
                }
            }

            ActividadPBMIValidacion.ActividadesPBMI = datos;
            ActividadPBMIValidacion.ValidationFiles = validation;


            return await Task.FromResult(ActividadPBMIValidacion);
        }

        private async Task<ActividadPBMIValidation> ProcesarActividades(bool check, int tipoPrograma,
           List<string> permisos, string programar, int? numAniosMulti, int programaFinanciero,
           int filtroActivo, int filtroSubdireccion, int filtroInstalacion, int filtroAnio, int filtroPot, int filtroGrupo, int filtroTipoEquipo)
        {
            var ActividadPBMIValidacion = new ActividadPBMIValidation();
            var datos = new List<ACTIVIDADES_PBMI>();
            var validation = new List<ActividadPBMIValidationFile>();

            //Obtener listado de catalogos
            var listCatActivoProduccion = await getCatActivoProduccion(filtroActivo);
            var listCatInstalacion = await getCatInstalacionByIdActivo(filtroActivo);
            var listGrupoInstalacion = await getCatGrupoInstalacion();
            var listCatEquipo = await getCatEquipo(filtroActivo);
            var listCatTipoEquipo = await getCatTiposEquipo();
            var listCatTiposMmto = await getTipoMmto();
            var listCatEspecialidadMmto = await getCatEspecialidadMmto();
            var listCatActividadPrincipal = await getCatActividad();
            var listCatSubActividad = await getCatSubActividad();
            var listCatPrograma = await getCatPrograma();
            var listResponsableActividad = await getCatResponsableAct();
            var listResponsableContrato = await getCatResponsableCon();
            var listCatInstalacionK = await getCatInstalacionK();
            var listCatActividadGAE = await getCatActividadGAE();
            var listCatFrecuencia = await getCatFrecuencia();
            var listCatContratos = await getCatContratos();
            // Obtener busqueda personalizada 
            var listPBMI = await getActividadesPBMIbyActivo(filtroActivo);
            var addPDMI = new List<ACTIVIDADES_PBMI>();

            var preListaActividades = listPBMI.Where(x => x.anioEjecucion == filtroAnio
                    && x.idSubdireccion == filtroSubdireccion
                    && x.idInstalacion == filtroInstalacion
                    && x.idPot == filtroPot
                    && x.idGrupoInstalacion == filtroGrupo
                ).ToList();

            if (preListaActividades.Count > 0)
            {
                // Obtener la lista prevalidada
                datos.AddRange(preListaActividades);
            }
            else
            {
                ActividadPBMIValidationFile dataError = new ActividadPBMIValidationFile
                {
                    Registro = 0,
                    Campo = "Busqueda de Actividadades",
                    Activo = listCatActivoProduccion.Where(f => f.IdActivoProduccion == filtroActivo).FirstOrDefault().DescripcionActivo!,
                    Region = "",
                    ANIO = "",
                    Frecuencia = "",
                    Mensaje = "No existe informacion con la combinacion de la busqueda"
                };

                validation.Add(dataError);
            }


            ActividadPBMIValidacion.ActividadesPBMI = datos;
            ActividadPBMIValidacion.ValidationFiles = validation;


            return await Task.FromResult(ActividadPBMIValidacion);
        }

        public async Task<List<CAT_ACTIVO_PRODUCCION>> getCatActivoProduccion(int idActivo)
        {
            return await _context.CAT_ACTIVO_PRODUCCIONs
                .Where(x => x.IdActivoProduccion == idActivo)
                .Select(x => new CAT_ACTIVO_PRODUCCION
                {
                    IdActivoProduccion = x.IdActivoProduccion,
                    Clave = x.Clave,
                    DescripcionActivo = x.DescripcionActivo,
                    SubdireccionId = x.SubdireccionId

                }).ToListAsync();
        }

        public async Task<string?> getMaxNomenclatura(int ejercicio, int activo)
        {
            var result = _context.ACTIVIDADES_PBMIs
                 .OrderByDescending(x => x.nomenclaturaCSU)
                 .Where(x => x.idActivoProduccion == activo
                    && x.anioEjecucion == ejercicio)
                 .FirstOrDefault();
            return result != null ? result.nomenclaturaCSU : null;
        }

        public async Task<List<ACTIVIDADES_PBMI>> getActividadesPBMIbyActivo(int idActivo)
        {
            return await _context.ACTIVIDADES_PBMIs
                .Where(x => x.idActivoProduccion == idActivo)
                .Select(x => new ACTIVIDADES_PBMI
                {
                    idActivoProduccion = x.idActivoProduccion,
                    idEquipo = x.idEquipo,
                    idInstalacionUT = x.idInstalacionUT,
                    idFrecuencia = x.idFrecuencia,
                    idActividadPrincipal = x.idActividadPrincipal,
                    idSubactividad = x.idSubactividad,
                    anioEjecucion = x.anioEjecucion,
                    idPrograma = x.idPrograma,
                    idPot = x.idPot,
                    idGrupoInstalacion = x.idGrupoInstalacion,
                    idSubdireccion = x.idSubdireccion,
                    idInstalacion = x.idInstalacion,
                    nomenclaturaCSU = x.nomenclaturaCSU
                }).ToListAsync();
        }

        public async Task<List<ACTIVIDADES_PBMI>> getActividadesCalculoPBMIByActivo(int idActivo)
        {
            return await _context.ACTIVIDADES_PBMIs
                .Where(x => x.idActivoProduccion == idActivo)
                .Select(x => new ACTIVIDADES_PBMI
                {
                    idActivoProduccion = x.idActivoProduccion,
                    idEquipo = x.idEquipo,
                    idInstalacionUT = x.idInstalacionUT,
                    idFrecuencia = x.idFrecuencia,
                    idActividadPrincipal = x.idActividadPrincipal,
                    idSubactividad = x.idSubactividad,
                    anioEjecucion = x.anioEjecucion,
                    idPrograma = x.idPrograma,
                    idPot = x.idPot,
                    idGrupoInstalacion = x.idGrupoInstalacion,
                    idSubdireccion = x.idSubdireccion,
                    idInstalacion = x.idInstalacion,
                    nomenclaturaCSU = x.nomenclaturaCSU
                }).ToListAsync();
        }

        public async Task<List<ACTIVIDADES_PBMI>> getActividadesPBMIbyCSU(List<string> nomenclaturas)
        {

            return await _context.ACTIVIDADES_PBMIs
                .OrderBy(x => x.masterKey)
                .ThenBy(x => x.prioridadFrecuencia)
                .Where(x => nomenclaturas.Contains(x.nomenclaturaCSU!))
                .Select(x => new ACTIVIDADES_PBMI
                {
                    idActividadPBMI = x.idActividadPBMI,
                    anioEjecucion = x.anioEjecucion,
                    masterKey = x.masterKey,
                    idFrecuencia = x.idFrecuencia,
                    frecuenciaDescGAM = x.frecuenciaDescGAM,
                    tipoFrecuencia = x.tipoFrecuencia,
                    prioridadFrecuencia = x.prioridadFrecuencia,
                    valorFrecuencia = x.valorFrecuencia,
                    fechaInicioActividadReal = x.fechaInicioActividadReal,
                    costosTotalMX = x.costosTotalMX,
                }).ToListAsync();
        }

        public async Task<List<CatInstalacionResponse>> getCatInstalacionByIdActivo(int idActivo)
        {
            return await _context.CAT_INSTALACIONEs
                .Include(x => x.IdActivoNavigation)
                .Where(x => x.IdActivo == idActivo)
                .Select(x => new CatInstalacionResponse
                {
                    IdInstalacion = x.IdInstalacion,
                    IdInstalacionUT = x.IdInstalacionUT,
                    IdActivo = x.IdActivo.Value,
                    NombreActivo = x.IdActivoNavigation.DescripcionActivo,
                    DescripcionInstalacionSAP = x.DescripcionInstalacionSAP,
                    NombreCortoInstalacion = x.NombreCortoInstalacion,
                    Proceso = x.Proceso,
                    TipoInstalacion = x.TipoInstalacion,
                    CondicionOperativa = x.CondicionOperativa,
                    EntidadFederativa = x.EntidadFederativa,
                    Latitud = x.Latitud,
                    Longitud = x.Longitud,
                    QuienAdministra = x.QuienAdministra,
                    UsuarioCreacion = x.UsuarioCreacion,
                    FechaCreacion = x.FechaCreacion,
                    //IdGrupoInstalacion = x.idInstalacionEquipo!.Value
                }).ToListAsync();
        }

        public async Task<List<CAT_GRUPOS_INSTALACIONES_EQUIPO>> getCatGrupoInstalacion()
        {
            return await _context.CAT_GRUPOS_INSTALACIONES_EQUIPOs
                .Select(x => new CAT_GRUPOS_INSTALACIONES_EQUIPO
                {
                    idGrupoInstalacionEquipo = x.idGrupoInstalacionEquipo,
                    descripcionGrupoInstalacionEquipo = x.descripcionGrupoInstalacionEquipo
                }).ToListAsync();
        }

        public async Task<List<EQUIPO>> getCatEquipo(int idActivo)
        {
            return await _context.EQUIPOs
                .Where(x => x.IdActivoProduccion == idActivo)
                .Select(x => new EQUIPO
                {
                    IdInstalacion = x.IdInstalacion,
                    NumeroSAPEquipo = x.NumeroSAPEquipo,
                    DescripcionEquipo = x.DescripcionEquipo,
                    TagEquipo = x.TagEquipo,
                    CondicionOperativa = x.CondicionOperativa,
                    IdEquipo = x.IdEquipo
                }).ToListAsync();
        }

        public async Task<List<CAT_ESPECIALIDAD_MANTENIMIENTO>> getCatEspecialidadMmto()
        {
            return await _context.CAT_ESPECIALIDAD_MANTENIMIENTOs
                .Select(x => new CAT_ESPECIALIDAD_MANTENIMIENTO
                {
                    IdEspecialidad = x.IdEspecialidad,
                    DescripcionEspecialidad = x.DescripcionEspecialidad
                }).ToListAsync();
        }

        public async Task<List<CAT_SUBCLASIFICACIONES_ACTIVIDADE>> getCatSubclasificacionActividades()
        {
            return await _context.CAT_SUBCLASIFICACIONES_ACTIVIDADEs
                .Select(x => new CAT_SUBCLASIFICACIONES_ACTIVIDADE
                {
                    idSubClasificacionActividad = x.idSubClasificacionActividad,
                    descripcionSubclasificacionActividad = x.descripcionSubclasificacionActividad
                }).ToListAsync();
        }

        public async Task<List<CAT_CLASIFICACIONES_ACTIVIDADE>> getCatClasificacionesActividades()
        {
            return await _context.CAT_CLASIFICACIONES_ACTIVIDADEs
                .Select(x => new CAT_CLASIFICACIONES_ACTIVIDADE
                {
                    idClasificacionActividad = x.idClasificacionActividad,
                    descripcionClasificacionActividad = x.descripcionClasificacionActividad,
                    tieneAnomalia = x.tieneAnomalia
                }).ToListAsync();
        }

        public async Task<List<CAT_TIPOS_ANOMALIAS>> getCatTiposAnomalias()
        {
            return await _context.CAT_TIPOS_ANOMALIASes
                .Select(x => new CAT_TIPOS_ANOMALIAS
                {
                    idTipoAnomalia = x.idTipoAnomalia,
                    descripcionTiposAnomalias = x.descripcionTiposAnomalias,
                    idClasificacionActividad = x.idClasificacionActividad
                }).ToListAsync();
        }

        public async Task<List<CAT_ACTIVIDADES_PRINCIPALE>> getCatActividad()
        {
            return await _context.CAT_ACTIVIDADES_PRINCIPALEs
                .Select(x => new CAT_ACTIVIDADES_PRINCIPALE
                {
                    IdActividadPrincipal = x.IdActividadPrincipal,
                    DescripcionActividadPrincipal = x.DescripcionActividadPrincipal
                }).ToListAsync();
        }
        public async Task<List<CAT_SUBACTIVIDADE>> getCatSubActividad()
        {
            return await _context.CAT_SUBACTIVIDADEs
                .Select(x => new CAT_SUBACTIVIDADE
                {
                    IdSubactividad = x.IdSubactividad,
                    DescripcionSubactividad = x.DescripcionSubactividad
                }).ToListAsync();
        }

        public async Task<List<CAT_PROGRAMA>> getCatPrograma()
        {
            return await _context.CAT_PROGRAMAs
                .Select(x => new CAT_PROGRAMA
                {
                    IdPrograma = x.IdPrograma,
                    ClavePrograma = x.ClavePrograma,
                }).ToListAsync();
        }

        public async Task<List<CAT_RESPONSABLE_ACTIVIDAD>> getCatResponsableAct()
        {
            return await _context.CAT_RESPONSABLE_ACTIVIDADs
                .Select(x => new CAT_RESPONSABLE_ACTIVIDAD
                {
                    IdResponsableActividad = x.IdResponsableActividad,
                    DescripcionResponsableActividad = x.DescripcionResponsableActividad
                }).ToListAsync();
        }

        public async Task<List<CAT_RESPONSABLE_CONTRATO>> getCatResponsableCon()
        {
            return await _context.CAT_RESPONSABLE_CONTRATOs
                .Select(x => new CAT_RESPONSABLE_CONTRATO
                {
                    IdResponsableContrato = x.IdResponsableContrato,
                    DescripcionResponsableContrato = x.DescripcionResponsableContrato
                }).ToListAsync();
        }

        public async Task<List<CAT_INSTALACION_K>> getCatInstalacionK()
        {
            return await _context.CAT_INSTALACION_Ks
                .Select(x => new CAT_INSTALACION_K
                {
                    IdInstalacionK = x.IdInstalacionK,
                    DescripcionInstalacionK = x.DescripcionInstalacionK
                }).ToListAsync();
        }

        public async Task<List<CAT_ACTIVIDAD_GAE>> getCatActividadGAE()
        {
            return await _context.CAT_ACTIVIDAD_GAEs
                .Select(x => new CAT_ACTIVIDAD_GAE
                {
                    IdActividadGAE = x.IdActividadGAE,
                    DescripcionActividadGAE = x.DescripcionActividadGAE
                }).ToListAsync();
        }

        public async Task<List<CAT_FRECUENCIum>> getCatFrecuencia()
        {
            return await _context.CAT_FRECUENCIAs
                .Select(x => new CAT_FRECUENCIum
                {
                    IdFrecuencia = x.IdFrecuencia,
                    FrecuenciaDescGAM = x.FrecuenciaDescGAM,
                    TipoFrecuencia = x.TipoFrecuencia,
                    Prioridad = x.Prioridad,
                    FrecuenciaDecimal = x.FrecuenciaDecimal
                }).ToListAsync();
        }

        public async Task<List<CAT_CONTRATO>> getCatContratos()
        {
            return await _context.CAT_CONTRATOs
                .Include(x => x.IdEstatusContratoNavigation)
                .Select(x => new CAT_CONTRATO
                {
                    IdContrato = x.IdContrato,
                    DescripcionContrato = x.DescripcionContrato,
                    FechaTerminoContractual = x.FechaTerminoContractual,
                    IdEstatusContrato = x.IdEstatusContrato,
                }).ToListAsync();
        }

        public async Task<List<CAT_TIPOS_MANTENIMIENTO>> getTipoMmto()
        {
            return await _context.CAT_TIPOS_MANTENIMIENTOs
                .Select(x => new CAT_TIPOS_MANTENIMIENTO
                {
                    IdTipoMantenimiento = x.IdTipoMantenimiento,
                    DescripcionTipoMantenimiento = x.DescripcionTipoMantenimiento
                }).ToListAsync();
        }

        public async Task<List<CAT_TIPOS_EQUIPO>> getCatTiposEquipo()
        {
            return await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new CAT_TIPOS_EQUIPO
                {
                    DescripcionTipoEquipo = x.DescripcionTipoEquipo,
                    CodigoTipoEquipo = x.CodigoTipoEquipo,
                    IdTipoEquipo = x.IdTipoEquipo
                }).ToListAsync();
        }

        public async Task<int?> GetSubdireccion(string value)
        {
            var result = _context.CAT_SUBDIRECCIONs
                 .Where(x => x.DescripcionSubdireccion == value)
                 .FirstOrDefault();
            return result != null ? result.IdSubdireccion : null;
        }

        public byte[] GenerarExcelErrores(List<ActividadPBMIValidationFile> errores)
        {
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add("Errores");
                // Encabezados
                ws.Cells[1, 1].Value = "Registro";
                ws.Cells[1, 2].Value = "Campo";
                ws.Cells[1, 3].Value = "Mensaje";
                int row = 2;
                foreach (var err in errores)
                {
                    ws.Cells[row, 1].Value = err.Registro;
                    ws.Cells[row, 2].Value = err.Campo;
                    ws.Cells[row, 3].Value = err.Mensaje;
                    row++;
                }

                // Estilo del encabezado
                using (var range = ws.Cells[1, 1, 1, 3]) // Fila 1, columnas 1 a 3
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.IndianRed); // Cambia el color aquí
                    range.Style.Font.Color.SetColor(Color.White); // Texto blanco
                }

                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }

        public Task<List<ActividadPBMIValidationFile>> ObtenerErrores(int tipoCargaId, int subdireccionId, int activoId, string anio)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ActividadPBMIResponse>> ConsultarAsync()
        {
            return await _context.ACTIVIDADES_PBMIs
                .OrderByDescending(x => x.idActividadPBMI)
               .Select(x => new ActividadPBMIResponse
               {
                   IdActividadPBMI = x.idActividadPBMI,
                   IdActivoProduccion = x.idActivoProduccion!.Value,
                   DescripcionActivo = x.DescripcionActivo,
                   IdInstalacion = x.idInstalacion!.Value,
                   IdInstalacionUT = x.idInstalacionUT,
                   DescripcionInstalacion = x.descripcionInstalacionSAP,
                   GrupoInstalacion = x.descripcionGrupoInstalacion,
                   AnioEjecucion = x.anioEjecucion!.Value,
                   DescripcionPot = x.descripcionPot,
                   NumeroSAPEquipo = x.numeroSAPEquipo,
                   DescripcionEquipo = x.descripcionEquipo,
                   TagEquipo = x.tagEquipo,
                   CondicionOperativa = x.condicionOperativa,
                   NumeroSAPInferior = x.numeroSAPinferior,
                   DescripcionEquipoInferior = x.descripcionEquipoInferior,
                   IdTipoEquipo = x.idTipoEquipo!.Value,
                   DescripcionTipoEquipo = x.descripcionTipoEquipo,
                   IdTipoMantenimiento = x.idTipoMantenimiento!.Value,
                   DescripcionTipoMantenimiento = x.descripcionTipoMantenimiento,
                   IdEspecialidad = x.idEspecialidad!.Value,
                   DescripcionEspecialidad = x.descripcionEspecialidad,
                   PlanSAP = x.planSAP,
                   IdClasificacionActividad = x.idClasificacionActividad!.Value,
                   DescripcionClasificacionActividad = x.descripcionClasificacionActividad,
                   IdTipoAnomalia = x.idTipoAnomalia,
                   DescripcionTipoAnomalia = x.descripcionTipoAnomaria,
                   IdSubclasificacionActividad = x.idSubclasificacionActividad!.Value,
                   DescripcionSubclasificacionActividad = x.descripcionSubclasificacionActividad,
                   IdActividadPrincipal = x.idActividadPrincipal!.Value,
                   DescripcionActividadPrincipal = x.descripcionActividadPrincipal,
                   IdSubActividad = x.idSubactividad!.Value,
                   DescripcionSubActividad = x.descripcionSubActividad,
                   DescripcionAmpliada = x.descripcionAmpliada,
                   ClavePrograma = x.clavePrograma,
                   DescripcionInstalacionK = x.descripcionInstalacionK,
                   HorasHombreActividad = x.horasHombreActividad,
                   DescripcionActividadGAE = x.descripcionActividadGAE,
                   FechaUltimoMantenimiento = x.fechaUltimoMantenimientoRealizado.ToString(),
                   FrecuenciaDescGam = x.frecuenciaDescGAM,

               }).ToListAsync();
        }
    }
}
