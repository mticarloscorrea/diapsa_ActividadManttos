using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories
{
 

    public class CatalogosActividadesUnitOfWork : ICatalogosActividadesUnitOfWork
    {
        private readonly AppDbContext _db;

        public CatalogosActividadesUnitOfWork(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public IGenericRepository<CatCategorium> Categorias => new GenericRepository<CatCategorium>(_db);
        public IGenericRepository<CatClaseActividad> Clases => new GenericRepository<CatClaseActividad>(_db);
        public IGenericRepository<CatUnidadMedidaActividad> Unidades => new GenericRepository<CatUnidadMedidaActividad>(_db);
        public IGenericRepository<CatTipoActivoMantenimiento> TiposActivo => new GenericRepository<CatTipoActivoMantenimiento>(_db);
        public IGenericRepository<CAT_TIPOS_EQUIPO> TiposEquipo => new GenericRepository<CAT_TIPOS_EQUIPO>(_db);
        public IGenericRepository<CAT_TIPOS_MANTENIMIENTO> TiposMantto => new GenericRepository<CAT_TIPOS_MANTENIMIENTO>(_db);
        public IGenericRepository<CAT_FRECUENCIum> Frecuencias => new GenericRepository<CAT_FRECUENCIum>(_db);

        
    
        public Task<int> SaveAsync() => _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
    }
}
