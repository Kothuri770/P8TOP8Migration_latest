using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using P8TOP8.BusinessObjects;
using P8TOP8.DataAccess;
using P8TOP8.Logger;
using System.Collections;
using System.Configuration;
using System.Security.Cryptography;
using System.IO;
namespace P8TOP8.BusinessLogic
{
    public class ContentCopyingBusinessLogic
    {
        #region
        ContentCopyingDataAccess objContentCopyingDataAccess = new ContentCopyingDataAccess();
        ContentCopyingBusinessObjects objContentCopyingBusinessObjects = new ContentCopyingBusinessObjects();
        XMLControler objXMLControler = new XMLControler();
        PasswordHashing objPasswordHashing = new PasswordHashing();
        IDMDesktopClass objIDMDesktopClass = new IDMDesktopClass();
        MonitorBusinessObjects objMonitorBusinessObjects = new MonitorBusinessObjects();
         

        MonitorDataAccess objmonitordataaccess = new MonitorDataAccess();
        #endregion
        /// <summary>
        /// Repository Details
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
        /// Decrypting String
        /// </summary>
        /// <param name="sData"></param>
        /// <returns></returns>
        public string DecryptString(string sData)
        {
            return objPasswordHashing.DecryptString(sData);
        }
        /// <summary>
        /// Getting ISDocClass
        /// </summary>
        /// <param name="classQuey"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        //public DataTable GetISDocClassNames(string classQuey, string oracleCS)
        //{
        //    return objContentCopyingDataAccess.GetRecordSet(classQuey, oracleCS, false);
        //}
        /// <summary>
        /// Creating DatataTable Skelton
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="columnNames"></param>
        public void DataTableskeleton(out DataTable dt, string[] columnNames)
        {
            dt = new DataTable();
            try
            {
                for (int i = 0; i < columnNames.Length; i++)
                {
                    DataColumn col = new DataColumn(columnNames[i]);
                    col.DataType = typeof(string);
                    dt.Columns.Add(col);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "DataTableskeleton", "ContentCopyingBusinessLogic", 1);
            }
        }
        /// <summary>
        /// IS Records bulkInsertion
        /// </summary>
        /// <param name="objContentCopyingBusinessObjects"></param>
        /// <returns></returns>
        //public bool ISRecordsBulkInsertion(ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        //{
        //    bool ISRecordsBulkInsertion = false;

        //    string resultstring2 = null;
        //    DataTable dtOracleRecords = new DataTable();
        //    try
        //    {

        //        if (objContentCopyingDataAccess.HasOracleConnection(objContentCopyingBusinessObjects.oracleCS))
        //        {

        //            dtOracleRecords = objContentCopyingDataAccess.GetRecordSetOralce(objContentCopyingBusinessObjects.oracleCS, objContentCopyingBusinessObjects.OracleRecordsQuery, false);

        //            if (dtOracleRecords.Rows.Count > 0)
        //            {

        //                //if (objContentCopyingDataAccess.HasOracleConnection(objContentCopyingBusinessObjects.oracleCS))
        //                //{
        //                List<string> lstcolumn = new List<string>();

        //                DataTable dtSourceColumns = objContentCopyingDataAccess.GetRecordSetOralce(objContentCopyingBusinessObjects.oracleCS, objContentCopyingBusinessObjects.DocTabIndex, false);

        //                for (int dbColm = 0; dbColm < dtOracleRecords.Columns.Count; dbColm++)
        //                {
        //                    lstcolumn.Add(dtOracleRecords.Columns[dbColm].ColumnName);
        //                }

        //                List<string> lstISRecordsColumns = new List<string>();
        //                lstISRecordsColumns = objContentCopyingDataAccess.GetColumnNames(objMonitorBusinessObjects.oracleCS);
        //                // List<string> resultColumns = lstcolumn.Except(lstISRecordsColumns).ToList();
        //                var ColumnNmewithU = from w in lstISRecordsColumns where w.StartsWith("U") select w;

        //                List<string> finalList = new List<string>();
        //                finalList = ColumnNmewithU.ToList();

        //                lstcolumn.Except(finalList).ToList();
        //                string sqlstr = "";
        //                if (finalList.Count > 0)
        //                {
        //                    foreach (string lst in finalList)
        //                    {
        //                        //sqlstr = sqlstr + lst + " " + "VARCHAR2(300)" + ",";
        //                        var results = (from myRow in dtSourceColumns.AsEnumerable() where myRow["COLUMN_NAME"].Equals(lst) select myRow["DATA_TYPE"] + "|" + myRow["DATA_LENGTH"]).FirstOrDefault();
        //                        //  var results = (from myRow in ColumnNamewithU.AsEnumerable() where myRow["COLUMN_NAME"].Equals(lst) select myRow["DATA_TYPE"] + "|" + myRow["DATA_LENGTH"]).FirstOrDefault();

