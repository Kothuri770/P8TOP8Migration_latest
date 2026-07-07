using System.Windows.Forms;

namespace P8TOP8.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Collections;
    using System.Data;
    using P8TOP8.DataAccess;
    using P8TOP8.Logger;
    using System.IO;
        using System.Xml;
    using System.Xml.Linq;
    public class PropertyMappingBusinessLogic
    {
        #region
        XMLControler objXMLControler = new XMLControler();
        PropertyMappingDataAccess objPropertyMappingDataAccess = new PropertyMappingDataAccess();
        PasswordHashing objPasswordHashing = new PasswordHashing();
        FileNetController objFileNetController = new FileNetController();
        #endregion
        /// <summary>
        /// getReposiotryConfigDetails
        /// </summary>
        /// <param name="xmlName"></param>
        /// <param name="rootNodeName"></param>
        /// <param name="sourceSystem"></param>
        /// <returns></returns>
        public Hashtable getReposiotryConfigDetails(string xmlName, string rootNodeName, string sourceSystem)
        {
            return objXMLControler.getReposiotryConfigDetails(xmlName, rootNodeName, sourceSystem);
        }
        /// <summary>
        /// GetISDocClassNames
        /// </summary>
        /// <param name="classQuey"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        public DataTable GetISDocClassNames(string classQuey, string oracleCS)
        {
            return objPropertyMappingDataAccess.GetRecordSet(classQuey, oracleCS, false);
        }

        public DataTable GetSourceFEMClassNames(string classQuey, string DB2CS)
        {
            //return objPropertyMappingDataAccess.GetRecordSet(classQuey, DB2CS, false);
            return objPropertyMappingDataAccess.GetRecordSetSql(classQuey, DB2CS, false);
        }
        /// <summary>
        /// DecryptString
        /// </summary>
        /// <param name="sData"></param>
        /// <returns></returns>
        public string DecryptString(string sData)
        {
            return objPasswordHashing.DecryptString(sData);
        }
        /// <summary>
        /// FetchClassIndexDB
        /// </summary>
        /// <param name="docTabaIndex"></param>
        /// <param name="docClassProp"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        /// 
        public DataTable BindOriginaldata(string docTabaIndex, string docClassProp, string oracleCS)
        {
            try
            {
                DataTable DoctabaProp = objPropertyMappingDataAccess.GetRecordSet(docTabaIndex, oracleCS, false);
                DataTable PropName = new DataTable();
                DataTableskeleton(out PropName, new string[] { "SorcePropName", "ISPropertyName", "ISPropertyDataType", "ISPropertyLength" });
                DataTable docClassPropNames = objPropertyMappingDataAccess.GetRecordSet(docTabaIndex, oracleCS, false);
                for (int row = 0; row < docClassPropNames.Rows.Count; row++)
                {
                    try
                    {
                        //if (!Convert.ToString(docClassPropNames.Rows[row][0]).StartsWith("F_"))
                        //{
                        DataRow drow = PropName.NewRow();
                        drow["SorcePropName"] = Convert.ToString(docClassPropNames.Rows[row][0]);
                        drow["ISPropertyName"] = Convert.ToString(docClassPropNames.Rows[row][1]);

                        // Select data type from property table 
                        DataRow[] dr = DoctabaProp.Select("COLUMN_NAME = '" + Convert.ToString(docClassPropNames.Rows[row][0]) + "'");
                        if (dr.Length > 0)
                        {
                            drow["ISPropertyDataType"] = Convert.ToString(dr[0][1]);
                            drow["ISPropertyLength"] = Convert.ToString(dr[0][2]);
                        }
                        else
                        {
                            drow["ISPropertyDataType"] = "string";
                            drow["ISPropertyLength"] = "64";
                        }

                        PropName.Rows.Add(drow);
                    }
                    // }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchClassIndexDB", "PropertyMappingBusinessLogic", 1);
                    }

                }
                PropName.Columns.Add(new DataColumn("TargetPropName", typeof(string)));
                PropName.Columns.Add(new DataColumn("TargetPropDataType", typeof(string)));

                return PropName;
            }

            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchClassIndexDB", "PropertyMappingBusinessLogic", 1);
                return null;
            }
        }
        /// <summary>
        /// Getting Class Index
        /// </summary>
        /// <param name="docTabaIndex"></param>
        /// <param name="docClassProp"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        public DataTable FetchClassIndexDB(string docTabaIndex, string docClassProp, string oracleCS)
        {
            try
            {
                DataTable DoctabaProp = objPropertyMappingDataAccess.GetRecordSet(docTabaIndex, oracleCS, false);
                DataTable PropName = new DataTable();
                //DataTableskeleton(out PropName, new string[] { "SorcePropName", "ISPropertyName", "ISPropertyDataType", "ISPropertyLength" });

                DataTableskeleton(out PropName, new string[] { "SrcFEMSYMBName", "SrcTargetPropDataType", "SrcFEMPropLength" });

                DataTable docClassPropNames = objPropertyMappingDataAccess.GetRecordSet(docTabaIndex, oracleCS, false);

                DataTable Docpronames = objPropertyMappingDataAccess.GetRecordSet(docClassProp, oracleCS, false);

                for (int row = 0; row < docClassPropNames.Rows.Count; row++)
                {
                    try
                    {
                        //if (!Convert.ToString(docClassPropNames.Rows[row][0]).StartsWith("F_"))
                        //{
                        DataRow drow = PropName.NewRow();
                        drow["SrcFEMSYMBName"] = Convert.ToString(docClassPropNames.Rows[row][0]);
                        // drow["ISPropertyName"] = Convert.ToString(docClassPropNames.Rows[row][1]);

                        // Select data type from property table 
                        DataRow[] dr = DoctabaProp.Select("COLUMN_NAME = '" + Convert.ToString(docClassPropNames.Rows[row][0]) + "'");
                        if (dr.Length > 0)
                        {
                            drow["SrcTargetPropDataType"] = Convert.ToString(dr[0][1]);
                            drow["SrcFEMPropLength"] = Convert.ToString(dr[0][2]);
                        }
                        else
                        {
                            drow["SrcTargetPropDataType"] = "string";
                            drow["SrcFEMPropLength"] = "64";
                        }
                        PropName.Rows.Add(drow);
                    }
                    // }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchClassIndexDB", "PropertyMappingBusinessLogic", 1);
                    }
                }
                PropName.Columns.Add(new DataColumn("TargetPropName", typeof(string)));
                PropName.Columns.Add(new DataColumn("TargetPropDataType", typeof(string)));

                return PropName;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchClassIndexDB", "PropertyMappingBusinessLogic", 1);
                return null;
            }
        }

        public DataTable FetchClassIndexSource(string url, string objectStoreName, string DocumentClass, string FemDetailsXMLFileFullpath)
        {

            DataTable table = new DataTable();
            DataColumn col1 = new DataColumn("SrcFEMSYMBName");
            DataColumn col2 = new DataColumn("SrcTargetPropDataType");
            DataColumn col4 = new DataColumn("SrcFEMPropLength");
            col1.DataType = typeof(string);
            col2.DataType = typeof(string);
            col4.DataType = typeof(string);
            table.Columns.Add(col1);
            table.Columns.Add(col2);
            table.Columns.Add(col4);
            try
            {

                XmlDocument xml = new XmlDocument();

                XDocument xmldoc = XDocument.Load(FemDetailsXMLFileFullpath);

                xml.LoadXml(Convert.ToString(xmldoc));
                XmlNodeList xnMTOMURL = xml.SelectNodes("FEM/MTOMURL");

                foreach (XmlNode xmlURL in xnMTOMURL)
                {

                    if (xmlURL.SelectSingleNode("CEURL").InnerText == url)
                    {
                        XmlNodeList xnObjectStores = xmlURL.SelectNodes("OBJECTSTOREDETAILS/OBJECTSTORE");
                        foreach (XmlNode xnObjectStore in xnObjectStores)
                        {
                            if (xnObjectStore.SelectSingleNode("NAME").InnerText == objectStoreName)
                            {

                                XmlNodeList xnDocClassNames = xnObjectStore.SelectNodes("DOCUMENTCLASS");
                                foreach (XmlNode xnClassName in xnDocClassNames)
                                {
                                    if (xnClassName.SelectSingleNode("NAME").InnerText == DocumentClass)
                                    {
                                        XmlNodeList xmlProperties = xnClassName.SelectNodes("PROPERTIES");
                                        foreach (XmlNode xnProp in xmlProperties)
                                        {
                                            DataRow row = table.NewRow();

                                            row[col1] = xnProp.SelectSingleNode("DISPLAYNAME").InnerText;
                                            row[col2] = xnProp.SelectSingleNode("DATATYPE").InnerText;
                                            //row[col3] = xnProp.SelectSingleNode("DATATYPE").InnerText;
                                            row[col4] = xnProp.SelectSingleNode("LENGTH").InnerText;
                                            //row[col5] = xnProp.SelectSingleNode("DEFAULTVALUE").InnerText;
                                            table.Rows.Add(row);
                                        }

                                    }
                                }

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {

                //throw new Exception("Error " + ex.Message.ToString());
            }
            table.Columns.Add(new DataColumn("TargetPropName", typeof(string)));
            table.Columns.Add(new DataColumn("TargetPropDataType", typeof(string)));


            return table;
        }



        public DataTable RenamibColNames(string docClassProp, DataTable dt, string oracleCS)
        {

            DataTable docClassPropNames = objPropertyMappingDataAccess.GetRecordSet(docClassProp, oracleCS, false);
            try
            {
                for (int j = 0; j < docClassPropNames.Rows.Count - 1; j++)
                {
                    for (int i = 0; i < dt.Rows.Count - 1; i++)
                    {
                        //if (dt.Rows[i][0].ToString() == "DocumentDesc")
                        //{
                        //   // throw new Exception(dt.Rows[i][0].ToString());
                        //}
                        if (dt.Rows[i][0].ToString() == docClassPropNames.Rows[j][1].ToString())
                        {
                            dt.Rows[i][0] = docClassPropNames.Rows[j][0];
                        }
                    }
                }
            }
            catch
            {

            }
            return dt;
        }

        /// <summary>
        /// DataTableskeleton
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="columnNames"></param>
        public void DataTableskeleton(out DataTable dt, string[] columnNames)
        {
            dt = new DataTable();
            try
            {

                for (int i = 0; i < columnNames.Length; i++)
                {
                    DataColumn col = new DataColumn(columnNames[i]);
                    col.DataType = typeof(string);
                    col.DataType = typeof(string);
                    dt.Columns.Add(col);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "DataTableskeleton", "PropertyMappingBusinessLogic", 1);
            }

        }
        /// <summary>
        /// GenerateXML
        /// </summary>
        /// <param name="XMLName"></param>
        /// <param name="URL"></param>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public bool GenerateXML(string XMLName, string URL, string UserName, string Password)
        {
            return objFileNetController.GenerateXML(XMLName, URL, UserName, Password);
        }
        /// <summary>
        /// bindDropDownDocumentStore
        /// </summary>
        /// <param name="objectStoreName"></param>
        /// <param name="cmbDocumentClass"></param>
        /// <param name="URL"></param>
        /// <param name="FemDetailsXMLFileFullpath"></param>
        public void bindDropDownDocumentStore(string objectStoreName, ComboBox cmbDocumentClass, string URL, string FemDetailsXMLFileFullpath)
        {
            objFileNetController.bindDropDownDocumentStore(objectStoreName, cmbDocumentClass, URL, FemDetailsXMLFileFullpath);
        }
        /// <summary>
        /// bindClassProperties
        /// </summary>
        /// <param name="url"></param>
        /// <param name="objectStoreName"></param>
        /// <param name="DocumentClass"></param>
        /// <param name="FemDetailsXMLFileFullpath"></param>
        /// <returns></returns>
        public DataTable bindClassProperties(string url, string objectStoreName, string DocumentClass, string FemDetailsXMLFileFullpath)
        {
            return objFileNetController.bindClassProperties(url, objectStoreName, DocumentClass, FemDetailsXMLFileFullpath);
        }
        public DataTable FetchDatabaseColumns(string tableName, string connectionString)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("SorcePropName", typeof(string)));
            dt.Columns.Add(new DataColumn("SorceDatatype", typeof(string)));
            dt.Columns.Add(new DataColumn("TargetPropName", typeof(string)));
            dt.Columns.Add(new DataColumn("TargetPropDataType", typeof(string)));

            try
            {
                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    string sql = "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName";
                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@tableName", tableName);
                        using (System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                        {
                            DataTable schemaTable = new DataTable();
                            da.Fill(schemaTable);
                            foreach (DataRow row in schemaTable.Rows)
                            {
                                DataRow newRow = dt.NewRow();
                                newRow["SorcePropName"] = row["COLUMN_NAME"];
                                newRow["SorceDatatype"] = row["DATA_TYPE"];
                                newRow["TargetPropName"] = "";
                                newRow["TargetPropDataType"] = "STRING";
                                dt.Rows.Add(newRow);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "FetchDatabaseColumns", "PropertyMappingBusinessLogic", 1);
            }

            return dt;
        }

        /// <summary>
        /// Connection
        /// </summary>
        /// <param name="url"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Connection(string url, string username, string password)
        {
            return objFileNetController.Connection(url, username, password);
        }
    }
}
