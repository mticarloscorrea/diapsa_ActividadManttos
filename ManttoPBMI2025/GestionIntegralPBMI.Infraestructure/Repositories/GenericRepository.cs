using GestionIntegralPBMI.Core.Interfaces;
using GestionIntegralPBMI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Infraestructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<T> _set;

        public GenericRepository(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _set = _db.Set<T>();
        }

        public IQueryable<T> Query() => _set.AsQueryable();
        public Task<T?> GetAsync(object id) => _set.FindAsync(id).AsTask();
        public Task AddAsync(T entity) => _set.AddAsync(entity).AsTask();
        public void Remove(T entity) => _set.Remove(entity);
        public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate) => _set.AnyAsync(predicate);
    }
}