        //                        sqlstr = sqlstr + lst + " " + results.Split('|')[0] + "(" + results.Split('|')[1] + ")" + ",";

        //                        //  sqlstr = sqlstr.Replace("A37", "DOCUMENTTITLE");
        //                        //string datetimereplace=sqlstr.Replace("", "');
        //                    }

        //                    string resultstring1 = sqlstr.Replace("BLOB(4000)", "BLOB");
        //                    resultstring2 = resultstring1.Replace("TIMESTAMP(6)(11)", "TIMESTAMP(6)");

        //                    bool hasColumnsInsetdtbl = objContentCopyingDataAccess.AddColumnsToISTable(objMonitorBusinessObjects.oracleCS, "Alter Table DESTINATION Add(" + resultstring2.TrimEnd(',') + ")");


        //                    if (hasColumnsInsetdtbl == false)
        //                    {
        //                        LogInfo.RegisterLogInfo("Table Columns not updated", "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);
        //                    }
        //                }

        //                DataTable dtDocumentInfo = new DataTable();
        //                DataTableskeleton(out dtDocumentInfo, lstcolumn.ToArray());

        //                lstcolumn = null;

        //                DataTable dtSqlRecords = objContentCopyingDataAccess.GetRecordSetOrcleServerDB(objMonitorBusinessObjects.oracleCS, objContentCopyingBusinessObjects.MetaDataSelectAllQuery, false);
        //                if (dtSqlRecords.Rows.Count > 0)
        //                {

        //                    List<string> lstFDocIdSql = new List<string>();
        //                    if (dtSqlRecords.Rows.Count > 0)
        //                    {

        //                        lstFDocIdSql = dtSqlRecords.AsEnumerable().Select(row => row["U6456_F_DOCNUMBER"].ToString()).ToList();
        //                    }

        //                    for (int i = 0; i < dtOracleRecords.Rows.Count; i++)
        //                    {
        //                        if (lstFDocIdSql.Contains(Convert.ToString(dtOracleRecords.Rows[i]["U6456_F_DOCNUMBER"])))
        //                        {
        //                            dtOracleRecords.Rows[i].Delete();
        //                        }
        //                        else
        //                        {

        //                            DataRow drDocInfo = dtDocumentInfo.NewRow();
        //                            for (int col = 0; col < dtDocumentInfo.Columns.Count; col++)
        //                            {
        //                                drDocInfo[dtDocumentInfo.Columns[col].ColumnName] = Convert.ToString(dtOracleRecords.Rows[i][dtDocumentInfo.Columns[col].ColumnName]);
        //                            }
        //                            dtDocumentInfo.Rows.Add(drDocInfo);

        //                        }
        //                    }

        //                    dtOracleRecords.AcceptChanges();

        //                    lstFDocIdSql = null;
        //                    dtSqlRecords = null;
        //                }

        //                if (dtOracleRecords.Rows.Count > 0)
        //                {
        //                    DataColumn dcStatus = new DataColumn("MIGRATION_STATUS", typeof(string));
        //                    dcStatus.DefaultValue = "Pending";
        //                    dtOracleRecords.Columns.Add(dcStatus);

        //                    DataColumn dcIsdownloaded = new DataColumn("IMPORTED_STATUS", typeof(string));
        //                    dcIsdownloaded.DefaultValue = "Pending";
        //                    dtOracleRecords.Columns.Add(dcIsdownloaded);


        //                    ISRecordsBulkInsertion = objContentCopyingDataAccess.BulkInsert(dtOracleRecords, objMonitorBusinessObjects.oracleCS, "DESTINATION");

        //                    if (ISRecordsBulkInsertion)
        //                    {
        //                        LogInfo.RegisterLogInfo("Records Bulk Insertion Suceess. Records Successfully Inserted. Count : " + dtOracleRecords.Rows.Count, "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);

        //                    }
        //                    else
        //                    {
        //                        LogInfo.RegisterLogInfo("Records Bulk Insertion were not happen. Records Count : " + dtOracleRecords.Rows.Count, "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);

        //                    }

        //                }
        //                else
        //                {

        //                    LogInfo.RegisterLogInfo("After filtering Records the Records are zero to Insert Temp DB", "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);
        //                }
        //                //}
        //                //else
        //                //{
        //                //    LogInfo.RegisterLogInfo("Oracle Connection Failed", "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);

