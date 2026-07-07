namespace P8TOP8.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Data;
    using P8TOP8.Logger;
    using P8TOP8.BusinessObjects;
    public class MonitorDataAccess
    {
        #region Global Objects Declaration

        MonitorBusinessObjects objMonitorBusinessObjects = new MonitorBusinessObjects();
        //DB2Server objDB2Server = new DB2Server();
        OracleServer objOracleServer = new OracleServer();
        SqlServer objSqlServer = new SqlServer();
        PostgreSQL objPostgreSQL = new PostgreSQL();
        #endregion
        /// <summary>
        /// GetRecordSet
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="oracleCS"></param>
        /// <param name="IsSp"></param>
        /// <returns></returns>
        public DataTable GetRecordSet(string spName, string oracleCS, bool IsSp)
        {
            try
            {
                DataTable dtRecordSet = new DataTable();
                objOracleServer = new OracleServer(oracleCS);
                dtRecordSet = objOracleServer.GetRecordSet(spName, IsSp);
                return dtRecordSet;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "PropertyMappingDataAccess", 1);
                return null;
                //throw;
            }
        }
        public DataTable GetRecordSetSql(string spName, string oracleCS, bool IsSp)
        {
            try
            {
                DataTable dtRecordSet = new DataTable();
                objSqlServer = new SqlServer(oracleCS);
                //objPostgreSQL=new PostgreSQL(oracleCS);
                dtRecordSet = objSqlServer.GetRecordSet(spName, IsSp);
                //dtRecordSet = objPostgreSQL.GetRecordSet(spName, IsSp);
                return dtRecordSet;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "PropertyMappingDataAccess", 1);
                return null;
                //throw;
            }
        }
        /// <summary>
        /// GetISRecords `
        /// </summary>
        /// <param name="objMonitorBusinessObjects"></param>
        /// <returns></returns>
        public DataTable GetISRecords(ContentCopyingBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                //return GetRecordSet(objMonitorBusinessObjects.MetaDataQuery, objMonitorBusinessObjects.oracleCS, false);
                return GetRecordSetSql(objMonitorBusinessObjects.MetaDataSelectQuery, objMonitorBusinessObjects.oracleCS, false);
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetISRecords", "MonitorDataAccess", 1);
                return null;
            }
        }
        public DataTable GetISRecords(MonitorBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                //return GetRecordSet(objMonitorBusinessObjects.MetaDataQuery, objMonitorBusinessObjects.oracleCS, false);
                return GetRecordSetSql(objMonitorBusinessObjects.MetaDataQuery, objMonitorBusinessObjects.SqlCS, false);
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetISRecords", "MonitorDataAccess", 1);
                return null;
            }
        }

        /// <summary>
        /// UpdateStatus
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="methodType"></param>
        /// <param name="docNo"></param>
        /// <param name="ErrorInfo"></param>
        public void UpdateStatus(string Oraclecs, string methodType, string object_id, string ErrorInfo, string object_class_id, string fromdate, string todate, string guid)
        {
            try
            {
                objOracleServer.UpdateStatus(Oraclecs, methodType, object_id, ErrorInfo, object_class_id, fromdate, todate, guid);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Monitor dataaccess", "ProcessDocuments", "Monitor", 1);
            }
        }
        public void UPdateChecksumbefore(string Oraclecs, string checksumbefore, string object_id, string ChecksumFilename)
        {
            objOracleServer.UpdateChecksum(Oraclecs, checksumbefore, object_id, ChecksumFilename);
        }
        public void UPdateChecksumAfter(string Oraclecs, string checksumafter, string object_id, string checksumfilename)
        {
            objOracleServer.UpdateChecksumAfter(Oraclecs, checksumafter, object_id, checksumfilename);
        }

        public void UpdateStatusSQL_FileNet(string Oraclecs, string methodType, string object_id, string ErrorInfo, string object_class_id, string fromdate, string todate, string guid)
        {
            try
            {
                objSqlServer.UpdateStatus(Oraclecs, methodType, object_id, ErrorInfo, object_class_id, fromdate, todate, guid,"","","","","");
                //objPostgreSQL.UpdateStatus(Oraclecs, methodType, object_id, ErrorInfo, object_class_id, fromdate, todate, BlobPath, Mimetype,size,folderpath,filename, filefullpath);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Monitor dataaccess", "ProcessDocuments", "Monitor", 1);
            }
        }

        public void UpdateStatusSql(string Oraclecs, string methodType, string object_id, string ErrorInfo, string object_class_id, string fromdate, string todate, string BlobPath, string Mimetype, string size, string folderpath, string filename, string filefullpath)
        {
            try
            {
                objSqlServer.UpdateStatus(Oraclecs, methodType, object_id, ErrorInfo, object_class_id, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename, filefullpath);
                //objPostgreSQL.UpdateStatus(Oraclecs, methodType, object_id, ErrorInfo, object_class_id, fromdate, todate, BlobPath, Mimetype,size,folderpath,filename, filefullpath);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Monitor dataaccess", "ProcessDocuments", "Monitor", 1);
            }
        }
        public void UPdateChecksumbeforeSql(string Oraclecs, string checksumbefore, string object_id, string ChecksumFilename)
        {
            objSqlServer.UpdateChecksum(Oraclecs, checksumbefore, object_id, ChecksumFilename);
        }
        public void UPdateChecksumAfterSql(string Oraclecs, string checksumafter, string object_id, string checksumfilename)
        {
            objSqlServer.UpdateChecksumAfter(Oraclecs, checksumafter, object_id, checksumfilename);
        }
    }
}
