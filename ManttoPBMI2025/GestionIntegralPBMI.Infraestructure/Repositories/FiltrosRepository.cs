using GestionIntegralPBMI.Core.DTOs.Catalogos.CatEquipo;
using GestionIntegralPBMI.Core.DTOs.Combo;
using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories
{
    public class FiltrosRepository : IFiltrosRepository
    {
        private readonly AppDbContext _context;
        public FiltrosRepository(AppDbContext context) { _context = context; }

        public async Task<List<ComboDTO>> ConsultarSubdireccionesAsync()
            => await _context.CAT_SUBDIRECCIONs
                .Select(x => new ComboDTO { Id = x.IdSubdireccion, Descripcion = x.DescripcionSubdireccion })
                .ToListAsync();




        public async Task<List<ComboDTO>> ObtenerActivosAsync(int subdireccionId)
        {
            var query = _context.CAT_ACTIVO_PRODUCCIONs.AsQueryable();

            if (subdireccionId > 0)
                query = query.Where(x => x.SubdireccionId == subdireccionId);

            return await query
                .Select(x => new ComboDTO
                {
                    Id = x.IdActivoProduccion,
                    Descripcion = x.DescripcionActivo
                })
                .ToListAsync();
        }

        public async Task<List<ComboDTO>> ObtenerMunicipiosAsync(int entidadId)
        {
            var query = _context.CAT_MUNICIPIOs.AsQueryable();

            if (entidadId > 0)
                query = query.Where(x => x.IdEntidad == entidadId);

            return await query
                .OrderBy(x => x.NombreMunicipio)
                .Select(x => new ComboDTO
                {
                    Id = x.IdMunicipio,
                    Descripcion = x.NombreMunicipio
                })
                .ToListAsync();
        }

        public async Task<List<ComboDTO>> ObtenerInstalacionesAsync(int activoId)
            => await _context.CAT_INSTALACIONEs
                .Where(x => x.IdActivo == activoId)
                .Select(x => new ComboDTO { Id = x.IdInstalacion, Descripcion = x.DescripcionInstalacionSAP })
                .ToListAsync();

        public async Task<List<ComboDTO>> ObtenerInstalacionesByGrupoAsync(int activoId, int grupoId)
            => await _context.CAT_INSTALACIONEs
                .Where(x => x.IdActivo == activoId && x.idInstalacionEquipo == grupoId)
                .Select(x => new ComboDTO { Id = x.IdInstalacion, Descripcion = x.DescripcionInstalacionSAP })
                .ToListAsync();

        public async Task<List<ComboDTO>> ObtenerGrupoInstalacionesDuctosAsync()
            => await _context.CAT_GRUPOS_INSTALACIONES_EQUIPOs
                .Select(x => new ComboDTO { Id = x.idGrupoInstalacionEquipo, Descripcion = x.descripcionGrupoInstalacionEquipo })
                .ToListAsync();

        public async Task<List<ComboDTO>> ObtenerTiposEquipoAsync()
            => await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new ComboDTO { Id = x.IdTipoEquipo, Descripcion = x.DescripcionTipoEquipo })
                .ToListAsync();

        public async Task<List<ComboDTO>> ObtenerEquiposAsync(int idInstalacion, int idTipoEquipo, int idActivoProduccion)
            => await _context.EQUIPOs
                .Where(x => x.IdInstalacion == idInstalacion && x.IdTipoEquipo == idTipoEquipo && x.IdActivoProduccion == idActivoProduccion)
                .Select(x => new ComboDTO { Id = x.IdEquipo, Descripcion = x.DescripcionEquipo })
                .ToListAsync();

        public async Task<List<ComboDTO>> ObtenerTiposMantenimientoAsync()
            => await _context.CAT_TIPOS_MANTENIMIENTOs
                .Select(x => new ComboDTO { Id = x.IdTipoMantenimiento, Descripcion = x.DescripcionTipoMantenimiento })
                .ToListAsync();

        public async Task<EquiposDTO> ObtenerCatalogosEquiposAsync()
        {

            var subdirecciones = await _context.CAT_SUBDIRECCIONs
                .Select(x => new CatalogoEquiposDto { Id = x.IdSubdireccion, Texto = x.DescripcionSubdireccion })
                .ToListAsync();

            var activos = await _context.CAT_ACTIVO_PRODUCCIONs
                .Select(x => new CatalogoEquiposDto { Id = x.IdActivoProduccion, Texto = x.DescripcionActivo })
                .ToListAsync();

            var tiposEquipos = await _context.CAT_TIPOS_EQUIPOs
                .Select(x => new CatalogoEquiposDto { Id = x.IdTipoEquipo, Texto = x.DescripcionTipoEquipo })
                .ToListAsync();

            var condiciones = new List<string> { "Nuevo", "Operando", "No aplica" };


            return new EquiposDTO
            {
                Activos = activos,
                Subdirecciones = subdirecciones,
                Condiciones = condiciones,
                TiposEquipos = tiposEquipos
            };
        }

        public async Task<List<ComboDTO>> ObterCatalogoCategoriaAsync()
            => await _context.CatCategoria
               .Select(x => new ComboDTO { Id = x.CategoriaID, Descripcion = x.Nombre })
               .ToListAsync();
    }
}