using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepository : IRepository<Session>
    {
       public Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategoryAsync();

       public Task<int> GetCountOfBookedSlotsAsync(int sessionId );

      public Task<Session?> GetSessionWithTrainerAndCategory(int id);

       public Task<bool> IsTrainerBusyAsync(int trainerId, DateTime start, DateTime end, int excludeSessionId);

    }
}
