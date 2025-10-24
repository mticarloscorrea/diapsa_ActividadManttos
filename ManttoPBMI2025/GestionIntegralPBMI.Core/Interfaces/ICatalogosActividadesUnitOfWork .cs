using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.Interfaces
{
    public interface ICatalogosActividadesUnitOfWork
    {
        IGenericRepository<CatCategorium> Categorias { get; }
        IGenericRepository<CatClaseActividad> Clases { get; }
        IGenericRepository<CatUnidadMedidaActividad> Unidades { get; }
        IGenericRepository<CatTipoActivoMantenimiento> TiposActivo { get; }
        IGenericRepository<CAT_TIPOS_EQUIPO> TiposEquipo { get; }
        IGenericRepository<CAT_TIPOS_MANTENIMIENTO> TiposMantto { get; }
        IGenericRepository<CAT_FRECUENCIum> Frecuencias { get; }
        Task<int> SaveAsync();
    }
}
