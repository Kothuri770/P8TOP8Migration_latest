namespace P8TOP8
{
    using System;
    using System.Data;
    using System.Windows.Forms;
    using System.Configuration;
    using P8TOP8.BusinessObjects;
    using P8TOP8.BusinessLogic;
    using System.Collections;
    using P8TOP8.Logger;
    using System.Threading;
    using System.Globalization;

    public partial class DataExtraction : UserControl
    {
        #region DataExtration objects Declaration
        ContentCopyingBusinessLogic objContentCopyingBusinessLogic = new ContentCopyingBusinessLogic();
        ContentCopyingBusinessObjects objContentCopyingBusinessObjects = new ContentCopyingBusinessObjects();
        DataTable dt;
        PasswordHashing objPasswordHashing = new PasswordHashing();
        public int totalfilescount = 0;
        bool imageExtraction = false;
        private static object lockExport = new object();
        int Minvalue = Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMinvalue"]);
        int Maxvalue = Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMaxvalue"]);
        #endregion
        public DataExtraction()
        {
            InitializeComponent(); ApplyRoundedButtons(this);
        }
        /// <summary>
        /// Binding Document Class
        /// </summary>
        /// <param name="query"></param>
        /// <param name="oracleCS"></param>
        MonitorBusinessLogic objMonitorBusinessLogic = new MonitorBusinessLogic();
        public void BindDocClass(string query, string oracleCS)
        {
            try
            {
                dt = new DataTable();

                dt = objMonitorBusinessLogic.GetISDocClassNamesSql(query, oracleCS);

                if (dt.Rows.Count > 0)
                {
                    cmbDocumentClass.DataSource = null;
                    DataRow newRow = dt.NewRow();
                    newRow["DOCCLASSCODE"] = "0";
                    newRow["DOCCLASSNAME"] = " ";
                    dt.Rows.InsertAt(newRow, 0);

                    cmbDocumentClass.DataSource = dt;
                    cmbDocumentClass.DisplayMember = "DOCCLASSNAME";
                    cmbDocumentClass.ValueMember = "DOCCLASSCODE";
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
        /// AddingColumnsToISTable
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private DataTable AddingColumnsToISTable(DataTable dt)
        {
            try
            {

                DataColumn dcSqlServerCS = new DataColumn("OracleCS", typeof(string));
                dcSqlServerCS.DefaultValue = objContentCopyingBusinessObjects.oracleCS;
                dt.Columns.Add(dcSqlServerCS);


                DataColumn dcExtractPath = new DataColumn("ExtractPath", typeof(string));
                dcExtractPath.DefaultValue = objContentCopyingBusinessObjects.ExtractPath;
                dt.Columns.Add(dcExtractPath);

                //DataColumn dcBackup = new DataColumn("BackupPath", typeof(string));
                //dcBackup.DefaultValue = objContentCopyingBusinessObjects.BackupPath;
                //dt.Columns.Add(dcBackup);

                DataColumn dcAnnotationID = new DataColumn("DocID", typeof(string));
                dcAnnotationID.DefaultValue = "";
                dt.Columns.Add(dcAnnotationID);

                DataColumn dcLibName = new DataColumn("LibName", typeof(string));
                dcLibName.DefaultValue = objContentCopyingBusinessObjects.ISLibrary;
                dt.Columns.Add(dcLibName);

                DataColumn dcUserName = new DataColumn("UserName", typeof(string));
                dcUserName.DefaultValue = objContentCopyingBusinessObjects.ISUsername;
                dt.Columns.Add(dcUserName);

                DataColumn dcPassword = new DataColumn("Password", typeof(string));
                dcPassword.DefaultValue = objContentCopyingBusinessObjects.ISPassword;
                dt.Columns.Add(dcPassword);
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
        /// Copying content
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnContentCopy_Click(object sender, EventArgs e)
        {
            try
            {
                btnContentCopy.Invoke(new Action(() => btnContentCopy.Enabled = false));
                btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = true));
                pbLoading.Visible = true;
                lblStatus.Visible = true;
                lblStatus.Text = "Copying....";
                objContentCopyingBusinessObjects.DocTabIndex = Convert.ToString(ConfigurationSettings.AppSettings["DocTabaIndexes"]);
                if (txtFromDate.Text != string.Empty && txtToDate.Text != string.Empty)
                {
                    objContentCopyingBusinessObjects.MetaDataSelectQuery = ConfigurationSettings.AppSettings["ISQuery"].ToString() + " Migration_Status='Pending' and Extracted_Status='Pending' and object_class_id='" + cmbDocumentClass.SelectedValue + "' AND Create_date BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                }
                else
                {
                    objContentCopyingBusinessObjects.MetaDataSelectQuery = ConfigurationSettings.AppSettings["ISQuery"].ToString() + " Migration_Status='Pending' and Extracted_Status='Pending' and object_class_id='" + cmbDocumentClass.SelectedValue + "'";
                }
                objContentCopyingBusinessObjects.ISDocClassName = cmbDocumentClass.SelectedValue.ToString();
                objContentCopyingBusinessObjects.MetaDataSP = Convert.ToString(ConfigurationSettings.AppSettings["MetaDataSP"]);
                objContentCopyingBusinessObjects.ExtractPath = Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]);
                objContentCopyingBusinessObjects.CheckSumValue = Convert.ToBoolean(Convert.ToString(ConfigurationSettings.AppSettings["CheckSum"]));

                lblStatus.Visible = true;
                lblStatus.Text = "Processing...";
                pbLoading.Visible = true;
                lblCount.Visible = true;
                lblProcessingCount.Visible = true;
                lblProcessingCount.Text = Convert.ToString(0);
                lblTotalCount.Text = Convert.ToString(0);
                lblTotalCount.Visible = true;
                lblDivide.Visible = true;
                dt = new DataTable();
                dt = objMonitorBusinessLogic.GetISRecords(objContentCopyingBusinessObjects);
                if (dt.Rows.Count > 0)
                {
                    imageExtraction = true;
                    dt = AddingColumnsToISTable(dt);
                    lblTotalCount.Text = Convert.ToString(dt.Rows.Count);
                    bgExtraction.RunWorkerAsync();
                }
                else
                {
                    MessageBox.Show("There is no Pending Records to Migrate", "ISTOP8Migration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LogInfo.RegisterLogInfo("No Pending Records to Start", "GetRecords", "Monitor", 1);

                    btnContentCopy.Invoke(new Action(() => btnContentCopy.Enabled = true));
                    btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = false));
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnContentCopy_Click", "ContentCopying", 1);
            }
        }
        /// <summary>
        /// Datat Extraction Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DataExtraction_Load(object sender, EventArgs e)
        {
            try
            {
                btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = false));
                ConfigurationBusinessObjects configobj = new ConfigurationBusinessObjects();
                Hashtable hstblFemConfig = objMonitorBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                Hashtable hstblDataBaseDtls = objContentCopyingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/SQL", "SQL");
                objContentCopyingBusinessObjects.MtomUrl = Convert.ToString(hstblFemConfig["MTOMURL"]);
                objContentCopyingBusinessObjects.FemUserName = Convert.ToString(hstblFemConfig["FEMUserName"]);
                objContentCopyingBusinessObjects.FemPassword = objMonitorBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword"]));
                objContentCopyingBusinessObjects.ObjectStore = Convert.ToString(hstblFemConfig["ObjectStore"]);

                //objContentCopyingBusinessObjects.ISLibrary = Convert.ToString(hstblDataBaseDtls["Library"]);
                //objContentCopyingBusinessObjects.ISUsername = Convert.ToString(hstblDataBaseDtls["ISUserName"]);
                //configobj.UserName = Convert.ToString(hstblDataBaseDtls["UserName"]);
                objContentCopyingBusinessObjects.ISPassword = objContentCopyingBusinessLogic.DecryptString(Convert.ToString(hstblDataBaseDtls["ISPassword"]));
                objContentCopyingBusinessObjects.oracleCS = "server=" + Convert.ToString(hstblDataBaseDtls["HostName"]) + ";database=" + Convert.ToString(hstblDataBaseDtls["DatabaseName"]) + ";User id=" + Convert.ToString(hstblDataBaseDtls["UserName"]) + ";password=" + objPasswordHashing.DecryptString(Convert.ToString(hstblDataBaseDtls["Password"])) + ";";
                objContentCopyingBusinessObjects.docClassQuery = ConfigurationSettings.AppSettings["ISDocClassQuery"].ToString();
                objContentCopyingBusinessObjects.oracleQuery = Convert.ToString(ConfigurationSettings.AppSettings["ISQuery"]);
                objContentCopyingBusinessObjects.MetaDataSelectQuery = Convert.ToString(ConfigurationSettings.AppSettings["SelectQuery"]);
                objContentCopyingBusinessObjects.DateDiffernce = Convert.ToString(System.Configuration.ConfigurationSettings.AppSettings["DateDiffrence"]);
                objContentCopyingBusinessObjects.RecordsCount = Convert.ToString(ConfigurationSettings.AppSettings["RecordsCount"]);
                BindDocClass(objContentCopyingBusinessObjects.docClassQuery, objContentCopyingBusinessObjects.oracleCS);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ContentCopying_Load", "ContentCopying", 1);
            }
        }
        /// <summary>
        /// From DAte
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "dtpFromDate_ValueChanged", "ContentCopying", 1);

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
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "dtpToDate_ValueChanged", "ContentCopying", 1);
                //throw;
            }
        }
        /// <summary>
        /// background worker
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bgExtraction_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            StartProcess();
        }
        /// <summary>
        /// Adding records to ThreadPool
        /// </summary>
        private void StartProcess()
        {
            try
            {
                if (imageExtraction == true)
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
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (imageExtraction == true)
                            {
                                //Setting Thereadpool threads count
                                ThreadPool.SetMinThreads(Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMinvalue"].ToString()), Convert.ToInt32(ConfigurationSettings.AppSettings["ThreadMaxvalue"].ToString()));
                                //objContentCopyingBusinessLogic.UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISInProgress", Convert.ToString(dr["F_DOCNUMBER"]), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "");
                                //Assigning datarow to ThreadPool
                                ThreadPool.QueueUserWorkItem(new WaitCallback(ProcessDocuments), new object[] { dr });
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "StartProcess", "JobMonitor", 1);
            }
        }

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
                    objContentCopyingBusinessLogic.UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISInProgress", inProgrss.Remove(0, 1), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "","","","","", "");
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Failed to updated pending records status as InProgress Error :" + ex.Message, "UpdatingRecordsToInPrgrss", "Monitor", 1);
            }
        }
        /// <summary>
        /// ProcessDocuments
        /// </summary>
        /// <param name="dr"></param>
        private void ProcessDocuments(object dr)
        {
            lock (lockExport)
            {
                if (imageExtraction)
                {
                    object[] data = dr as object[];
                    DataRow dRow = (DataRow)data[0];
                    bool ImageExtractionCompleted = false;
                    ImageExtractionCompleted = objContentCopyingBusinessLogic.ExtractISImages(dRow, objContentCopyingBusinessObjects);
                    if (ImageExtractionCompleted)
                    {
                        totalfilescount--;
                        lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Text = Convert.ToString(Convert.ToInt32(lblProcessingCount.Text) + 1)));
                       // objContentCopyingBusinessLogic.UpdateStatus(Convert.ToString(dRow["OracleCS"]), "ISImported", Convert.ToString(dRow["F_DOCNUMBER"]), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "");

                        LogInfo.RegisterLogInfo("Record Download completed" + Convert.ToString(dRow["documentid"]), "ProcessDocuments", "DataExtraction", 1);
                        //if (lblProcessingCount.ToString() == lblTotalCount.ToString())
                        //{
                        //    //IDMDesktopClass IDT = new IDMDesktopClass();
                        //    //IDT.IDMForceLogOFF();
                        //}
                    }
                    else
                    {
                        totalfilescount--;
                        //updating the Lable count
                        lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Text = Convert.ToString(Convert.ToInt32(lblProcessingCount.Text) + 1)));
                        //objContentCopyingBusinessLogic.UpdateStatus(Convert.ToString(dRow["OracleCS"]), "ISFailed", Convert.ToString(dRow["F_DOCNUMBER"]), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "");

                        LogInfo.RegisterLogInfo("Record Commital Failed" + Convert.ToString(dRow["documentid"]), "ProcessDocuments", "DataExtraction", 1);
                        //if (lblProcessingCount.ToString() == lblTotalCount.ToString())
                        //{
                        //    //IDMDesktopClass IDT = new IDMDesktopClass();
                        //    //IDT.IDMForceLogOFF();
                        //}
                    }
                    if (totalfilescount == 0)
                    {
                        try
                        {
                            if (imageExtraction)
                            {
                                if (tmrExtract.Enabled == false)
                                {
                                    this.Invoke(new Action(() => tmrExtract.Start()));
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LogInfo.RegisterLogInfo("Error:" + ex.Message, "ProcessDocuments", "Monitor", 1);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// timer
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tmrExtract_Tick(object sender, EventArgs e)
        {
            if (imageExtraction == true)
            {
                this.Invoke(new Action(() => tmrExtract.Stop()));
                if (bgExtraction.IsBusy == false)
                {
                    try
                    {
                        dt = new DataTable();
                        //dt = objContentCopyingBusinessLogic.GetISRecords(objContentCopyingBusinessObjects);
                        dt=objMonitorBusinessLogic.GetISRecords(objContentCopyingBusinessObjects);
                        if (dt.Rows.Count > 0)
                        {
                            imageExtraction = true;
                            //dt = dsISRecords.Tables[0];
                            dt = AddingColumnsToISTable(dt);
                            lblTotalCount.Invoke(new Action(() => lblTotalCount.Text = Convert.ToString(Convert.ToInt32(lblTotalCount.Text) + Convert.ToInt32(dt.Rows.Count))));
                            StartProcess();
                        }
                        else
                        {
                            imageExtraction = false;
                            LogInfo.RegisterLogInfo("Importing Process Completed", "tmrExtract_Tick", "DataExtraction", 1);
                            btnContentCopy.Invoke(new Action(() => btnContentCopy.Enabled = true));
                            btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = false));
                            lblStatus.Invoke(new Action(() => lblStatus.Visible = true));
                            lblStatus.Invoke(new Action(() => lblStatus.Text = "Process Completed..."));
                            pbLoading.Invoke(new Action(() => pbLoading.Visible = false));
                            lblCount.Invoke(new Action(() => lblCount.Visible = true));
                            lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Visible = true));
                            lblTotalCount.Invoke(new Action(() => lblTotalCount.Visible = true));
                            lblDivide.Invoke(new Action(() => lblDivide.Visible = true));
                        }
                    }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Importing Process Completed", "tmrExtract_Tick", "DataExtraction", 1);
                        btnContentCopy.Invoke(new Action(() => btnContentCopy.Enabled = true));
                        btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = false));
                        lblStatus.Invoke(new Action(() => lblStatus.Visible = true));
                        lblStatus.Invoke(new Action(() => lblStatus.Text = "Process Completed..."));
                        pbLoading.Invoke(new Action(() => pbLoading.Visible = false));
                        lblCount.Invoke(new Action(() => lblCount.Visible = true));
                        lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Visible = true));
                        lblTotalCount.Invoke(new Action(() => lblTotalCount.Visible = true));
                        lblDivide.Invoke(new Action(() => lblDivide.Visible = true));
                        //   LogInfo.RegisterLogInfo("Importing Process not Completed", "tmrExtract_Tick", "DataExtraction", 1);
                    }
                }
            }
        }
        /// <summary>
        /// stoping tool
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStopExtract_Click(object sender, EventArgs e)
        {
            try
            {
                imageExtraction = false;
                tmrExtract.Stop();

                if (bgExtraction.IsBusy == false || bgExtraction.IsBusy == true)
                {
                    bgExtraction.CancelAsync();
                }
                imageExtraction = false;

                btnContentCopy.Invoke(new Action(() => btnContentCopy.Enabled = true));
                btnStopExtract.Invoke(new Action(() => btnStopExtract.Enabled = false));
                lblStatus.Invoke(new Action(() => lblStatus.Visible = true));
                lblStatus.Invoke(new Action(() => lblStatus.Text = "Process Stopped..."));
                pbLoading.Invoke(new Action(() => pbLoading.Visible = false));
                lblProcessingCount.Invoke(new Action(() => lblProcessingCount.Visible = true));
                lblDivide.Invoke(new Action(() => lblDivide.Visible = true));
                lblTotalCount.Invoke(new Action(() => lblTotalCount.Visible = true));

                totalfilescount = 0;

                string stopSNo = "";
                foreach (DataRow dRow in dt.Rows)
                {
                    stopSNo = stopSNo + "," + "'" + dRow["documentid"].ToString() + "'";
                }
                if (stopSNo.Remove(0, 1) != string.Empty)
                {
                    //Updating the Documents Status as Pending
                    objContentCopyingBusinessLogic.UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISPending", stopSNo.Remove(0, 1), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "","","","","", "");
                }
                LogInfo.RegisterLogInfo("Importing Process Stopped By User", "btnStopExtract_Click", "DataExtraction", 1);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnStopExtract_Click", "DataExtraction", 1);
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

