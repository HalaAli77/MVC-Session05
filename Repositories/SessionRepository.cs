using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Repositories;

public class SessionRepository : GenericRepository<GymSession>, ISessionRepository
{
    public SessionRepository(GymDbContext context) : base(context) { }

    public IEnumerable<GymSession> GetAllWithTrainer()
        => _dbContext.Sessions.Include(s => s.Trainer).ToList();

    public GymSession? GetByIdWithTrainer(int id)
        => _dbContext.Sessions.Include(s => s.Trainer)
            .FirstOrDefault(s => s.Id == id);
}
