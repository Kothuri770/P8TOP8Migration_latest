using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace P8TOP8.BusinessObjects
{
   public class ContentCopyingBusinessObjects
    {
        public string MtomUrl { get; set; }
        public string FemUserName { get; set; }
        public string FemPassword { get; set; }
        public string ObjectStore { get; set; }
        public string ISDocClassName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SqlServerCS { get; set; }
        public string oracleCS { get; set; }
        public string docClassQuery { get; set; }
        public string OracleRecordsQuery { get; set; }
        public string oracleQuery { get; set; }
        public string MetaDataSelectQuery { get; set; }
        public string MetaDataSelectAllQuery { get; set; }
        public string DateDiffernce { get; set; }
        public string RecordsCount { get; set; }
        public string MetaDataSP { get; set; }
        public string ISLibrary { get; set; }
        public string ISUsername { get; set; }
        public string ISPassword { get; set; }
        public string ExtractPath { get; set; }
        public static string DocID { get; set; }
        public string DocTabIndex { get; set; }
        public static string ErrorInfo { get; set; }
        public string ORACLETEMP { get; set; }
        public bool CheckSumValue { get; set; }
        public static string Checksubefore { get; set; }
        public static string Checksumafter { get; set; }
             
    }
}
