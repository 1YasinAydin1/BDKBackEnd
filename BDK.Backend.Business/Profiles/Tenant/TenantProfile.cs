using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
namespace BDK.Backend.Business.Profiles
{
    public class TenantProfile : Profile
    {
        public TenantProfile()
        {
            CreateMap<TenantAddDto, Tenant>();
        }
    }
}
