using BDK.Backend.Entities.Enums;
namespace BDK.Backend.Entities.Dtos
{
    public class FileManagementAddDto
    {
        public BdkModuleEnum FileContent { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
    }
}
