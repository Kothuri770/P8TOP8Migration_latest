

namespace P8TOP8.BusinessLogic
{
    using System.Data;
    using P8TOP8.DataAccess;
    using P8TOP8.BusinessObjects;
    using System.Collections;

    public class ReportsBusinessLogic
    {
        #region
        ReportBusinessObjects objReportBusinessObjects = new ReportBusinessObjects();
        XMLControler objXMLControler = new XMLControler();
        PasswordHashing objPasswordHashing = new PasswordHashing();
        SqlServer objSqlServer = new SqlServer();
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

        public string DecryptString(string sData)
        {
            return objPasswordHashing.DecryptString(sData);

        }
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
      

        public void UpdateDocClass(string sqlServerCS, string docclass, string docclassnumber)
        {
            // objReportsDataAccess.UpdateDocClass(sqlServerCS, docclass, docclassnumber);
        }
    }
}
