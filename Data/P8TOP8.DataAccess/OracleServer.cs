using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using P8TOP8.Logger;
using P8TOP8.BusinessObjects;
using System.Collections;
using System.Configuration;

namespace P8TOP8.DataAccess
{
    public class OracleServer
    {

        private static object lockUpdate = new object();
        OracleConnection oraCon;

        /// <summary>
        /// Constructor
        /// </summary>
        public OracleServer()
        {
        }

        public OracleServer(string connecionString)
        {
            try
            {
                oraCon = new OracleConnection(connecionString);
                //changes done by -- to restrict multiple connections
                if (oraCon.State != ConnectionState.Open)
                {
                    oraCon.Open();
                }
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "OracleServer", "OracleServer", 1);
                // throw;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool HasConnection()
        {
            bool IsValid = false;
            try
            {
                oraCon.Open();
                IsValid = true;
            }
            catch
            {
                IsValid = false;
            }
            try
            {
                oraCon.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasConnection", "OracleServer", 1);
            }
            return IsValid;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public bool HasConnection(string connectionString)
        {
            oraCon = new OracleConnection(connectionString);
            bool IsValid = false;
            try
            {
                oraCon.Open();
                IsValid = true;
            }
            catch (Exception ex)
            {
                IsValid = false;
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasConnection", "OracleServer", 1);
            }
            try
            {
                oraCon.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasConnection", "OracleServer", 1);
            }
            return IsValid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spName"></param>
        /// <returns></returns>
        public DataTable GetRecordSet(string spName, bool IsSp)
        {
            try
            {
                DataTable newDataTable = new DataTable();
                OracleCommand newCommand = new OracleCommand();
                if (IsSp)
                {
                    newCommand.CommandType = CommandType.StoredProcedure;
                }
                else
                {
                    newCommand.CommandType = CommandType.Text;
                }
                newCommand.CommandText = spName;
                newCommand.Connection = oraCon;
                OracleDataAdapter newDataAdapter = new OracleDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "OracleServer", 1);
                return null;
                // throw;
            }

        }
        /// <summary>
        ///  
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DataTable GetRecordSet(string spName, object[] par)
        {
            try
            {

                DataTable newDataTable = new DataTable();
                OracleCommand newCommand = new OracleCommand();
                //newCommand.Parameters.Clear();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = oraCon;
                OracleParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OracleParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                OracleDataAdapter newDataAdapter = new OracleDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "OracleServer", 1);
                return null;
                //throw;
            }

        }
        /// <summary>
        /// GetRecordsSet
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DataSet GetRecordsSet(string spName, object[] par)
        {
            try
            {
                DataSet newDataTable = new DataSet();
                OracleCommand newCommand = new OracleCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = oraCon;
                OracleParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OracleParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                OracleDataAdapter newDataAdapter = new OracleDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordsSet", "OracleServer", 1);
                return null;
                //throw;
            }

        }
        /// <summary>
        /// BulkInsert
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="oracleCS"></param>
        /// <param name="destinationTable"></param>
        /// <returns></returns>
        public bool BulkInsert(DataTable dt, string oracleCS, string destinationTable)
        {
            bool hasDocBulkInsert = false;
            List<string> ac = new List<string>();
            using (OracleConnection dbConnection = new OracleConnection(oracleCS))
            {
                dbConnection.Open();
                try
                {
                    using (OracleBulkCopy obc = new OracleBulkCopy(dbConnection, OracleBulkCopyOptions.Default))
                    {
                        // Index table name in docrobo DB
                        obc.DestinationTableName = destinationTable;

                        // Bulk insert for class names 
                        foreach (var column in dt.Columns)
                            obc.ColumnMappings.Add(column.ToString(), column.ToString());
                        obc.WriteToServer(dt);
                        //LogInfo.RegisterLogInfo("All records successfully inserted rows count " + dt.Rows.Count, "BulkInsert", "OracleServer", 1);
                        //sbLogger.AppendInfoLog("All records successful inserted rows count " + dtDocumentInfo.Rows.Count);
                    }
                    dbConnection.Close();
                    return hasDocBulkInsert = true;
                }
                catch (Exception ex)
                {
                    dbConnection.Close();
                    MonitorBusinessObjects.ErrorInfo = ex.Message;
                    LogInfo.RegisterLogInfo("Bulk Insertion Failed for Annotations" + ex.Message, "BulkInsert", "OracleServer", 1);
                    return hasDocBulkInsert;
                }
            }
        }
        /// <summary>
        /// GetColumnNames
        /// </summary>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        public List<string> GetColumnNames(string oracleCS)
        {

            using (OracleConnection conn = new OracleConnection(oracleCS))
            {
                try
                {
                    string[] restrictions = new string[3] { null, ConfigurationSettings.AppSettings["Tablename"], null };
                    conn.Open();
                    var columnList = conn.GetSchema("Columns", restrictions).AsEnumerable().Select(s => s.Field<String>("Column_Name")).ToList();
                    conn.Close();
                    return columnList;

                }
                catch (Exception ex)
                {
                    conn.Close();
                    MonitorBusinessObjects.ErrorInfo = ex.Message;
                    LogInfo.RegisterLogInfo("Error" + ex.Message, "GetColumnNames", "OracleServer", 1);
                    return null;
                    // throw;
                }

            }


        }
        /// <summary>
        /// GetCHEKCKSUMVALUE
        /// </summary>
        /// <param name="DOCID"></param>
        /// <returns></returns>
        public DataTable GetCHEKCKSUMVALUE(string DOCID)
        {

            try
            {
                DataTable newDataTable = new DataTable();

                OracleCommand newCommand = new OracleCommand();

                newCommand.CommandType = CommandType.Text;

                newCommand.CommandText = "select * from checksumtable  where F_DOCNUMBER='" + DOCID + "'";
                newCommand.Connection = oraCon;
                // oraCon.Open();
                OracleDataAdapter newDataAdapter = new OracleDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                // oraCon.Close();
                return newDataTable;

            }
            catch
            {
                return null;

            }
            // return null;
        }
        //public List<string> GetColumnNames1(string sqlServerCS)
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(sqlServerCS))
        //        {
        //            string[] restrictions = new string[4] { null, null, "IS_Migration_MetaData", null };
        //            conn.Open();
        //            var columnList = conn.GetSchema("Columns", restrictions).AsEnumerable().Select(s => s.Field<String>("Column_Name")).ToList();
        //            return columnList;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MonitorBusinessObjects.ErrorInfo = ex.Message;
        //        LogInfo.RegisterLogInfo("Error" + ex.Message, "GetColumnNames", "SqlServer", 1);
        //        return null;
        //        // throw;
        //    }

