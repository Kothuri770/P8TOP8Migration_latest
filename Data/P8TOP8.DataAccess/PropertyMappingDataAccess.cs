
namespace P8TOP8.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Data;
    using P8TOP8.Logger;
    public class PropertyMappingDataAccess
    {
        #region
        //OLEDBDataLayer objOLEDBDataLayer = new OLEDBDataLayer();
        OracleServer objOracleServer = new OracleServer();
        SqlServer objSqlServer = new SqlServer();
        #endregion
        /// <summary>
        /// GetRecordSet
        /// </summary>
        /// <param name="spName"></param>
        /// <param name="DB2CS"></param>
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
                dtRecordSet = objSqlServer.GetRecordSet(spName, IsSp);
                return dtRecordSet;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRecordSet", "PropertyMappingDataAccess", 1);
                return null;
                //throw;
            }
        }
    }
}
