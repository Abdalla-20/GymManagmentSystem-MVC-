using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

public class UnitOfWork : IUnitOfWork
{
    private readonly GymDbContext _dbcontext;
    public IMemberRepository memberRepository { get; }
    public IMemberShipRepository MemberShipRepository { get; }
    public ISessionRepository sessionRepository { get; }
    public ITrainerRepository trainerRepository { get; }
    public IPlanRepository planRepository { get; }
    public IBookingRepository bookingRepository { get; }


    public UnitOfWork(GymDbContext dbcontext, IMemberRepository memberRepository, ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IPlanRepository planRepository, IMemberShipRepository memberShipRepository, IBookingRepository bookingRepository)
    {
        _dbcontext = dbcontext;
        this.memberRepository = memberRepository;
        this.MemberShipRepository = memberShipRepository;
        this.sessionRepository = sessionRepository;
        this.trainerRepository = trainerRepository;
        this.planRepository = planRepository;
        this.bookingRepository = bookingRepository;
    }
    private Dictionary<string, object> Repos = new Dictionary<string, object>();

    public IRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
    {
        var type = typeof(TEntity).Name;

        if (!string.IsNullOrEmpty(type) && Repos.TryGetValue(type, out object value))
        {
            return (IRepository<TEntity>)Repos[type];
        }
        var repo = new Repository<TEntity>(_dbcontext);

        Repos[type] = repo;

        return repo;
    }
    public async Task<int> SaveChangesAsync()
    {
        return await _dbcontext.SaveChangesAsync();
    }
}
