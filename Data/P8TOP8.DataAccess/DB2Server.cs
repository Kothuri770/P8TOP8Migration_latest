using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IBM.Data.DB2;
using P8TOP8.Logger;
using P8TOP8.BusinessObjects;
using System.Data;
using System.Configuration;

namespace P8TOP8.DataAccess
{
    public class DB2Server
    {
        IBM.Data.DB2.DB2Connection conn;
        private static object lockUpdate = new object();

        public DB2Server()
        {

        }

        public DB2Server(string connecionString)
        {
            try
            {
                conn = new DB2Connection(connecionString);
                //changes done by -- to restrict multiple connections
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DB2Server", "DB2Server", 1);
            }
        }

        public bool ConnectDb(string connectString)
        {
            bool isConnection = false;
            try
            {
                IBM.Data.DB2.DB2Connection conn = new IBM.Data.DB2.DB2Connection(connectString);
                conn.Open();
                isConnection = true;
                conn.Close();
            }
            catch (Exception ex)
            {
                isConnection = false;
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ConnectDb", "DB2Server", 1);
            }
            return isConnection;
        }

        public DataTable GetRecordSet(string spName, bool IsSp)
        {
            try
            {
                DataTable newDataTable = new DataTable();
                DB2Command newCommand = new DB2Command(spName);
                DB2Properties obj = new DB2Properties();
                List<DB2Properties> lstDB2Properties = new List<DB2Properties>();
                if (IsSp)
                {
                    newCommand.CommandType = CommandType.StoredProcedure;
                }
                else
                {
                    newCommand.CommandType = CommandType.Text;
                }
                newCommand.CommandText = spName;
                newCommand.Connection = conn;
                DB2DataAdapter newDataAdapter = new DB2DataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "DB2Server", 1);
                return null;
                // throw;
            }
        }

        public void UpdateStatus(string DB2CS, string methodType, string object_id, string ErrorInfo, string object_class_id, string frmdate, string todate, string guid)
        {
            lock (lockUpdate)
            {
                DB2Connection dbCon = new DB2Connection(DB2CS);
                DB2Command cmd = null;
                try
                {
                    dbCon.Open();

                    if (methodType == "InProgress")
                    {
                        cmd = new DB2Command("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'InProgress'  where object_id IN hextoraw('" + object_id + "') and object_class_id IN hextoraw('" + object_class_id + "')", dbCon);
                    }
                    else if (methodType == "Pending")
                    {
                        cmd = new DB2Command("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Pending',Error_Info='" + ErrorInfo.Replace("\'", "") + "', Migrated_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "'  where object_id IN hextoraw('" + object_id + "') and MIGRATION_STATUS = 'InProgress' and object_class_id IN hextoraw('" + object_class_id + "')", dbCon);
                    }
                    else if (methodType == "Migrated")
                    {
                        cmd = new DB2Command("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set P8_DOC_ID = '" + guid + "', MIGRATION_STATUS = 'Migrated', Error_Info= null, Migrated_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "'   where object_id IN hextoraw('" + object_id + "') and object_class_id IN hextoraw('" + object_class_id + "')", dbCon);
                    }
                    else
                    {
                        cmd = new DB2Command("Update " + ConfigurationSettings.AppSettings["Tablename"] + " set MIGRATION_STATUS = 'Failed', Error_Info='" + ErrorInfo.Replace("\'", "") + "',  Migrated_Date='" + DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormat"]) + "' where object_id IN hextoraw('" + object_id + "') and object_class_id IN hextoraw('" + object_class_id + "')", dbCon);
                    }
                    cmd.ExecuteNonQuery();

                    LogInfo.RegisterLogInfo(" Executed  Update statements  for DocNumber:" + object_id + " to " + methodType + cmd.CommandText.ToString(), "UpdateStatus", "OracleServer", 1);

                    dbCon.Close();

                    if (methodType == "InProgress" || methodType == "Migrated" || methodType == "Failed" || methodType == "ProcessMigrated")
                    {
                        LogInfo.RegisterLogInfo("Updated document status as :" + methodType + " For DocNumber :" + object_id, "", "", 1);
                    }
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Record Status Not Updated for DocNumber:" + object_id + " to" + methodType + " Error:" + ex.Message + cmd.CommandText.ToString(), "UpdateStatus", "DB2Server", 1);
                    dbCon.Close();
                }
            }
        }

        public void UpdateChecksum(string DB2CS, string checksumbefore, string object_id, string checkFilename)
        {
            DB2Connection dbCon = new DB2Connection(DB2CS);
            DB2Command cmd = null;
            DB2DataAdapter orda;
            DataTable dt = new DataTable();
            try
            {
                orda = new DB2DataAdapter("Select * from " + ConfigurationSettings.AppSettings["Checksumtablename"] + " where object_id='" + object_id + "' and FILENAME='" + checkFilename + "'", dbCon);
                orda.Fill(dt);
                if (dbCon.State == ConnectionState.Closed || dbCon.State == ConnectionState.Broken)
                {
                    dbCon.Open();
                }
                if (dt.Rows.Count > 0)
                {
                    cmd = new DB2Command("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMBEFORE='" + checksumbefore + "' where object_id='" + object_id + "' and FILENAME='" + checkFilename + "'", dbCon);
                }
                //-------------------End------------------------------//
                else
                {
                    cmd = new DB2Command("Insert into " + ConfigurationSettings.AppSettings["Checksumtablename"] + " Values ('" + object_id + "','" + checksumbefore + "','" + "after" + "','" + checkFilename + "', 'Pending')", dbCon);
                }
                cmd.ExecuteNonQuery();
                LogInfo.RegisterLogInfo("CheckSum Before Updated for DocNumber:" + object_id + ", FileName:" + checkFilename, "UpdateChecksum", "DB2Server", 1);
                dbCon.Close();
                dt = null;
            }
            catch (Exception exm)
            {
                LogInfo.RegisterLogInfo("Error :" + cmd.CommandText.ToString() + exm.Message.ToString() + "DocNumber: " + object_id + " FileName:" + checkFilename, "UpdateChecksum", "DB2Server", 1);
                dbCon.Close();
                dt = null;
            }
        }

        public void UpdateChecksumAfter(string DB2CS, string checksumafter, string object_id, string checkFilename)
        {
            DB2Connection dbCon = new DB2Connection(DB2CS);
            DB2Command cmd = null;
            try
            {
                dbCon.Open();
                cmd = new DB2Command("update " + ConfigurationSettings.AppSettings["Checksumtablename"] + " set CHECKSUMAFTER='" + checksumafter + "', CHECKSUM_STATUS = 'Completed' where object_id='" + object_id + "' and FILENAME='" + checkFilename + "'", dbCon);
                cmd.ExecuteNonQuery();
                LogInfo.RegisterLogInfo("CheckSum After Updated for DocNumber:" + object_id + " FileName:" + checkFilename, "UpdateChecksum", "DB2Server", 1);
                dbCon.Close();
            }
            catch (Exception exm)
            {
                LogInfo.RegisterLogInfo("Error :" + cmd.CommandText.ToString() + exm.Message.ToString() + "DocNumber: " + object_id + " FileName:" + checkFilename, "UpdateChecksum", "DB2Server", 1);
                dbCon.Close();
            }
        }
    }
}
