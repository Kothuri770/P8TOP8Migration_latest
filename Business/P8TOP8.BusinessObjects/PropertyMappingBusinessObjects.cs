using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
namespace P8TOP8.BusinessObjects
{
    public class PropertyMappingBusinessObjects
    {
        public string SourceDocumentClass { get; set; }
        public string DestinationDocumentClass { get; set; }
        public string MtomUrl { get; set; }
        public string FemUserName { get; set; }
        public string FemPassword { get; set; }
        public string ObjectStore { get; set; }
        public string MtomUrl2 { get; set; }
        public string FemUserName2 { get; set; }
        public string FemPassword2 { get; set; }
        public string ObjectStore2 { get; set; }
        public string docTabaIndexes { get; set; }
        public string docClassProp { get; set; }
        public string oracleConnection { get; set; }
        public string DB2Connection { get; set; }

        public DataTable dtFemProp { get; set; }
    }
}
