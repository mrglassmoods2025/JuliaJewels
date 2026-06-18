using log4net;
using System;
using System.Configuration;
using System.Web.UI.WebControls;
using JuliaJewels.DAL;

namespace JuliaJewels.Forms
{
    
    public partial class Login : System.Web.UI.Page
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Login));
        string cn = ConfigurationManager.ConnectionStrings["cn"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {            

            log.Info("WWE Stats Started");
        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)
        {
          //  log.Info("Login Attempt for user: " + Login1.UserName);
            using (DbManager dm = new DbManager(DataProvider.SqlServer, cn))
            {
                dm.Open();
                dm.CreateParameters(2);
                dm.AddParameters(0, "@Username", Login1.UserName);
                dm.AddParameters(1, "@Password", Login1.Password);

                dm.ExecuteReader(System.Data.CommandType.StoredProcedure, "spLogin");

                while (dm.DataReader.Read())
                {
                    if (dm.DataReader["Password"].ToString() == Login1.Password)
                    {
                        if ((bool)dm.DataReader["ChangePwd"] == true)
                        {
                            Response.Redirect("ForgotPassword.aspx?pnlChange=1");
                        }
                        else
                        {
                            log.Info("User authenticated successfully");
                            log.Info("Setting User Session and redirecting to Main.aspx");
                            Session["ID"] = dm.DataReader["UserID"].ToString();
                            Session["Role"] = dm.DataReader["Role"].ToString();
                            Session["IsWrestler"] = dm.DataReader["IsWrestler"].ToString();
                            Session["Brand"] = dm.DataReader["Brand"].ToString();
                            if (Session["IsWrestler"].ToString() == "True")
                            {
                                Response.Redirect("../Forms/Main.aspx?IsWrestler=1");
                            }
                            else
                            {
                                Response.Redirect("../Forms/Main.aspx");
                            }
                            //Session["IsVet"] = dm.DataReader["IsVeteran"]; 
                            
                        }
                    }
                }
            }
        }
    }
}