using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.Repository;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly BibliotecaContext _context;
    private readonly DbSet<TEntity> _dbSet;

    public Repository(BibliotecaContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<IEnumerable<TEntity>> Get() =>
        await _dbSet.ToListAsync();

    public async Task<TEntity?> GetById(int id) =>
        await _dbSet.FindAsync(id);

    public async Task Add(TEntity entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(TEntity entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void Delete(TEntity entity) =>
        _dbSet.Remove(entity);

    public async Task Save() =>
        await _context.SaveChangesAsync();
}
