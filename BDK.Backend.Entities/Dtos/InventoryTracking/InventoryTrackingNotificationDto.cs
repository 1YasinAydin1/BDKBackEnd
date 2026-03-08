namespace BDK.Backend.Entities.Dtos
{
    public class InventoryTrackingNotificationDto
    {
        public List<string> Emails { get; set; }
        public string UserName { get; set; }
        public string InventoryName { get; set; }
        public string Quantity { get; set; }
        public string MinQuantity { get; set; }
        public string CurrentQuantity { get; set; }
        public string OldQuantity { get; set; }
    }
}