        //}

        /// <summary>
        /// AddColumnsToISTable
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="queryString"></param>
        /// <returns></returns>
        public bool AddColumnsToISTable(string oracleCS, string queryString)
        {

            OracleConnection con = new OracleConnection(oracleCS);
            con.Open();
            OracleCommand cmd = new OracleCommand(queryString, con);
            try
            {
                cmd.ExecuteNonQuery();
                con.Close();
                return true;
            }
            catch (OracleException ae)
            {
                con.Close();
                MonitorBusinessObjects.ErrorInfo = ae.Message;
                LogInfo.RegisterLogInfo("Error:" + ae.Message, "AddColumnsToISTable", "OracleServer", 1);
                return false;
            }

        }
        /// <summary>
        /// Update Records Status
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="methodType"></param>
        /// <param name="docNo"></param>
        /// <param name="ErrorInfo"></param>
        public void UpdateStatus(string oracleCs, string methodType, string DOCUMENTID, string ErrorInfo, string DOCCLASSCODE, string frmdate, string todate, string guid)
        {
            lock (lockUpdate)
            {
                OracleConnection dbCon = new OracleConnection(oracleCs);
                OracleCommand cmd = null;
                try
                {
                    dbCon.Open();

                    if (methodType == "InProgress")
                    {
                        cmd = new OracleCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'InProgress'  where DOCUMENTID IN (" + DOCUMENTID + ") and DOCCLASSCODE IN ('" + DOCCLASSCODE + "')", dbCon);
                    }
                    else if (methodType == "Pending")
                    {
                        cmd = new OracleCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "')  where DOCUMENTID IN (" + DOCUMENTID + ") and MIGRATION_STATUS = 'InProgress' and DOCCLASSCODE IN ('" + DOCCLASSCODE + "')", dbCon);
                    }
                    else if (methodType == "Migrated")
                    {
                        cmd = new OracleCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set P8_DOC_ID = '" + guid + "', MIGRATION_STATUS = 'Migrated', Error_Info= null, Migrated_Date=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "') where DOCUMENTID IN ('" + DOCUMENTID + "') and DOCCLASSCODE IN ('" + DOCCLASSCODE + "')", dbCon);
                    }
                    else
                    {
                        cmd = new OracleCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "') where DOCUMENTID IN ('" + DOCUMENTID + "') and DOCCLASSCODE IN ('" + DOCCLASSCODE + "')", dbCon);
                    }
                    cmd.ExecuteNonQuery();

                    // LogInfo.RegisterLogInfo(" Executed  Update statements  for DocNumber:" + docNo + " to " + methodType + cmd.CommandText.ToString()  , "UpdateStatus", "OracleServer", 1);

                    dbCon.Close();

