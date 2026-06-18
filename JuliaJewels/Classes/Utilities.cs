using log4net;
using System;
using System.Configuration;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Text;
using JuliaJewels.DAL;

namespace JuliaJewels.Classes
{
    public class Utilities
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Utilities));

        public int GetWrestlerID(string wrestlerName)
        {
            int wrestlerID = 0;
            using (DbManager dm = new DbManager(DataProvider.SqlServer, ConfigurationManager.ConnectionStrings["cn"].ToString()))
            {
                dm.Open();
                dm.CreateParameters(1);
                dm.AddParameters(0, "@WrestlerName", wrestlerName);
                wrestlerID = Convert.ToInt32(dm.ExecuteScalar(CommandType.StoredProcedure, "spGetWrestlerID"));
            }
            return wrestlerID;
        }

        public void SendEmail(string To, string From, string subject, string message)
        {
            log.Info("SendEmail method called to send password reset email.");
            using (MailMessage mm = new MailMessage(To, From))
            {
                mm.Subject = subject;
                mm.Body = message;

                mm.IsBodyHtml = false;
                mm.To.Add(To);
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                NetworkCredential NetworkCred = new NetworkCredential("jerrywood840@gmail.com", "xijz aiwh cmsv pred");
                smtp.Credentials = NetworkCred;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Port = 587;
                smtp.Send(mm);
            }
        }

        public int getUserID(string LoginName)
        {
            int userID = 0;
            using (DbManager dm = new DbManager(DataProvider.SqlServer, ConfigurationManager.ConnectionStrings["cn"].ToString()))
            {
                dm.Open();
                dm.CreateParameters(1);
                dm.AddParameters(0, "@UserName", LoginName);
                userID = Convert.ToInt32(dm.ExecuteScalar(CommandType.StoredProcedure, "spGetUserID"));
            }
            return userID;
        }

        public string Message(string Message)
        {
            string msg = string.Empty;
            StringBuilder sb = new StringBuilder();
            sb.Append("<script type = 'text/javascript'>");
            sb.Append("window.onload=function(){");
            sb.Append("alert('");
            sb.Append(Message);
            sb.Append("')};");
            sb.Append("</script>");

            msg = sb.ToString();

            return msg;
        }
    }

}