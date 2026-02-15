using System.Linq.Expressions;
using GestionEscolar.Infrastructure.Data;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;

namespace GestionEscolar.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T :
    BaseEntity
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<T?> GetByAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).SingleOrDefaultAsync();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync(); 
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity); 
    }

    public void UpdateAsync(T entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void DeleteAsync(T entity)
    {
        if (_dbSet.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }
        _dbSet.Remove(entity);
    }

    public async Task<T?> GetByIdWhithIncludesAsync(Guid id, params string[] includes)
    {
        IQueryable<T> query = _dbSet;

        foreach (string include in includes)
        {
            query = query.Include(include);
        }
        
        return await query.SingleOrDefaultAsync(p => p.Id == id); 
    }
}