using System.Linq.Expressions;

namespace GestionEscolar.Model.Interfaces.Repository;

public interface IGenericRepository<T>
{
    public Task<T?> GetByIdAsync(Guid id);
    public Task<T?> GetByAsync(Expression<Func<T, bool>> predicate);
    public Task<IEnumerable<T>> GetAllAsync();
    public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    public Task AddAsync(T entity);
    public void UpdateAsync(T entity);
    public void DeleteAsync(T entity);
    public Task<T?> GetByIdWhithIncludesAsync(Guid id, params string[] includes);
}