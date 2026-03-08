namespace BDK.Backend.Entities.Dtos
{
    public class UserAddDto
    {
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsInventoryAuthority { get; set; }
    }
}
