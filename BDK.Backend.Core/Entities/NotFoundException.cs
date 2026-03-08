namespace BDK.Backend.Core.Entities
{
    public class NotFoundException : Exception
    {
        public NotFoundException() : base()
        {
        }

        public NotFoundException(object data)
        {
            Id = data.ToString();
        }

        public string Id { get; set; }
    }
}
