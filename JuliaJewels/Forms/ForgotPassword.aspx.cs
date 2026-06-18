using log4net;
using System;
using System.Configuration;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Web.UI;
using JuliaJewels.Classes;
using JuliaJewels.DAL;

namespace JuliaJewels.Forms
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
       private static readonly ILog log = LogManager.GetLogger(typeof(ForgotPassword));
        readonly string _cn = ConfigurationManager.ConnectionStrings["cn"].ToString();
        CssAdder aa = new CssAdder();
        //private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        Random rnd = new Random();
        private string TempPwd = string.Empty;
        private Utilities u = new Utilities();

        protected void Page_Load(object sender, EventArgs e)
        {
            //aa.AddCss(this, Session["Brand"].ToString());
            log.Info("Page Load");
            if (Request.QueryString["pnlChange"] == "1")
            {
                Panel1.Visible = false;
                Panel2.Visible = true;
            }
            else
            {
                Panel1.Visible = true;
                Panel2.Visible = false;
            }
        }
      
        private void SendEmail()
        {
            log.Info("SendEmail method called to send password reset email.");
            MailMessage mm = new MailMessage("ewood@shopliivemore.com", "wood.edward1969@gmail.com");
            try
            {
                mm.Subject = "test";
                mm.Body = "email testing";

                mm.IsBodyHtml = false;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                NetworkCredential NetworkCred = new NetworkCredential("jw.gmts@gmail.com", "J89key7!@#");
                smtp.Credentials = NetworkCred;
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                smtp.Port = 587;
                smtp.Send(mm);
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", u.Message("Email Sent"));
              
                //ClientScript.RegisterStartupScript(GetType(), "alert", "alert('Email sent.');", true);
            }
            finally
            {
                mm?.Dispose();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            log.Info(GenPassword() + " is the generated password for user: " + UserName.Text);
            using (DbManager dm = new DbManager(DataProvider.SqlServer, _cn))
            {
                dm.Open();
                dm.CreateParameters(3);
                dm.AddParameters(0, "@UserName", UserName.Text);
                TempPwd = GenPassword();
                dm.AddParameters(1, "@Password", GenPassword());
                dm.AddParameters(2, "@ChangePwd", true);

                dm.ExecuteNonQuery(CommandType.StoredProcedure, "spChangePassword");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", u.Message("Please copy the code down to use as a temp password.The code is " + TempPwd));
            }
        }

        private string GenPassword()
        {
            //log.Info("Generating temporary password for user: " + UserName.Text);
            var pwd = Convert.ToString(rnd.Next(4, 10));
            return pwd;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
           log.Info("Attempting to update password for user: " + UserName.Text);
            if (pwd == VerifyPwd)
            {
                using (DbManager dm = new DbManager(DataProvider.SqlServer, _cn))
                {
                    dm.Open();
                    dm.CreateParameters(3);
                    dm.AddParameters(0, "@UserName", UserName.Text);
                    dm.AddParameters(1, "@Password", pwd.Text);
                    dm.AddParameters(2, "@ChangePwd", false);

                    dm.ExecuteNonQuery(CommandType.StoredProcedure, "spChangePassword");
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", u.Message("The password haS been changed"));
                    
                    Response.Redirect("Login.aspx");
                }
            }
        }
    }
}