namespace P8TOP8
{
    using System;
    using System.Data;
    using System.Text;
    using System.Windows.Forms;
    using P8TOP8.BusinessLogic;
    using P8TOP8.Logger;
    using System.Configuration;
    using P8TOP8.BusinessObjects;
    using System.IO;
    using System.Collections;
    using System.Globalization;

    public partial class ReconReports : UserControl
    {
        #region Reports Objects Declaraton
        ReportBusinessObjects objReportBusinessObjects = new ReportBusinessObjects();
        ReportsBusinessLogic objReportsBusinessLogic = new BusinessLogic.ReportsBusinessLogic();
        PasswordHashing objPasswordhashing = new PasswordHashing();
        DataTable dt;
        #endregion
        /// <summary>
        /// 
        /// </summary>
        public ReconReports()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Reports Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// 

        MonitorBusinessObjects objMonitorBusinessObjects = new MonitorBusinessObjects();
        private void ReconReports_Load(object sender, EventArgs e)
        {
            try
            {

                Hashtable hstblDataBaseDtls = objReportsBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/SQL", "SQL");
                //objReportBusinessObjects.oracleCS = "Data Source=" + Convert.ToString(hstblDataBaseDtls["ServerName"]) + "/" + Convert.ToString(hstblDataBaseDtls["DataSource"]) + ";User ID=" + Convert.ToString(hstblDataBaseDtls["UserName"]) + ";Password=" + objPasswordhashing.DecryptString(Convert.ToString(hstblDataBaseDtls["Password"])) + ";";
                objReportBusinessObjects.oracleCS = "server=" + Convert.ToString(hstblDataBaseDtls["HostName"]) + ";database=" + Convert.ToString(hstblDataBaseDtls["DatabaseName"]) + ";User id=" + Convert.ToString(hstblDataBaseDtls["UserName"]) + ";password=" + objPasswordhashing.DecryptString(Convert.ToString(hstblDataBaseDtls["Password"])) + ";";
                objReportBusinessObjects.docClassQuery = ConfigurationSettings.AppSettings["ISDocClassQuery"].ToString();
                objReportBusinessObjects.MetaDataSelectQuery = Convert.ToString(ConfigurationSettings.AppSettings["SelectQuery"]);
                //objReportBusinessObjects.ORACLETEMP = ConfigurationSettings.AppSettings["OraTestDB"];
                dtpFromDate.CustomFormat = "yyyyMMdd";

                dtpToDate.CustomFormat = "yyyyMMdd";

                BindDocClass(objReportBusinessObjects.docClassQuery, objReportBusinessObjects.oracleCS);
                lblcount.Visible = false;
                lblrowcount.Visible = false;
                cmbStatusType.Items.Insert(0, " ");
                cmbStatusType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ReconReports_Load", "ReconReports", 1);

            }
        }

        MonitorBusinessLogic objMonitorBusinessLogic = new MonitorBusinessLogic();
        public void GetReports()
        {
            try
            {
                DataTable fetchds = new DataTable();

                string queryString = "";
                string queryString1 = "";

                if (txtFromDate.Text != string.Empty && txtToDate.Text != string.Empty)
                {
                    if (cmbStatusType.SelectedItem.ToString() == "Extract_Pending")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Pending' and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_Pending")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Pending'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extract_InProgress")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='InProgress'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_InProgress")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='InProgress'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extracted")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Extracted'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Migrated'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extract_Failed")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Failed'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_Failed")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Failed'  and object_class_id='" + cmbDocumentClass.SelectedValue + "' and  CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";
                    }
                    //  objReportsBusinessLogic.UpdateDocClass(objReportBusinessObjects.ORACLETEMP, cmbDocumentClass.Text,cmbDocumentClass.SelectedValue.ToString());
                    // queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  object_class_id='" + cmbDocumentClass.SelectedValue + "' AND CREATE_DATE BETWEEN '" + Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd") + "' AND '" + Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd") + "'";

                    // queryString = "update (" + objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "'))" + "set DOCUMENTCLASS='" + cmbDocumentClass.Text + "'";


