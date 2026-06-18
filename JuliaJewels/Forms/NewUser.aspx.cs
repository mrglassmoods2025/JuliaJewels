using log4net;
using System;
using System.Configuration;
using JuliaJewels.Classes;
using JuliaJewels.DAL;

namespace JuliaJewels.Forms
{
    public partial class NewUser : System.Web.UI.Page
    {
      
        string cn = ConfigurationManager.ConnectionStrings["cn"].ToString();
        private static readonly ILog log = LogManager.GetLogger(typeof(NewUser));
        private Utilities u = new Utilities();
        //CssAdder aa = new CssAdder();
        protected void Page_Load(object sender, EventArgs e)
        {
            //aa.AddCss(this, Session["Brand"].ToString());
        }

        private void ClearFields()
        {

        }
        protected void ddlUserState_Load(object sender, EventArgs e)
        {
            try
            {
                DbManager dm = new DbManager(DataProvider.SqlServer, cn);
                try
                {
                    dm.Open();
                    dm.ExecuteReader(System.Data.CommandType.StoredProcedure, "spLoadStates");

                    ddlUserState.Items.Add("---->Select One<-----");
                    while (dm.DataReader.Read())
                    {
                        ddlUserState.Items.Add(dm.DataReader["StateAbbr"].ToString());
                    }
                }
                finally
                {
                    dm?.Dispose();
                }
            }
            catch (Exception ex) 
            {
                log.Error("There is an error " + ex.Message);
            }
            finally { }
        }

        protected void txtUserName_Unload(object sender, EventArgs e)
        {
          // aa.AddCss(this, Session["Brand"].ToString());
            DbManager dm = new DbManager(DataProvider.SqlServer, cn);
            try
            {
                dm.Open();
                dm.CreateParameters(1);

                dm.AddParameters(0, "@UserName", txtUserName.Text);
                dm.ExecuteReader(System.Data.CommandType.StoredProcedure, "spIsUserInDB");

                while (dm.DataReader.Read())
                {
                    if (dm.DataReader["UserName"].ToString().Length > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", u.Message("The user is already in the database.Please enter a new user"));
                    }
                }
            }
            finally
            {
                dm?.Dispose();
            }
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            DbManager dm = new DbManager(DataProvider.SqlServer, cn);
            try
            {
                log.Info("Adding new user " + txtUserFName + " " + txtUserLName );
                dm.Open();
                dm.CreateParameters(13);
                dm.AddParameters(0, "@firstName", txtUserFName.Text);
                dm.AddParameters(1, "@LastName", txtUserLName.Text);
                dm.AddParameters(2, "@Address", txtUserAddress.Text);
                dm.AddParameters(3, "@Address2", txtUserAddress2.Text);
                dm.AddParameters(4, "@City", txtUserCity.Text);
                dm.AddParameters(5, "@State", ddlUserState.SelectedValue.ToString());
                dm.AddParameters(6, "@ZipCode", txtUserZipCode.Text);
                dm.AddParameters(7, "@EmailAddress", txtUserEmailAddress.Text);
                dm.AddParameters(8, "@UserName", txtUserName.Text);
                dm.AddParameters(9, "@Password", txtPassword.Text);
                dm.AddParameters(10, "@PhoneNumber", txtUserPhone.Text);
                dm.AddParameters(11, "@Role", GetRoleID(ddlRole.SelectedValue));
                dm.AddParameters(12, "@DOB", txtDOB.Text);
                

            dm.ExecuteNonQuery(System.Data.CommandType.StoredProcedure, "spAddUser");

                log.Info("New User has been added");
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", u.Message("New User Added"));
                clear();
            }
            finally
            {
                dm?.Dispose();
            }
        }

        private int GetRoleID(string Desc)
        {
            int roleID = 0;
            DbManager dm = new DbManager(DataProvider.SqlServer, cn);
            try
            {
                dm.Open();
                dm.CreateParameters(1);
                dm.AddParameters(0, "@RoleDesc", Desc);

                dm.ExecuteReader(System.Data.CommandType.StoredProcedure, "spGetRoleID");

                while(dm.DataReader.Read())
                {
                    roleID = Convert.ToInt32(dm.DataReader["RoleID"]);
                }
            }
            finally
            {
                dm?.Dispose();
            }

            return roleID;
        }

        private void clear()
        {
            log.Info("Cleating all fields");
           txtUserFName.Text = string.Empty;
           txtUserLName.Text = string.Empty;
           txtUserAddress.Text = string.Empty;
           txtUserAddress2.Text = string.Empty; 
           txtUserCity.Text = string.Empty;
           ddlUserState.SelectedIndex = 0;
           txtUserZipCode.Text = string.Empty;
           txtUserEmailAddress.Text = string.Empty;
           txtUserName.Text = string.Empty;
           txtPassword.Text = string.Empty;
           txtUserPhone.Text = string.Empty;
         
        }
        
        protected void ddlRole_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack) return;

            DbManager dm = new DbManager(DataProvider.SqlServer, cn);
            try
            {
                dm.Open();
                dm.ExecuteReader(System.Data.CommandType.StoredProcedure, "spGetRole");

                while(dm.DataReader.Read())
                {
                    ddlRole.Items.Add(dm.DataReader["RodeDesc"].ToString());
                }
            }
            finally
            {
                dm?.Dispose();
            }
        }
    }
}