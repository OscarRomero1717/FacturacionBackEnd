using System.Linq.Expressions;

namespace Facturacion.Dominio._02.Interfaces
{
    
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync2(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task DeleteAsync(int id);
       
    }
}
