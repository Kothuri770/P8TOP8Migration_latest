using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ISTOP8.DataAccess;
using System.Data;
namespace ISTOP8.BusinessLogic
{
    
  public class ExtractISimagesBusinessLogic
    {

      IDMDesktopClass objIDMDesktopClass = new IDMDesktopClass();
      ExtractISimagesDataAccess objExtractISimagesDataAccess = new ExtractISimagesDataAccess();
        /// <summary>
        /// Extraction Of IS Images
        /// </summary>
        /// <param name="drExtraction"></param>
        /// <returns></returns>
        public bool ExtractISImages(DataRow drExtraction)
        {
            return objIDMDesktopClass.SaveDoc(drExtraction);
        }
        /// <summary>
        /// Get From Date
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="fromDate"></param>
        /// <param name="dateDiff"></param>
        /// <returns></returns>
        public string GetFromDate(string sqlServerCS, string fromDate, string dateDiff)
        {
            return objExtractISimagesDataAccess.GetFromDate(sqlServerCS, fromDate, dateDiff);
        }
        /// <summary>
        /// Get To Date
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="toDate"></param>
        /// <param name="dateDiff"></param>
        /// <returns></returns>
        public string GetToDate(string sqlServerCS, string toDate, string dateDiff)
        {
            return objExtractISimagesDataAccess.GetToDate(sqlServerCS, toDate, dateDiff);
        }
    }
}
