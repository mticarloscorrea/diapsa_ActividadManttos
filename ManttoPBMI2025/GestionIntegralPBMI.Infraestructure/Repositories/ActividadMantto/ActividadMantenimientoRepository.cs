using GestionIntegralPBMI.Core.DTOs.ActividadMantto;
using GestionIntegralPBMI.Core.Interfaces.ActividadMantto;
using GestionIntegralPBMI.Core.Responses.Common;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories.ActividadMantto
{
    public sealed class ActividadMantenimientoRepository : IActividadMantenimientoRepository
    {
        private readonly AppDbContext _db;
        public ActividadMantenimientoRepository(AppDbContext db) => _db = db;
        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposActivosByCategoriaAsync(int categoriaId, CancellationToken ct) =>
    await _db.CatTipoActivoMantenimientos
        .Where(t => t.CategoriaID == categoriaId)            // <- filtro por pestaña
        .OrderBy(t => t.Nombre)
        .Select(t => new ValueTuple<int, string>(t.TipoActivoID, t.Nombre))
        .ToListAsync(ct);
        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetClasesAsync(CancellationToken ct) =>
            await _db.CatClaseActividads
                .OrderBy(x => x.Nombre)
                .Select(x => new ValueTuple<int, string>(x.ClaseActividadID, x.Nombre))
                .ToListAsync(ct);

        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetCategoriasAsync(CancellationToken ct) =>
            await _db.CatCategoria
                .OrderBy(x => x.Nombre)
                .Select(x => new ValueTuple<int, string>(x.CategoriaID, x.Nombre))
                .ToListAsync(ct);

        // Ya no se usa en UI (se mantiene por compatibilidad)
        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposEquipoByCategoriaAsync(int categoriaId, CancellationToken ct) =>
            await _db.CAT_TIPOS_EQUIPOs
                .Where(te => _db.Actividads.Any(a => a.CategoriaID == categoriaId && a.IdTipoEquipo == te.IdTipoEquipo))
                .OrderBy(te => te.DescripcionTipoEquipo)
                .Select(te => new ValueTuple<int, string>(te.IdTipoEquipo, te.DescripcionTipoEquipo))
                .Distinct()
                .ToListAsync(ct);

        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetTiposActivosAsync(CancellationToken ct) =>
            await _db.CatTipoActivoMantenimientos
                .OrderBy(t => t.Nombre)
                .Select(t => new ValueTuple<int, string>(t.TipoActivoID, t.Nombre))
                .ToListAsync(ct);

        public async Task<IReadOnlyList<(int Id, string Nombre)>> GetFrecuenciasAsync(CancellationToken ct) =>
            await _db.CAT_FRECUENCIAs
                .OrderBy(f => f.Frecuencia)
                .Select(f => new ValueTuple<int, string>(f.IdFrecuencia, f.Frecuencia))
                .ToListAsync(ct);

        public async Task<IReadOnlyList<ActividadMatrizFilaDto>> GetMatrizPorCategoriaAsync(
        int categoriaId, CancellationToken ct)
        {
            // columnas dinámicas
            var tiposActivos = await _db.CatTipoActivoMantenimientos
                .OrderBy(t => t.Nombre)
                .Select(t => new { t.TipoActivoID, t.Nombre })
                .ToListAsync(ct);

            // actividades de la categoría
            var acts = await _db.Actividads
                .Where(a => a.CategoriaID == categoriaId)
                .Select(a => new {
                    a.ActividadID,
                    a.CategoriaID,
                    a.ClaseActividadID,
                    ClaseNombre = a.ClaseActividad!.Nombre,
                    a.Descripcion
                })
                .OrderBy(a => a.ClaseNombre).ThenBy(a => a.Descripcion)
                .ToListAsync(ct);

            if (acts.Count == 0) return Array.Empty<ActividadMatrizFilaDto>();

            var actIds = acts.Select(a => a.ActividadID).ToList();

            // todas las AF de esas actividades
            var afs = await _db.ActividadFrecuencia
                .Where(af => actIds.Contains(af.ActividadID))
                .Select(af => new {
                    af.ActividadFrecuenciaID,
                    af.ActividadID,
                    af.IdFrecuencia,
                    FrecuenciaNombre = af.IdFrecuenciaNavigation!.Frecuencia
                })
                .ToListAsync(ct);

            var afIds = afs.Select(x => x.ActividadFrecuenciaID).ToList();

            // Aplicaciones por AF
            var apps = await _db.ActividadAplicacions
                .Where(x => afIds.Contains(x.ActividadFrecuenciaID))
                .Select(x => new { x.ActividadFrecuenciaID, x.TipoActivoID, x.Aplica })
                .ToListAsync(ct);

            // armar filas: una por (Actividad, Frecuencia)
            var result = new List<ActividadMatrizFilaDto>(afs.Count);

            foreach (var af in afs.OrderBy(x =>
                     acts.First(a => a.ActividadID == x.ActividadID).ClaseNombre)
                    .ThenBy(x => acts.First(a => a.ActividadID == x.ActividadID).Descripcion)
                    .ThenBy(x => x.FrecuenciaNombre))
            {
                var a = acts.First(x => x.ActividadID == af.ActividadID);

                var fila = new ActividadMatrizFilaDto
                {
                    ActividadFrecuenciaID = af.ActividadFrecuenciaID,
                    ActividadID = a.ActividadID,
                    CategoriaID = a.CategoriaID,
                    ClaseActividadID = a.ClaseActividadID ?? 0,
                    ClaseActividadNombre = a.ClaseNombre,
                    DescripcionActividad = a.Descripcion,
                    IdFrecuencia = af.IdFrecuencia,
                    FrecuenciaNombre = af.FrecuenciaNombre
                };

                foreach (var ta in tiposActivos)
                {
                    var aplica = apps.Any(ap =>
                        ap.ActividadFrecuenciaID == af.ActividadFrecuenciaID &&
                        ap.TipoActivoID == ta.TipoActivoID &&
                        ap.Aplica);

                    fila.TiposActivos.Add(new TipoActivoCheckDto
                    {
                        TipoActivoID = ta.TipoActivoID,
                        Nombre = ta.Nombre,
                        Aplica = aplica
                    });
                }

                result.Add(fila);
            }

            return result;
        }

        // Toggle atómico para checkbox (AF x TipoActivo)
        public async Task<bool> ToggleAplicacionAsync(int actividadFrecuenciaId, int tipoActivoId, bool aplica, string user, CancellationToken ct)
        {
            var app = await _db.ActividadAplicacions
                .FirstOrDefaultAsync(x => x.ActividadFrecuenciaID == actividadFrecuenciaId && x.TipoActivoID == tipoActivoId, ct);

            if (app is null)
            {
                app = new ActividadAplicacion
                {
                    ActividadFrecuenciaID = actividadFrecuenciaId,
                    TipoActivoID = tipoActivoId,
                    Aplica = aplica,
                    FechaCreacion = DateTime.UtcNow,
                    UsuarioCreacion = user
                };
                _db.ActividadAplicacions.Add(app);
            }
            else
            {
                app.Aplica = aplica;
                app.FechaModificacion = DateTime.UtcNow;
                app.UsuarioModificacion = user;
            }

            await _db.SaveChangesAsync(ct);
            return true;
        }
        public async Task<Actividad?> GetActividadByIdAsync(int id, CancellationToken ct)
        {
            // Trae solo los campos que necesitas
            return await _db.Set<Actividad>()
                .AsNoTracking()
                .Where(a => a.ActividadID == id)
                .Select(a => new Actividad
                {
                    ActividadID = a.ActividadID,
                    CategoriaID = a.CategoriaID,
                    ClaseActividadID = a.ClaseActividadID,
                    Descripcion = a.Descripcion,
                    IdTipoMantenimiento = a.IdTipoMantenimiento,
                    UnidadMedidaActividadID = a.UnidadMedidaActividadID
                })
                .FirstOrDefaultAsync(ct);
        }
        // Upsert con múltiples frecuencias y TA aplicados a TODAS las AF vigentes
        public async Task<int> UpsertActividadAsync(ActividadUpsertRequest req, string user, CancellationToken ct)
        {
            // 1) Upsert Actividad
            Actividad entidad;
            if (req.ActividadID.HasValue)
            {
                entidad = await _db.Actividads.FirstAsync(x => x.ActividadID == req.ActividadID.Value, ct);
                entidad.Descripcion = req.Descripcion;
                entidad.CategoriaID = req.CategoriaID;
                entidad.ClaseActividadID = req.ClaseActividadID;
                // NUEVO
                entidad.IdTipoMantenimiento = req.IdTipoMantenimiento;
                entidad.UnidadMedidaActividadID = req.UnidadMedidaActividadID;
                entidad.FechaModificacion = DateTime.UtcNow;
                entidad.UsuarioModificacion = user;
            }
            else
            {
                entidad = new Actividad
                {
                    Descripcion = req.Descripcion,
                    CategoriaID = req.CategoriaID,
                    ClaseActividadID = req.ClaseActividadID,
                    // NUEVO
                   IdTipoMantenimiento = req.IdTipoMantenimiento,
                    UnidadMedidaActividadID = req.UnidadMedidaActividadID,
                    FechaCreacion = DateTime.UtcNow,
                    UsuarioCreacion = user
                };
                _db.Actividads.Add(entidad);
            }
            await _db.SaveChangesAsync(ct);

            // 2) Sync ActividadFrecuencia (N:M por actividad)
            var actuales = await _db.ActividadFrecuencia
                .Where(x => x.ActividadID == entidad.ActividadID)
                .ToListAsync(ct);

            var actualesIds = actuales.Select(x => x.IdFrecuencia).ToHashSet();
            var nuevosIds = (req.FrecuenciasIds ?? new()).Distinct().ToHashSet();

            var porAgregar = nuevosIds.Except(actualesIds).ToList();
            var porEliminar = actuales.Where(x => !nuevosIds.Contains(x.IdFrecuencia)).ToList();

            if (porEliminar.Count > 0)
            {
                var delAfIds = porEliminar.Select(x => x.ActividadFrecuenciaID).ToList();
                var delApps = _db.ActividadAplicacions.Where(x => delAfIds.Contains(x.ActividadFrecuenciaID));
                _db.ActividadAplicacions.RemoveRange(delApps);
                _db.ActividadFrecuencia.RemoveRange(porEliminar);
                await _db.SaveChangesAsync(ct);
            }

            foreach (var idF in porAgregar)
            {
                _db.ActividadFrecuencia.Add(new ActividadFrecuencium
                {
                    ActividadID = entidad.ActividadID,
                    IdFrecuencia = idF,
                    FechaCreacion = DateTime.UtcNow,
                    UsuarioCreacion = user
                });
            }
            await _db.SaveChangesAsync(ct);

            // 3) Aplicar TiposActivos a TODAS las AF vigentes de la actividad
            var afVigentes = await _db.ActividadFrecuencia
                .Where(x => x.ActividadID == entidad.ActividadID)
                .ToListAsync(ct);

            foreach (var af in afVigentes)
            {
                var existentes = await _db.ActividadAplicacions
                    .Where(x => x.ActividadFrecuenciaID == af.ActividadFrecuenciaID)
                    .ToListAsync(ct);

                var reqIds = (req.TiposActivos ?? new()).Select(t => t.TipoActivoID).ToHashSet();

                // borrar los que ya no vienen
                _db.ActividadAplicacions.RemoveRange(existentes.Where(x => !reqIds.Contains(x.TipoActivoID)));

                foreach (var t in req.TiposActivos ?? new())
                {
                    var app = existentes.FirstOrDefault(x => x.TipoActivoID == t.TipoActivoID);
                    if (app is null)
                    {
                        _db.ActividadAplicacions.Add(new ActividadAplicacion
                        {
                            ActividadFrecuenciaID = af.ActividadFrecuenciaID,
                            TipoActivoID = t.TipoActivoID,
                            Aplica = t.Aplica,
                            FechaCreacion = DateTime.UtcNow,
                            UsuarioCreacion = user
                        });
                    }
                    else
                    {
                        app.Aplica = t.Aplica;
                        app.FechaModificacion = DateTime.UtcNow;
                        app.UsuarioModificacion = user;
                    }
                }
                await _db.SaveChangesAsync(ct);
            }

            return entidad.ActividadID;
        }

        public async Task<BaseResponse> DeleteActividadAsync(int actividadId, CancellationToken ct)
        {
            var act = await _db.Actividads.FindAsync([actividadId], ct);
            if (act is null) return new BaseResponse(false, "No existe la actividad.");
            // Eliminar en cascada si FK no lo hace: AF + Aplicaciones
            var afs = await _db.ActividadFrecuencia.Where(x => x.ActividadID == actividadId).ToListAsync(ct);
            if (afs.Count > 0)
            {
                var afIds = afs.Select(x => x.ActividadFrecuenciaID).ToList();
                var apps = await _db.ActividadAplicacions.Where(x => afIds.Contains(x.ActividadFrecuenciaID)).ToListAsync(ct);
                _db.ActividadAplicacions.RemoveRange(apps);
                _db.ActividadFrecuencia.RemoveRange(afs);
            }

            _db.Actividads.Remove(act);
            await _db.SaveChangesAsync(ct);
            return new BaseResponse(true);
        }

        public async Task<IReadOnlyList<ActividadMatrizDto>> GetMatrizAsync(
       int categoriaId, int idTipoEquipo, int claseActividadId, CancellationToken ct)
        {
            // 1) Catálogo de columnas dinámicas (Tipos de Activo)
            var tiposActivos = await _db.CatTipoActivoMantenimientos
                .OrderBy(t => t.Nombre)
                .Select(t => new { t.TipoActivoID, t.Nombre })
                .ToListAsync(ct);

            // 2) Actividades base (si idTipoEquipo == 0, se ignora el filtro de tipo equipo)
            var actsQuery = _db.Actividads
                .Where(a => a.CategoriaID == categoriaId &&
                            a.ClaseActividadID == claseActividadId);

            if (idTipoEquipo > 0)
                actsQuery = actsQuery.Where(a => a.IdTipoEquipo == idTipoEquipo);

            var acts = await actsQuery
                .Select(a => new { a.ActividadID, a.CategoriaID, a.ClaseActividadID, a.Descripcion })
                .OrderBy(a => a.Descripcion)
                .ToListAsync(ct);

            if (acts.Count == 0)
                return Array.Empty<ActividadMatrizDto>();

            var actIds = acts.Select(a => a.ActividadID).ToList();

            // 3) Todas las frecuencias por actividad (multi-frecuencia)
            var afs = await _db.ActividadFrecuencia
                .Where(af => actIds.Contains(af.ActividadID))
                .Select(af => new { af.ActividadFrecuenciaID, af.ActividadID, af.IdFrecuencia })
                .ToListAsync(ct);

            // 4) Todas las aplicaciones por AF (para colapsar TA a nivel Actividad)
            var afIds = afs.Select(x => x.ActividadFrecuenciaID).ToList();
            var apps = await _db.ActividadAplicacions
                .Where(x => afIds.Contains(x.ActividadFrecuenciaID))
                .Select(x => new { x.ActividadFrecuenciaID, x.TipoActivoID, x.Aplica })
                .ToListAsync(ct);

            // 5) Armar DTO resultante (una fila por Actividad)
            var result = new List<ActividadMatrizDto>(acts.Count);

            foreach (var a in acts)
            {
                var afByAct = afs.Where(x => x.ActividadID == a.ActividadID).ToList();

                var dto = new ActividadMatrizDto
                {
                    ActividadID = a.ActividadID,
                    CategoriaID = a.CategoriaID,
                    ClaseActividadID = a.ClaseActividadID ?? 0,
                    DescripcionActividad = a.Descripcion,
                    // multi: todas las frecuencias ligadas a la actividad
                    FrecuenciasIds = afByAct.Select(x => x.IdFrecuencia).Distinct().ToList(),
                    TiposActivos = new List<TipoActivoCheckDto>()
                };

                // Colapsar Tipos de Activo a nivel Actividad:
                // si CUALQUIER AF de la actividad tiene Aplica=true para ese TA, marcamos true.
                foreach (var ta in tiposActivos)
                {
                    var aplica = (from af in afByAct
                                  join ap in apps on af.ActividadFrecuenciaID equals ap.ActividadFrecuenciaID
                                  where ap.TipoActivoID == ta.TipoActivoID && ap.Aplica
                                  select 1).Any();

                    dto.TiposActivos.Add(new TipoActivoCheckDto
                    {
                        TipoActivoID = ta.TipoActivoID,
                        Nombre = ta.Nombre,
                        Aplica = aplica
                    });
                }

                result.Add(dto);
            }

            return result;
        }

    }

}
