namespace P8TOP8
{

    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Windows.Forms;
    using P8TOP8.BusinessLogic;
    using P8TOP8.BusinessObjects;
    using P8TOP8.Logger;
    using System.IO;
    using System.Collections;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Threading;
using System.Net.Mail;
using System.Net;


    public partial class DataMigration : UserControl
    {
        #region DataMigration objects Declaration

        DataTable dt;
        MonitorBusinessLogic objMonitorBusinessLogic = new MonitorBusinessLogic();
        MonitorBusinessObjects objMonitorBusinessObjects = new MonitorBusinessObjects();
        MigrationandRemigration objmigrationandremigration = new MigrationandRemigration();
        PasswordHashing objPasswordHashing = new PasswordHashing();


        private bool ISTOP8migration = false;
        public int totalfilescount = 0;
        List<string> deleteFiles = new List<string>();
        private static object lockExport = new object();

        //int MigMinvalue = Convert.ToInt32(ConfigurationSettings.AppSettings["MigrationMinvalue"]);

        //int MIGMaxvalue = Convert.ToInt32(ConfigurationSettings.AppSettings["MIgrationMaxvalue"]);

        #endregion
        /// <summary>
        /// Constructor
        /// </summary>
        public DataMigration()
        {
            InitializeComponent(); ApplyRoundedButtons(this);
        }
        /// <summary>
        /// DataMigration Page Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// 
        public int failedrecords = 0;
        private void DataMigration_Load(object sender, EventArgs e)
        {
            try
            {
                btnStopMigration.Invoke(new Action(() => btnStopMigration.Enabled = false));
                LogInfo.RegisterLogInfo("Application Started", "Monitor_Load", "Monitor", 1);
                Hashtable hstblFemConfig = objMonitorBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                Hashtable hstblISConfig = objMonitorBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/SQL", "SQL");

                objMonitorBusinessObjects.MtomUrl = Convert.ToString(hstblFemConfig["MTOMURL"]);
                objMonitorBusinessObjects.FemUserName = Convert.ToString(hstblFemConfig["FEMUserName"]);
                objMonitorBusinessObjects.FemPassword = objMonitorBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword"]));
                objMonitorBusinessObjects.ObjectStore = Convert.ToString(hstblFemConfig["ObjectStore"]);
                objMonitorBusinessObjects.MtomUrl2 = Convert.ToString(hstblFemConfig["MTOMURL2"]);
                objMonitorBusinessObjects.FemUserName2 = Convert.ToString(hstblFemConfig["FEMUserName2"]);
                objMonitorBusinessObjects.FemPassword2 = objMonitorBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword2"]));
                objMonitorBusinessObjects.ObjectStore2 = Convert.ToString(hstblFemConfig["ObjectStore2"]);

                objMonitorBusinessObjects.docClassQuery = Convert.ToString(ConfigurationSettings.AppSettings["ISDocClassQuery"]);
                objMonitorBusinessObjects.RecordsCount = Convert.ToString(ConfigurationSettings.AppSettings["RecordsCount"]);
                objMonitorBusinessObjects.failedrecordsCount = Convert.ToString(ConfigurationSettings.AppSettings["failedrecordsCount"]);
                objMonitorBusinessObjects.ExtractPath = ConfigurationSettings.AppSettings["ExtractPath"].ToString();
                objMonitorBusinessObjects.AnnotationsQuery = Convert.ToString(ConfigurationSettings.AppSettings["Annationsquery"]);
                objMonitorBusinessObjects.ConvertDateQuery = ConfigurationSettings.AppSettings["ConvertDate"].ToString();

                //objMonitorBusinessObjects.oracleCS = "Data Source=" + Convert.ToString(hstblISConfig["DataSource"]) + ";Persist Security Info=True;User ID=" + Convert.ToString(hstblISConfig["UserName"]) + ";Password= " + objPasswordHashing.DecryptString(Convert.ToString(hstblISConfig["Password"])) + "";
                objMonitorBusinessObjects.SqlCS = "server=" + Convert.ToString(hstblISConfig["HostName"]) + ";database=" + Convert.ToString(hstblISConfig["DatabaseName"]) + ";User id=" + Convert.ToString(hstblISConfig["UserName"]) + ";password=" + objPasswordHashing.DecryptString(Convert.ToString(hstblISConfig["Password"])) + ";";
                objMonitorBusinessObjects.AutoRunValue = Convert.ToBoolean(ConfigurationSettings.AppSettings["AutoRun"]);
                objMonitorBusinessObjects.Category = Convert.ToString(ConfigurationSettings.AppSettings["CategoryProperty"]);
                objMonitorBusinessObjects.P8_DOC_IDFlagValue = Convert.ToBoolean(ConfigurationSettings.AppSettings["P8_DOC_IDFlagValue"]);
                objMonitorBusinessObjects.CheckSumValue = Convert.ToBoolean(ConfigurationSettings.AppSettings["CheckSum"]);
                objMonitorBusinessObjects.MailFlagValue = Convert.ToBoolean(ConfigurationSettings.AppSettings["MailFlag"]);
                objMonitorBusinessObjects.F_DocSearchQuery = Convert.ToString(ConfigurationSettings.AppSettings["F_DocSearchQuery"]);
                
                bool isCustom;
                if (bool.TryParse(ConfigurationSettings.AppSettings["IsCustomObject"], out isCustom))
                    objMonitorBusinessObjects.IsCustomObject = isCustom;
                else
                    objMonitorBusinessObjects.IsCustomObject = false;

                bool skipProps;
                if (bool.TryParse(ConfigurationSettings.AppSettings["SkipFileNetProperties"], out skipProps))
                    objMonitorBusinessObjects.SkipFileNetProperties = skipProps;
                else
                    objMonitorBusinessObjects.SkipFileNetProperties = false;

                BindTemplate();
                BindDocClass(objMonitorBusinessObjects.docClassQuery, objMonitorBusinessObjects.SqlCS);
                //if (objMonitorBusinessLogic.fnLogon(objMonitorBusinessObjects.MtomUrl, objMonitorBusinessObjects.FemUserName, objMonitorBusinessObjects.FemPassword, objMonitorBusinessObjects.ObjectStore))
                //{
                //    LogInfo.RegisterLogInfo("Source FileNet connection Success", "Monitor_Load", "Monitor", 1);
                //}
                //else
                //{
                //    MessageBox.Show("Source FileNet Connection Fail,Please Check Configurations");
                //    LogInfo.RegisterLogInfo("FileNet Connection Fail,Please Check Configurations", "DataMigration_Load", "DataMigration", 1);
                //}
                //if (objMonitorBusinessLogic.fnLogon(objMonitorBusinessObjects.MtomUrl2, objMonitorBusinessObjects.FemUserName2, objMonitorBusinessObjects.FemPassword2, objMonitorBusinessObjects.ObjectStore2))
                //{
                //    LogInfo.RegisterLogInfo("Destination FileNet connection Success", "Monitor_Load", "Monitor", 1);
                //}
                //else
                //{
                //    MessageBox.Show("Destination FileNet Connection Fail,Please Check Configurations");
                //    LogInfo.RegisterLogInfo("FileNet Connection Fail,Please Check Configurations", "DataMigration_Load", "DataMigration", 1);
                //}
                hstblFemConfig = null;
                hstblISConfig = null;
                if (objMonitorBusinessObjects.AutoRunValue == true)
                {
                    CheckApplicationStatus();
                    btnStartMigration_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DataMigration_Load", "Monitor", 1);
            }
        }
        private void CheckApplicationStatus()
        {
            try
            {
                DataTable dt = new DataTable();
                dt = objMonitorBusinessLogic.GetRecordSet(ConfigurationSettings.AppSettings["SchedularSelectQuery"], objMonitorBusinessObjects.SqlCS);
                txtFromDate.Text = Convert.ToString(Convert.ToDateTime(dt.Rows[0]["From_Date"]).ToShortDateString());
                txtToDate.Text = Convert.ToString(Convert.ToDateTime(dt.Rows[0]["todate"]).ToShortDateString());
                cmbISDocumentClass.SelectedIndex = cmbISDocumentClass.FindString(Convert.ToString(dt.Rows[0]["Document_Class"]));
                cmbTemplate.SelectedIndex = cmbTemplate.FindString(Convert.ToString(dt.Rows[0]["TemplateName"]));
                dt = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "CheckApplicationStatus", "Monitor", 1);
            }
        }
        /// <summary>
        /// Bind Template XML Name
        /// </summary>
        private void BindTemplate()
        {
            try
            {
                cmbTemplate.Items.Insert(0, "-Select-");
                string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\Templates\\";
                string[] templateNames = Directory.GetFiles(path, "*XML", SearchOption.AllDirectories);
                dt = new DataTable();
                dt.Columns.Add(new DataColumn("TemplatePath", typeof(string)));
                dt.Columns.Add(new DataColumn("TemplateName", typeof(string)));
                foreach (string item in templateNames)
                {
                    dt.Rows.Add(item, Path.GetFileNameWithoutExtension(item));
                }
                dt.Rows.InsertAt(dt.NewRow(), 0);
                cmbTemplate.DataSource = dt;
                cmbTemplate.DisplayMember = "TemplateName";
                cmbTemplate.ValueMember = "TemplatePath";

                dt = null;
                path = null;
                templateNames = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindTemplate", "Monitor", 1);
            }
        }
        /// <summary>
        /// Binding Document Class
        /// </summary>
        /// <param name="query"></param>
        /// <param name="oracleCS"></param>
        public void BindDocClass(string query, string oracleCS)
        {
            try
            {
                DataSet ds = new DataSet();
                dt = new DataTable();
                dt = objMonitorBusinessLogic.GetISDocClassNamesSql(query, oracleCS);

                if (dt.Rows.Count > 0)
                {
                    cmbISDocumentClass.DataSource = null;
                    DataRow newRow = dt.NewRow();
                    newRow["DOCCLASSCODE"] = "0";
                    newRow["DOCCLASSNAME"] = " ";
                    dt.Rows.InsertAt(newRow, 0);

                    cmbISDocumentClass.DataSource = dt;
                    cmbISDocumentClass.DisplayMember = "DOCCLASSNAME";
                    cmbISDocumentClass.ValueMember = "DOCCLASSCODE";
                }
                else
                {
                    MessageBox.Show("There is no document Classes");
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindDocClass", "ContentCopying", 1);
            }
        }
        /// <summary>
        /// Screen To Fields
        /// </summary>
        /// 
        private void ScreenToFields()
        {
            try
            {

                objMonitorBusinessObjects.DocumentClass = Convert.ToString(cmbISDocumentClass.SelectedValue);
                objMonitorBusinessObjects.TemplateName = Convert.ToString(cmbTemplate.SelectedValue);
                objMonitorBusinessObjects.FromDate = txtFromDate.Text;
                objMonitorBusinessObjects.ToDate = txtToDate.Text;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ScreenToFields", "Monitor", 1);
            }
        }
        /// <summary>
        /// Getting xml Data
        /// </summary>
        private void GetXmlData()
        {
            try
            {
                if (File.Exists(objMonitorBusinessObjects.TemplateName))
                {
                    DataSet dsXml = new DataSet();
                    dsXml.ReadXml(objMonitorBusinessObjects.TemplateName);
                    if (dsXml.Tables.Count > 0)
                    {
                        objMonitorBusinessObjects.dtDocumentClass = dsXml.Tables[0];
                        objMonitorBusinessObjects.dtProperties = dsXml.Tables[1];
                    }
                    dsXml = null;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetXmlData", "Monitor", 1);
            }
        }
        /// <summary>
        /// Decrypting Password
        /// </summary>
        /// <param name="sData"></param>
        /// <returns></returns>
        public string DecryptString(string sData)
        {
            return objPasswordHashing.DecryptString(sData);
        }
        /// <summary>
        /// Adding user defined columns to Data Table
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private DataTable AddingColumnsToISTable(DataTable dt)
        {
            try
            {
                DataColumn dcSqlServerCS = new DataColumn("OracleCS", typeof(string));
                dcSqlServerCS.DefaultValue = objMonitorBusinessObjects.oracleCS;
                dt.Columns.Add(dcSqlServerCS);

                DataColumn dcExtractPath = new DataColumn("ExtractPath", typeof(string));
                dcExtractPath.DefaultValue = objMonitorBusinessObjects.ExtractPath;
                dt.Columns.Add(dcExtractPath);
                dt.AcceptChanges();
                return dt;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "AddingColumnsToISTable", "Monitor", 1);
                return null;
            }
        }
        /// <summary>
        /// Processing Documents
        /// </summary>
        /// <param name="dr"></param>
        /// 
        private void ProcessDocuments(object dr)
        {
            lock (lockExport)
            {
                if (ISTOP8migration == true)
                {
                    object[] data = dr as object[];
                    DataRow dRow = (DataRow)data[0];
                    try
                    {
                        if (objmigrationandremigration.ProcessPendingRecordstoP8(dRow, objMonitorBusinessObjects) == true)
                        {
                            failedrecords = 0;
                            totalfilescount--;
                            //objmigrationandremigration.UpdateStatus(ConfigurationSettings.AppSettings["OraTestDB"].ToString(), "Migrated", Convert.ToString(dRow["F_DOCNUMBER"]), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate);
                            lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Text = Convert.ToString(Convert.ToInt32(lblProcessingCount.Text) + 1)));
                            //LogInfo.RegisterLogInfo("Updated document status as Migrated" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessDocuments", "Monitor", 1);
                        }
                        else
                        {
                            failedrecords++;
                            totalfilescount--;
                            lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Text = Convert.ToString(Convert.ToInt32(lblProcessingCount.Text) + 1)));
                        }
                        if (totalfilescount == 0)
                        {

                            try
                            {
                                if (tmrGetRecords.Enabled == false)
                                {
                                    this.Invoke(new Action(() => tmrGetRecords.Start()));
                                }
                            }
                            catch (Exception ex)
                            {
                                LogInfo.RegisterLogInfo("Error:" + ex.Message, "ProcessDocuments", "Monitor", 1);
                            }
                        }
                        if (failedrecords >= Convert.ToInt32(objMonitorBusinessObjects.failedrecordsCount))
                        {
                            if (objMonitorBusinessObjects.MailFlagValue == true)
                            {
                                //mail sending logic
                                try
                                {
                                    MailMessage mail = new MailMessage();
                                    mail.IsBodyHtml = true;
                                    mail.From = new MailAddress(ConfigurationSettings.AppSettings["MailToAddress"].ToString());
                                    mail.To.Add(ConfigurationSettings.AppSettings["MailToAddress"].ToString());
                                    mail.Subject = "Migration tool Stopped";
                                    mail.Body = "Migration tool Stopped, documents are failed continously. Please check";
                                    SmtpClient client = new SmtpClient("smtp.office365.com");
                                    client.Port = 587;
                                    client.EnableSsl = true;
                                    client.UseDefaultCredentials = false; // Important: This line of code must be executed before setting the NetworkCredentials object, otherwise the setting will be reset (a bug in .NET)
                                    NetworkCredential cred = new
                                    System.Net.NetworkCredential(ConfigurationSettings.AppSettings["MailFromAddress"].ToString(), ConfigurationSettings.AppSettings["MailPassword"].ToString());
                                    client.Credentials = cred;
                                    client.Send(mail);
                                    failedrecords = 0;
                                }
                                catch (Exception)
                                {
                                    failedrecords = 0;
                                }
                            }
                            btnStopMigration_Click(btnStopMigration, new EventArgs());
                            failedrecords = 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Error while processing" + ex.Message, "ProcessDocuments", "Monitor", 1);
                    }
                }
                MonitorBusinessObjects.docSearchID = "";
            }
            GC.Collect();
            GC.WaitForFullGCComplete();
        }
        /// <summary>
        /// Deleting Cache Files after migration
        /// </summary>
        /// <param name="dirPath"></param>
        private void DeleteCatchFiles(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                return;
            }
            DirectoryInfo Dr = new DirectoryInfo(dirPath);

            foreach (FileInfo cf in Dr.GetFiles())
            {

                try
                {
                    cf.Attributes = FileAttributes.Normal;
                    cf.Delete();
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Unable to delete catch : " + ex.Message, "DeleteCatchFiles", "", 1);
                }
            }
            foreach (DirectoryInfo CurDir in Dr.GetDirectories())
            {
                try
                {
                    foreach (FileInfo cf in CurDir.GetFiles())
                    {
                        cf.Attributes = FileAttributes.Normal;
                        cf.Delete();
                    }
                    foreach (DirectoryInfo subdir in CurDir.GetDirectories())
                    {
                        DeleteCatchFiles(subdir.FullName);
                    }
                    CurDir.Delete(true);
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Unable to delete catch : " + ex.Message, "DeleteCatchFiles", "", 1);
                }
            }
        }
        /// <summary>
        /// Updating Migration_Status as Inprogress..
        /// </summary>
        /// <param name="dt"></param>
        private void UpdatingRecordsToInPrgrss(DataTable dt)
        {
            try
            {
                string inProgrss = null;
                foreach (DataRow dRow in dt.Rows)
                {
                    inProgrss = inProgrss + "," + "'" + Convert.ToString(dRow["DOCUMENTID"]) + "'";
                }
                if (inProgrss.Remove(0, 1) != string.Empty)
                {
                    //objmigrationandremigration.UpdateStatus(objMonitorBusinessObjects.oracleCS, "InProgress", inProgrss.Remove(0, 1), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                    objmigrationandremigration.UpdateStatus(objMonitorBusinessObjects.SqlCS, "InProgress", inProgrss.Remove(0, 1), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, "", "", "", "", "","");
                    LogInfo.RegisterLogInfo("Updated Pending records status as InProgress for Doc IDs :" + inProgrss, "UpdatingRecordsToInPrgrss", "Monitor", 1);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Failed to updated pending records status as InProgress Error :" + ex.Message, "UpdatingRecordsToInPrgrss", "Monitor", 1);
            }
        }
        /// <summary>
        /// Adding records to ThreadPool
        /// </summary>
        private void StartProcess()
        {
            try
            {
                if (dt.Rows.Count > 0)
                {
                    totalfilescount = dt.Rows.Count;
                    try
                    {
                        Thread t = new Thread(() => UpdatingRecordsToInPrgrss(dt));
                        t.Start();
                    }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "UpdatingRecordsToInPrgrss", "Monitor", 1);
                    }

                    ThreadPool.SetMinThreads(Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMinvalue"].ToString()), Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMaxvalue"]));
                    foreach (DataRow dr in dt.Rows)
                    {
                        if (ISTOP8migration == true)
                        {
                            ThreadPool.QueueUserWorkItem(new WaitCallback(ProcessDocuments), new object[] { dr });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "StartProcess", "JobMonitor", 1);
            }

        }
        /// <summary>
        /// Start Migration Process
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStartMigration_Click(object sender, EventArgs e)
        {
            try
            {    
                if (txtFromDate.Text != string.Empty && txtToDate.Text != string.Empty)
                {
                    objMonitorBusinessObjects.MetaDataQuery = ConfigurationSettings.AppSettings["ISQuery"].ToString() + " Migration_Status='Pending' and Extracted_Status='Extracted' and object_class_id='" + cmbISDocumentClass.SelectedValue + "' AND Create_date BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                }
                else
                {
                    objMonitorBusinessObjects.MetaDataQuery = ConfigurationSettings.AppSettings["ISQuery"].ToString() + " Migration_Status='Pending' and Extracted_Status='Extracted' and object_class_id='" + cmbISDocumentClass.SelectedValue + "'";
                }
                    LogInfo.RegisterLogInfo(objMonitorBusinessObjects.MetaDataQuery, "btnStartMigration_Click", "Monitor", 1);
                    btnStartMigration.Enabled = false;
                    btnStopMigration.Enabled = true;
                    lblStatus.Visible = true;
                    lblStatus.Text = "Processing..";
                    pbLoading.Visible = true;
                    lblCount.Visible = true;
                    lblProcessingCount.Visible = true;
                    lblProcessingCount.Text = "0";
                    lblTotalCount.Text = "0";
                    lblTotalCount.Visible = true;
                    lblDivide.Visible = true;
                    ScreenToFields();
                    GetXmlData();
                    dt = new DataTable();
                    dt = objMonitorBusinessLogic.GetISRecords(objMonitorBusinessObjects);


                    if (dt.Rows.Count > 0)
                    {
                        ISTOP8migration = true;
                        lblTotalCount.Text = Convert.ToString(dt.Rows.Count);
                        bgMigration.RunWorkerAsync();
                    }
                    else
                    {
                        MessageBox.Show("There is no Pending Records to Migrate", "ISTOP8Migration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LogInfo.RegisterLogInfo("No Pending Records to Start", "GetRecords", "Monitor", 1);
                        btnStopMigration.Enabled = false;
                        btnStartMigration.Enabled = true;
                        lblStatus.Visible = false;
                        pbLoading.Visible = false;
                        lblCount.Visible = false;
                        lblProcessingCount.Visible = false;
                        lblTotalCount.Visible = false;
                        lblDivide.Visible = false;
                    }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnStartMigration_Click", "Monitor", 1);
            }
        }
        /// <summary>
        /// Stop Migration Process
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStopMigration_Click(object sender, EventArgs e)
        {
            try
            {
                ISTOP8migration = false;
                tmrGetRecords.Stop();
                if (bgMigration.IsBusy == false || bgMigration.IsBusy == true)
                {
                    bgMigration.CancelAsync();
                }
                btnStartMigration.Invoke(new Action(() => btnStartMigration.Enabled = true));
                btnStopMigration.Invoke(new Action(() => btnStopMigration.Enabled = false));
                lblStatus.Invoke(new Action(() => lblStatus.Visible = true));
                lblStatus.Invoke(new Action(() => lblStatus.Text = "Process Stopped..."));
                pbLoading.Invoke(new Action(() => pbLoading.Visible = false));
                lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Visible = true));
                lblDivide.Invoke(new Action(() => lblDivide.Visible = true));
                lblTotalCount.Invoke(new Action(() => lblTotalCount.Visible = true));
                totalfilescount = 0;

                //Updating the Documents Status as Pending
                string stopSNo = "";
                foreach (DataRow dRow in dt.Rows)
                {
                    stopSNo = stopSNo + "," + "'" + dRow["DOCUMENTID"].ToString() + "'";
                }
                if (stopSNo.Remove(0, 1) != string.Empty)
                {
                   // objmigrationandremigration.UpdateStatus(objMonitorBusinessObjects.oracleCS, "Pending", stopSNo.Remove(0, 1), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                    objmigrationandremigration.UpdateStatus(objMonitorBusinessObjects.SqlCS, "Pending", stopSNo.Remove(0, 1), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, "", "", "", "", "", "");
                }
                LogInfo.RegisterLogInfo("Migration Process Stopped By User", "btnStopMigration", "Monitor", 1);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnStopMigration_Click", "Monitor", 1);
            }
        }
        /// <summary>
        /// Timer Start
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tmrGetRecords_Tick(object sender, EventArgs e)
        {
            try
            {
                if (ISTOP8migration == true)
                {
                    this.Invoke(new Action(() => tmrGetRecords.Stop()));
                    if (bgMigration.IsBusy == false)
                    {
                        dt = new DataTable();
                        dt = objMonitorBusinessLogic.GetISRecords(objMonitorBusinessObjects);

                        if (dt.Rows.Count > 0)
                        {
                            ISTOP8migration = true;
                            lblTotalCount.Invoke(new Action(() => lblTotalCount.Text = Convert.ToString(Convert.ToInt32(lblTotalCount.Text) + Convert.ToInt32(dt.Rows.Count))));
                            StartProcess();
                        }
                        else
                        {
                            ISTOP8migration = false;
                            LogInfo.RegisterLogInfo("Migration Process Completed", "GetRecords", "Monitor", 1);
                            btnStopMigration.Invoke(new Action(() => btnStopMigration.Enabled = false));
                            btnStartMigration.Invoke(new Action(() => btnStartMigration.Enabled = true));
                            lblStatus.Invoke(new Action(() => lblStatus.Visible = true));
                            lblStatus.Invoke(new Action(() => lblStatus.Text = "Process Completed..."));
                            pbLoading.Invoke(new Action(() => pbLoading.Visible = false));
                            lblCount.Invoke(new Action(() => lblCount.Visible = true));
                            lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Visible = true));
                            lblTotalCount.Invoke(new Action(() => lblTotalCount.Visible = true));
                            lblDivide.Invoke(new Action(() => lblDivide.Visible = true));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Exception occurred ", "tmrGetRecords_Tick", "Monitor", 1);
            }
        }
        /// <summary>
        /// Back ground Worker Process
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bgMigration_DoWork(object sender, DoWorkEventArgs e)
        {
            StartProcess();
        }
        /// <summary>
        /// From Date
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dtpFromDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtFromDate.Text = dtpFromDate.Text;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "dtpFromDate_ValueChanged", "Monitor", 1);
            }
        }
        /// <summary>
        /// To Date
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dtpToDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtToDate.Text = dtpToDate.Text;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "dtpToDate_ValueChanged", "Monitor", 1);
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

