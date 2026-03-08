using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
namespace BDK.Backend.Business.Profiles
{
    public class TaskManagementProfile : Profile
    {
        public TaskManagementProfile()
        {
            CreateMap<TaskManagement, TaskManagementVm>()
                  .ForMember(dest => dest.UserNames,
                      opt => opt.MapFrom(src =>
                          string.Join(", ", src.TaskUsers.Select(su => $"{su.User.FirstName} {su.User.LastName}"))))
                  .ForMember(dest => dest.UserIds,
                      opt => opt.MapFrom(src => src.TaskUsers.Select(su => su.UserId)));


            CreateMap<TaskManagementAddDto, TaskManagement>();
            CreateMap<TaskManagementUpdateDto, TaskManagement>();
            CreateMap<TaskManagementUpdateForUserDto, TaskManagement>();
        }
    }
}
