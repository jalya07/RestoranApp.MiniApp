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
    public Task<T> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<T> GetByIdAsync(bool isTracking = false, params string[] includes)
    {
        throw new NotImplementedException();
    }

    public IQueryable<T> GetAll(Expression<Func<T, bool>> predicate = null)
    {
        var query = table.AsQueryable();
        return query.Where(predicate);
        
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
        table.AddAsync(entity);
    }

    public void Delete(T entity)
    {
        table.Remove(entity);
    }

    public bool IsExistAsync(Expression<Func<T, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task SaveChangesAsync()
    {
        throw new NotImplementedException();
    }
}