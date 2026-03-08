using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    internal class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            CreateMap<Document, DocumentVm>();
            CreateMap<DocumentAddDto, Document>();
        }
    }
}
