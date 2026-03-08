namespace BDK.Backend.Entities.Dtos
{
    public class TaskManagementNotificationDto
    {
        public List<string> Emails { get; set; }
        public string UserName { get; set; }
        public string TaskCode { get; set; }
        public string JobDesc { get; set; }
        public byte OldStatus { get; set; }
        public byte Status { get; set; }
        public string Explanation { get; set; }
    }
}
