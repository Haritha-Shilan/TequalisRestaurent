using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using TequalisRestaurent.Data;
using TequalisRestaurent.Models;

namespace TequalisRestaurent.Repository
{
    public class Repository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly ApplicationDbContext _dbcontext;
        private readonly DbSet<T> _dbSet;
        public Repository(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
            _dbSet = dbcontext.Set<T>();
        }
        public async Task AddAsync(T entity)
        {
            _dbSet.Add(entity); // No external generators involved so add will work.//AddAsync exists to support special asynchronous value generators
            await _dbcontext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null) return ;
            
            _dbSet.Remove(entity);
            await _dbcontext.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByPropertyAsync<Prop>(Prop prop, string propertyName, QueryOptions<T> options)
        {
            IQueryable<T> query = _dbSet;

            if (options.HasWhere)
                query = query.Where(options.Where);

            if(options.HasOrderBy)
                query = query.OrderBy(options.OrderBy);

            foreach (var include in options.GetIncludes)
            {
                query = query.Include(include);
            }


            return await query.Where(e=>EF.Property<Prop>(e,propertyName).Equals(prop)).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id,QueryOptions<T> options)
        {
            IQueryable<T> query = _dbSet;

            if(options.HasWhere)
                query = query.Where(options.Where);

            if(options.HasOrderBy)
                query = query.OrderBy(options.OrderBy);

            foreach (var include in options.GetIncludes)
            {
                query= query.Include(include);
            }

            var key= _dbcontext.Model.FindEntityType(typeof(T)).FindPrimaryKey().Properties.FirstOrDefault();

            var primaryKey = key?.Name;

            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, primaryKey) == id);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _dbcontext.SaveChangesAsync();

        }
    }
}
