namespace P8TOP8
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Windows.Forms;
    using P8TOP8.Logger;
    using P8TOP8.BusinessLogic;
    using System.Configuration;
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        public void validatingCredentials(string userName, string passWord)
        {
            try
            {
                //string oracleServerCS = ConfigurationSettings.AppSettings["OracleCS"].ToString();
                //LoginBusinessLogic objLoginBusinessLogic = new LoginBusinessLogic();
                //bool isValid = objLoginBusinessLogic.validateCredentials(userName, passWord, oracleServerCS);
                //if (isValid == true)
                //{
                //    this.Hide();
                //    Home objHome = new Home();
                //    objHome.ShowDialog();
                //}
                //else
                //{
                //    MessageBox.Show("Login failed!!", "Data Migration Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //}

            }
            catch (Exception ex)
            {
               LogInfo.RegisterLogInfo("Error :" + ex.Message, "validatingCredentials", "Login", 1);
                //throw;
            }


        }
      
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtUserName.Text != "" && txtPassword.Text != "")
                {

                    validatingCredentials(txtUserName.Text, txtPassword.Text);
                   
                }
                else
                {
                    MessageBox.Show("Please Enter Credentials", "DataMigration Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnLogin_Click", "Login", 1);
                //throw;
            }

        }

        private void pbMinmize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
