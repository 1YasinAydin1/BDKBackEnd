
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;

namespace BDK.Backend.Project.Communication.EmailManager
{
    public interface IEmailManager
    {
        void SendCreatePasswordEmail(Guid psrGuid, string userMail);
        void SendInventoryNotificationPasswordEmail(InventoryTrackingNotificationDto dto);
        void SendPeriodicInspectionNotificationEmail(List<PeriodicInspection> periodics, List<string> users);
        void SendTaskManagementNotificationUpdateEmail(TaskManagementNotificationDto dto);
    }
}
