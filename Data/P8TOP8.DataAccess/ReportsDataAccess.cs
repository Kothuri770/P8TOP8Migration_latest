using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ISTOP8.DataAccess;
using System.Data;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Configuration;
using ISTOP8.Logger;

namespace ISTOP8.DataAccess
{
    public class ReportsDataAccess
    {
        #region
    OracleServer objOracleServer = new OracleServer();
        DataTable dtfetchRecord=new DataTable();
        #endregion
        /// <summary>
        /// HasSqlServerCSConnection
        /// </summary>
        /// <param name="SqlServerCS"></param>
        /// <returns></returns>
        public bool HasSqlServerCSConnection(string oracleCS)
        {
            try
            {
                bool IsValid = false;
                objOracleServer = new OracleServer(oracleCS);
                IsValid = objOracleServer.HasConnection();
                objOracleServer = null;
                return IsValid;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "HasSqlServerCSConnection", "ConfigurationDataAccess", 1);
                return false;
                //throw;
            }

        }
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "ReportsDataAccess", 1);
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
        //public DataTable GetRecordsSet(string spName, object[] par)
        //{
         
        //     return objOracleServer.GetRecordsSet(spName, par);

       
        //}

     /// <summary>
        /// FetchRecord
     /// </summary>
     /// <param name="connectionstring"></param>
     /// <param name="docclass"></param>
     /// <param name="status"></param>
     /// <param name="frmdate"></param>
     /// <param name="todate"></param>
     /// <param name="datediff"></param>
     /// <returns></returns>

        public DataTable FetchRecord(string queryString,string oracleCS)
        {

            return GetRecordSet(queryString, oracleCS, false);
           
        }

        public DataTable bindDoclass(string queryString, string oracleCS)

        { 
        
        return GetRecordSet(queryString, oracleCS, false);
        }

        public void UpdateDocClass(string sqlServerCS,  string docclass,string docclassnumber)
        {

            objOracleServer.UpdateDocClass(sqlServerCS, docclass, docclassnumber);

        }

    }
}
