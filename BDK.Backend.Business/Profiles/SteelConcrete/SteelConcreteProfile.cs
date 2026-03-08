using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class SteelConcreteProfile : Profile
    {
        public SteelConcreteProfile()
        {
            CreateMap<SteelConcrete, SteelConcreteVm>()
                .ForMember(dest => dest.Name,
                    act => act.MapFrom(src => src.FileManagement.Name))
                .ForMember(dest => dest.TypeName,
                    act => act.MapFrom(src => src.Type.Name + " - " + src.Type.Definition_));

            CreateMap<SteelConcreteAddDto, SteelConcrete>();
            CreateMap<SteelConcreteUpdateDto, SteelConcrete>();
            
        }
    }
}
