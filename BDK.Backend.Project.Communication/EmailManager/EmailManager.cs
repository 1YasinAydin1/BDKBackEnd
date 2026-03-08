using BDK.Backend.Core.CrossCuttingConcerns;
using BDK.Backend.Core.CrossCuttingConcerns.Logging.SeriLog;
using BDK.Backend.Entities.Concrete;
using BDK.Backend.Entities.Dtos;
using BDK.Backend.Entities.Enums;
using BDK.Backend.Helper.AppSetting;
using BDK.Backend.Project.Communication.Entities;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace BDK.Backend.Project.Communication.EmailManager
{
    public class EmailManager(ISeriLogService _seriLogService) : IEmailManager
    {

        private readonly EmailInfo emailInfo = new EmailInfo()
        {
            FromMail = "bdkyapiinsaat@gmail.com",
            Host = "smtp.gmail.com",
            Password = "gken ublp wovz rgry",
            Port = 587,
            Name = "BDK",
            UseSsl = true
        };

        public void SendCreatePasswordEmail(Guid psrGuid, string userMail)
        {

            string contentRootPath = Directory.GetCurrentDirectory();
            string webRootPath = Path.Combine(contentRootPath, "wwwroot");

            var pathToFile = webRootPath + "/MailTemplates/create-password.html";
            var builder = new BodyBuilder();
            var logoUrl = AppSettings.BackEndUrl + "/Content/BDKLogo/logo.png";

            using (StreamReader sourceReader = File.OpenText(pathToFile))
            {
                builder.HtmlBody = sourceReader.ReadToEnd();
            }

            var link = AppSettings.FrontEndUrl + "/new-password/" + psrGuid;
            string htmlBody = builder.HtmlBody.Replace("{{LINK}}", link).Replace("{{LOGO}}", logoUrl);

            var mailMessage = new MailMessage(emailInfo.FromMail, userMail)
            {
                Subject = $"{emailInfo.Name} Şifre Oluşturma",
                IsBodyHtml = true,
                Body = htmlBody
            };
            EmailInformation(mailMessage, emailInfo);
        }

        public void SendInventoryNotificationPasswordEmail(InventoryTrackingNotificationDto dto)
        {

            string contentRootPath = Directory.GetCurrentDirectory();
            string webRootPath = Path.Combine(contentRootPath, "wwwroot");

            var pathToFile = webRootPath + "/MailTemplates/inventory-notification.html";
            var builder = new BodyBuilder();
            var logoUrl = AppSettings.BackEndUrl + "/Content/BDKLogo/logo.png";

            using (StreamReader sourceReader = File.OpenText(pathToFile))
            {
                builder.HtmlBody = sourceReader.ReadToEnd();
            }

            string htmlBody = builder.HtmlBody.Replace("{{USER}}", dto.UserName)
                                              .Replace("{{INVENTORY}}", dto.InventoryName)
                                              .Replace("{{OLDQUANTITY}}", dto.OldQuantity)
                                              .Replace("{{QUANTITY}}", dto.Quantity)
                                              .Replace("{{CURRENTQUANTITY}}", dto.CurrentQuantity)
                                              .Replace("{{MINQUANTITY}}", dto.MinQuantity)
                                              .Replace("{{LOGO}}", logoUrl);
            

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailInfo.FromMail),
                Subject = $"{emailInfo.Name} - Asgari Stok Bildirimi",
                IsBodyHtml = true,
                Body = htmlBody
            };
            foreach (var Email in dto.Emails)
                mailMessage.To.Add(Email);
            
            EmailInformation(mailMessage, emailInfo);
        }

        public void SendTaskManagementNotificationUpdateEmail(TaskManagementNotificationDto dto)
        {
            string contentRootPath = Directory.GetCurrentDirectory();
            string webRootPath = Path.Combine(contentRootPath, "wwwroot");

            var pathToFile = webRootPath + "/MailTemplates/task-update-notification.html";
            var builder = new BodyBuilder();
            var logoUrl = AppSettings.BackEndUrl + "/Content/BDKLogo/logo.png";

            using (StreamReader sourceReader = File.OpenText(pathToFile))
            {
                builder.HtmlBody = sourceReader.ReadToEnd();
            }

            string[] taskManagementStatus = ["Yeni","Tamamlandı","Beklemede","Tamamlanamadı"];

            string htmlBody = builder.HtmlBody.Replace("{{USER}}", dto.UserName)
                                              .Replace("{{TASKCODE}}", dto.TaskCode)
                                              .Replace("{{JOBDESC}}", dto.JobDesc)
                                              .Replace("{{OLDSTATUSCLASS}}", ((TaskManagementStatus)dto.OldStatus).ToString())
                                              .Replace("{{OLDSTATUS}}", taskManagementStatus[dto.OldStatus])
                                              .Replace("{{STATUSCLASS}}", ((TaskManagementStatus)dto.Status).ToString())
                                              .Replace("{{STATUS}}", taskManagementStatus[dto.Status])
                                              .Replace("{{EXPLANATION}}", dto.Explanation)
                                              .Replace("{{LOGO}}", logoUrl);


            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailInfo.FromMail),
                Subject = $"{emailInfo.Name} - İş Takip Bildirimi",
                IsBodyHtml = true,
                Body = htmlBody
            };
            foreach (var Email in dto.Emails)
                mailMessage.To.Add(Email);

            EmailInformation(mailMessage, emailInfo);
        }

        public void SendPeriodicInspectionNotificationEmail(List<PeriodicInspection> periodics,List<string> users)
        {
            string contentRootPath = Directory.GetCurrentDirectory();
            string webRootPath = Path.Combine(contentRootPath, "wwwroot");

            var pathToFile = webRootPath + "/MailTemplates/periodic-inspection-notificaiton.html";
            var builder = new BodyBuilder();
            var logoUrl = AppSettings.BackEndUrl + "/Content/BDKLogo/logo.png";

            using (StreamReader sourceReader = File.OpenText(pathToFile))
            {
                builder.HtmlBody = sourceReader.ReadToEnd();
            }


            var datasBuilder = new StringBuilder();

            foreach (var periodic in periodics)
            {
                datasBuilder.AppendFormat(@"
                    <p>
                        <span class=""info"">{0}</span> lokasyonunda, demirbaş adı : 
                        <span class=""info"">{1}</span> olan muayenenin tarihi dolmak üzeredir.
                    </p>
                    <p>
                        Muayene Başlangıç tarihi : <span class=""startDate"">{2:dd.MM.yyyy}</span>
                    </p>
                    <p>
                        Muayene Bitiş tarihi : <span class=""endDate"">{3:dd.MM.yyyy}</span>
                    </p>",
                periodic.Location.Definition_,
                periodic.SubFixture.Definition_,
                periodic.PeriodicStartDate,
                periodic.PeriodicFinishDate);
            }

            string htmlBody = builder.HtmlBody.Replace("{{DATA}}", datasBuilder.ToString())
                                              .Replace("{{LOGO}}", logoUrl);

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailInfo.FromMail),
                Subject = $"{emailInfo.Name} - Muayene Bildirimi",
                IsBodyHtml = true,
                Body = htmlBody
            };
            foreach (var email in users)
                mailMessage.To.Add(email);

            EmailInformation(mailMessage, emailInfo);
        }


        private void EmailInformation(MailMessage mail, EmailInfo emailInfo)
        {
            try
            {
                var client = new SmtpClient
                {
                    Port = emailInfo.Port,
                    EnableSsl = emailInfo.UseSsl,
                    Host = emailInfo.Host,
                    Timeout = 20000
                };

                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(emailInfo.FromMail, emailInfo.Password);

                client.Send(mail);
            }
            catch (Exception e)
            {
                _seriLogService.Error(new { mail.From, mail.To, mail.Subject, mail.Body, mail.Headers }, e, LogType.Mail);
            }
        }

    }
}