                    fetchds = objMonitorBusinessLogic.GetISDocClassNamesSql(queryString, objReportBusinessObjects.oracleCS);

                }
                if (txtFromDate.Text == string.Empty && txtToDate.Text == string.Empty)
                {

                    if (cmbStatusType.SelectedItem.ToString() == "Extract_Pending")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Pending' ";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_Pending")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Pending' ";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extract_InProgress")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='InProgress'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_InProgress")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='InProgress' ";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extracted")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Extracted' ";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Migrated' ";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Extract_Failed")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " Extracted_Status='Failed'";
                    }
                    else if (cmbStatusType.SelectedItem.ToString() == "Migrated_Failed")
                    {
                        queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='Failed' ";
                    }
                    // objReportsBusinessLogic.UpdateDocClass(objReportBusinessObjects.ORACLETEMP, cmbDocumentClass.Text, cmbDocumentClass.SelectedValue.ToString());
                    // queryString = objReportBusinessObjects.MetaDataSelectQuery + " migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  object_class_id='" + cmbDocumentClass.SelectedValue + "'";
                    //queryString = "update (" + objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "'))" + "set DOCUMENTCLASS='" + cmbDocumentClass.Text + "'";

                    //queryString1 = objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "')";
                    fetchds = objMonitorBusinessLogic.GetISDocClassNamesSql(queryString, objReportBusinessObjects.oracleCS);
                }

                if (fetchds.Rows.Count > 0)
                {
                    lblcount.Visible = true;
                    lblrowcount.Visible = true;
                    lblrowcount.Text = "Number Of Records :";

                    lblcount.Text = fetchds.Rows.Count.ToString();
                    DataTable dtchangedocclass = new DataTable();

                    dtchangedocclass = fetchds;
                    dgvReports.DataSource = dtchangedocclass;
                    fetchds = null;
                }

                else
                {
                    dgvReports.DataSource = null;
                    lblcount.Text = fetchds.Rows.Count.ToString();
                    //this.dgvReports.Rows.Clear();
                    MessageBox.Show("No Records are avialable");

                }
                //con.Close();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetReports", "ReconReports", 1);

            }




        }
        /// <summary>
        /// Getting Report values
        /// </summary>
        //public void GetReports()
        //{
        //    try
        //    {
        //        DataTable fetchds = new DataTable();

        //        string queryString = "";
        //        string queryString1 = "";

        //        if (txtFromDate.Text != string.Empty && txtToDate.Text != string.Empty)
        //        {
        //            //  objReportsBusinessLogic.UpdateDocClass(objReportBusinessObjects.ORACLETEMP, cmbDocumentClass.Text,cmbDocumentClass.SelectedValue.ToString());
        //            queryString = objReportBusinessObjects.MetaDataSelectQuery + " ISM.Process_Status='" + cmbStatusType.SelectedItem.ToString() + "'  and  ISM.OBJECT_CLASS_ID='" + cmbDocumentClass.SelectedValue + "' and ISM.CREATE_DATE >='" + Convert.ToDateTime(txtFromDate.Text).ToString(ConfigurationSettings.AppSettings["DateFormatforDocversion"]) + "' AND ISM.CREATE_DATE <='" + Convert.ToDateTime(txtToDate.Text).ToString(ConfigurationSettings.AppSettings["DateFormatforDocversion"]) + "'";

        //            // queryString = "update (" + objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "'))" + "set DOCUMENTCLASS='" + cmbDocumentClass.Text + "'";


        //            // fetchds = objReportsBusinessLogic.FetchRecord(queryString, objMonitorBusinessObjects.oracleCS);

        //        }
        //        if (txtFromDate.Text == string.Empty && txtToDate.Text == string.Empty)
        //        {
        //            // objReportsBusinessLogic.UpdateDocClass(objReportBusinessObjects.ORACLETEMP, cmbDocumentClass.Text, cmbDocumentClass.SelectedValue.ToString());
        //            queryString = objReportBusinessObjects.MetaDataSelectQuery + "  Process_Status='" + cmbStatusType.SelectedItem.ToString() + "'  and  OBJECT_CLASS_ID='" + cmbDocumentClass.SelectedValue + "'";
        //            //queryString = "update (" + objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "'))" + "set DOCUMENTCLASS='" + cmbDocumentClass.Text + "'";

        //            //queryString1 = objReportBusinessObjects.MetaDataSelectQuery + " WHERE  migration_status='" + cmbStatusType.SelectedItem.ToString() + "'  and  f_DOCCLASSNUMBER=" + cmbDocumentClass.SelectedValue + " AND TO_CHAR(TO_DATE('1/1/1970','mm/dd/yyyy') +F_ENTRYDATE) BETWEEN TO_DATE('" + Convert.ToDateTime(txtFromDate.Text).ToString("dd-MMM-yyyy") + "') AND TO_DATE('" + Convert.ToDateTime(txtToDate.Text).ToString("dd-MMM-yyyy") + "')";
        //            //fetchds = objReportsBusinessLogic.FetchRecord(queryString, objMonitorBusinessObjects.oracleCS);
        //        }

        //        if (fetchds.Rows.Count > 0)
        //        {
        //            lblcount.Visible = true;
        //            lblrowcount.Visible = true;
        //            lblrowcount.Text = "Number Of Records :";

        //            lblcount.Text = fetchds.Rows.Count.ToString();
        //            DataTable dtchangedocclass = new DataTable();

        //            dtchangedocclass = fetchds;


        //            // dtchangedocclass.Columns.Add("DOCUMENTCLASS", GetType(System.String));


        //            // System.Data.DataColumn newColumn = new System.Data.DataColumn("DOCUMENT_CLASS", typeof(System.String));
        //            //  newColumn.DefaultValue = "DOCUMENTCLASS";


        //            //dtchangedocclass.Columns.Add(newColumn);
        //            //newColumn.SetOrdinal(1);



        //            //for (int i = 0; i < dtchangedocclass.Rows.Count; i++)
        //            //{
        //            //    if (dtchangedocclass.Rows[i]["DOC_CLASS_NUMBER"].ToString() == cmbDocumentClass.SelectedValue.ToString())
        //            //    {

        //            //        dtchangedocclass.Rows[i]["DOCUMENT_CLASS"] = cmbDocumentClass.Text;
        //            //    }


        //            //}
        //            dgvReports.DataSource = dtchangedocclass;







        //            fetchds = null;

        //        }

        //        else
        //        {
        //            dgvReports.DataSource = null;
        //            lblcount.Text = fetchds.Rows.Count.ToString();
        //            //this.dgvReports.Rows.Clear();
        //            MessageBox.Show("No Records are avialable");

        //        }
        //        //con.Close();




        //    }
        //    catch (Exception ex)
        //    {
        //        LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetReports", "ReconReports", 1);

        //    }




        //}
        /// <summary>
        /// Binding document class
        /// </summary>
        /// <param name="query"></param>
        /// <param name="oracleCS"></param>
        public void BindDocClass(string query, string oracleCS)
        {

            DataSet ds = new DataSet();
            try
            {
                dt = new DataTable();
                //ds.ReadXml(Path.Combine("FEMXML", "ClassKEY" + ".XML"));
                //dt = ds.Tables[0];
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindDocClass", "Monitor", 1);
            }





            //try
            //{
            //    dt = new DataTable();

            //    dt = objReportsBusinessLogic.GetISDocClassNames(query, oracleCS);

            //    if (dt.Rows.Count > 0)
            //    {
            //        cmbDocumentClass.DataSource = null;
            //        DataRow newRow = dt.NewRow();
            //        newRow["F_DOCCLASSNUMBER"] = "0";
            //        newRow["f_docclassname"] = " ";
            //        dt.Rows.InsertAt(newRow, 0);

            //        cmbDocumentClass.DataSource = dt;
            //        cmbDocumentClass.DisplayMember = "f_docclassname";
            //        cmbDocumentClass.ValueMember = "F_DOCCLASSNUMBER";
            //    }
            //    else
            //    {
            //        MessageBox.Show("There is no document Classes");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindDocClass", "Configuration", 1);

            //}



        }
        /// <summary>
        /// Fetching Records
        /// </summary>
        /// <param name="connectionstring"></param>
        /// <param name="docclass"></param>
        /// <param name="status"></param>
        /// <param name="frmdate"></param>
        /// <param name="todate"></param>
        /// <param name="datediff"></param>
        /// <returns></returns>
        //public DataTable FetchRecord(string connectionstring, int docclass, string status, string frmdate, string todate)
        //{
        //    try
        //    {

        //     return objReportsBusinessLogic.FetchRecord(objReportBusinessObjects.MetaDataSelectQuery,2,"","","",1)


        //    }
        //    catch (Exception ex)
        //    {
        //        LogInfo.RegisterLogInfo("Error :"+ex.Message, "FetchRecord", "ReconReports", 1);
        //        return null;
        //    }


        //}
        /// <summary>
        /// Exporting to CSV
        /// </summary>
        /// <param name="dGV"></param>
        /// <param name="filename"></param>
        private void ToCsV(DataGridView dGV, string filename)
        {
            try
            {


                string stOutput = "";
                // Export titles:
                string sHeaders = "";

                int count = dGV.RowCount - 1;
                stOutput += "Total Number Of Records :" + count + "\r\n";
                stOutput += " " + "\r\n";

                for (int j = 0; j < dGV.Columns.Count; j++)
                    sHeaders = sHeaders.ToString() + Convert.ToString(dGV.Columns[j].HeaderText) + "\t";
                stOutput += sHeaders + "\r\n";
                // Export data.
                for (int i = 0; i < dGV.RowCount - 1; i++)
                {
                    string stLine = "";
                    for (int j = 0; j < dGV.Rows[i].Cells.Count; j++)
                        stLine = stLine.ToString() + Convert.ToString(dGV.Rows[i].Cells[j].Value) + "\t";
                    stOutput += stLine + "\r\n";
                }

                DataTable dt = new DataTable();



                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(stOutput);
                FileStream fs = new FileStream(filename, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length); //write the encoded file
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Data export completed..");

            }
            catch (Exception ex)
            {
                Logger.LogInfo.RegisterLogInfo("Error :" + ex.Message, "ToCsV", "ReconReports", 1);
                //throw;
            }
        }
        /// <summary>
        /// Report Generation
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {

                if (cmbDocumentClass.SelectedIndex > 0 && cmbStatusType.SelectedIndex > 0)
                {
                    Loading objLoading = new Loading();
                    objLoading.Show();
                    GetReports();
                    objLoading.Close();
                    objLoading = null;

                }
                else
                {
                    MessageBox.Show("Please select Document class and DocumentStatus");
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnShowReport_Click", "ReconReports", 1);
            }
        }
        /// <summary>
        /// Export Report
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {


                if (cmbDocumentClass.SelectedIndex > 0 && cmbStatusType.SelectedIndex > 0)
                {
                    try
                    {
                        // DateTime.TryParseExact(txtFromDate.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out eDate); 
                        Loading objLoading = new Loading();
                        //  DateTime dt = DateTime.ParseExact("24/01/2013", "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
                        //  DateTime ToDate = DateTime.ParseExact(txtFromDate.Text, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                        DateTime ToDate = Convert.ToDateTime(txtToDate.Text);
                        string fdate = fromDate.ToString("yyyyMMdd");
                        string tdate = ToDate.ToString("yyyyMMdd");
                        objLoading.Show();
                        SaveFileDialog sfd = new SaveFileDialog();
                        sfd.Filter = "Excel Documents (*.xls)|*.xls";
                        sfd.FileName = ConfigurationSettings.AppSettings["ExtractPath"].ToString()+"\\"+cmbDocumentClass.Text + "_" + fdate.Replace("/", "") + "_ To _" + tdate.Replace("/", "") + "_" + cmbStatusType.Text + "_" + DateTime.Now.ToString("yyyyMMdd hh:mm:ss").Replace(":", "") + ".xls";
                        //if (sfd.ShowDialog() == DialogResult.OK)
                        //{

                            ToCsV(dgvReports, sfd.FileName);
                            objLoading.Close();
                            objLoading = null;
                        //}


                    }
                    catch (Exception ex)
                    {
                        Logger.LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnExport_Click", "ReconReports", 1);
                        // throw;
                    }
                }

                else
                {
                    MessageBox.Show("Please select DocumentClass and DocumentStatus");

                }

            }
            catch (Exception ex)
            {

                // throw;
            }
        }
        /// <summary>
        /// 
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

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "Date picker From Date", "Reports", 1);
            }
        }
        /// <summary>
        /// 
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "Date picker To Date", "Reports", 1);

            }
        }



    }
}
