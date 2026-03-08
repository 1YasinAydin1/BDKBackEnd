using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class ProgressPaymentProfile : Profile
    {
        public ProgressPaymentProfile()
        {
            CreateMap<ProgressPayment, ProgressPaymentVm>();

            CreateMap<ProgressPaymentUpdateDto,ProgressPayment>();
            CreateMap<ProgressPaymentAddDto, ProgressPayment>();
        }
    }
}
