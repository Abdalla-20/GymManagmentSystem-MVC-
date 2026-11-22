using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Booking.InterFaces;
using GymManagmentSystem.BLL.Services.Booking.ViewModels;
using GymManagmentSystem.BLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;

namespace GymManagmentSystem.BLL.Services.Booking.Classes;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper mapper;

    public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct = default)
    {
        try
        {
            var booking = await _unitOfWork.sessionRepository.GetAllSessionsWithTrainerAndCategoryAsync();

            var filtered = booking.Where(s => s.EndDate >= DateTime.Now);

            var mappedSessions = mapper.Map<IEnumerable<SessionViewModel>>(filtered).ToList();

            foreach (var session in mappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(session.Id);
            }

            return Result<IEnumerable<SessionViewModel>>.Ok(mappedSessions);
        }
        catch
        {
            return Result<IEnumerable<SessionViewModel>>.Fail("Internal Server Error");
        }
    }
    public async Task<Result> CreateNewBookingAsync(CreateBookingViewModel createBookingViewModel, CancellationToken ct = default)
    {
        try
        {
            var session = await _unitOfWork.sessionRepository.GetByIdAsync(createBookingViewModel.SessionId, ct);
            if (session is null) return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("session started,cannot be booked");

            var hasActiveMemberShip = await _unitOfWork.MemberShipRepository.AnyAsync
                             (m => m.MemberId == createBookingViewModel.MemberId && m.EndDate > DateTime.Now, ct);
            if (!hasActiveMemberShip)
                return Result.Fail("Member doesnotHave an active memberShip");

            var isAlreadyBooked = await _unitOfWork.bookingRepository.AnyAsync
                             (b => b.SessionId == createBookingViewModel.SessionId && b.MemberId == createBookingViewModel.MemberId, ct);
            if (isAlreadyBooked)
                return Result.Fail("Session already booked");

            var bookedSession = await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(createBookingViewModel.SessionId);
            if (bookedSession >= session.Capacity)
                return Result.Fail("session is full");

            var memberSession = mapper.Map<MemberSession>(createBookingViewModel);
            await _unitOfWork.bookingRepository.AddAsync(memberSession);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
            {
                return Result.Ok();
            }
            else
            {
                return Result.Fail("Failed To Book Session");
            }
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }
    public async Task<IEnumerable<MemberForSessionViewModel>> GetMemberForUpCommingSessionByIdAsync(int sessionId, CancellationToken ct = default)
    {
        var bookings = await _unitOfWork.bookingRepository.GetSessionByIdAsync(sessionId, ct);

        return mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);
    }
    public async Task<IEnumerable<MemberForSessionViewModel>> GetMemberForOnGoingSessionByIdAsync(int sessionId, CancellationToken ct = default)
    {
        var bookings = await _unitOfWork.bookingRepository.GetSessionByIdAsync(sessionId, ct);

        return mapper.Map<IEnumerable<MemberForSessionViewModel>>(bookings);
    }

    public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropdownViewModelAsync(int sessionId, CancellationToken ct = default)
    {
        var booking = await _unitOfWork.bookingRepository.GetAllAsync(s => s.SessionId == sessionId, ct: ct);
        var bookedMembers = booking.Select(x => x.MemberId);
        var availableMembers = await _unitOfWork.GetRepository<Member>().GetAllAsync(m => !bookedMembers.Contains(m.Id));

        return mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
    }
    public async Task<Result> MarkAsAttend(int memberId, int sessionId, CancellationToken ct = default)
    {
        var booking = await _unitOfWork.bookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking: true, ct);

        if (booking is null)
            return Result.NotFound("Booking is not found");

        booking.IsAttended = true;
        booking.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.bookingRepository.UpdateAsync(booking);

        var result = await _unitOfWork.SaveChangesAsync();
        return result > 0 ? Result.Ok() : Result.Fail("Faild to mark as attend");
    }
    public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
    {
        var session = await _unitOfWork.sessionRepository.GetByIdAsync(sessionId, ct);

        if (session is null)
        {
            return Result.NotFound("Session Not Found");
        }

        if (session.StartDate <= DateTime.Now)
        {
            return Result.Fail("Session Started, Can not cancel booking");
        }

        var booking = await _unitOfWork.bookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking: true, ct);

        if (booking is null)
        {
            return Result.NotFound("Booking Not Found");
        }

        await _unitOfWork.bookingRepository.DeleteAsync(booking);

        var result = await _unitOfWork.SaveChangesAsync() > 0;

        if (result)
        {
            return Result.Ok();
        }
        else
        {
            return Result.Fail("Failed To Delete Booking  ");
        }
    }

}

