using System.Linq.Expressions;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Interface;

public interface IRepository<T> where T : BaseEntity
{
    Task<T> GetByIdAsync(int id);
    Task<T> GetByIdAsync(int id,bool isTracking=false, params string[] includes);
    IQueryable<T> GetAll(Expression<Func<T, bool>> predicate=null);
    IQueryable<T> GetAll(bool isTracking=false,int page=1,int take=2,params string[] includes);
    IQueryable<T> GetAll(bool isTracking=false,Expression<Func<T, bool>> predicate=null,params string[] includes);
    Task AddAsync(T entity);
    void Delete(T entity);
    Task<bool> IsExistAsync(Expression<Func<T, bool>> predicate);
    Task SaveChangesAsync();
}