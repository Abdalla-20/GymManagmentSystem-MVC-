using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public IMemberRepository memberRepository { get; }
        public IMemberShipRepository MemberShipRepository { get; }
        public ISessionRepository sessionRepository { get;  }
        public ITrainerRepository trainerRepository { get; }
        public IPlanRepository planRepository { get; }
        public IBookingRepository bookingRepository { get; }
        IRepository<TEntity> GetRepository<TEntity>() where TEntity :BaseEntity , new();
        
        Task<int> SaveChangesAsync();



    }
}
