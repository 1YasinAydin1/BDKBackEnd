using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class InventoryReportProfile : Profile
    {
        public InventoryReportProfile()
        {
            CreateMap<InventoryReport, InventoryReportVm>()
                .ForMember(dest => dest.InventoryName,
                           opt => opt.MapFrom(src => src.InventoryTracking.MainProductType.Name
                                                + " - " +
                                                src.InventoryTracking.SubProductType.Name))
                .ForMember(dest => dest.InventoryUnitOfMeasurement,
                           opt => opt.MapFrom(src => src.InventoryTracking.UnitOfMeasurement))
                .ForMember(dest => dest.InventoryLocationName,
                           opt => opt.MapFrom(src => src.InventoryTracking.Location.Definition_));

            CreateMap<InventoryReportAddDto, InventoryReport>();
        }
    }
}
