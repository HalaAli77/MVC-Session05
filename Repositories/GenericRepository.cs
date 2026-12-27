using GymManagement.Data;

namespace GymManagement.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    protected readonly GymDbContext _dbContext;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IEnumerable<TEntity> GetAll()
        => _dbContext.Set<TEntity>().ToList();

    public TEntity? GetById(int id)
        => _dbContext.Set<TEntity>().Find(id);

    public void Add(TEntity entity)
        => _dbContext.Set<TEntity>().Add(entity);

    public void Update(TEntity entity)
        => _dbContext.Set<TEntity>().Update(entity);

    public void Delete(TEntity entity)
        => _dbContext.Set<TEntity>().Remove(entity);

    public void Save()
        => _dbContext.SaveChanges();
}
