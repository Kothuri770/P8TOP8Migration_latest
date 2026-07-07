namespace P8TOP8
{
    using System;
    using System.Windows.Forms;
    using P8TOP8.Logger;
    using P8TOP8.BusinessLogic;
    using P8TOP8.BusinessObjects;
    using System.IO;
    public partial class Configurations : UserControl
    {
        public Configurations()
        {
            InitializeComponent(); ApplyRoundedButtons(this);
        }
        #region Configuration Objects Declaration
        ConfigurationBusinessObjects objConfigurationBusinessObjects = new ConfigurationBusinessObjects();
        ConfigurationBusinessLogic objConfigurationBusinessLogic = new ConfigurationBusinessLogic();
        public static string xmlFileName = Path.Combine(Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath), @"ISTOP8Config.XML");
        #endregion
        /// <summary>
        /// Configurations Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Configurations_Load(object sender, EventArgs e)
        {
            cmdSourcesystem.SelectedIndex = 0;
            getXmlConfigurations();
        }
        /// <summary>
        /// Screent To Fields
        /// </summary>
        /// 
        private void ScreenToFields()
        {
            try
            {
                if (objConfigurationBusinessObjects == null)
                {
                    objConfigurationBusinessObjects = new ConfigurationBusinessObjects();
                }
                if (cmdSourcesystem.SelectedItem.ToString() == "Database")
                {
                    objConfigurationBusinessObjects.SourceSystem = cmdSourcesystem.SelectedItem.ToString();
                    objConfigurationBusinessObjects.HostName = txtDataSource.Text;
                    objConfigurationBusinessObjects.DatabaseName = textDatabasename.Text;
                    objConfigurationBusinessObjects.UserName = txtUserId.Text;
                    objConfigurationBusinessObjects.Password = objConfigurationBusinessLogic.EncryptString(txtPassword.Text);
                    objConfigurationBusinessObjects.PortNumber = txtPortNumber.Text;
                }
                if (cmdSourcesystem.SelectedItem.ToString() == "Source / Target")
                {
                    objConfigurationBusinessObjects.MtomUrl = txtMtomUrl.Text;
                    objConfigurationBusinessObjects.FemUserName = txtFemUserName.Text;
                    objConfigurationBusinessObjects.FemPassword = objConfigurationBusinessLogic.EncryptString(txtFemPassword.Text);
                    objConfigurationBusinessObjects.ObjectStore = txtObjectStore.Text;
                    objConfigurationBusinessObjects.MtomUrl2 = txtMtomUrl2.Text;
                    objConfigurationBusinessObjects.FemUserName2 = txtFemUserName2.Text;
                    objConfigurationBusinessObjects.FemPassword2 = objConfigurationBusinessLogic.EncryptString(txtFemPassword2.Text);
                    objConfigurationBusinessObjects.ObjectStore2 = txtObjectStore2.Text;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ScreenToFields", "Configurations", 1);
            }
        }
        /// <summary>
        /// Objects To Screen
        /// </summary>
        private void ObjectToScreen()
        {
            try
            {
                if (Convert.ToString(cmdSourcesystem.SelectedItem) == "Database")
                {
                    cmdSourcesystem.SelectedValue = objConfigurationBusinessObjects.SourceSystem;
                    txtDataSource.Text = objConfigurationBusinessObjects.HostName;
                    textDatabasename.Text = objConfigurationBusinessObjects.DatabaseName;
                    txtUserId.Text = objConfigurationBusinessObjects.UserName;
                    txtPassword.Text = objConfigurationBusinessLogic.DecryptString(objConfigurationBusinessObjects.Password);
                    txtPortNumber.Text = objConfigurationBusinessObjects.PortNumber;

                }
                if (Convert.ToString(cmdSourcesystem.SelectedItem) == "Source / Target")
                {
                    txtMtomUrl.Text = objConfigurationBusinessObjects.MtomUrl;
                    txtFemUserName.Text = objConfigurationBusinessObjects.FemUserName;
                    txtFemPassword.Text = objConfigurationBusinessLogic.DecryptString(objConfigurationBusinessObjects.FemPassword);
                    txtObjectStore.Text = objConfigurationBusinessObjects.ObjectStore;

                    txtMtomUrl2.Text = objConfigurationBusinessObjects.MtomUrl2;
                    txtFemUserName2.Text = objConfigurationBusinessObjects.FemUserName2;
                    txtFemPassword2.Text = objConfigurationBusinessLogic.DecryptString(objConfigurationBusinessObjects.FemPassword2);
                    txtObjectStore2.Text = objConfigurationBusinessObjects.ObjectStore2;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ObjectToScreen", "Configurations", 1);
            }
        }
        /// <summary>
        /// GetXmlConfiguration
        /// </summary>
        private void getXmlConfigurations()
        {
            try
            {
                if (Convert.ToString(cmdSourcesystem.SelectedItem) == "Database")
                {
                    objConfigurationBusinessObjects = objConfigurationBusinessLogic.getReposiotryConfigDetails(xmlFileName, "ISTOP8Config/SQL", "SQL");
                    ObjectToScreen();
                }
                else
                {
                    objConfigurationBusinessObjects = objConfigurationBusinessLogic.getReposiotryConfigDetails(xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                    ObjectToScreen();
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getXmlConfigurations", "Configurations", 1);
            }
        }
        /// <summary>
        /// ClearText
        /// </summary>
        /// <param name="pnlISConfiguration"></param>
        private void clearText(Control pnlISConfiguration)
        {
            try
            {
                foreach (Control c in pnlISConfiguration.Controls)
                {
                    if (c is TextBox)
                    {
                        TextBox txt = c as TextBox;
                        if (txt != null)
                        {
                            txt.Text = "";
                        }
                    }
                    if (c is ComboBox)
                    {
                        ComboBox cmb = c as ComboBox;
                        if (cmb.SelectedIndex >= 0)
                        {
                            cmb.SelectedIndex = -1;
                        }
                    }
                    if (c.Controls.Count > 0)
                    {
                        clearText(c);
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "clearText", "Configurations", 1);
            }
            //ClearInputs(ctrl.Controls);
        }
        /// <summary>
        /// Fem Details Save
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFemSave_Click(object sender, EventArgs e)
        {
            try
            {
                Loading objLoading = new Loading();
                objLoading.Show();
                ScreenToFields();
                objConfigurationBusinessLogic.writeXmlData(xmlFileName, "ISTOP8Config/FileNet", objConfigurationBusinessObjects);
                MessageBox.Show("FileNet Configurations Added");
                objConfigurationBusinessObjects = null;
                objLoading.Close();
                objLoading = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnFemSave_Click", "Configuration", 1);
                // throw;
            }
        }
        /// <summary>
        /// Test Fem connection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                Loading objLoading = new Loading();
                objLoading.Show();
                if (objConfigurationBusinessLogic.Connection(txtMtomUrl.Text, txtFemUserName.Text, txtFemPassword.Text))
                {
                    objLoading.Close();
                    MessageBox.Show("Filenet Connection Success", "FEM Server Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    objLoading.Close();
                    MessageBox.Show("Unable to loging to CE", "FEM server Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                objLoading = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnTest_Click", "FileNetConfiguration", 1);
            }
        }
        /// <summary>
        /// IS Configuration Save
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnISSave_Click(object sender, EventArgs e)
        {
            try
            {
                Loading objLoading = new Loading();
                objLoading.Show();
                ScreenToFields();
                objConfigurationBusinessLogic.writeXmlData(xmlFileName, "ISTOP8Config/SQL", objConfigurationBusinessObjects);
                objLoading.Close();
                objLoading = null;
                MessageBox.Show("DataBase Configurations Added");
                objConfigurationBusinessObjects = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnISSave_Click", "Configuration", 1);

            }
        }
        /// <summary>
        /// Selecting Source System Type
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmdSourcesystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                getXmlConfigurations();
                switch (cmdSourcesystem.SelectedIndex)
                {
                    case 0:
                        pnlFemConfigurations.Visible = true;
                        pnlISConfiguration.Visible = false;
                        //lblStatus.Text = "FileNet Configuration";
                        break;
                    case 1:
                        pnlISConfiguration.Visible = true;
                        pnlFemConfigurations.Visible = false;
                        //lblStatus.Text = "IS Configuration";
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "cmdSourcesystem_SelectedIndexChanged", "Configurations", 1);

            }
        }
        /// <summary>
        /// Test Connection OracleDB
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDBTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                string connection = "Data Source=" + txtDataSource.Text + ";Persist Security Info=True;User ID=" + txtUserId.Text + ";Password= " + txtPassword.Text + "";
                //string connection = "server=" + txtDataSource.Text + ";Port="+txtPortNumber.Text+";database=" + textDatabasename.Text + ";uid=" + txtUserId.Text + ";password=" + txtPassword.Text + ";";
                if (objConfigurationBusinessLogic.GetsqlConnection(connection))
                {
                    MessageBox.Show("Test Connection Success");
                    LogInfo.RegisterLogInfo("DB_ConnectionStatus", "Connection Success", "Configuration", 1);
                }
                else
                {
                    MessageBox.Show("Test Connection Failed" + MonitorBusinessObjects.ErrorInfo);
                    LogInfo.RegisterLogInfo("DB_ConnectionStatus " + MonitorBusinessObjects.ErrorInfo, "btnDBTestConnection_Click", "Configuration", 1);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message.ToString());
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnDBTestConnection_Click", "Configuration", 1);
            }
        }
        /// <summary>
        /// Test Connection ImageServices
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btnFemDestinationTest_Click(object sender, EventArgs e)
        {
            try
            {
                Loading objLoading = new Loading();
                objLoading.Show();
                if (objConfigurationBusinessLogic.Connection(txtMtomUrl2.Text, txtFemUserName2.Text, txtFemPassword2.Text))
                {
                    objLoading.Close();
                    MessageBox.Show("Filenet Connection Success", "FEM Server Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    objLoading.Close();
                    MessageBox.Show("Unable to loging to CE", "FEM server Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                objLoading = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnTest_Click", "FileNetConfiguration", 1);
            }
        }

   
    
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern System.IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private void ApplyRoundedButtons(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control c in parent.Controls)
            {
                if (c is System.Windows.Forms.Button btn)
                {
                    btn.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 15, 15));
                }
                else if (c.HasChildren)
                {
                    ApplyRoundedButtons(c);
                }
            }
        }
}
}

