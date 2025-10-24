using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatActivoProduccion;
using GestionIntegralPBMI.Core.DTOs.Catalogos.CatSubdireccion;
using GestionIntegralPBMI.Core.Interfaces.Catalogos;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories.Catalogos
{
    public class CatSubdireccionService : ICatSubdireccionService
    {
        private readonly AppDbContext _context;

        public CatSubdireccionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CatSubdireccionResponse>> ConsultarAsync()
        {
            return await _context.CAT_SUBDIRECCIONs
                .Select(x => new CatSubdireccionResponse
                {
                    Clave = x.IdSubdireccion,
                    Descripcion = x.DescripcionSubdireccion
                }).ToListAsync();
        }

        public async Task<int?> GetSubdireccion(string value)
        {
            /*
            var result = await _context.CAT_SUBDIRECCIONs
                .Where(x => x.DescripcionSubdireccion == value)
                .Select(x => new CAT_SUBDIRECCION
                {
                    DescripcionSubdireccion = value
                }).FirstAsync();
            return result != null ? result.IdSubdireccion : null;*/

            /*
            var result = _context.CAT_SUBDIRECCIONs
                .Where(x => x.DescripcionSubdireccion == value)
                .FirstOrDefault();
            return result != null ? result.IdSubdireccion : null;*/

            var result = await _context.CAT_SUBDIRECCIONs
                .Where(x => x.DescripcionSubdireccion == value)
                .Select(x => new CAT_SUBDIRECCION
                {
                    DescripcionSubdireccion = value
                })
                .FirstOrDefaultAsync();

            return  result != null ? result.IdSubdireccion : null;
        }
    }

}
