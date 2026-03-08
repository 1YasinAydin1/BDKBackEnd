using AutoMapper;
using BDK.Backend.Core.Entities.Dtos;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class UserGroupProfile : Profile
    {
        public UserGroupProfile()
        {
            CreateMap<User, CoreUserDto>()
                .ForMember(dest => dest.MobileNumber,
                    act => act.MapFrom(src => src.PhoneNumber));

            CreateMap<TenantAddDto, User>();
            CreateMap<User, UserVm>()
                .ForMember(dest => dest.CompoundNoun,
                    act => act.MapFrom(src => src.FirstName + " " + src.LastName));

            CreateMap<UserAddDto, User>();
            CreateMap<UserUpdateDto, User>();
            CreateMap<UserUpdateAuthorityDto, User>();
        }
    }
}
