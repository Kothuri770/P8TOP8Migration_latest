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
namespace P8TOP8.DataAccess
{
    public class SqlServer
    {
        //
        public SqlServer()
        {

        }
        SqlConnection newSqlConnection;
        private static object lockUpdate = new object();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="connecionString"></param>
        public SqlServer(string connecionString)
        {
            try
            {
                newSqlConnection = new SqlConnection(connecionString);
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
                newSqlConnection.Open();
                IsValid = true;
            }
            catch
            {
                IsValid = false;
            }
            try
            {
                newSqlConnection.Close();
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
            newSqlConnection = new SqlConnection(connectionString);
            bool IsValid = false;
            try
            {
                newSqlConnection.Open();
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
                newSqlConnection.Close();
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
                SqlCommand newCommand = new SqlCommand();
                if (IsSp)
                {
                    newCommand.CommandType = CommandType.StoredProcedure;
                }
                else
                {
                    newCommand.CommandType = CommandType.Text;
                }
                newCommand.CommandText = spName;
                newCommand.Connection = newSqlConnection;
                SqlDataAdapter newDataAdapter = new SqlDataAdapter(newCommand);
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
                SqlCommand newCommand = new SqlCommand();
                //newCommand.Parameters.Clear();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newSqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                SqlDataAdapter newDataAdapter = new SqlDataAdapter(newCommand);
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
                SqlCommand newCommand = new SqlCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newSqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                SqlDataAdapter newDataAdapter = new SqlDataAdapter(newCommand);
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
                SqlCommand newCommand = new SqlCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = newSqlConnection;
                SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                SqlDataAdapter newDataAdapter = new SqlDataAdapter(newCommand);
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
            SqlCommand newCommand = new SqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newSqlConnection;
            try
            {
                newSqlConnection.Open();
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
                newSqlConnection.Close();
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
            SqlCommand newCommand = new SqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newSqlConnection;
            SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
                newSqlConnection.Open();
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
                newSqlConnection.Close();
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
            SqlCommand newCommand = new SqlCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = newSqlConnection;
            SqlParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (SqlParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
                newSqlConnection.Open();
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
                newSqlConnection.Close();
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
            using (SqlConnection dbConnection = new SqlConnection(sqlServerCS))
            {
                dbConnection.Open();
                try
                {
                    using (SqlBulkCopy sbc = new SqlBulkCopy(dbConnection))
                    {
                        // Index table name in docrobo DB
                        sbc.DestinationTableName = destinationTable;
                        // Bulk insert for class names 
                        foreach (var column in dt.Columns)
                            sbc.ColumnMappings.Add(column.ToString(), column.ToString());
                        sbc.WriteToServer(dt);
                        LogInfo.RegisterLogInfo("All records successful inserted rows count " + dt.Rows.Count, "BulkInsert", "SqlServer", 1);
                        //sbLogger.AppendInfoLog("All records successful inserted rows count " + dtDocumentInfo.Rows.Count);
                    }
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
                using (SqlConnection conn = new SqlConnection(sqlServerCS))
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
        /// <param name="sqlStr"></param>
        /// <returns></returns>
        public bool AddColumnsToISTable(string sqlServerCS, string sqlStr)
        {

            SqlConnection con = new SqlConnection(sqlServerCS);
            con.Open();
            SqlCommand cmd = new SqlCommand(sqlStr, con);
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
        public void UpdateStatus(string sqlServerCS, string methodType, string DOCUMENTID, string ErrorInfo, string DOCCLASSCODE, string frmdate, string todate, string guid, string Mimetype, string size, string folderpath, string filename, string filefullpath)
        {
            lock (lockUpdate)
            {
                    SqlConnection dbCon = new SqlConnection(sqlServerCS);
                    try
                    {
                        LogInfo.RegisterLogInfo("sqlServerCS:" + sqlServerCS, "UpdateStatus", "SqlServer", 1);
                        SqlCommand cmd;
                        dbCon.Open();
                        // updating the Document Status
                        if (methodType == "InProgress")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'InProgress'  where object_id IN (" + DOCUMENTID + ")", dbCon);
                        }
                        else if (methodType == "ISInProgress")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'InProgress'  where object_id IN (" + DOCUMENTID + ")", dbCon);
                        }
                        else if (methodType == "Pending")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "'  where object_id IN (" + DOCUMENTID + ") and MIGRATION_STATUS = 'InProgress'", dbCon);
                        }
                        else if (methodType == "ISPending")
                        {

                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "'  where object_id IN (" + DOCUMENTID + ") and Extracted_Status = 'InProgress'", dbCon);
                        }
                        else if (methodType == "ISFailed")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set Extracted_Status = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "' where object_id IN ('" + DOCUMENTID + "')", dbCon);
                        }
                        else if (methodType == "ISImported")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + "  set FOLDERPATH = '" + folderpath + "', FileFullPath = '" + filefullpath + "', Extracted_Status='Extracted',Extracted_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "',Error_Info= null  where object_id IN ('" + DOCUMENTID + "')", dbCon);
                        }
                        else if (methodType == "Migrated")
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set p8_doc_id='" + guid + "', MIGRATION_STATUS = 'Migrated', Error_Info= null, Migrated_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "' where object_id IN ('" + DOCUMENTID + "')", dbCon);
                        }
                        else
                        {
                            cmd = new SqlCommand("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") + "' where object_id IN ('" + DOCUMENTID + "')", dbCon);
                        }
                        cmd.ExecuteNonQuery();

