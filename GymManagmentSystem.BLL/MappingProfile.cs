using AutoMapper;
using GymManagmentSystem.BLL.Services.Booking.ViewModels;
using GymManagmentSystem.BLL.Services.Members.ViewModels;
using GymManagmentSystem.BLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.BLL.Services.Plans.ViewModels;
using GymManagmentSystem.BLL.Services.Sessions.ViewModels;
using GymManagmentSystem.BLL.Services.Trainers.ViewModels;
using GymManagmentSystem.DAL.Models;

namespace GymManagmentSystem.BLL;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MemberProfile();
        SessionProfile();
        TrainerProfile();
        PlanProfile();
        MemberShipProfile();
        BookingProfile();
    }

    private void MemberProfile()
    {
        CreateMap<Member, MemberDetailsViewModel>()
           .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} , {src.Address.Street} , {src.Address.City}"))
           .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
           .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d/M/yyyy")));

        CreateMap<Member, MemberViewModel>()
           .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

        CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();

        CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));

        CreateMap<MemberToUpdateViewModel, Member>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Photo, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.City = src.City;
                dest.Address.Street = src.Street;
                dest.Address.BuildingNumber = src.BuildingNumber;
            });

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                City = src.City,
                Street = src.Street,
                BuildingNumber = src.BuildingNumber
            }))
            .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));
    }
    private void TrainerProfile()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Speciality));

        CreateMap<CreateTrainerViewModel, Trainer>()
           .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
           {
               City = src.City,
               Street = src.Street,
               BuildingNumber = src.BuildingNumber
           }));

        CreateMap<Trainer, TrainerDetailsViewModel>()
          .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} , {src.Address.Street} , {src.Address.City}"))
          .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d/M/yyyy")))
          .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Speciality.ToString()));

        CreateMap<Trainer, TrainerToUpdateViewModel>()
          .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
          .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
          .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));

        CreateMap<TrainerToUpdateViewModel,Trainer>()
           .ForMember(dest => dest.Name, opt => opt.Ignore()) 
           .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore()) 
           .ForMember(dest => dest.Gender, opt => opt.Ignore())
           .AfterMap((src, dest) =>
           {
               dest.Address.City = src.City;
               dest.Address.Street = src.Street;
               dest.Address.BuildingNumber = src.BuildingNumber;
           });
    }
    private void SessionProfile()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
            .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));

        CreateMap<Session, SessionDetailesViewModel>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
            .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
            .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

        CreateMap<Session, SessionToUpdateViewModel>();

        CreateMap<SessionToUpdateViewModel, Session>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Capacity, opt => opt.Ignore());

        CreateMap<CreateSessionViewModel, Session>();

        CreateMap<Trainer, TrainerSelectedViewModel>();
        CreateMap<Category, CategorySelectedViewModel>();
    }
    private void PlanProfile()
    {
        CreateMap<Plan, PlansViewModel>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.DurationDays));

        CreateMap<Plan,PlansDetailesViewModel >()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.DurationDays));

        CreateMap<Plan, PlansToUpdateViewModel>()
            .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.DurationDays));

        CreateMap<PlansToUpdateViewModel, Plan>()
            .ForMember(dest => dest.DurationDays, opt => opt.MapFrom(src => src.Duration))
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore());


    }
    private void MemberShipProfile()
    {
        CreateMap<CreateMemberShipViewModel, MemberShip>()
               .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now))
               .ForMember(dest => dest.EndDate, opt => opt.Ignore());

        CreateMap<MemberShip, MemberShipForMemberViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<MemberShip, MembershipViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<Member, MemberSelectListViewModel>();
        CreateMap<Plan, PlanSelectListViewModel>();
    }
    private void BookingProfile()
    {
        CreateMap<CreateBookingViewModel, MemberSession>()
            .ForMember(dest => dest.IsAttended, opt => opt.MapFrom(src => false))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        CreateMap<MemberSession, MemberForSessionViewModel>();
            

    }

}