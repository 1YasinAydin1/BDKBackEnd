using AutoMapper;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Vms;

namespace BDK.Backend.Business.Profiles
{
    public class FileManagementProfile : Profile
    {
        public FileManagementProfile()
        {
            CreateMap<FileManagement, FileManagementVm>();
        }
    }
}
