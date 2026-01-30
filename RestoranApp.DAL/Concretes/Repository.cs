using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestoranApp.DAL.Data;
using RestoranApp.DAL.Interface;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Concretes;

public class Repository<T>:IRepository<T> where T : BaseEntity 
{
    private readonly RestoranAppDbContext _restoranAppDbContext;
    private readonly DbSet<T> table;

    public Repository(RestoranAppDbContext _restoranAppDbContext)
    {
        this._restoranAppDbContext = _restoranAppDbContext;
        table = _restoranAppDbContext.Set<T>();
    }
    
    public async Task<T> GetByIdAsync(int id)
    {
        return await table.FindAsync(id);
    }

    public async Task<T> GetByIdAsync(int id,bool isTracking = false, params string[] includes)
    {
        var query = table.AsQueryable();
        if (!isTracking)
            query = query.AsNoTracking();
        if (includes != null)
        {
            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }
        }
        return await query.FirstOrDefaultAsync(e=>e.Id==id);
    }

    public IQueryable<T> GetAll(Expression<Func<T, bool>> predicate = null)
    {
        var query = table.AsQueryable();
        if (predicate != null)
            query = query.Where(predicate);
        return query;
        
    }

    public IQueryable<T> GetAll(bool isTracking = false, int page = 1, int take = 2, params string[] includes)
    {
        var query = table.AsQueryable();
        if (!isTracking)
            query = query.AsNoTracking();
        if (includes != null)
        {
            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }
        }
        return query.Skip((page - 1) * take).Take(take);
        
    }

    public IQueryable<T> GetAll(bool isTracking = false, Expression<Func<T, bool>> predicate = null, params string[] includes)
    {
        var query = table.AsQueryable();
        if (!isTracking)
            query = query.AsNoTracking();
        if (includes != null)
        {
            foreach (var includeProperty in includes)
            {
                query = query.Include(includeProperty);
            }
        }
        return query.Where(predicate);
    }

    public async Task AddAsync(T entity)
    {
        await table.AddAsync(entity);
    }

    public void Delete(T entity)
    {
        table.Remove(entity);
    }

    public async Task<bool> IsExistAsync(Expression<Func<T, bool>> predicate)
    {
        return await table.AnyAsync(predicate);
    }

    public async Task SaveChangesAsync()
    {
        await _restoranAppDbContext.SaveChangesAsync();
    }
}