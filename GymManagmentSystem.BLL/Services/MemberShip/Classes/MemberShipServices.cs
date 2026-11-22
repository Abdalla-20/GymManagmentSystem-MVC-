using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.MemberShip.Interfaces;
using GymManagmentSystem.BLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;

namespace GymManagmentSystem.BLL.Services.MemberShip.Classes;

public class MemberShipServices : IMemberShipServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper mapper;

    public MemberShipServices(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Result> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken cancellationToken = default)
    {
        try
        {
            var isMemberExists = await _unitOfWork.GetRepository<GymManagmentSystem.DAL.Models.Member>().AnyAsync(m => m.Id == model.MemberId, cancellationToken);

            if (!isMemberExists)
            {
                return Result.NotFound("Member Not Found");
            }

            var plan = await _unitOfWork.GetRepository<GymManagmentSystem.DAL.Models.Plan>().GetByIdAsync(model.PlanId, cancellationToken);

            if (plan is null)
            {
                return Result.NotFound("Plan Not Found");
            }

            if (!plan.IsActive)
            {
                return Result.Fail("Plan Is Not Active");
            }

            var hasAvtiveMemberSip = await _unitOfWork.MemberShipRepository.
                AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, cancellationToken);

            if (hasAvtiveMemberSip)
            {
                return Result.Fail("Member Already Has an Active Membership");
            }

            var entity = mapper.Map<GymManagmentSystem.DAL.Models.MemberShip>(model);
            entity.EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays);

            await _unitOfWork.MemberShipRepository.AddAsync(entity);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
            {
                return Result.Ok();
            }
            else
            {
                return Result.Fail("Member is not Added");
            }
        }
        catch (OperationCanceledException)
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken cancellationToken = default)
    {
        var memberShips= await _unitOfWork.MemberShipRepository.GetAllMemberShipsWithMebersAndPlansAsync(m=>m.EndDate > DateTime.Now, cancellationToken);

        return mapper.Map<IEnumerable<MembershipViewModel>>(memberShips);
    }
  
    public async Task<Result> DeleteActiveMemberShipAsync(int memberId, CancellationToken cancellationToken = default)
    {
        try
        {
            var active = await _unitOfWork.MemberShipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now, tracking: true, cancellationToken);
            if (active == null)
            {
                return Result.NotFound("Active membership not found for the member.");
            }

            await _unitOfWork.MemberShipRepository.DeleteAsync(active);

            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
            {
                return Result.Ok();
            }
            else
            {
                return Result.Fail("Failed to cancel the membership.");
            }
        }
        catch (OperationCanceledException)
        {
            return Result.Fail("Internal Server Error");
        }
    }

    public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForSelectListAsync(CancellationToken cancellationToken = default)
    {
        var members = await _unitOfWork.GetRepository<DAL.Models.Member>().GetAllAsync(ct: cancellationToken);
        return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
    }

    public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForSelectListAsync(CancellationToken cancellationToken = default)
    {
        var plans = await _unitOfWork.GetRepository<DAL.Models.Plan>().GetAllAsync(p=>p.IsActive,ct: cancellationToken);
        return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
    }
}
