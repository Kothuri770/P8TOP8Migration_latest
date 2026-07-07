namespace P8TOP8
{
    using System;
    using System.Data;
    using System.Text;
    using System.Windows.Forms;
    using System.Collections;
    using P8TOP8.BusinessLogic;
    using P8TOP8.BusinessObjects;
    using P8TOP8.Logger;
    using System.Configuration;
    using System.IO;
    using System.Xml;
    using System.Xml.Linq;
    using System.Collections.Generic;
    public partial class PropertyMap : UserControl
    {
        #region property Map Objects Declaration
        PropertyMappingBusinessLogic objPropertyMappingBusinessLogic = new PropertyMappingBusinessLogic();
        PropertyMappingBusinessObjects objPropertyMappingBusinessObjects = new PropertyMappingBusinessObjects();
        public static bool IsEdit { get; set; }
        #endregion
        public PropertyMap()
        {
            InitializeComponent(); ApplyRoundedButtons(this);
        }
        /// <summary>
        /// PropertyMap Load
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PropertyMap_Load(object sender, EventArgs e)
        {
            Loading objLoading = new Loading();
            objLoading.Show();
            GetConfigurationDetails();
            BindTemplate();
            BindISDocClasses();
            BindFEMDocClass1();
            //BindFEMDocClass();
            objLoading.Close();
        }
        /// <summary>
        /// Getting configuration Details
        /// </summary>
        private void GetConfigurationDetails()
        {
            try
            {
                PasswordHashing objPasswordHashng = new PasswordHashing();
                //Hashtable hstblISConfig = objPropertyMappingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/Oracle", "Oracle");
                Hashtable hstblISConfig = objPropertyMappingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/SQL", "SQL");
                Hashtable hstblFemConfig = objPropertyMappingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                //objPropertyMappingBusinessObjects.oracleConnection = "Data Source=" + Convert.ToString(hstblISConfig["DataSource"]) + ";Persist Security Info=True;User ID=" + Convert.ToString(hstblISConfig["UserName"]) + ";Password= " + objPasswordHashng.DecryptString(Convert.ToString(hstblISConfig["Password"])) + "";
                objPropertyMappingBusinessObjects.oracleConnection = "server=" + Convert.ToString(hstblISConfig["HostName"]) + ";database=" + Convert.ToString(hstblISConfig["DatabaseName"]) + ";uid=" + Convert.ToString(hstblISConfig["UserName"]) + ";password=" + objPasswordHashng.DecryptString(Convert.ToString(hstblISConfig["Password"])) + ";";
                objPropertyMappingBusinessObjects.MtomUrl = Convert.ToString(hstblFemConfig["MTOMURL"]);
                objPropertyMappingBusinessObjects.FemUserName = Convert.ToString(hstblFemConfig["FEMUserName"]);
                objPropertyMappingBusinessObjects.FemPassword = objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword"]));
                objPropertyMappingBusinessObjects.ObjectStore = Convert.ToString(hstblFemConfig["ObjectStore"]);
                objPropertyMappingBusinessObjects.MtomUrl2 = Convert.ToString(hstblFemConfig["MTOMURL2"]);
                objPropertyMappingBusinessObjects.FemUserName2 = Convert.ToString(hstblFemConfig["FEMUserName2"]);
                objPropertyMappingBusinessObjects.FemPassword2 = objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword2"]));
                objPropertyMappingBusinessObjects.ObjectStore2 = Convert.ToString(hstblFemConfig["ObjectStore2"]);
                objPropertyMappingBusinessObjects.docTabaIndexes = Convert.ToString(ConfigurationSettings.AppSettings["DocTabaIndexes"]);
                objPropertyMappingBusinessObjects.docClassProp = Convert.ToString(ConfigurationSettings.AppSettings["DocClassProp"]);
                Loading objLoading = new Loading();
                objLoading.Show();
                //objPropertyMappingBusinessLogic.GenerateXML("FileNet", objPropertyMappingBusinessObjects.MtomUrl, objPropertyMappingBusinessObjects.FemUserName, objPropertyMappingBusinessObjects.FemPassword);
                objLoading.Close();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetConfigurationDetails", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Binding Document class
        /// </summary>
        /// 

        private void BindISDocClasses()
        {
            try
            {
                DataSet ds = new DataSet();
                DataTable dt;
                if (!File.Exists(Path.Combine("FEMXML", "ClassKEY" + ".XML")))
                {
                    dt = objPropertyMappingBusinessLogic.GetSourceFEMClassNames(Convert.ToString(ConfigurationSettings.AppSettings["ISDocClassQuery"].ToString()), objPropertyMappingBusinessObjects.oracleConnection);
                    ///  dt.Columns.RemoveAt(0);

                    for (int rowi = 0; rowi < dt.Rows.Count; rowi++)
                    {
                        object array = dt.Rows[rowi][0];
                    }
                    //dt.Columns.RemoveAt(0);
                    ds.Tables.Add(dt);
                    ds.WriteXml(Path.Combine("FEMXML", "ClassKEY" + ".XML"));

                    if (dt.Rows.Count > 0)
                    {
                        cmbSourceDocClass.DataSource = null;
                        DataRow newRow = dt.NewRow();
                        newRow["DOCCLASSCODE"] = "";
                        newRow["DOCCLASSNAME"] = "";
                        dt.Rows.InsertAt(newRow, 0);
                        cmbSourceDocClass.DataSource = dt;
                        cmbSourceDocClass.DisplayMember = "DOCCLASSNAME";
                        cmbSourceDocClass.ValueMember = "DOCCLASSCODE";
                    }
                    else
                    {
                        MessageBox.Show("There is no document Classes");
                    }
                }
                else
                {
                    ds.ReadXml(Path.Combine("FEMXML", "ClassKEY" + ".XML"));
                    dt = ds.Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        cmbSourceDocClass.DataSource = null;
                        DataRow newRow = dt.NewRow();
                        newRow["DOCCLASSCODE"] = "";
                        newRow["DOCCLASSNAME"] = "";
                        dt.Rows.InsertAt(newRow, 0);
                        cmbSourceDocClass.DataSource = dt;
                        cmbSourceDocClass.DisplayMember = "DOCCLASSNAME";
                        cmbSourceDocClass.ValueMember = "DOCCLASSCODE";
                    }
                    else
                    {
                        MessageBox.Show("There is no document Classes");
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindISDocClasses", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Binding Fem class
        /// </summary>
        private void BindFEMDocClass()
        {
            try
            {
                Hashtable hstblFemConfig = objPropertyMappingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                if (File.Exists(Path.Combine("FEMXML", "FileNet" + ".XML")))
                {
                    objPropertyMappingBusinessLogic.bindDropDownDocumentStore(Convert.ToString(hstblFemConfig["ObjectStore2"]), cmbDestinationDocClass, Convert.ToString(hstblFemConfig["MTOMURL2"]), Path.Combine("FEMXML", "FileNet.XML"));
                    cmbDestinationDocClass.Items.Insert(0, "-Select-");
                }
                else
                {
                    if (objPropertyMappingBusinessLogic.Connection(Convert.ToString(hstblFemConfig["MTOMURL2"]), Convert.ToString(hstblFemConfig["FEMUserName2"]), objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword2"]))))
                    {
                        if (objPropertyMappingBusinessLogic.GenerateXML("FileNet", Convert.ToString(hstblFemConfig["MTOMURL2"]), Convert.ToString(hstblFemConfig["FEMUserName2"]), objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword2"]))))
                        {
                            objPropertyMappingBusinessLogic.bindDropDownDocumentStore(Convert.ToString(hstblFemConfig["ObjectStore2"]), cmbDestinationDocClass, Convert.ToString(hstblFemConfig["MTOMURL2"]), Path.Combine("FEMXML", "FileNet.XML"));
                            cmbDestinationDocClass.Items.Insert(0, "-Select-");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Unable to loging to CE", "FEM server Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindFEMDocClass", "PropertyMapping", 1);
            }
        }
        private void BindFEMDocClass1()
        {
            try
            {
                Hashtable hstblFemConfig = objPropertyMappingBusinessLogic.getReposiotryConfigDetails(Configurations.xmlFileName, "ISTOP8Config/FileNet", "FileNet");
                if (File.Exists(Path.Combine("FEMXML", "FileNet1" + ".XML")))
                {
                    objPropertyMappingBusinessLogic.bindDropDownDocumentStore(Convert.ToString(hstblFemConfig["ObjectStore"]), cmbDestinationDocClass, Convert.ToString(hstblFemConfig["MTOMURL"]), Path.Combine("FEMXML", "FileNet1.XML"));
                    cmbDestinationDocClass.Items.Insert(0, "-Select-");
                }
                else
                {
                    if (objPropertyMappingBusinessLogic.Connection(Convert.ToString(hstblFemConfig["MTOMURL"]), Convert.ToString(hstblFemConfig["FEMUserName"]), objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword"]))))
                    {
                        if (objPropertyMappingBusinessLogic.GenerateXML("FileNet1", Convert.ToString(hstblFemConfig["MTOMURL"]), Convert.ToString(hstblFemConfig["FEMUserNam1"]), objPropertyMappingBusinessLogic.DecryptString(Convert.ToString(hstblFemConfig["FEMPassword"]))))
                        {
                            objPropertyMappingBusinessLogic.bindDropDownDocumentStore(Convert.ToString(hstblFemConfig["ObjectStore"]), cmbDestinationDocClass, Convert.ToString(hstblFemConfig["MTOMURL"]), Path.Combine("FEMXML", "FileNet1.XML"));
                            cmbDestinationDocClass.Items.Insert(0, "-Select-");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Unable to loging to CE", "FEM server Connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindFEMDocClass", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Clearing Fields
        /// </summary>
        private void ClearFields()
        {
            try
            {
                cmbPropertyTemplate.Text = "";
                cmbDestinationDocClass.SelectedIndex = -1;
                cmbSourceDocClass.SelectedIndex = -1;
                lblPropCount.Text = "";
                cmbFEMProperties.Text = "";
                dgvPropMapping.DataSource = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ClearFields", "PropertyMap", 1);
            }
        }
        /// <summary>
        /// Source Document Selected changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbSourceDocClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbSourceDocClass.SelectedIndex > 0)
                {
                    string tableName = ConfigurationSettings.AppSettings["Tablename"];
                    if (string.IsNullOrEmpty(tableName))
                        tableName = "DocVersion";

                    DataTable dtProperties = objPropertyMappingBusinessLogic.FetchDatabaseColumns(tableName, objPropertyMappingBusinessObjects.oracleConnection);
                    
                    dgvPropMapping.AutoGenerateColumns = false;
                    dgvPropMapping.Columns.Clear();
                    dgvPropMapping.ReadOnly = false;
                    dgvPropMapping.AllowUserToDeleteRows = true;

                    DataGridViewTextBoxColumn colSourceProp = new DataGridViewTextBoxColumn();
                    colSourceProp.DataPropertyName = "SorcePropName";
                    colSourceProp.HeaderText = "Source Property Name";
                    colSourceProp.Name = "SorcePropName";
                    colSourceProp.ReadOnly = true;
                    dgvPropMapping.Columns.Add(colSourceProp);

                    DataGridViewTextBoxColumn colSourceType = new DataGridViewTextBoxColumn();
                    colSourceType.DataPropertyName = "SorceDatatype";
                    colSourceType.HeaderText = "Source Data Type";
                    colSourceType.Name = "SorceDatatype";
                    colSourceType.ReadOnly = true;
                    dgvPropMapping.Columns.Add(colSourceType);

                    DataGridViewTextBoxColumn colTargetProp = new DataGridViewTextBoxColumn();
                    colTargetProp.DataPropertyName = "TargetPropName";
                    colTargetProp.HeaderText = "Target Property Name";
                    colTargetProp.Name = "TargetPropName";
                    dgvPropMapping.Columns.Add(colTargetProp);

                    DataGridViewComboBoxColumn colTargetType = new DataGridViewComboBoxColumn();
                    colTargetType.DataPropertyName = "TargetPropDataType";
                    colTargetType.HeaderText = "Target Data Type";
                    colTargetType.Name = "TargetPropDataType";
                    colTargetType.Items.AddRange("STRING", "INTEGER", "DOUBLE", "BOOLEAN", "DATE", "OBJECT", "BINARY");
                    dgvPropMapping.Columns.Add(colTargetType);

                    dgvPropMapping.DataSource = dtProperties;
                    dgvPropMapping.Focus();
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "cmbSourceDocClass_SelectedIndexChanged", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Destination Doc Class Event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbDestinationDocClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                objPropertyMappingBusinessObjects.dtFemProp = objPropertyMappingBusinessLogic.bindClassProperties(objPropertyMappingBusinessObjects.MtomUrl2, objPropertyMappingBusinessObjects.ObjectStore2, cmbDestinationDocClass.Text, Path.Combine("FEMXML", "FileNet.XML"));
                lblPropCount.Text = cmbFEMProperties.Items.Count + "/" + Convert.ToString(objPropertyMappingBusinessObjects.dtFemProp.Rows.Count - 1) + "";
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "cmbDestinationDocClass_SelectedIndexChanged", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Cell Click in Grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvPropMapping_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    if (cmbDestinationDocClass.SelectedIndex > 0)
                    {
                        //LONG:  BIGINT,INTEGER,SMALLINT
                        //BINARY: BLOB,CLOB
                        //BOOLEAN,
                        //DATE: DATE
                        //DOUBLE: DOUBLE,DECIMAL
                        //GUID,STRING : CHAR,VARCHAR
                        //OBJECT: XML

                        StringBuilder Query = new StringBuilder();

                        if (dgvPropMapping.SelectedRows.ToString() != "")
                        {
                            //Query.Append("'" + Convert.ToString(dgvPropMapping.Rows[0].Cells["ISPropertyName"].Value).Trim() + "',");
                            Query.Append("'" + Convert.ToString(dgvPropMapping.Rows[0].Cells["SrcFEMSYMBName"].Value).Trim() + "',");
                        }

                        if (Query.Length > 0)
                        {
                            Query.Remove(Query.Length - 1, 1);
                        }
                        try
                        {
                            cmbFEMProperties.DataSource = objPropertyMappingBusinessObjects.dtFemProp;
                            cmbFEMProperties.DisplayMember = "DESCRIPTION";
                            cmbFEMProperties.ValueMember = "DISPLAYNAME";
                            //switch (Convert.ToString(dgvPropMapping.Rows[e.RowIndex].Cells["ISPropertyDataType"].Value).Trim())
                            //{
                            //    // Bind properties from FEM
                            //    case "VARCHAR2":
                            //        cmbFEMProperties.DataSource = objPropertyMappingBusinessObjects.dtFemProp.Select("( DATATYPE= 'STRING')").CopyToDataTable<DataRow>();
                            //        cmbFEMProperties.DisplayMember = "DESCRIPTION";
                            //        cmbFEMProperties.ValueMember = "DISPLAYNAME";
                            //        break;
                            //    case "NUMBER":
                            //        cmbFEMProperties.DataSource = objPropertyMappingBusinessObjects.dtFemProp.Select("( DATATYPE= 'INTEGER')").CopyToDataTable<DataRow>();
                                                        //        cmbFEMProperties.DisplayMember = "DESCRIPTION";
                            //        cmbFEMProperties.ValueMember = "DISPLAYNAME";
                            //        break;
                            //    case "DECIMAL":
                            //        cmbFEMProperties.DataSource = objPropertyMappingBusinessObjects.dtFemProp.Select("( DATATYPE= 'DOUBLE')").CopyToDataTable<DataRow>();
                            //        cmbFEMProperties.DisplayMember = "DESCRIPTION";
                            //        cmbFEMProperties.ValueMember = "DISPLAYNAME";
                            //        break;
                            //    default:
                            //        cmbFEMProperties.DataSource = null;
                            //        break;
                            //}

                        }
                        catch (Exception ex)
                        {
                            LogInfo.RegisterLogInfo("Error :" + ex.Message, "dgvPropMapping_CellClick", "PropertyMapping", 1);

                        }

                        lblPropCount.Text = cmbFEMProperties.Items.Count + "/" + Convert.ToString(objPropertyMappingBusinessObjects.dtFemProp.Rows.Count - 1) + "";
                        dgvPropMapping.Rows[e.RowIndex].Selected = true;
                    }
                    else
                    {
                        MessageBox.Show("Please select document class");
                    }


                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "dataGridView1_CellClick", "PropertyMapping", 1);
                //throw;
            }
        }
        /// <summary>
        /// Mapping Properties
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMap_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFEMProperties.SelectedValue != null)
                {
                    dgvPropMapping.Rows[dgvPropMapping.SelectedCells[0].RowIndex].Cells["TargetPropName"].Value = cmbFEMProperties.SelectedValue.ToString();
                    dgvPropMapping.Rows[dgvPropMapping.SelectedCells[0].RowIndex].Cells["TargetDataType"].Value = objPropertyMappingBusinessObjects.dtFemProp.Select("( DISPLAYNAME= '" + cmbFEMProperties.SelectedValue.ToString() + "')")[0][2].ToString();
                    dgvPropMapping.Update();
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnMap_Click", "PropertyMapping", 1);
                //throw;
            }
        }
        /// <summary>
        /// Remove Property mapping
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPropMapping.SelectedCells.Count > 0)
                {
                    int rowIndex = dgvPropMapping.SelectedCells[0].RowIndex;
                    if (rowIndex >= 0 && !dgvPropMapping.Rows[rowIndex].IsNewRow)
                    {
                        dgvPropMapping.Rows.RemoveAt(rowIndex);
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnRemove_Click", "TemplateCreation", 1);
            }
        }
        /// <summary>
        /// Saveing Template
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPropertyTemplate.Text != "" && cmbDestinationDocClass.SelectedIndex > 0 && cmbSourceDocClass.SelectedIndex > 0)
                {
                    Loading objLoading = new Loading();
                    objLoading.Show();

                    if (!Directory.Exists("Templates"))
                    {
                        Directory.CreateDirectory("Templates");
                    }
                    if (cmbPropertyTemplate.Text.Trim() != "")
                    {

                        DataSet dsTemplate = new DataSet();
                        DataTable dt = new DataTable();
                        // BusinessLayer.XMLControler obj = new BusinessLayer.XMLControler();
                        objPropertyMappingBusinessLogic.DataTableskeleton(out dt, new string[] { "DBClassNames", "DocumentClass" });

                        DataRow dr = dt.NewRow();

                        dr["DBClassNames"] = cmbSourceDocClass.Text;
                        dr["DocumentClass"] = cmbDestinationDocClass.Text;

                        dt.Rows.Add(dr);
                        dsTemplate.Tables.Add(dt);
                        //  DataTable dtTemp = (DataTable)dgvPropMapping.DataSource;

                        DataTable grv = dgvPropMapping.DataSource as DataTable;

                        DataTable grvCpy = new DataTable("EDITDT");
                        for (int i = 0; i < grv.Columns.Count; i++)
                        {
                            grvCpy.Columns.Add(new DataColumn(grv.Columns[i].ColumnName, typeof(string)));
                        }
                        foreach (DataRow row in grv.Rows)
                        {
                            grvCpy.LoadDataRow(row.ItemArray, true);
                        }

                        dsTemplate.Tables.Add(grvCpy);

                        if (File.Exists(Path.Combine("Templates", cmbPropertyTemplate.Text + ".XML")))
                        {
                            File.Exists(Path.Combine("Templates", cmbPropertyTemplate.Text + ".XML")); // Dummy call since original had Delete
                            File.Delete(Path.Combine("Templates", cmbPropertyTemplate.Text + ".XML"));
                        }

                        for (int i = dsTemplate.Tables[1].Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow drow = dsTemplate.Tables[1].Rows[i];
                            if (drow["TargetPropName"] == DBNull.Value || drow["TargetPropName"].ToString().Trim() == "")
                            {
                                drow.Delete();
                            }
                        }
                        dsTemplate.Tables[1].AcceptChanges();

                        dsTemplate.WriteXml(Path.Combine("Templates", cmbPropertyTemplate.Text + ".XML"));
                    }
                    objLoading.Close();
                    MessageBox.Show("Template Saved", "Data Migration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BindTemplate();
                    ClearFields();
                    objLoading = null;
                }
                else
                {
                    MessageBox.Show("Please fill all the query details", "Property Mapping", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "btnSaveTemplate_Click", "PropertyMapping", 1);
            }
        }
        /// <summary>
        /// Binding Template
        /// </summary>
        private void BindTemplate()
        {
            try
            {
                //cmbPropertyTemplate.Items.Insert(0, "-Select-");
                string path = Path.GetDirectoryName(Application.ExecutablePath) + "\\Templates\\";
                string[] templateNames = Directory.GetFiles(path, "*XML", SearchOption.AllDirectories);
                DataTable dt = new DataTable();
                dt.Columns.Add(new DataColumn("TemplatePath", typeof(string)));
                dt.Columns.Add(new DataColumn("TemplateName", typeof(string)));
                foreach (string item in templateNames)
                {
                    dt.Rows.Add(item, Path.GetFileNameWithoutExtension(item));
                }
                dt.Rows.InsertAt(dt.NewRow(), 0);
                cmbPropertyTemplate.DataSource = dt;
                cmbPropertyTemplate.DisplayMember = "TemplateName";
                cmbPropertyTemplate.ValueMember = "TemplatePath";

                dt = null;
                path = null;
                templateNames = null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "BindTemplate", "Property Mapping", 1);
            }
        }
        /// <summary>
        /// Loading Template into Grid
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbPropertyTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbPropertyTemplate.Text != "")
                {
                    string path = cmbPropertyTemplate.SelectedValue.ToString();

                    DataTable dtDocumentClass = new DataTable();
                    DataTable dtProperties = new DataTable();
                    if (File.Exists(path))
                    {
                        DataSet dsXml = new DataSet();
                        dsXml.ReadXml(path);
                        if (dsXml.Tables.Count > 0)
                        {
                            dtDocumentClass = dsXml.Tables[0];
                            dtProperties = dsXml.Tables[1];
                            dgvPropMapping.DataSource = dtProperties;

                            this.cmbSourceDocClass.SelectedIndexChanged -= new EventHandler(cmbSourceDocClass_SelectedIndexChanged);

                            cmbSourceDocClass.Text = Convert.ToString(dtDocumentClass.Rows[0][0]);
                            cmbDestinationDocClass.Text = Convert.ToString(dtDocumentClass.Rows[0][1]);

                            this.cmbSourceDocClass.SelectedIndexChanged += new EventHandler(cmbSourceDocClass_SelectedIndexChanged);
                        }
                        dsXml = null;
                    }
                }
                else
                {
                    this.dgvPropMapping.DataSource = null;
                    this.dgvPropMapping.Rows.Clear();
                    cmbSourceDocClass.Text = "";
                    cmbDestinationDocClass.Text = "";
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "cmbPropertyTemplate_SelectedIndexChanged", "Property Mapping", 1);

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

