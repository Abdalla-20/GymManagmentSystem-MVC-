using AutoMapper;
using GymManagmentSystem.BLL.Common;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.Interfaces;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Models.Enums;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;


namespace GymManagmentSystem.BLL.Services.Sessions.Classes;

public class SessionService : ISessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Result<IEnumerable<SessionViewModel>?>> GetAllSessionsAsync()
    {
        var sessions = await _unitOfWork.sessionRepository.GetAllSessionsWithTrainerAndCategoryAsync();

        var MappedSesions = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);

        foreach (var session in MappedSesions)
        {
            session.AvailableSlots =
                session.Capacity - await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(session.Id);
        }

        return Result<IEnumerable<SessionViewModel>?>.Ok(MappedSesions);
    }

    public async Task<Result> CreateSessionAsync(CreateSessionViewModel model)
    {
        try
        {
            if (model.EndDate <= model.StartDate) return Result.Validation("EndDate must be After startDate ");

            if (model.StartDate <= DateTime.Now) return Result.Validation("StartDate must be In the Future ");

            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity must be between 1 and 25");

            var trainer = await _unitOfWork.GetRepository<GymManagmentSystem.DAL.Models.Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer == null) return Result.NotFound("Trainer not found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (category == null) return Result.NotFound("Category not found");

            var isValid = Enum.TryParse<Speciality>(category.CategoryName, true, out var categorySpeciality);
            if (!isValid || trainer.Speciality != categorySpeciality)
                return Result.Validation("Can not create session: Trainer speciality does not match the category");

            var session = _mapper.Map<Session>(model);
            await _unitOfWork.sessionRepository.AddAsync(session);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            return result ? Result.Ok() : Result.Fail("Failed to create session");
        }
        catch (Exception ex)
        {
           return Result.Fail("Internal Server Error");
        }

    }

    public async Task<Result<IEnumerable<CategorySelectedViewModel>?>> GetCategoriesForDropDownAsync()
    {
        var result = await _unitOfWork.GetRepository<Category>().GetAllAsync(); 
        var model = _mapper.Map<IEnumerable<CategorySelectedViewModel>>(result);

        return Result<IEnumerable<CategorySelectedViewModel>?>.Ok(model);
    }

    public async Task<Result<IEnumerable<TrainerSelectedViewModel>>> GetTrainersForDropDownAsync()
    {
        var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();

        var model = _mapper.Map<IEnumerable<TrainerSelectedViewModel>>(result);

        return Result<IEnumerable<TrainerSelectedViewModel>>.Ok(model);
    }

    public async Task<Result<SessionDetailesViewModel?>> GetSessionDetailsAsync(int? Id)
    {
        try
        {
            if (Id == null || Id.Value <= 0)
            {
                return Result<SessionDetailesViewModel?>.Fail("Invalid Id");
            }

            var session = await _unitOfWork.sessionRepository.GetSessionWithTrainerAndCategory(Id.Value);

            if (session == null)
            {
                return Result<SessionDetailesViewModel?>.Fail("Session Not Found");
            }

            var model = _mapper.Map<SessionDetailesViewModel>(session);

            model.AvailableSlots = model.Capacity
                - await _unitOfWork.sessionRepository.GetCountOfBookedSlotsAsync(session.Id);

            return Result<SessionDetailesViewModel?>.Ok(model);
        }
        catch 
        {
            return Result<SessionDetailesViewModel?>.Fail("Internal Server Error");
        }
    }

    public async Task<Result<SessionToUpdateViewModel?>> GetSessionToUpdateAsync(int? Id)
    {
        try
        {
            if (Id == null || Id.Value == 0)
            {
                return Result<SessionToUpdateViewModel?>.Fail("Id not found");
            }

            var session = await _unitOfWork.sessionRepository.GetByIdAsync(Id.Value);
            if (session == null)
            {
                return Result<SessionToUpdateViewModel?>.Fail("Session not found");
            }

            if (session.StartDate <= DateTime.Now)
            {
                return Result<SessionToUpdateViewModel?>.Fail("Just upcoming sessions can be updated");
            }

            var model = _mapper.Map<SessionToUpdateViewModel>(session);
            return Result<SessionToUpdateViewModel?>.Ok(model);
        }
        catch
        {
            return Result<SessionToUpdateViewModel?>.Fail("Internal server error");
        }
    }

    public async Task<Result> UpdateSessionAsync(SessionToUpdateViewModel model)
    {
        if (model == null)
        {
            return Result.Fail("Session not found");
        }

        var session = await _unitOfWork.sessionRepository.GetByIdAsync(model.Id);

        if (session == null)
        {
            return Result.Fail("Session not found");
        }

        if (session.StartDate <= DateTime.Now)
        {
            return Result.Fail("Just upcoming sessions can be updated");
        }

        if (model.StartDate < DateTime.Now )
        {
            return Result.Fail("Start time must be in futre");
        }

        if (model.EndDate <= model.StartDate)
        {
            return Result.Fail("EndDate Must be after StartDate");
        }

        var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
        if (trainer == null) return Result.NotFound("Trainer not found");

        var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);
        if (category == null) return Result.NotFound("Category not found");

        var isValid = Enum.TryParse<Speciality>(category.CategoryName, true, out var categorySpeciality);

        if (!isValid || trainer.Speciality != categorySpeciality)
            return Result.Validation("Trainer does not match the session category");

        var sessions = await _unitOfWork.GetRepository<Session>().GetAllAsync();

        bool IsTrainerBusy = sessions.Any(x=>
            x.Id !=model.Id &&
            x.TrainerId==model.TrainerId &&
            x.StartDate <model.EndDate &&
            x.EndDate >model.StartDate
            );

        if (IsTrainerBusy)
        {
            return Result.Fail("This Trainer booked");
        }

        _mapper.Map(model, session);

        await _unitOfWork.GetRepository<Session>().UpdateAsync(session);

        var result = await _unitOfWork.SaveChangesAsync() > 0;

        if (result)
        {
            return Result.Ok();
        }
        else
        {
            return Result.Fail("Session Can not be Updated");
        }
    }

    public async Task<Result> DeleteSessionAsync(int? Id)
    {
        try
        {
            if (Id == null || Id.Value <= 0)
            {
                return Result.Fail("Invalid Id");
            }

            var session = await _unitOfWork.sessionRepository.GetByIdAsync(Id.Value);

            if (session == null)
            {
                return Result.Fail("Session not found");
            }

            if (session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now)
            {
                return Result.Fail("Cannot delete a session that has already started or is in progress");
            }

            await _unitOfWork.GetRepository<Session>().DeleteAsync(session);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
            {
                return Result.Ok();
            }
            else
            {
                return Result.Fail("Session Can not be Deleted");
            }
        }
        catch 
        {
            return Result.Fail("Internal server error");
        }
    }
}
