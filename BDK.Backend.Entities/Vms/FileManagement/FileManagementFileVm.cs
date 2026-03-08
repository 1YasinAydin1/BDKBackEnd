using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Vms
{
    public class FileManagementFileVm
    {
        public string path { get; set; }
        public BdkModuleEnum type { get; set; }
    }
}
