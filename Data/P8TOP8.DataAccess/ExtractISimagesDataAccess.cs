using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ISTOP8.BusinessObjects;
using ISTOP8.Logger;
using System.Data;
namespace ISTOP8.DataAccess
{
   public class ExtractISimagesDataAccess
    {
       ExtractISimagesBusinessObjects objExtractISimagesBusinessObjects = new ExtractISimagesBusinessObjects();
        /// <summary>
        /// GetFromDate
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="fromDate"></param>
        /// <param name="dateDiff"></param>
        /// <returns></returns>
        public string GetFromDate(string sqlServerCS, string fromDate, string dateDiff)
        {
            try
            {
                DataTable dt = new DataTable();
                string frmdt = "";
                object[] parm = {
                       new  System.Data.SqlClient.SqlParameter("@DateDiff",dateDiff),
                                            new  System.Data.SqlClient.SqlParameter("@Date",Convert.ToDateTime(fromDate).ToShortDateString())
                            };
                dt = GetRecordSetSqlServerDB(sqlServerCS, "spGetFloatDate", parm);
                if (dt.Rows.Count > 0)
                {
                    frmdt = Convert.ToString(dt.Rows[0][0]);

                }
                else
                {
                    frmdt = "";
                }
                return frmdt;
            }
            catch (Exception ex)
            {
                ExtractISimagesBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "GetFromDate", "MonitorDataAccess", 1);
                return null;
            }
        }
        /// <summary>
        /// GetToDate
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="toDate"></param>
        /// <param name="dateDiff"></param>
        /// <returns></returns>
    }
}
