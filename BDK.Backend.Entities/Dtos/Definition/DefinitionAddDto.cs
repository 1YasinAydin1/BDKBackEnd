using BDK.Backend.Entities.Enums;

namespace BDK.Backend.Entities.Dtos
{
    public class DefinitionAddDto
    {
        public BdkModuleEnum ModuleType { get; set; }
        public DefinitionEnum DefinitionType { get; set; }
        public string Name { get; set; }
        public string Definition_ { get; set; }
        public Guid? ParentDefinitionId { get; set; }
    }
}