        //                //}
        //            }
        //            else
        //            {
        //                LogInfo.RegisterLogInfo("There is no Records in IS DataBase to Download Specified Date Range", "ISRecordsBulkInsertion", "JobMonitorBusinessLogic", 1);

        //            }
        //        }
        //        else
        //        {
        //            LogInfo.RegisterLogInfo("Oracle Connection Failed", "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);

        //        }
        //        //}
        //    }
        //    catch (Exception exe)
        //    {
        //        LogInfo.RegisterLogInfo("Error :" + exe.Message, "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);
        //        return false;

        //    }

        //    //try
        //    //{

        //    //}
        //    //catch (Exception exe)
        //    //{

        //    //    LogInfo.RegisterLogInfo("Error :" + exe.Message, "ISRecordsBulkInsertion", "ContentCopyingBusinessLogic", 1);

        //    //}
        //    GC.Collect();
        //    return ISRecordsBulkInsertion;


        //}
        ///// <summary>
        ///// Get From Date
        ///// </summary>
        ///// <param name="sqlServerCS"></param>
        ///// <param name="fromDate"></param>
        ///// <param name="dateDiff"></param>
        ///// <returns></returns>
        // public string GetFromDate(string sqlServerCS, string fromDate,string dateDiff)
        // {
        //     return objContentCopyingDataAccess.GetFromDate(sqlServerCS, fromDate,dateDiff);
        // }
        /// <summary>
        /// Get To Date
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="toDate"></param>
        /// <param name="dateDiff"></param>
        /// <returns></returns>
        //public string GetToDate(string sqlServerCS, string toDate,string dateDiff)
        //{
        //    return objContentCopyingDataAccess.GetToDate(sqlServerCS, toDate, dateDiff);
        //}
        /// <summary>
        /// Extraction Of IS Images
        /// </summary>
        /// <param name="drExtraction"></param>
        /// <returns></returns>
        /// 

        public bool ExtractISImages(DataRow drExtraction, ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        {
            if (objIDMDesktopClass.SaveDoc_Extract(drExtraction, objContentCopyingBusinessObjects) == false)
            {
                return false;
            }
            else
            {
                //if (objContentCopyingBusinessObjects.CheckSumValue == true)
                //{
                //    try
                //    {
                //        for (int filecount = 0; filecount < objIDMDesktopClass.ExtracedFIlePath.Count(); filecount++)
                //        {
                //            ISchecksumbefore(objIDMDesktopClass.ExtracedFIlePath[filecount], Convert.ToString(drExtraction["F_DOCNUMBER"]), objContentCopyingBusinessObjects);
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        LogInfo.RegisterLogInfo("Error:Checksum before failed to Extract" + ex.Message + Convert.ToString(drExtraction["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                //    }
                //}
                return true;
            }
        }

        public bool ISchecksumbefore(string filename, string fDocNumber, ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        {
            try
            {
                using (var md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead(filename))
                    {
                        ContentCopyingBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                        objmonitordataaccess.UPdateChecksumbefore(objContentCopyingBusinessObjects.oracleCS, ContentCopyingBusinessObjects.Checksubefore, fDocNumber, Path.GetFileName(filename));
                        stream.Flush();
                        stream.Close();
                        ContentCopyingBusinessObjects.Checksubefore = null;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString(), "checksum", "MigrationandRemigration", 1);
                return false;
            }
        }

        /// <summary>
        /// Getting IS Records
        /// </summary>
        /// <param name="objMonitorBusinessObjects"></param>
        /// <returns></returns>
        public DataTable GetISRecords(ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        {
            try
            {
               // return objContentCopyingDataAccess.GetRecordSet(objContentCopyingBusinessObjects.MetaDataSelectQuery, objContentCopyingBusinessObjects.oracleCS, false);
                return null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetISRecords", "MonitorDataAccess", 1);
                return null;
            }
        }
        /// <summary>
        /// Updating Status
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="methodType"></param>
        /// <param name="docNo"></param>
        /// <param name="ErrorInfo"></param>
        /// 
        public void UpdateStatus(string sqlServerCS, string methodType, string docNo, string ErrorInfo, string docClass, string fromdate, string todate, string BlobPath, string Mimetype, string size, string folderpath, string filename, string filefullpath)
        {
            objmonitordataaccess.UpdateStatusSql(sqlServerCS, methodType, docNo, ErrorInfo, docClass, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename, filefullpath);
        }
    }
}
