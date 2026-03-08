using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class TimeSheetProfile : Profile
    {
        public TimeSheetProfile()
        {
            CreateMap<TimeSheet, TimeSheetVm>()
            .ForMember(dest => dest.TimeSheetStatus,
               opt => opt.MapFrom(src => (byte?)src.TimeSheetStatus));
            CreateMap<TimeSheetContentAddDto, TimeSheet>();
        }
    }
}
