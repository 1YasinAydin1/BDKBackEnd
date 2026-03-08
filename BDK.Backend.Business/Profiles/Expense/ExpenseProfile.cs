using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
namespace BDK.Backend.Business.Profiles
{
    public class ExpenseProfile : Profile
    {
        public ExpenseProfile()
        {
            CreateMap<Expense, ExpenseVm>()
                .ForMember(dest => dest.Name,
                    act => act.MapFrom(src => src.FileManagement.Name));

            CreateMap<ExpenseUpdateDto, Expense>();
            CreateMap<ExpenseAddDto, Expense>();

        }
    }
}
