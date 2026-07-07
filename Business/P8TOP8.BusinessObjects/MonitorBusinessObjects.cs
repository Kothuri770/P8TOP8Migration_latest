using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace P8TOP8.BusinessObjects
{
   public class MonitorBusinessObjects
    {
        public string MtomUrl { get; set; }
        public string FemUserName { get; set; }
        public string FemPassword { get; set; }
        public string ObjectStore { get; set; }
        public string MtomUrl2 { get; set; }
        public string FemUserName2 { get; set; }
        public string FemPassword2 { get; set; }
        public string ObjectStore2 { get; set; }
        public string docClassQuery { get; set; }
        public string DateDiff { get; set; }
        public string ISLibrary { get; set; }
        public string ISUsername { get; set; }
        public string ISPassword { get; set; }
        public string oracleConnection { get; set; }
        public string DocumentClass { get; set; }
        public string TemplateName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string RecordsCount { get; set; }
        public string failedrecordsCount { get; set; }
        public string oracleCS { get; set; }
        public string SqlCS { get; set; }
        public string DB2CS { get; set; }
        public string MetaDataQuery { get; set; }
        public string ExtractPath { get; set; }
        public string BackupPath { get; set; }
        public string RejectPath { get; set; }
        public DataTable dtDocumentClass { get; set; }
        public DataTable dtProperties { get; set; }
        public static string DocID { get; set; }
        public static string ErrorInfo { get; set; }
        public static string Checksumafter { get; set; }
        public static string Checksubefore { get; set; }
        public string AnnotationsQuery { get; set; }
        public string ORACLETEMP { get; set; }
        public string ConvertDateQuery { get; set; }
        public string OLDMOMURL { get; set; }
        public string OLDUNAME { get; set; }
        public string OLDPASSWORD { get; set; }
        public string OLDOBJSTORE { get; set; }
        public string CHECKSUMPATH { get; set; }
        public string  Docguid { get; set; }
        public string Cacherecords { get; set; }
        public string Extension { get; set; }
        public bool AutoRunValue { get; set; }
        public bool CheckSumValue { get; set; }
        public bool P8_DOC_IDFlagValue { get; set; }
        public string Category { get; set; }
        public bool MailFlagValue { get; set; }
        public string F_DocSearchQuery { get; set; }
        public static string docSearchID { get; set; }
        public string DB2Connection { get; set; }
        public bool IsCustomObject { get; set; }
        public bool SkipFileNetProperties { get; set; }
    }
}
