namespace BDK.Backend.Entities.Dtos
{
    public class CreatePasswordDto
    {
        public Guid PsrGuid { get; set; }
        public string Password { get; set; }
    }
}
