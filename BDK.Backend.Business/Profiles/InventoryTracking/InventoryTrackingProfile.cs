using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;
namespace BDK.Backend.Business.Profiles
{
    public class InventoryTrackingProfile : Profile
    {
        public InventoryTrackingProfile()
        {
            CreateMap<InventoryTracking, InventoryTrackingVm>()
                .ForMember(dest => dest.UserNames,
                           opt => opt.MapFrom(src =>
                               string.Join(", ", src.InventoryUsers.Select(su => su.User.FirstName + " " + su.User.LastName).ToList())));

            CreateMap<InventoryTrackingAddDto, InventoryTracking>();
            CreateMap<InventoryTrackingUpdateDto, InventoryTracking>();
        }
    }
}
