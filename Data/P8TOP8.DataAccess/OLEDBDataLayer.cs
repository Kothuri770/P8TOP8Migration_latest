namespace P8TOP8.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Data;
    using System.Data.OleDb;
    using System.Collections;
    using P8TOP8.Logger;
    using P8TOP8.BusinessObjects;
  public  class OLEDBDataLayer
    {
        OleDbConnection oleDBCon;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="connecionString"></param>
      
         /// <summary>
        /// 
        /// </summary>
        /// <param name="connecionString"></param>
        
      public OLEDBDataLayer()
      {
  }
        public OLEDBDataLayer(string connecionString)
        {
            try
            {
                oleDBCon = new OleDbConnection(connecionString);
                //oleDBCon.Open();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "OLEDBDataLayer", "OLEDBDataLayer", 1);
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
                oleDBCon.Open();
                IsValid = true;
            }
            catch
            {
                IsValid = false;
            }
            try
            {
                oleDBCon.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
               LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasConnection", "OLEDBDataLayer", 1);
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
            oleDBCon = new OleDbConnection(connectionString);
            bool IsValid = false;
            try
            {
                oleDBCon.Open();
                IsValid = true;
            }
            catch
            {
                IsValid = false;
            }
            try
            {
                oleDBCon.Close();
            }
            catch(Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasConnection", "OLEDBDataLayer", 1);
            }
            return IsValid;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="spName"></param>
        /// <returns></returns>
        public DataTable GetRecordSet(string spName,bool IsSp)
        {
            try
            {
                DataTable newDataTable = new DataTable();
                OleDbCommand newCommand = new OleDbCommand();
                if (IsSp)
                {
                    newCommand.CommandType = CommandType.StoredProcedure;
                }
                else
                {
                    newCommand.CommandType = CommandType.Text;
                }
                newCommand.CommandText = spName;
                newCommand.Connection = oleDBCon;
                OleDbDataAdapter newDataAdapter = new OleDbDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "OLEDBDataLayer", 1);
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
                OleDbCommand newCommand = new OleDbCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = oleDBCon;
                OleDbParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OleDbParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                OleDbDataAdapter newDataAdapter = new OleDbDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
               LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "OLEDBDataLayer", 1);
                return null;
               // throw;
            }
  
        }

        public DataSet GetRecordsSet(string spName, object[] par)
        {
            try
            {
                DataSet newDataTable = new DataSet();
                OleDbCommand newCommand = new OleDbCommand();
                newCommand.CommandType = CommandType.StoredProcedure;
                newCommand.CommandText = spName;
                newCommand.Connection = oleDBCon;
                OleDbParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OleDbParameter)lamdaExprection).ToArray();
                newCommand.Parameters.AddRange(Par);
                OleDbDataAdapter newDataAdapter = new OleDbDataAdapter(newCommand);
                newDataAdapter.Fill(newDataTable);
                return newDataTable;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordsSet", "OLEDBDataLayer", 1);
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
            OleDbCommand newCommand = new OleDbCommand();
            newCommand.CommandType=CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection= oleDBCon;
            try
            {
                oleDBCon.Open();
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
                oleDBCon.Close();
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "OLEDBDataLayer", 1);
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
            OleDbCommand newCommand = new OleDbCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = oleDBCon;
            OleDbParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OleDbParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
               oleDBCon.Open();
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
                oleDBCon.Close();
            }
            catch(Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "InsertRecordSet", "OLEDBDataLayer", 1);
            }
            return IsValid;
        }

        public bool DeleteRecordSet(string spName, object[] par)
        {
            bool IsValid = false;
            OleDbCommand newCommand = new OleDbCommand();
            newCommand.CommandType = CommandType.StoredProcedure;
            newCommand.CommandText = spName;
            newCommand.Connection = oleDBCon;
            OleDbParameter[] Par = ((IEnumerable)par).Cast<object>().Select(lamdaExprection => (OleDbParameter)lamdaExprection).ToArray();
            newCommand.Parameters.AddRange(Par);
            try
            {
                oleDBCon.Open();
                if (newCommand.ExecuteNonQuery() > 0)
                {
                    IsValid = true;
                }
                else
                {
                    IsValid = false;
                }
            }
            catch(Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
               LogInfo.RegisterLogInfo("Error :" + ex.Message, "DeleteRecordSet", "OLEDBDataLayer", 1);
            }
            try
            {
                oleDBCon.Close();
            }
            catch
            {
            }
            return IsValid;
        }

        public DataSet GetDocumentInfo(string jobid, string FromDate, string ToDate, string sqlconnection)
        {
            try
            {
                OleDbConnection cn = new OleDbConnection(sqlconnection);
                cn.Open();
                OleDbCommand cmd = new OleDbCommand("SP_GetDocumentsInfoDetails", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@JobID",OleDbType.Guid).Value = new Guid(jobid);
                cmd.Parameters.Add("@FromDate", OleDbType.Date).Value = FromDate;
                cmd.Parameters.Add("@ToDate", OleDbType.Date).Value = ToDate;
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetDocumentInfo", "OLEDBDataLayer", 1);
                return null;
            }


        }



    }
}