                    if (methodType == "ISInProgress" || methodType == "ISPending" || methodType == "ISImported" || methodType == "ISFailed" || methodType == "Migrated" || methodType == "Failed" || methodType == "ProcessMigrated")
                    {
                        LogInfo.RegisterLogInfo("Updated document status as :" + methodType + " For DocNumber :" + DOCUMENTID, "", "", 1);
                    }
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Record Status Not Updated for DocNumber:" + DOCUMENTID + " to" + methodType + " Error:" + ex.Message + cmd.CommandText.ToString(), "UpdateStatus", "OracleServer", 1);
                    dbCon.Close();
                }
            }
        }
        /// <summary>
        /// Fetching Records for Reports
        /// </summary>
        /// <param name="connectionstring"></param>
        /// <param name="docclass"></param>
        /// <param name="status"></param>
        /// <param name="frmdate"></param>
        /// <param name="todate"></param>
        /// <param name="datediff"></param>
        /// <returns></returns>
        public DataSet FetchRecord(string connectionstring, int docclass, string status, string frmdate, string todate, int datediff)
        {
            OracleConnection con = new OracleConnection(connectionstring);
            try
            {
                //DataSet dt1 = new DataSet();

                //   OracleConnection con = new OracleConnection(connectionstring);
                con.Open();
                OracleCommand cmd = new OracleCommand("GETRECRDS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ISDocClass", SqlDbType.Int).Value = docclass;
                cmd.Parameters.Add("@StatusType", SqlDbType.NVarChar).Value = status;
                cmd.Parameters.Add("@FrmDate", SqlDbType.NVarChar).Value = frmdate;
                cmd.Parameters.Add("@Todate", SqlDbType.NVarChar).Value = todate;
                cmd.Parameters.Add("@DateDiff", SqlDbType.Int).Value = datediff;


                OracleDataAdapter da = new OracleDataAdapter(cmd);

                DataSet ds = new DataSet();
                da.Fill(ds);
                con.Close();
                return ds;


            }
            catch (Exception ex)
            {
                con.Close();
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetDocumentInfo", "OracleServer", 1);
                return null;
            }

        }
        /// <summary>
        /// UpdateStatusGUID
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="methodType"></param>
        /// <param name="docNo"></param>
        /// <param name="GUID"></param>
        public void UpdateStatusGUID(string sqlServerCS, string methodType, string docNo, string GUID)
        {
            lock (lockUpdate)
            {
                OracleConnection dbCon = new OracleConnection(sqlServerCS);
                OracleCommand cmd;
                try
                {
                    dbCon.Open();
                    if (methodType == "Migrated")
                    {
                        cmd = new OracleCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " Set migration_status='Migrated',GUID='" + GUID + "'   where OBJECT_ID='" + docNo + "'", dbCon);
                        cmd.ExecuteNonQuery();
                        dbCon.Close();
                    }

                }
                catch (Exception exm)
                {
                    dbCon.Close();
                    LogInfo.RegisterLogInfo("Record Status Not Updated for DocNumber:" + docNo + " Error:" + exm.Message, "UpdateStatusGUID", "OracleServer", 1);

                }
            }
        }
        /// <summary>
        /// UpdateDocClass
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="docclas"></param>
        /// <param name="docclassnumber"></param>
        public void UpdateDocClass(string sqlServerCS, string docclas, string docclassnumber)
        {
            OracleConnection dbCon = new OracleConnection(sqlServerCS);
            OracleCommand cmd;
            try
            {
                dbCon.Open();
                cmd = new OracleCommand("update " + ConfigurationSettings.AppSettings["Tablename"] + " set DOCUMENTCLASS='" + docclas + "' where F_DOCCLASSNUMBER=" + docclassnumber + "", dbCon);
                cmd.ExecuteNonQuery();
                dbCon.Close();
            }
            catch (Exception exm)
            {
                dbCon.Close();
            }
        }
        /// <summary>
        /// UpdateChecksum
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="checksumbefore"></param>
        /// <param name="FDOCNUMBER"></param>
        /// <param name="checkFilename"></param>
        public void UpdateChecksum(string sqlServerCS, string checksumbefore, string DOCUMENTID, string checkFilename)
        {
            OracleConnection dbCon = new OracleConnection(sqlServerCS);
            OracleCommand cmd = null;
            OracleDataAdapter orda;
            DataTable dt = new DataTable();
            try
            {

                //--------------- newly Added Code-----------------//

                orda = new OracleDataAdapter("Select * from " + ConfigurationSettings.AppSettings["Checksumtablename"] + " where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                orda.Fill(dt);
                if (dbCon.State == ConnectionState.Closed || dbCon.State == ConnectionState.Broken)
                {
                    dbCon.Open();
                }

                if (dt.Rows.Count > 0)
                {


                    cmd = new OracleCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMBEFORE='" + checksumbefore + "' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                }
                //-------------------End------------------------------//
                else
                {
                    cmd = new OracleCommand("Insert into " + ConfigurationSettings.AppSettings["Checksumtablename"] + " Values ('" + DOCUMENTID + "','" + checksumbefore + "','" + "after" + "','" + checkFilename + "', 'Pending')", dbCon);
                }
                cmd.ExecuteNonQuery();
                LogInfo.RegisterLogInfo("CheckSum Before Updated for DocNumber:" + DOCUMENTID + ", FileName:" + checkFilename, "UpdateChecksum", "OracleServer", 1);
                dbCon.Close();
                dt = null;
            }
            catch (Exception exm)
            {
                LogInfo.RegisterLogInfo("Error :" + cmd.CommandText.ToString() + exm.Message.ToString() + "DocNumber: " + DOCUMENTID + " FileName:" + checkFilename, "UpdateChecksum", "OracleServer", 1);
                dbCon.Close();
                dt = null;
            }
        }
        /// <summary>
        /// UpdateChecksumAfter
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="checksumafter"></param>
        /// <param name="FDOCNUMBER"></param>
        /// <param name="checkFilename"></param>
        public void UpdateChecksumAfter(string sqlServerCS, string checksumafter, string DOCUMENTID, string checkFilename)
        {
            OracleConnection dbCon = new OracleConnection(sqlServerCS);
            OracleCommand cmd = null;
            try
            {
                dbCon.Open();
                cmd = new OracleCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMAFTER='" + checksumafter + "', CHECKSUM_STATUS = 'Completed' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                cmd.ExecuteNonQuery();
                LogInfo.RegisterLogInfo("CheckSum After Updated for DocNumber:" + DOCUMENTID + " FileName:" + checkFilename, "UpdateChecksum", "OracleServer", 1);
                dbCon.Close();
            }
            catch (Exception exm)
            {
                LogInfo.RegisterLogInfo("Error :" + cmd.CommandText.ToString() + exm.Message.ToString() + "DocNumber: " + DOCUMENTID + " FileName:" + checkFilename, "UpdateChecksum", "OracleServer", 1);
                dbCon.Close();
            }
        }
        /// <summary>
        /// UpdateAnnoatationStatus
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="FDOCNUMBER"></param>
        /// <param name="Annostatus"></param>
        public void UpdateAnnoatationStatus(string sqlServerCS, string FDOCNUMBER, string Annostatus)
        {

            OracleConnection dbCon = new OracleConnection(sqlServerCS);
            OracleCommand cmd;
            try
            {
                dbCon.Open();
                cmd = new OracleCommand("update " + ConfigurationSettings.AppSettings["docannotaioninfo"] + " set ANNOTATIONSTATUS='" + Annostatus + "' where F_ANNOTATEDID='" + FDOCNUMBER + "' and DOCANNID='" + MonitorBusinessObjects.DocID + "'", dbCon);
                cmd.ExecuteNonQuery();
                dbCon.Close();
            }
            catch (Exception exm)
            {
                LogInfo.RegisterLogInfo("Error :" + exm.Message.ToString() + "DocNumber: " + FDOCNUMBER, "UpdateAnnoatationStatus", "OracleServer", 1);
                dbCon.Close();
            }
        }
        /// <summary>
        /// Annotation
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="Docnumber"></param>
        /// <returns></returns>
        public DataTable Annotation(string sqlServerCS, string Docnumber)
        {
            try
            {


                DataTable newDataTable = new DataTable();

                OracleCommand newCommand = new OracleCommand();

                newCommand.CommandType = CommandType.Text;

                newCommand.CommandText = "select * from " + ConfigurationSettings.AppSettings["docannotaioninfo"] + "  where F_ANNOTATEDID='" + Docnumber + "' and docannid='" + MonitorBusinessObjects.DocID + "'";
                newCommand.Connection = oraCon;
                // oraCon.Open();
                OracleDataAdapter newDataAdapter = new OracleDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                // oraCon.Close();
                return newDataTable;

            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString() + "DocNumber: " + Docnumber, "Annotation", "OracleServer", 1);
                return null;

            }
        }

        public string ReturnDocId(string connectionstring, int f_docNum)
        {
            OracleConnection con = new OracleConnection(connectionstring);
            string docID = "";
            try
            {
                string Query = "SELECT P8_DOC_ID FROM " + Convert.ToString(ConfigurationSettings.AppSettings["Tablename"]) + " WHERE F_DOCNUMBER = '" + f_docNum + "'";
                con.Open();
                OracleCommand cmd = new OracleCommand(Query, con);
                OracleDataReader dr = null;
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    docID = Convert.ToString(dr["P8_DOC_ID"]);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString() + "DocNumber: " + f_docNum, "ReturnDocId", "OracleServer", 1);
            }
            return docID;
        }
    }
}