                         LogInfo.RegisterLogInfo(" Executed  Update statements  for DocNumber:" + DOCUMENTID + " to " + methodType + cmd.CommandText.ToString()  , "UpdateStatus", "SQLServer", 1);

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

                SqlConnection con = new SqlConnection(connectionstring);
                con.Open();
                SqlCommand cmd = new SqlCommand("GETRECRDS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ISDocClass", SqlDbType.Int).Value = docclass;
                cmd.Parameters.Add("@StatusType", SqlDbType.NVarChar).Value = status;
                cmd.Parameters.Add("@FrmDate", SqlDbType.NVarChar).Value = frmdate;
                cmd.Parameters.Add("@Todate", SqlDbType.NVarChar).Value = todate;
                cmd.Parameters.Add("@DateDiff", SqlDbType.Int).Value = datediff;


                SqlDataAdapter da = new SqlDataAdapter(cmd);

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
            SqlConnection dbCon = new SqlConnection(sqlServerCS);
            SqlCommand cmd = null;
            SqlDataAdapter orda;
            DataTable dt = new DataTable();
            try
            {

                //--------------- newly Added Code-----------------//

                orda = new SqlDataAdapter("Select * from " + ConfigurationSettings.AppSettings["Checksumtablename"] + " where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                orda.Fill(dt);
                if (dbCon.State == ConnectionState.Closed || dbCon.State == ConnectionState.Broken)
                {
                    dbCon.Open();
                }

                if (dt.Rows.Count > 0)
                {
                    cmd = new SqlCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMBEFORE='" + checksumbefore + "' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
                }
                //-------------------End------------------------------//
                else
                {
                    cmd = new SqlCommand("Insert into " + ConfigurationSettings.AppSettings["Checksumtablename"] + " Values ('" + DOCUMENTID + "','" + checksumbefore + "','" + "after" + "','" + checkFilename + "', 'Pending')", dbCon);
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
            SqlConnection dbCon = new SqlConnection(sqlServerCS);
            SqlCommand cmd = null;
            try
            {
                dbCon.Open();
                cmd = new SqlCommand("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMAFTER='" + checksumafter + "', CHECKSUM_STATUS = 'Completed' where DOCUMENTID='" + DOCUMENTID + "' and FILENAME='" + checkFilename + "'", dbCon);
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
