using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class EmployeeDefinitionProfile : Profile
    {
        public EmployeeDefinitionProfile()
        {
            CreateMap<EmployeeDefinition, EmployeeDefinitionVm>();

            CreateMap<EmployeeDefinitionAddDto, EmployeeDefinition>();

            CreateMap<EmployeeDefinitionUpdateDto, EmployeeDefinition>();
        }
    }
}
