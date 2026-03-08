using BDK.Backend.Core.Entities.Abstract;

namespace BDK.Backend.Entities.Dtos
{
    public class TenantAddDto : IDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Vkn { get; set; }
        public string LogoPath { get; set; }
        public string PhoneNumber { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
