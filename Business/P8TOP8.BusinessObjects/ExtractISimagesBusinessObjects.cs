using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace P8TOP8.BusinessObjects
{
   public class ExtractISimagesBusinessObjects
   {
       public string DocumentClass { get; set; }
       public string FromDate { get; set; }
       public string ToDate { get; set; }
       public string RecordsCount { get; set; }
       public string SqlServerCS { get; set; }
       public string DateDiff { get; set; }
       public static string ErrorInfo { get; set; }
    }
}
