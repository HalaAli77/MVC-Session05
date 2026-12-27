using GymManagement.Models;

namespace GymManagement.Repositories;

public interface ISessionRepository : IGenericRepository<GymSession>
{
    IEnumerable<GymSession> GetAllWithTrainer();
    GymSession? GetByIdWithTrainer(int id);
}
