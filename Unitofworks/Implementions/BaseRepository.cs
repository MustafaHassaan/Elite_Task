using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Reositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Unitofworks.Implementions
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly EliteContext _ECon;
        protected readonly DbSet<T> _Dbs;
        public BaseRepository(EliteContext ECon)
        {
            _ECon = ECon;
            _Dbs = _ECon.Set<T>();
        }
        public async Task<T> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _Dbs.SingleOrDefaultAsync(predicate);
        }
        public async Task<List<T>> GetAllAsync()
        {
            return await _Dbs.AsNoTracking().ToListAsync();
        }
        public async Task<T> GetAsync(int id)
        {
            return await _Dbs.FindAsync(id);
        }
    }
}
