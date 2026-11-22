using GymManagmentSystem.DAL.Data.Contexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.DAL.Repositories.Classes;

public class BookingRepository : Repository<MemberSession>, IBookingRepository
{
    public BookingRepository(GymDbContext dbContext) : base(dbContext)
    {


    }

    public async Task<IEnumerable<MemberSession>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
    => await _dbContext.MemberSessions
                             .AsNoTracking()
                             .Include(b => b.Member)
                             .Where(b => b.SessionId == sessionId)
                             .ToListAsync(ct);
}

