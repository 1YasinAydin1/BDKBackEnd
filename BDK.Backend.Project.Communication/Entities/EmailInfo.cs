namespace BDK.Backend.Project.Communication.Entities
{
    public class EmailInfo
    {
        public string FromMail { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public bool UseSsl { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

    }
}
