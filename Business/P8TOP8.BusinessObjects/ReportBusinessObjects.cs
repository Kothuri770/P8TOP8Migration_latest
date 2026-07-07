using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;



namespace P8TOP8.BusinessObjects
{
 public class ReportBusinessObjects
    {
        public int  DocumentClass { get; set; }
        public string StatusType { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Connectionstring { get; set; }
        public string DateDifference { get; set; }
        public string Rowcount { get; set; }
      
        public int datediff { get; set; }
        public string FetchRecords {get; set;}
        public string oracleCS {get; set; }

        public string docClassQuery { get; set; }
        public string MetaDataSelectQuery { get; set; }
        public string ORACLETEMP { get; set; }

      


    }
}
