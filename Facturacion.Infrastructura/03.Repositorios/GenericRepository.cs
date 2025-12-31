using Facturacion.Dominio._02.Interfaces;
using Facturacion.Infrastructura._01.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace Facturacion.Infrastructura._03.Repositorio;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.FirstOrDefaultAsync(predicate);
    }

    public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AnyAsync(predicate);
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.CountAsync(predicate);
    }

    public virtual async Task AddAsync2(T entity)
    {
        try
        {
            await _dbSet.AddAsync(entity);
            _context.Entry(entity).State = EntityState.Added;
            var result = await _context.SaveChangesAsync();

        }
        catch (Exception)
        {

            throw;
        }
    
    }

    public async virtual void Update(T entity)

    {

        try
        {
            _dbSet.Update(entity);
            _context.Entry(entity).State = EntityState.Modified;
             var result = await _context.SaveChangesAsync();
           
        }
        catch (Exception)
        {

            throw;
        }
        
    }


    public virtual async Task UpdateAsync(T entity)
    {

        try
        {
            _dbSet.Update(entity);
            // Esta línea en general no hace falta si ya usas Update:
            // _context.Entry(entity).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {

            throw;
        }
      
    }

    public virtual void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public virtual async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            Delete(entity);
        }

    }

   
}
