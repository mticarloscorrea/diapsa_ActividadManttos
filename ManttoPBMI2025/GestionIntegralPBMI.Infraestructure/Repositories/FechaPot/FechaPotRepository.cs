using GestionIntegralPBMI.Core.DTOs;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.Core.Interfaces.FechaPot;
using GestionIntegralPBMI.Infraestructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GestionIntegralPBMI.Infraestructure.Repositories.FechaPot
{
    public class FechaPotRepository : IFechaPotRepository
    {
        private readonly AppDbContext _context;

        public FechaPotRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<CAT_FECHAS_POT> ObtenerFechas(int tipoAsignacion, int anio)
        {
            string tipoStr = tipoAsignacion.ToString();
            string anioStr = anio.ToString();

            return _context.CAT_FECHAS_POTs
                .Where(f => f.tipo_asignacion == tipoStr && f.years == anioStr)
                .ToList();
        }

        public  void  GuardarFechasAsync(List<CAT_FECHAS_POT> fechas)
        {
     
            //    _context.CAT_FECHAS_POTs.AddRange(fechas);
         
            //_context.SaveChanges();





            foreach (var nueva in fechas)
            {
                var existente =  _context.CAT_FECHAS_POTs
                    .FirstOrDefault(f =>
                        f.tipo_asignacion == nueva.tipo_asignacion &&
                        f.years == nueva.years &&
                        f.NumPots == nueva.NumPots);

                if (existente != null)
                {
                    // Actualizar
                    existente.FechaInicioPots = nueva.FechaInicioPots;
                    existente.FechaFinalPots = nueva.FechaFinalPots;
                    existente.FechaCierrePots = nueva.FechaCierrePots;
                    _context.CAT_FECHAS_POTs.Update(existente);
                }
                else
                {
                    // Insertar
                     _context.CAT_FECHAS_POTs.Add(nueva);
                }
            }

             _context.SaveChanges();
        }

     
    }

    public class CatalogoService : ICatalogoService
    {
        public List<ComboItem> ObtenerAnios()
        {
            var anioActual = DateTime.Now.Year;
            return Enumerable.Range(anioActual - 5, 10)
                .Select(a => new ComboItem { Value = a.ToString(), Text = a.ToString() })
                .ToList();
        }
    }
}
