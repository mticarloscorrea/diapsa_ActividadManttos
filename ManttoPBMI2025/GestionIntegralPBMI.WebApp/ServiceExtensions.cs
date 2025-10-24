using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Core.Interfaces.ActicidadPBMI;
using GestionIntegralPBMI.Core.Interfaces.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces.CargaMasivaAutorizaciones;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Core.Interfaces.FechaPot;
using GestionIntegralPBMI.Core.Interfaces.Mantenimiento;
using GestionIntegralPBMI.Core.Interfaces.CargaMasiva.Actividades;
using GestionIntegralPBMI.Infraestructure.Repositories;
using GestionIntegralPBMI.Infraestructure.Repositories.ActividadMantto;
using GestionIntegralPBMI.Infraestructure.Repositories.ActividadPBMI;
using GestionIntegralPBMI.Infraestructure.Repositories.CargaMasivaAutorizaciones;
using GestionIntegralPBMI.Infraestructure.Repositories.Catalogos;
using GestionIntegralPBMI.Infraestructure.Repositories.FechaPot;
using GestionIntegralPBMI.Infraestructure.Repositories.Mantenimiento;
using GestionIntegralPBMI.Infraestructure.Services;

namespace GestionIntegralPBMI.WebApp
{

    public static class ServiceExtensions
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {

            // Servicios de catálogo
            services.AddScoped<ICatActividadGAEService, CatActividadGAERepository>();
            services.AddScoped<ICatSubdireccionService, CatSubdireccionService>();
            services.AddScoped<ICatActivoProduccionService, CatActivoProduccionRepository>();
            services.AddScoped<ICatFrecuenciaService, CatFrecuenciaRepository>();
            services.AddScoped<ICatInstalacionService, CatInstalacionRepository>();
            services.AddScoped<ICatDuctoService, CatDuctoRepository>();
            services.AddScoped<ICatSubclasificacionService, CatSubclasificacionRepository>();
            services.AddScoped<ICatClasificacionService, CatClasificacionRepository>();
            services.AddScoped<ICatClasificacionService, CatClasificacionRepository>();
            services.AddScoped<ICatClasificacionService, CatClasificacionRepository>();
            services.AddScoped<ICatTipoAnomaliaService, CatTipoAnomaliaRepository>();
            services.AddScoped<ICatMatrizGeneralService, CatMatrizGeneralRepository>();


            services.AddScoped<IFechaPotRepository, FechaPotRepository>();
            services.AddScoped<ICatalogoService, CatalogoService>();
            // Aquí puedes seguir agregando otros servicios como:
            // services.AddScoped<ICatActivoProduccionService, CatActivoProduccionRepository>();
            // services.AddScoped<ICatInstalacionService, CatInstalacionRepository>();
            services.AddScoped<IActividadManttoRepository, ActividadManttoRepository>();
            services.AddScoped<IAutorizaActividadRepository, AutorizaActividadRepository>();

            // Servicios de PBMI
            //services.AddScoped<IRelActividadInstalacionService , RelActividadInstalacionRepository>();
            services.AddScoped<IActividadPBMIService, ActividadPBMIReposotiry>();
            // Servicios de Carga Masiva Autorizaciones
            services.AddScoped<ICargaMasivaAutorizacionesService, CargaMasivaAutorizacionesReposotiry>();
            services.AddScoped<ICargaMasivaActividadService, CargaMasivaActividadReposotiry>();


            services.AddScoped<IFiltrosRepository, FiltrosRepository>();
            services.AddScoped<IFiltrosService, FiltrosService>();
            services.AddScoped<ICargaPronosticoPotService, CargaPronosticoPotService>();

            services.AddScoped<IMontoPresupuestalActivoRepository, MontoPresupuestalActivoRepository>();

            services.AddScoped<ICatalogosActividadesUnitOfWork, CatalogosActividadesUnitOfWork>();


            services.AddScoped<ICatalogosActividadesUnitOfWork, CatalogosActividadesUnitOfWork>();
            services.AddScoped<ICategoriasService, CategoriasService>();
            services.AddScoped<IClasesActividadService, ClasesActividadService>();
            services.AddScoped<IUnidadesActividadService, UnidadesActividadService>();
            services.AddScoped<ITipoActivoMantenimientoService, TipoActivoMantenimientoService>();
            services.AddScoped<ITiposEquipoService, TiposEquipoService>();
            services.AddScoped<ITiposMantenimientoService, TiposMantenimientoService>();
            services.AddScoped<IFrecuenciasService, FrecuenciasService>();

            services.AddScoped<IActividadMantenimientoRepository, ActividadMantenimientoRepository>();
            return services;
        }
    }
}

