using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using P8TOP8.Logger;
using P8TOP8.BusinessObjects;
using System.Configuration;
using Npgsql;
using NpgsqlTypes;
using IBM.Data.DB2;
namespace P8TOP8.DataAccess
{
    public class PostgreSQL
    {
        //
        public PostgreSQL()
        {

        }
        NpgsqlConnection newNpgsqlConnection;
        private static object lockUpdate = new object();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="connecionString"></param>
        public PostgreSQL(string connecionString)
        {
            try
            {
                newNpgsqlConnection = new NpgsqlConnection(connecionString);
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "SqlServer", "SqlServer", 1);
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
                newNpgsqlConnection.Open();
                IsValid = true;
            }
            catch
            {
                IsValid = false;
            }
            try
            {
                newNpgsqlConnection.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "SqlServer", "SqlServer", 1);
            }
            return IsValid;
        }

        public bool HasConnection(string connectionString)
        {
            newNpgsqlConnection = new NpgsqlConnection(connectionString);
            bool IsValid = false;
            try
            {
                newNpgsqlConnection.Open();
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
                newNpgsqlConnection.Close();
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
                NpgsqlCommand newCommand = new NpgsqlCommand();
                if (IsSp)
                {
                    newCommand.CommandType = CommandType.StoredProcedure;
                }
                else
                {
                    newCommand.CommandType = CommandType.Text;
                }
                newCommand.CommandText = spName;
                newCommand.Connection = newNpgsqlConnection;
                NpgsqlDataAdapter newDataAdapter = new NpgsqlDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "SqlServer", 1);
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
                NpgsqlCommand newCommand = new NpgsqlCommand();
                //newCommand.Parameters.Clear();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newNpgsqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                NpgsqlDataAdapter newDataAdapter = new NpgsqlDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "SqlServer", 1);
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
                NpgsqlCommand newCommand = new NpgsqlCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newNpgsqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                NpgsqlDataAdapter newDataAdapter = new NpgsqlDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordsSet", "SqlServer", 1);
                return null;
                //throw;
            }

        }
        /// <summary>
        /// GetMigrationMetaData
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public DataTable GetMigrationMetaData(string spName, object[] par)
        {
            try
            {
                DataTable newDataTable = new DataTable();
                NpgsqlCommand newCommand = new NpgsqlCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newNpgsqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                NpgsqlDataAdapter newDataAdapter = new NpgsqlDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordsSet", "SqlServer", 1);
                return null;
                //throw;
            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="spName"></param>
        /// <returns></returns>
        public bool InsertRecordSet(string spName)
        {

            bool IsValid = false;
            NpgsqlCommand newCommand = new NpgsqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newNpgsqlConnection;
            try
            {
                newNpgsqlConnection.Open();
                if (newCommand.ExecuteNonQuery() > 0)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = false;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "SqlServer", 1);
            }
            try
            {
                newNpgsqlConnection.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "SqlServer", 1);
            }
            return IsValid;
        }
        /// <summary>
        ///  
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public bool InsertRecordSet(string spName, object[] par)
        {
            bool IsValid = false;
            NpgsqlCommand newCommand = new NpgsqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newNpgsqlConnection;
            SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
                newNpgsqlConnection.Open();
                if (newCommand.ExecuteNonQuery() > 0)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = false;
                }
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "SqlServer", 1);
            }
            try
            {
                newNpgsqlConnection.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "SqlServer", 1);
            }
            return IsValid;
        }
        /// <summary>
        /// DeleteRecordSet
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="par"></param>
        /// <returns></returns>
        public bool DeleteRecordSet(string spName, object[] par)
        {
            bool IsValid = false;
            NpgsqlCommand newCommand = new NpgsqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newNpgsqlConnection;
            SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
                newNpgsqlConnection.Open();
                if (newCommand.ExecuteNonQuery() > 0)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = false;
                }
            }
            catch
            {
            }
            try
            {
                newNpgsqlConnection.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DeleteRecordSet", "SqlServer", 1);
            }
            return IsValid;
        }

        /// <summary>
        /// BulkInsert
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="sqlServerCS"></param>
        /// <param name="destinationTable"></param>
        /// <returns></returns>
        public bool BulkInsert(DataTable dt, string sqlServerCS, string destinationTable)
        {
            bool hasDocBulkInsert = false;
            using (NpgsqlConnection dbConnection = new NpgsqlConnection(sqlServerCS))
            {
                dbConnection.Open();
                try
                {
                    //using (SqlBulkCopy sbc = new SqlBulkCopy(dbConnection))
                    //{
                    //    // Index table name in docrobo DB
                    //    sbc.DestinationTableName = destinationTable;
                    //    // Bulk insert for class names 
                    //    foreach (var column in dt.Columns)
                    //        sbc.ColumnMappings.Add(column.ToString(), column.ToString());
                    //    sbc.WriteToServer(dt);
                    //    LogInfo.RegisterLogInfo("All records successful inserted rows count " + dt.Rows.Count, "BulkInsert", "SqlServer", 1);
                    //    //sbLogger.AppendInfoLog("All records successful inserted rows count " + dtDocumentInfo.Rows.Count);
                    //}
                    return hasDocBulkInsert = true;
                }

                catch (Exception ex)
                {
                    MonitorBusinessObjects.ErrorInfo = ex.Message;
                    LogInfo.RegisterLogInfo("", "BulkInsert", "SqlServer", 1);
                    return hasDocBulkInsert;
                }
            }

        }
        /// <summary>
        /// GetColumnNames
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <returns></returns>
        public List<string> GetColumnNames(string sqlServerCS)
        {
            try
            {
                using (NpgsqlConnection conn = new NpgsqlConnection(sqlServerCS))
                {
                    string[] restrictions = new string[4] { null, null, "ISRecords", null };
                    conn.Open();
                    var columnList = conn.GetSchema("Columns", restrictions).AsEnumerable().Select(s => s.Field<String>("Column_Name")).ToList();
                    return columnList;
                }
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error" + ex.Message, "GetColumnNames", "SqlServer", 1);
                return null;
                // throw;
            }

        }

        //public List<string> GetColumnNames1(string sqlServerCS)
        //{
        //    try
        //    {
        //        using (NpgsqlConnection conn = new NpgsqlConnection(sqlServerCS))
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
        /// <param name="sqlStr"></param>
        /// <returns></returns>
        public bool AddColumnsToISTable(string sqlServerCS, string sqlStr)
        {

            NpgsqlConnection con = new NpgsqlConnection(sqlServerCS);
            con.Open();
            NpgsqlCommand cmd = new NpgsqlCommand(sqlStr, con);
            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (SqlException ae)
            {
                MonitorBusinessObjects.ErrorInfo = ae.Message;
                LogInfo.RegisterLogInfo("Error:" + ae.Message, "AddColumnsToISTable", "SqlServer", 1);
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
        public void UpdateStatus(string sqlServerCS, string methodType, string DOCUMENTID, string ErrorInfo, string DOCCLASSCODE, string frmdate, string todate, string BlobPath, string Mimetype,string size,string folderpath,string filename, string filefullpath)
        {
            lock (lockUpdate)
            {
                NpgsqlConnection dbCon = new NpgsqlConnection(sqlServerCS);
                try
                {
                    LogInfo.RegisterLogInfo("sqlServerCS:" + sqlServerCS, "UpdateStatus", "SqlServer", 1);
                    NpgsqlCommand cmd;
                    dbCon.Open();
                    // updating the Document Status
                    if (methodType == "InProgress")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'InProgress'  where Node_ID IN (" + DOCUMENTID + ")", dbCon);
                    }
                    else if (methodType == "ISInProgress")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'InProgress'  where Node_ID IN (" + DOCUMENTID + ")", dbCon);
                    }
                    else if (methodType == "Pending")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "'  where Node_ID IN (" + DOCUMENTID + ") and MIGRATION_STATUS = 'InProgress'", dbCon);
                    }
                    else if (methodType == "ISPending")
                    {

                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "'  where Node_ID IN (" + DOCUMENTID + ") and Extracted_Status = 'InProgress'", dbCon);
                    }
                    else if (methodType == "ISFailed")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "' where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
                    }
                    else if (methodType == "ISImported")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + "  set ALFRESCO_MIME_TYPE = '" + Mimetype + "', Size_in_bytes = '" + size + "',FOLDERPATH = '" + folderpath + "', FileFullPath = '" + filefullpath+ "',FileName = '" + filename+"', Extracted_Status='Extracted',Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "',Error_Info= null  where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
                    }
                    else if (methodType == "Migrated")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set BlobPath = '" + BlobPath + "',  MIGRATION_STATUS = 'Migrated', Error_Info= null, Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "' where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
                    }
                    else
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "' where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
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
                    dbCon.Close();
                    LogInfo.RegisterLogInfo("Record Status Not Updated for DocNumber:" + DOCUMENTID + " Error:" + ex.Message, "UpdateStatus", "SqlServer", 1);

                }
            }
        }
        public void UpdateStatus_bkp(string sqlServerCS, string methodType, string DOCUMENTID, string ErrorInfo, string DOCCLASSCODE, string frmdate, string todate, string guid)
        {
            lock (lockUpdate)
            {
                try
                {
                    NpgsqlConnection dbCon = new NpgsqlConnection(sqlServerCS);
                    LogInfo.RegisterLogInfo("sqlServerCS:" + sqlServerCS, "UpdateStatus", "SqlServer", 1);

                    NpgsqlCommand cmd;
                    dbCon.Open();
                    // updating the Document Status
                    if (methodType == "InProgress")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'InProgress'  where Node_ID IN (" + DOCUMENTID + ")", dbCon);
                    }
                    else if (methodType == "Pending")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "'  where Node_ID IN (" + DOCUMENTID + ") and MIGRATION_STATUS = 'InProgress'", dbCon);
                    }
                    else if (methodType == "Migrated")
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set P8_DOC_ID = '" + guid + "', MIGRATION_STATUS = 'Migrated', Error_Info= null, Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "' where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
                    }
                    else
                    {
                        cmd = new NpgsqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "' where Node_ID IN ('" + DOCUMENTID + "')", dbCon);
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
                    LogInfo.RegisterLogInfo("Record Status Not Updated for DocNumber:" + DOCUMENTID + " Error:" + ex.Message, "UpdateStatus", "SqlServer", 1);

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
            try
            {
                //DataSet dt1 = new DataSet();

                NpgsqlConnection con = new NpgsqlConnection(connectionstring);
                con.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("GETRECRDS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ISDocClass", NpgsqlDbType.Varchar).Value = docclass;
                cmd.Parameters.Add("@StatusType", NpgsqlDbType.Varchar).Value = status;
                cmd.Parameters.Add("@FrmDate", NpgsqlDbType.Varchar).Value = frmdate;
                cmd.Parameters.Add("@Todate", NpgsqlDbType.Varchar).Value = todate;
                cmd.Parameters.Add("@DateDiff", NpgsqlDbType.Integer).Value = datediff;
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);

                DataSet ds = new DataSet();
                da.Fill(ds);
                con.Close();
                return ds;


            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetDocumentInfo", "OLEDBDataLayer", 1);
                return null;
            }

        }


        public void UpdateChecksum(string sqlServerCS, string checksumbefore, string DOCUMENTID, string checkFilename)
        {
            NpgsqlConnection dbCon = new NpgsqlConnection(sqlServerCS);
            NpgsqlCommand cmd = null;
            NpgsqlDataAdapter orda;
            DataTable dt = new DataTable();
            try
            {

                //--------------- newly Added Code-----------------//

                orda = new NpgsqlDataAdapter("Select * from " + ConfigurationSettings.AppSettings["Checksumtablename"] + " where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                orda.Fill(dt);
                if (dbCon.State == ConnectionState.Closed || dbCon.State == ConnectionState.Broken)
                {
                    dbCon.Open();
                }

                if (dt.Rows.Count > 0)
                {
                    cmd = new NpgsqlCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMBEFORE='" + checksumbefore + "' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                }
                //-------------------End------------------------------//
                else
                {
                    cmd = new NpgsqlCommand("Insert into " + ConfigurationSettings.AppSettings["Checksumtablename"] + " Values ('" + DOCUMENTID + "','" + checksumbefore + "','" + "after" + "','" + checkFilename + "', 'Pending')", dbCon);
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
            NpgsqlConnection dbCon = new NpgsqlConnection(sqlServerCS);
            NpgsqlCommand cmd = null;
            try
            {
                dbCon.Open();
                cmd = new NpgsqlCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMAFTER='" + checksumafter + "', CHECKSUM_STATUS = 'Completed' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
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

    }
}
