using TequalisRestaurent.Models;

namespace TequalisRestaurent.Repository
{
    public interface IRepository<T> where T:  class, IEntity
    {
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);

        Task<T?> GetByIdAsync(int id, QueryOptions<T> options);

        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> GetAllByPropertyAsync<Prop>(Prop prop, string propertyName, QueryOptions<T> options);
    }
}
