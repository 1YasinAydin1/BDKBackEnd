using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class PeriodicInspectionProfile : Profile
    {
        public PeriodicInspectionProfile()
        {
            CreateMap<PeriodicInspection, PeriodicInspectionVm>();

            CreateMap<PeriodicInspectionUpdateDto, PeriodicInspection>();
            CreateMap<PeriodicInspectionAddDto, PeriodicInspection>();

        }
    }
}
