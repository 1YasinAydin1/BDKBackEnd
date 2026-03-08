using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    internal class DefinitionProfile : Profile
    {
        public DefinitionProfile()
        {
            CreateMap<Definition, DefinitionVm>()
                .ForMember(dest => dest.ParentDefinitionName,
                    act => act.MapFrom(src => src.ParentDefinition.Name));
            
            CreateMap<DefinitionAddDto, Definition>()
                .ForMember(dest => dest.DefinitionId,
                    act => act.MapFrom(src => src.ParentDefinitionId));

            CreateMap<DefinitionUpdateDto, Definition>();
        }
    }
}
