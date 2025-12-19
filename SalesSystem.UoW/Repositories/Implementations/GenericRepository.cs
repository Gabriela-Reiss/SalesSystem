using Microsoft.EntityFrameworkCore;
using SalesSystem.UoW.Context;
using SalesSystem.UoW.Repositories.Interfaces;

namespace SalesSystem.UoW.Repositories.Implementations;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{

    protected readonly SalesSystemDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(SalesSystemDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public IEnumerable<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public T GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }
}
