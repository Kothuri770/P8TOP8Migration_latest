using System.Windows.Forms;
namespace P8TOP8.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Data;
    using P8TOP8.DataAccess;
    using P8TOP8.BusinessObjects;
    using System.Collections;
    using P8TOP8.Logger;
    using FileNet.Api.Collection;
    using FileNet.Api.Core;
    using FileNet.Api.Constants;
    using System.IO;
    using Microsoft.Win32;
    using FileNet.Api.Query;
    using FileNet.Api.Property;
    using FileNet.Api.Util;
    using System.Configuration;
    using System.Security.Cryptography;

        using Microsoft.WindowsAzure.Storage.Blob;
    using System.Data.SqlClient;
    using Microsoft.Azure.KeyVault;
    using Business;
    using System.Threading;
    using Microsoft.Azure.KeyVault.Core;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.Azure;
    using Newtonsoft.Json.Linq;
    using Newtonsoft.Json;
    using System.Net;
    using Npgsql;
    using System.Linq;
    using FileNet.Api.Meta;

    public class MonitorBusinessLogic
    {
        #region
        MonitorDataAccess objMonitorDataAccess = new MonitorDataAccess();
        MonitorBusinessObjects objMonitorBusinessObjects = new MonitorBusinessObjects();
        XMLControler objXMLControler = new XMLControler();
        PasswordHashing objPasswordHashing = new PasswordHashing();
        IDMDesktopClass objIDMDesktopClass = new IDMDesktopClass();
        FileNetController objFileNetController = new FileNetController();
        static DataRow row;
        private static object lockExport = new object();
        #endregion
        /// <summary>
        /// Getting IS Document class
        /// </summary>
        /// <param name="classQuey"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        /// 


        public DataTable GetISDocClassNames(string classQuey, string oracleCS)
        {
            return objMonitorDataAccess.GetRecordSet(classQuey, oracleCS, false);
        }
        public DataTable GetISDocClassNamesSql(string classQuey, string oracleCS)
        {
            return objMonitorDataAccess.GetRecordSetSql(classQuey, oracleCS, false);
        }

        public DataTable GetSourceFEMClassNames(string classQuey, string DB2CS)
        {
            return objMonitorDataAccess.GetRecordSet(classQuey, DB2CS, false);
        }
        /// <summary>
        /// Getting Repository Details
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
        /// GetRecordSet
        /// </summary>
        /// <param name="quey"></param>
        /// <param name="oracleCS"></param>
        /// <returns></returns>
        public DataTable GetRecordSet(string quey, string oracleCS)
        {
            //return objMonitorDataAccess.GetRecordSet(quey, oracleCS, false);
            return objMonitorDataAccess.GetRecordSetSql(quey, oracleCS, false);
        }
        public Hashtable getReposiotryConfigDetailsIS(string xmlName, string rootNodeName, string sourceSystem)
        {
            return objXMLControler.getReposiotryConfigDetailsIS(xmlName, rootNodeName, sourceSystem);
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
        /// Getting IS Records
        /// </summary>
        /// <param name="objMonitorBusinessObjects"></param>
        /// <returns></returns>
        /// 
       // ContentCopyingBusinessObjects objContentCopyingBusinessObjects = new ContentCopyingBusinessObjects();
        public DataTable GetISRecords(ContentCopyingBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                return objMonitorDataAccess.GetISRecords(objMonitorBusinessObjects);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetISRecords", "MonitorDataAccess", 1);
                return null;
            }
        }
        public DataTable GetISRecords(MonitorBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                return objMonitorDataAccess.GetISRecords(objMonitorBusinessObjects);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetISRecords", "MonitorDataAccess", 1);
                return null;
            }
        }
        /// <summary>
        /// Extraction Of IS Images
        /// </summary>
        /// <param name="drExtraction"></param>
        /// <returns></returns>
        //public bool ExtractISImages(DataRow drExtraction)
        //{
        //    return objIDMDesktopClass.SaveDoc(drExtraction);
        //}
        /// <summary>
        /// Updating Status
        /// </summary>
        /// <param name="sqlServerCS"></param>
        /// <param name="methodType"></param>
        /// <param name="docNo"></param>
        /// <param name="ErrorInfo"></param>
        public void UpdateStatus(string DB2CS, string methodType, string OBJECT_ID, string ErrorInfo, string OBJECT_CLASS_ID, string fromdate, string todate, string BlobPath, string Mimetype, string size, string folderpath, string filename, string filefullpath)
        {
            //objMonitorDataAccess.UpdateStatus(DB2CS, methodType, OBJECT_ID, ErrorInfo, OBJECT_CLASS_ID, fromdate, todate, guid);
            objMonitorDataAccess.UpdateStatusSql(DB2CS, methodType, OBJECT_ID, ErrorInfo, OBJECT_CLASS_ID, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename, filefullpath);
        }
        public void UpdateStatus_FileNet(string DB2CS, string methodType, string OBJECT_ID, string ErrorInfo, string OBJECT_CLASS_ID, string fromdate, string todate, string guid)
        {
            objMonitorDataAccess.UpdateStatusSQL_FileNet(DB2CS, methodType, OBJECT_ID, ErrorInfo, OBJECT_CLASS_ID, fromdate, todate, guid);
            //objMonitorDataAccess.UpdateStatusSql(DB2CS, methodType, OBJECT_ID, ErrorInfo, OBJECT_CLASS_ID, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename, filefullpath);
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
            //return objMonitorDataAccess.GetFromDate(sqlServerCS, fromDate, dateDiff);
            return "";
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
            //return objMonitorDataAccess.GetToDate(sqlServerCS, toDate, dateDiff);
            return "";
        }
        /// <summary>
        /// GetID
        /// </summary>
        /// <param name="doclassname"></param>
        /// <param name="docid"></param>
        /// <returns></returns>
        public DataTable GetID(string doclassname, int docid)
        {
            try
            {
                IRepositoryRowSet rrs = FetchResultRowSet("*", doclassname, "F_DOCNUMBER=" + docid + "", FileNetController.OLDISTOP8objCEOS, 0);
                DataTable tableId = new DataTable();

                IEnumerator ie = rrs.GetEnumerator();
                tableId = GetRowPropertiesNameandValues(ie);

                return tableId;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo(ex.ToString(), "GetID", "MonitorBusinesslogic", 1);
                return null;

            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dRow"></param>
        /// <param name="objMonitorBusinessObjects"></param>
        /// <returns></returns>
        public bool UploadImageToFn(DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            lock (lockExport)
            {
                if (fnLogon(objMonitorBusinessObjects.MtomUrl, objMonitorBusinessObjects.FemUserName, objMonitorBusinessObjects.FemPassword, objMonitorBusinessObjects.ObjectStore) == true)
                {
                    bool UploadImageToFn = false;

                    try
                    {

                        // string fileName = Path.GetFullPath(Path.Combine(objMonitorBusinessObjects.ExtractPath, Convert.ToString(dRow["F_DOCNUMBER"])));
                        //fileName = fileName + Path.GetExtension(fileName);
                        string fileName = "";

                        //   string[] files = Directory.GetFiles(objMonitorBusinessObjects.ExtractPath);
                        int ContentPagecount = 0;
                        try
                        {
                            ContentPagecount = Convert.ToInt32(dRow["F_PAGES"]);
                        }
                        catch
                        {
                            ContentPagecount = 0;
                        }

                        // int ContentPagecount = Convert.ToInt32(dRow["F_PAGES"]);
                        List<string> allfilespaths = new List<string>();
                        if (ContentPagecount > 0)
                        {
                            for (int i = 1; i <= ContentPagecount; i++)
                            {

                                fileName = Convert.ToString(dRow["F_DOCNUMBER"]) + "_" + i + ".tif";


                                try
                                {
                                    using (var md5 = MD5.Create())
                                    {
                                        using (var stream = File.OpenRead(objMonitorBusinessObjects.ExtractPath + "\\" + fileName))
                                        {
                                            MonitorBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);

                                            //objMonitorDataAccess.UPdateChecksumbefore(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksubefore, dRow["F_DOCNUMBER"].ToString(), Path.GetFileName(fileName));
                                            objMonitorDataAccess.UPdateChecksumbeforeSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksubefore, dRow["F_DOCNUMBER"].ToString(), Path.GetFileName(fileName));
                                            LogInfo.RegisterLogInfo("Updated Checksum before for DOCID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);
                                            //checksumbefore = null;

                                        }
                                    }
                                }
                                catch (Exception ex)
                                {

                                    LogInfo.RegisterLogInfo("Checksum before error:" + ex.Message.ToString() + " " + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);

                                }
                                allfilespaths.Add(objMonitorBusinessObjects.ExtractPath + "\\" + fileName);

                            }

                        }
                        else
                        {

                            string[] files = Directory.GetFiles(objMonitorBusinessObjects.ExtractPath);

                            foreach (var file in files)
                            {
                                if (Path.GetFileNameWithoutExtension(file) == (Convert.ToString(dRow["F_DOCNUMBER"])))
                                {
                                    fileName = file;
                                }
                            }

                            // fileName = Convert.ToString(dRow["F_DOCNUMBER"]) + ".tif";
                            try
                            {
                                using (var md5 = MD5.Create())
                                {
                                    using (var stream = File.OpenRead(fileName))
                                    {
                                        MonitorBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);

                                        //objMonitorDataAccess.UPdateChecksumbefore(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksubefore, dRow["F_DOCNUMBER"].ToString(), Path.GetFileName(fileName));
                                        objMonitorDataAccess.UPdateChecksumbeforeSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksubefore, dRow["F_DOCNUMBER"].ToString(), Path.GetFileName(fileName));
                                        LogInfo.RegisterLogInfo("Updated Checksum before for DOCID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);
                                        //checksumbefore = null;

                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                                LogInfo.RegisterLogInfo("Checksum before error:" + ex.Message.ToString() + " " + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);

                            }
                            allfilespaths.Add(fileName);
                        }


                        try
                        {

                            //   UploadImageToFn = CreateDocument(allfilespaths, FileNetController.ISTOP8objCEOS, Convert.ToString(objMonitorBusinessObjects.dtDocumentClass.Rows[0]["DocumentClass"]), objMonitorBusinessObjects.dtProperties, Convert.ToString(dRow["DOC_UNI_ID"]), dRow, newGUID, objMonitorBusinessObjects);


                            if (UploadImageToFn == true)
                            {

                                try
                                {
                                    for (int i = 0; i < allfilespaths.Count; i++)
                                    {
                                        File.Move(allfilespaths[i], ConfigurationSettings.AppSettings["Cacherecordpath"] + Path.GetFileName(allfilespaths[i]));
                                    }



                                }
                                catch (Exception ex)
                                {


                                }

                                IDocument doc2 = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, objMonitorBusinessObjects.Docguid, null);

                                if (doc2.ContentElements.Count > 0)
                                {
                                    IContentElementList elements = doc2.ContentElements;
                                    for (int i = 0; i < doc2.ContentElements.Count; i++)
                                    {
                                        IContentTransfer element = (IContentTransfer)elements[i];
                                        string filename = objMonitorBusinessObjects.CHECKSUMPATH + element.RetrievalName;
                                        Stream stream = element.AccessContentStream();
                                        double size = writeContent(stream, filename);
                                        try
                                        {
                                            stream.Flush();
                                            stream.Close();
                                        }
                                        catch
                                        {


                                        }

                                        if (size != element.ContentSize)
                                            //    //  Console.Error.WriteLine("Invalid content size retrieved");
                                            throw new Exception("Invalid content size retrieved");

                                        try
                                        {
                                            using (var md5 = MD5.Create())
                                            {
                                                using (var stream1 = File.OpenRead(filename))
                                                {

                                                    MonitorBusinessObjects.Checksumafter = BitConverter.ToString(md5.ComputeHash(stream1)).Replace("-", string.Empty);

                                                    stream1.Close();
                                                    objMonitorDataAccess.UPdateChecksumAfter(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksumafter, dRow["F_DOCNUMBER"].ToString(), Path.GetFileName(filename));
                                                    LogInfo.RegisterLogInfo("Updated Checksum after for DOCID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);
                                                    //checksumbefore = null;
                                                    try
                                                    {
                                                        File.Delete(objMonitorBusinessObjects.CHECKSUMPATH + element.RetrievalName + "");
                                                    }
                                                    catch
                                                    {


                                                    }

                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            LogInfo.RegisterLogInfo("Checksum before error:" + ex.Message.ToString() + " " + Convert.ToString(dRow["F_DOCNUMBER"]), "UploadImagetoFn", "MonitorBusinessLogic", 1);

                                        }


                                    }
                                }
                                else
                                {
                                    objFileNetController.WriteContentToFile(doc2, objMonitorBusinessObjects.CHECKSUMPATH);

                                    try
                                    {
                                        using (var md5 = MD5.Create())
                                        {
                                            using (var stream = File.OpenRead(objMonitorBusinessObjects.CHECKSUMPATH + doc2.Id + ""))
                                            {
                                                string checksumafter = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                                                stream.Close();

                                                objMonitorDataAccess.UPdateChecksumAfter(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksumafter, dRow["F_DOCNUMBER"].ToString(), Convert.ToString(dRow["F_DOCNUMBER"]));
                                                File.Delete(objMonitorBusinessObjects.CHECKSUMPATH + doc2.Id + "");


                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {

                                        MonitorBusinessObjects.ErrorInfo = ex.Message;

                                    }


                                }

                                //  }



                                DataTable dtAnnotationInfo = new DataTable();
                                // Check Document Exist

                                //  dtAnnotationInfo = objMonitorDataAccess.GetRecordSet(objMonitorBusinessObjects.AnnotationsQuery + "'" + Convert.ToString(tableId.Rows[i][1]) + "'", objMonitorBusinessObjects.oracleCS, false);

                                dtAnnotationInfo = objMonitorDataAccess.GetRecordSet(objMonitorBusinessObjects.AnnotationsQuery + "'" + dRow["F_DOCNUMBER"].ToString() + "'", objMonitorBusinessObjects.oracleCS, false);


                                if (dtAnnotationInfo.Rows.Count > 0)
                                {

                                    List<string> lst = new List<string>();
                                    for (int annoCnt = 0; annoCnt < dtAnnotationInfo.Rows.Count; annoCnt++)
                                    {
                                        StringBuilder sbAnno = new StringBuilder();
                                        switch (Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]))
                                        {
                                            case "Highlight":

                                                lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##'  F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BRUSHCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BRUSHCOLOR"]) +
                                               "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) +

                                               "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) +

                                               //  "' F_ENTRYDATE=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") +

                                               "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) +
                                               "'  F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) +

                                               "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) +

                                               //"' F_MODIFYDATE=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") +



                                               "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) +
                                               "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) +
                                               "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) +
                                               "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) +
                                               "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) +
                                               "'>		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'></F_TEXT>	</PropDesc></FnAnno>");

                                                break;

                                            // drow F_CLASS_ID F_Creator
                                            case "Text":

                                                if (dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"] == null)
                                                {
                                                    lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                                                    //    lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                                                }
                                                else
                                                {
                                                    lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + "2" + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                                                    //   lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "'F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(2) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                                                }

                                                //lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + "2" + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                                                // lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                                                break;

                                            case "Pen":
                                                lst.Add(@"<FnAnno><PropDesc  F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='Pen' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_LINE_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_BACKMODE"]) + "' F_LINE_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_COLOR"]) + "' F_LINE_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_STYLE"]) + "' F_LINE_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_WIDTH"]) + "'  F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'><F_CUSTOM_BYTES/><F_POINTS>'" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'</F_POINTS><F_TEXT/></PropDesc><docaccesslevel>full</docaccesslevel></FnAnno>");


                                                break;

                                            case "Arrow":
                                                lst.Add(@"<FnAnno> <PropDesc  F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='Arrow' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_ARROWHEAD_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ARROWHEAD_SIZE"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_LINE_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_BACKMODE"]) + "' F_LINE_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_COLOR"]) + "' F_LINE_END_X='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_END_X"]) + "' F_LINE_END_Y='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_END_Y"]) + "' F_LINE_START_X='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_START_X"]) + "' F_LINE_START_Y='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_START_Y"]) + "' F_LINE_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_STYLE"]) + "' F_LINE_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_WIDTH"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'><F_CUSTOM_BYTES/><F_POINTS/>	<F_TEXT/></PropDesc></FnAnno>");

                                                break;

                                            case "StickyNote":
                                                lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='StickyNote' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "'  F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' >		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT>	</PropDesc></FnAnno>");
                                                break;

                                            case "Stamp":
                                                //Check with rotation
                                                lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "'  F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "'  F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "'  F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'>		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT>	</PropDesc></FnAnno>");
                                                break;

                                            default:
                                                break;
                                        }

                                        sbAnno.Clear();
                                        sbAnno = null;
                                    }

                                    PropertyFilter pf = new PropertyFilter();
                                    pf.AddIncludeProperty(new FilterElement(null, null, null, PropertyNames.CONTENT_ELEMENTS, null));
                                    for (int cnt = 0; cnt < lst.Count; cnt++)
                                    {
                                        //if condition

                                        //   bool result = fnLogon(objMonitorBusinessObjects.DESTINMTMOMURL, objMonitorBusinessObjects.DESTUNAME, objMonitorBusinessObjects.DESTPASSWORD, objMonitorBusinessObjects.DESTOBJSTORE);

                                        IDocument doc = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, Convert.ToString(objMonitorBusinessObjects.Docguid), pf);

                                        // Get element sequence number of 1st content element of the document.
                                        IContentElementList docContentList = doc.ContentElements;
                                        int elementSequenceNumber = (int)((IContentElement)docContentList[0]).ElementSequenceNumber;

                                        // Create the annotation.
                                        IAnnotation annObject = Factory.Annotation.CreateInstance(FileNetController.ISTOP8objCEOS, "Annotation");

                                        // Set the Document object to which the annotation applies on the annotation.
                                        annObject.AnnotatedObject = doc;

                                        // Specify the document's ContentElement to which the annotation applies.
                                        // The ContentElement is identified by its element sequence number.
                                        annObject.AnnotatedContentElement = elementSequenceNumber;

                                        // Set annotation's DescriptiveText property.
                                        annObject.DescriptiveText = "Annotation applied to the document's " + elementSequenceNumber + " content element.";
                                        annObject.MimeType = GetMimeType("annotations.xml");
                                        annObject.Save(RefreshMode.REFRESH);
                                        FileNet.Api.Util.Id anId = new FileNet.Api.Util.Id(annObject.Id.ToString());

                                        byte[] data = Encoding.ASCII.GetBytes(lst[cnt].Replace("##", Convert.ToString(anId)));
                                        MemoryStream stm = new MemoryStream(data, 0, data.Length);
                                        // Create ContentTransfer and ContentElementList objects for the annotation.
                                        IContentTransfer ctObject = Factory.ContentTransfer.CreateInstance();
                                        IContentElementList annContentList = Factory.ContentTransfer.CreateList();
                                        ctObject.SetCaptureSource(stm);

                                        // Add ContentTransfer object to list and set the list on the annotation.
                                        annContentList.Add(ctObject);

                                        annObject.ContentElements = annContentList;
                                        annObject.MimeType = GetMimeType("annotations.xml");
                                        annObject.Save(RefreshMode.REFRESH);
                                        // objMonitorDataAccess.UpdateAnnoatationStatus(objMonitorBusinessObjects.oracleCS, dRow["F_DOCNUMBER"].ToString(), "Completed");
                                        //objMonitorDataAccess.UPdateAnnotations(objMonitorBusinessObjects.ORACLETEMP, "Annotations Added Succesfully" + dtAnnotationInfo.Rows.Count, dRow["F_DOCNUMBER"].ToString());
                                    }

                                    UploadImageToFn = true;
                                    //DocFile.Close();

                                }

                            }

                            else
                            {
                                try
                                {
                                    for (int i = 0; i < allfilespaths.Count; i++)
                                    {
                                        File.Move(allfilespaths[i], ConfigurationSettings.AppSettings["Failurepath"] + Path.GetFileName(allfilespaths[i]));
                                    }



                                }
                                catch (Exception ex)
                                {


                                }

                            }
                            //  }
                            return UploadImageToFn;
                        }




                        catch (Exception ex)
                        {
                            MonitorBusinessObjects.ErrorInfo = ex.Message;
                            LogInfo.RegisterLogInfo("Error Commiting the Document FileName :" + ex.Message, "UploadImagetoFn", "MonitorBusinessLogic", 1);
                            return false;
                        }
                    }

                    catch (Exception ex)
                    {
                        MonitorBusinessObjects.ErrorInfo = ex.Message;
                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "UploadImagetoFn", "MonitorBusinessLogic", 1);

                        return false;
                    }

                }

                else
                {
                    LogInfo.RegisterLogInfo("Filenet login fail", "UploadImagetoFn", "MonitorBusinessLogic", 1);

                    return false;

                }

            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="oraclecs"></param>
        /// <param name="Docnumber"></param>
        public void Remigration(string oraclecs, string Docnumber)
        {
            DataTable dtAnnotationInfo = new DataTable();
            // Check Document Exist

            //  dtAnnotationInfo = objMonitorDataAccess.GetRecordSet(objMonitorBusinessObjects.AnnotationsQuery + "'" + Convert.ToString(tableId.Rows[i][1]) + "'", objMonitorBusinessObjects.oracleCS, false);

            //dtAnnotationInfo = objMonitorDataAccess.AnnotationInfo(oraclecs, ConfigurationSettings.AppSettings["AnnotationDocnumber"]);
            //objMonitorDataAccess.GetRecordSet(objMonitorBusinessObjects.AnnotationsQuery + "'117290'", objMonitorBusinessObjects.ORACLETEMP, false);


            if (dtAnnotationInfo.Rows.Count > 0)
            {

                List<string> lst = new List<string>();
                for (int annoCnt = 0; annoCnt < dtAnnotationInfo.Rows.Count; annoCnt++)
                {
                    StringBuilder sbAnno = new StringBuilder();
                    switch (Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]))
                    {
                        case "Highlight":

                            lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##'  F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BRUSHCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BRUSHCOLOR"]) +
                           "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) +

                           "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) +

                           //  "' F_ENTRYDATE=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") +

                           "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) +
                           "'  F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) +

                           "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) +

                           //"' F_MODIFYDATE=TO_DATE('" + DateTime.Now.ToString("dd MMM yyyy").Replace(" ", "-") +



                           "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) +
                           "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) +
                           "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) +
                           "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) +
                           "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) +
                           "'>		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'></F_TEXT>	</PropDesc></FnAnno>");

                            break;

                        // drow F_CLASS_ID F_Creator
                        case "Text":

                            if (dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"] == null)
                            {
                                lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                                //    lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                            }
                            else
                            {
                                lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + "2" + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                                //   lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "'F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(2) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                            }

                            //lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + "2" + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(Convert.ToDecimal(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + 0.5M) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");
                            // lst.Add(@"<FnAnno> <PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "' F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "' F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "' F_CUSTOM_BYTES='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CUSTOM_BYTES"]) + "' F_POINTS='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'><F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT></PropDesc></FnAnno>");

                            break;

                        case "Pen":
                            lst.Add(@"<FnAnno><PropDesc  F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='Pen' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_LINE_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_BACKMODE"]) + "' F_LINE_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_COLOR"]) + "' F_LINE_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_STYLE"]) + "' F_LINE_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_WIDTH"]) + "'  F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'><F_CUSTOM_BYTES/><F_POINTS>'" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_POINTS"]) + "'</F_POINTS><F_TEXT/></PropDesc><docaccesslevel>full</docaccesslevel></FnAnno>");


                            break;

                        case "Arrow":
                            lst.Add(@"<FnAnno> <PropDesc  F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='Arrow' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_ARROWHEAD_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ARROWHEAD_SIZE"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_LINE_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_BACKMODE"]) + "' F_LINE_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_COLOR"]) + "' F_LINE_END_X='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_END_X"]) + "' F_LINE_END_Y='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_END_Y"]) + "' F_LINE_START_X='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_START_X"]) + "' F_LINE_START_Y='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_START_Y"]) + "' F_LINE_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_STYLE"]) + "' F_LINE_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LINE_WIDTH"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'><F_CUSTOM_BYTES/><F_POINTS/>	<F_TEXT/></PropDesc></FnAnno>");

                            break;

                        case "StickyNote":
                            lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_CLASSNAME='StickyNote' F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "'  F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' >		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT>	</PropDesc></FnAnno>");
                            break;

                        case "Stamp":
                            //Check with rotation
                            lst.Add(@"<FnAnno>	<PropDesc F_ANNOTATEDID='##' F_CLASSID='{5CF11941-018F-11D0-A87A-00A0246922A5}' F_ID='##' F_CREATOR='" + Convert.ToString((dtAnnotationInfo.Rows[annoCnt]["F_CREATOR"])) + "' F_BACKCOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BACKCOLOR"]) + "' F_BORDER_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_BACKMODE"]) + "' F_BORDER_COLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_COLOR"]) + "' F_BORDER_STYLE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_STYLE"]) + "' F_BORDER_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_BORDER_WIDTH"]) + "'  F_CLASSNAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_CLASSNAME"]) + "'  F_ENTRYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ENTRYDATE"]) + "' F_FONT_BOLD='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_BOLD"]) + "' F_FONT_ITALIC='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_ITALIC"]) + "' F_FONT_NAME='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_NAME"]) + "' F_FONT_SIZE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_SIZE"]) + "' F_FONT_STRIKETHROUGH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_STRIKETHROUGH"]) + "' F_FONT_UNDERLINE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FONT_UNDERLINE"]) + "' F_FORECOLOR='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_FORECOLOR"]) + "' F_HASBORDER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HASBORDER"]) + "' F_HEIGHT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_HEIGHT"]) + "' F_LEFT='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_LEFT"]) + "' F_MODIFYDATE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MODIFYDATE"]) + "' F_MULTIPAGETIFFPAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_MULTIPAGETIFFPAGENUMBER"]) + "' F_ORDINAL='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ORDINAL"]) + "' F_PAGENUMBER='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_PAGENUMBER"]) + "' F_ROTATION='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_ROTATION"]) + "'  F_TEXT_BACKMODE='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT_BACKMODE"]) + "' F_TOP='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TOP"]) + "' F_WIDTH='" + Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_WIDTH"]) + "'>		<F_CUSTOM_BYTES/>		<F_POINTS/>		<F_TEXT Encoding='unicode'>" + ConvertStringToHex(Convert.ToString(dtAnnotationInfo.Rows[annoCnt]["F_TEXT"])) + "</F_TEXT>	</PropDesc></FnAnno>");
                            break;

                        default:
                            break;
                    }

                    sbAnno.Clear();
                    sbAnno = null;
                }

                PropertyFilter pf = new PropertyFilter();
                pf.AddIncludeProperty(new FilterElement(null, null, null, PropertyNames.CONTENT_ELEMENTS, null));
                for (int cnt = 0; cnt < lst.Count; cnt++)
                {
                    //if condition

                    //   bool result = fnLogon(objMonitorBusinessObjects.DESTINMTMOMURL, objMonitorBusinessObjects.DESTUNAME, objMonitorBusinessObjects.DESTPASSWORD, objMonitorBusinessObjects.DESTOBJSTORE);

                    IDocument doc = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, ConfigurationSettings.AppSettings["DocumentID"], pf);

                    // Get element sequence number of 1st content element of the document.
                    IContentElementList docContentList = doc.ContentElements;
                    int elementSequenceNumber = (int)((IContentElement)docContentList[0]).ElementSequenceNumber;

                    // Create the annotation.
                    IAnnotation annObject = Factory.Annotation.CreateInstance(FileNetController.ISTOP8objCEOS, "Annotation");

                    // Set the Document object to which the annotation applies on the annotation.
                    annObject.AnnotatedObject = doc;

                    // Specify the document's ContentElement to which the annotation applies.
                    // The ContentElement is identified by its element sequence number.
                    annObject.AnnotatedContentElement = elementSequenceNumber;

                    // Set annotation's DescriptiveText property.
                    annObject.DescriptiveText = "Annotation applied to the document's " + elementSequenceNumber + " content element.";
                    annObject.MimeType = GetMimeType("annotations.xml");
                    annObject.Save(RefreshMode.REFRESH);
                    FileNet.Api.Util.Id anId = new FileNet.Api.Util.Id(annObject.Id.ToString());

                    byte[] data = Encoding.ASCII.GetBytes(lst[cnt].Replace("##", Convert.ToString(anId)));
                    MemoryStream stm = new MemoryStream(data, 0, data.Length);
                    // Create ContentTransfer and ContentElementList objects for the annotation.
                    IContentTransfer ctObject = Factory.ContentTransfer.CreateInstance();
                    IContentElementList annContentList = Factory.ContentTransfer.CreateList();
                    ctObject.SetCaptureSource(stm);

                    // Add ContentTransfer object to list and set the list on the annotation.
                    annContentList.Add(ctObject);

                    annObject.ContentElements = annContentList;
                    annObject.MimeType = GetMimeType("annotations.xml");
                    annObject.Save(RefreshMode.REFRESH);
                    //objMonitorDataAccess.UpdateAnnoatationStatus(objMonitorBusinessObjects.ORACLETEMP, dRow["F_DOCNUMBER"].ToString(), "Completed");
                    //objMonitorDataAccess.UPdateAnnotations(objMonitorBusinessObjects.ORACLETEMP, "Annotations Added Succesfully" + dtAnnotationInfo.Rows.Count, dRow["F_DOCNUMBER"].ToString());
                }

                //  UploadImageToFn = true;
                //DocFile.Close();

            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static double writeContent(Stream stream, String filename)
        {
            byte[] buffer = new byte[4096];
            int bufferSize;
            double size = 0;
            // Open a binary writer for the stream
            BinaryWriter writer = new BinaryWriter(
            File.Open(filename, FileMode.Create));
            // Write the content
            while ((bufferSize = stream.Read(buffer, 0, buffer.Length)) != 0)
            {
                size += bufferSize;
                writer.Write(buffer, 0, bufferSize);
            }
            // Close the streams
            writer.Close();
            stream.Close();
            return size;
        }
        public static String convertGuidToWorkplaceFormat(String guid)
        {
            string result = "";
            try
            {
                String s1 = guid.Substring(0, 2);
                String s2 = guid.Substring(2, 2);
                String s3 = guid.Substring(4, 2);
                String s4 = guid.Substring(6, 2);
                String s5 = guid.Substring(8, 2);
                String s6 = guid.Substring(10, 2);
                String s7 = guid.Substring(12, 2);
                String s8 = guid.Substring(14, 2);
                String s9 = guid.Substring(16, 4);
                String s10 = guid.Substring(20);
                result = "{" + s4 + s3 + s2 + s1 + "-" + s6 + s5 + "-" + s8 + s7 + "-" + s9 + "-" + s10 + "}";
            }
            catch (Exception)
            {

            }
            return result;
        }
        /// <summary>
        /// Creating Documents
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="os"></param>
        /// <param name="classID"></param>
        /// <param name="dtMetaData"></param>
        /// <param name="BatchUniqueID"></param>
        /// <param name="dRow"></param>
        //public bool CreateDocument(string classID, DataTable dtMetaData, DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects, string DOCUMENTID)
        //{
        //    MonitorBusinessObjects.docSearchID = "";
        //    bool CreateDocument = false;
        //    //string guid = DOCUMENTID;
        //    CreateDocument = Azure_Upload(dtMetaData, dRow, dRow["FILEFULLPATH"].ToString(), dRow["u1708_documenttitle"].ToString(), objMonitorBusinessObjects.SqlCS, classID, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate);

        //    return CreateDocument;
        //}
        //download file to local folder
        public bool CreateDocument(string classID, DataTable dtMetaData, DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects, string object_id)
        {
            MonitorBusinessObjects.docSearchID = "";
            bool CreateDocument = false;
            lock (lockExport)
            {
                if (fnLogon(objMonitorBusinessObjects.MtomUrl, objMonitorBusinessObjects.FemUserName, objMonitorBusinessObjects.FemPassword, objMonitorBusinessObjects.ObjectStore) == true)
                {
                    try
                    {
                        string localFilePath = Convert.ToString(dRow["FilePath"]);
                        if (objMonitorBusinessObjects.IsCustomObject)
                        {
                            localFilePath = GenerateMetadataPdf(dtMetaData, dRow, Convert.ToString(dRow["DOCUMENTID"]));
                        }

                        if (File.Exists(localFilePath))
                        {
                            if (objMonitorBusinessObjects.CheckSumValue == true)
                            {
                                try
                                {
                                    using (var md5 = System.Security.Cryptography.MD5.Create())
                                    {
                                        using (var stream = File.OpenRead(localFilePath))
                                        {
                                            MonitorBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                                            objMonitorDataAccess.UPdateChecksumbeforeSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksubefore, Convert.ToString(dRow["DOCUMENTID"]), System.IO.Path.GetFileName(localFilePath));
                                            stream.Flush();
                                            stream.Close();
                                            MonitorBusinessObjects.Checksubefore = null;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogInfo.RegisterLogInfo("Error in ChecksumBefore: " + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                                    throw;
                                }
                            }

                            MonitorBusinessObjects.docSearchID = null;
                            IDocument doc = Factory.Document.CreateInstance(FileNetController.ISTOP8objCEOS, classID);
                            doc.Properties["DocumentTitle"] = Convert.ToString(dRow["DOCUMENTID"]);
                            // MAP PROPERTIES
                            if (!objMonitorBusinessObjects.SkipFileNetProperties)
                            {
                                for (int i = 0; i < dtMetaData.Rows.Count; i++)
                                {
                                    // Fem Prop name should not be empty which means it should be mapped 
                                    //in template designer screen
                                    if (Convert.ToString(dtMetaData.Rows[i]["TargetPropName"]) != "")
                                    {
                                        try
                                        {
                                            switch (Convert.ToString(dtMetaData.Rows[i]["TargetPropDataType"]))
                                            {
                                                case "BINARY":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])];
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : BINARY", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;
                                                case "BOOLEAN":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToBoolean(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : BOOLEAN", "MonitorBusinessLogic", 1);
                                                    }

                                                    break;

                                                case "TIMESTAMP(6)":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDouble(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : TIMESTAMP", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;

                                                case "DATE":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            //DataTable dt = objMonitorDataAccess.GetRecordSet(objMonitorBusinessObjects.ConvertDateQuery.Replace("F_ENTRYDATE", Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])])), objMonitorBusinessObjects.oracleCS, false);
                                                            //doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDateTime(dt.Rows[0].ItemArray[0].ToString());
                                                            string UTCDate = Convert.ToDateTime(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]).ToUniversalTime().ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'");
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDateTime(UTCDate);

                                                            //doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDateTime(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                            //doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDateTime(UTCDate);

                                                        }

                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : DATE", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;

                                                case "DOUBLE":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDouble(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {

                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : Double", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;

                                                case "FLOAT":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToDouble((dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]));
                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {

                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument :FLOAT", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;

                                                case "GUID":

                                                    try
                                                    {
                                                        doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = (dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : GUID", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;

                                                case "INTEGER":
                                                    try
                                                    {

                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToInt32(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }

                                                    }

                                                    catch (Exception ex)
                                                    {

                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument :INTEGER ", "MonitorBusinessLogic", 1);
                                                    }

                                                    break;
                                                case "LONG":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToInt32(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }
                                                    }

                                                    catch (Exception ex)
                                                    {

                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : LONG", "MonitorBusinessLogic", 1);
                                                    }

                                                    break;
                                                case "OBJECT":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = (object)(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                                                        }
                                                    }

                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : OBJECT", "MonitorBusinessLogic", 1);
                                                    }

                                                    break;
                                                case "STRING":
                                                    try
                                                    {
                                                        if (Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]) != "")
                                                        {
                                                            doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);

                                                        }
                                                    }
                                                    catch (Exception ex)
                                                    {
                                                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument : STRING", "MonitorBusinessLogic", 1);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                                        }
                                    }
                                }
                            }
                            try
                            {
                                //string mimeType = "";
                                //if (Convert.ToString(dRow["F_DOCFORMAT"]).Split(';')[0] == null)
                                //{
                                //    mimeType = FindFileType(filePath[0]);
                                //}
                                //else
                                //{
                                //    mimeType = Convert.ToString(dRow["F_DOCFORMAT"]).Split(';')[0];
                                //}

                                //if (isConvrsion)
                                //{
                                //    if (mimeType.ToUpper().Contains("TIF") || mimeType.ToUpper().Contains("TIFF"))
                                //    {
                                //        mimeType = "application/pdf";
                                //    }
                                //}
                                doc.Checkin(AutoClassify.DO_NOT_AUTO_CLASSIFY, CheckinType.MAJOR_VERSION);
                                string mimeType = objMonitorBusinessObjects.IsCustomObject ? "application/pdf" : dRow[ConfigurationSettings.AppSettings["Mimetypecolumn"].ToString()].ToString();
                                IContentElementList cel = CreateContentElementList(localFilePath, mimeType);
                                doc.ContentElements = cel;
                            }
                            catch (Exception ex)
                            {
                                LogInfo.RegisterLogInfo("Error:" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                                throw;
                            }

                            doc.Save(RefreshMode.REFRESH);
                            MonitorBusinessObjects.docSearchID = Convert.ToString(doc.Id);

                            if (objMonitorBusinessObjects.CheckSumValue == true)
                            {
                                try
                                {
                                    IDocument expDoc = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, MonitorBusinessObjects.docSearchID, null);
                                    IContentElementList elements = expDoc.ContentElements;
                                    for (int i = 0; i < elements.Count; i++)
                                    {
                                        IContentTransfer element = (IContentTransfer)elements[i];
                                        using (System.IO.Stream stream = element.AccessContentStream())
                                        {
                                            using (var md5 = System.Security.Cryptography.MD5.Create())
                                            {
                                                MonitorBusinessObjects.Checksumafter = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                                                objMonitorDataAccess.UPdateChecksumAfterSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksumafter, Convert.ToString(dRow["DOCUMENTID"]), element.RetrievalName);
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogInfo.RegisterLogInfo("Error in ChecksumAfter: " + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                                }
                            }

                            LogInfo.RegisterLogInfo("Document Commited Successfully - Doc ID :" + Convert.ToString(dRow["DOCUMENTID"]), "CreateDocument", "MonitorBusinessLogic", 1);

                            if (Convert.ToBoolean(ConfigurationSettings.AppSettings["MetadataInsert"]))
                            {
                                try
                                {
                                    using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(objMonitorBusinessObjects.SqlCS))
                                    {
                                        con.Open();

                                        string tableName = Convert.ToString(ConfigurationSettings.AppSettings["MetadataTableName"]);
                                        string docIdValue = Convert.ToString(dRow["DOCUMENTID"]);

                                        string checkSql = "SELECT COUNT(1) FROM " + tableName + " WHERE object_id = @DocIdCheck";
                                        using (System.Data.SqlClient.SqlCommand checkCmd = new System.Data.SqlClient.SqlCommand(checkSql, con))
                                        {
                                            checkCmd.Parameters.AddWithValue("@DocIdCheck", docIdValue);
                                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                                            using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand())
                                            {
                                                cmd.Connection = con;

                                                var colNames = new System.Collections.Generic.List<string>();
                                                var paramNames = new System.Collections.Generic.List<string>();
                                                var setClauses = new System.Collections.Generic.List<string>();

                                                // Explicitly inject OBJECT_ID since it cannot be NULL
                                                colNames.Add("OBJECT_ID");
                                                paramNames.Add("@ExplicitObjectId");
                                                cmd.Parameters.AddWithValue("@ExplicitObjectId", docIdValue);

                                                for (int iCount = 0; iCount < dtMetaData.Rows.Count; iCount++)
                                                {
                                                    string strColumnName = Convert.ToString(dtMetaData.Rows[iCount]["SorcePropName"]);
                                                    if (strColumnName.Equals("OBJECT_ID", StringComparison.OrdinalIgnoreCase))
                                                        continue;

                                                    string paramName = "@p" + iCount;
                                                    object paramValue = DBNull.Value;

                                                    string sourceProp = Convert.ToString(dtMetaData.Rows[iCount]["SorcePropName"]);
                                                    if (dRow.Table.Columns.Contains(sourceProp) && dRow[sourceProp] != DBNull.Value)
                                                    {
                                                        paramValue = dRow[sourceProp];
                                                    }

                                                    string strType = Convert.ToString(dtMetaData.Rows[iCount]["TargetPropDataType"]).ToUpper();
                                                    if (paramValue != DBNull.Value && paramValue.ToString().Trim() != "")
                                                    {
                                                        if (strType == "BOOLEAN")
                                                        {
                                                            paramValue = Convert.ToBoolean(paramValue).ToString();
                                                        }
                                                    }
                                                    else
                                                    {
                                                        paramValue = DBNull.Value;
                                                    }

                                                    colNames.Add(strColumnName);
                                                    paramNames.Add(paramName);
                                                    setClauses.Add(strColumnName + " = " + paramName);

                                                    cmd.Parameters.AddWithValue(paramName, paramValue);
                                                }

                                                if (exists > 0)
                                                {
                                                    cmd.CommandText = "UPDATE " + tableName + " SET " + string.Join(", ", setClauses.ToArray()) + " WHERE object_id = @DocIdKey";
                                                    cmd.Parameters.AddWithValue("@DocIdKey", docIdValue);
                                                }
                                                else
                                                {
                                                    cmd.CommandText = "INSERT INTO " + tableName + " (" + string.Join(", ", colNames.ToArray()) + ") VALUES (" + string.Join(", ", paramNames.ToArray()) + ")";
                                                }

                                                LogInfo.RegisterLogInfo("Executing Parameterized Query. IsUpdate: " + (exists > 0), "CreateDocument", "MonitorBusinessLogic", 1);
                                                cmd.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LogInfo.RegisterLogInfo("Error metadata insert: " + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                                    throw;
                                }
                            }

                            return CreateDocument = true;
                        }
                        else
                        {
                            LogInfo.RegisterLogInfo("Error: File not found", "CreateDocument", "MonitorBusinessLogic", 1);
                            // string messgae = ex.Message.Substring(0, 950);
                            UpdateStatus_FileNet(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "File not found", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                            return CreateDocument;
                        }
                    }

                    catch (Exception ex)
                    {
                        if (ex.Message.Length > 999)
                        {
                            LogInfo.RegisterLogInfo("Error:" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                            string messgae = ex.Message.Substring(0, 950);
                            UpdateStatus_FileNet(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae + "uploading document to P8 Process Failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                            return CreateDocument;
                        }
                        else
                        {
                            LogInfo.RegisterLogInfo("Error:" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                            UpdateStatus_FileNet(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                            return CreateDocument;
                        }
                    }
                }
                else
                {
                    LogInfo.RegisterLogInfo("Filenet login fail", "CreateDocument", "MonitorBusinessLogic", 1);
                    UpdateStatus_FileNet(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "Filenet login failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                    return false;
                }
            }
        }

        public bool DownloadDocument_Alfresco(string classID, DataTable dtMetaData, DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects, string DOCUMENTID, string FileName)
        {
            bool DownloadDocument = false;
            try
            {
                string ticket = "";
                string ticketurl = ConfigurationSettings.AppSettings["GetTicketUrl"].ToString();
                string json1 = "{\"userId\" : \"" + ConfigurationSettings.AppSettings["AlfrescoUserName"].ToString() + "\",\"password\" : \"" + ConfigurationSettings.AppSettings["AlfrescoPassword"].ToString() + "\"}";
                var httpWebRequest1 = (HttpWebRequest)WebRequest.Create(ticketurl);
                httpWebRequest1.ContentType = "application/json";
                httpWebRequest1.Method = "POST";
                using (var streamWriter = new StreamWriter(httpWebRequest1.GetRequestStream()))
                {
                    streamWriter.Write(json1);
                }
                using (System.Net.WebResponse response2 = httpWebRequest1.GetResponse())
                {
                    using (System.IO.StreamReader streamReader2 = new System.IO.StreamReader(response2.GetResponseStream()))
                    {
                        dynamic jsonResponseText = streamReader2.ReadToEnd();
                        JContainer data1 = JsonConvert.DeserializeObject(jsonResponseText);
                        ticket = data1.First.First.First.First.ToString();
                    }
                }

                var request = (HttpWebRequest)WebRequest.Create(ConfigurationSettings.AppSettings["NodeUrl"].ToString() + "/" + DOCUMENTID + "/content?attachment=true&alf_ticket=" + ticket);
                request.Timeout = 10000;
                request.ContentType = "application/octet-stream";
                request.Method = "GET";
                using (System.Net.WebResponse response2 = request.GetResponse())
                {
                    using (System.IO.StreamReader streamReader2 = new System.IO.StreamReader(response2.GetResponseStream()))
                    {
                        Stream jsonResponseText = streamReader2.BaseStream;
                        using (var fileStream = new FileStream(@"D:\\sampletes.tif", FileMode.Create, FileAccess.Write))
                        {
                            jsonResponseText.CopyTo(fileStream);
                        }
                    }
                }
                DownloadDocument = true;
                return DownloadDocument;
            }
            catch (Exception ex)
            {

                return DownloadDocument;
            }
        }
        private bool Azure_Upload(DataTable metadata, DataRow row, string path, string filename, string constring, string DocumentClass, string FromDate, string ToDate)
        {
            bool uploadDocument = false;
            try
            {
                string constr = Convert.ToString(ConfigurationSettings.AppSettings["AzurePostgresCon"]);
                LogInfo.RegisterLogInfo("AzureConstr   : " + constr, "Azure_Upload", "MonitorBusinessLogic", 1);

                //SqlConnection con = new SqlConnection(constring);
                //con.Open();
                uploadDocument = true;
                if (uploadDocument == true)
                {
                    //con.Close();
                    uploadDocument = false;
                    LogInfo.RegisterLogInfo("Azure Upload Started====", "Azure_Upload", "MonitorBusinessLogic", 1);
                    Microsoft.WindowsAzure.Storage.CloudStorageAccount storageAccount = Business.Utility.CreateStorageAccountFromConnectionString();
                    CloudBlobClient client = storageAccount.CreateCloudBlobClient();
                    LogInfo.RegisterLogInfo("containername  : " + Convert.ToString(ConfigurationSettings.AppSettings["containerName"]), "Azure_Upload", "MonitorBusinessLogic", 1);
                    CloudBlobContainer container = client.GetContainerReference(Convert.ToString(ConfigurationSettings.AppSettings["containerName"]));
                    container.CreateIfNotExists();
                    LogInfo.RegisterLogInfo("filename  : " + filename, "Azure_Upload", "MonitorBusinessLogic", 1);
                    //CloudBlockBlob blob = container.GetBlockBlobReference(row["FOLDERPATH"].ToString().Remove(0, 1) + "/" + filename);
                    CloudBlockBlob blob = container.GetBlockBlobReference("test");
                    LogInfo.RegisterLogInfo("Upload filename  : " + path, "Azure_Upload", "MonitorBusinessLogic", 1);
                    //for (int i = 0; i < metadata.Rows.Count; i++)
                    //{
                    //    if (Convert.ToString(metadata.Rows[i]["TargetPropName"]) != "")
                    //    {
                    //        try
                    //        {
                    //            if (Convert.ToString(row[Convert.ToString(metadata.Rows[i]["TargetPropDataType"])]) != "")
                    //            {
                    //                blob.Metadata.Add(Convert.ToString(metadata.Rows[i]["TargetPropName"]), Convert.ToString(row[Convert.ToString(metadata.Rows[i]["TargetPropDataType"])]));
                    //                //doc.Properties[Convert.ToString(dtMetaData.Rows[i]["TargetPropName"])] = Convert.ToString(dRow[Convert.ToString(dtMetaData.Rows[i]["SorcePropName"])]);
                    //            }
                    //            else
                    //            {
                    //                blob.Metadata.Add(Convert.ToString(metadata.Rows[i]["TargetPropName"]), "NULL");
                    //            }
                    //        }
                    //        catch (Exception ex)
                    //        {

                    //            LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
                    //            LogInfo.RegisterLogInfo("Error:" + ex.StackTrace.ToString(), "CreateDocument", "MonitorBusinessLogic", 1);
                    //        }
                    //    }
                    //}
                    using (var stream = System.IO.File.OpenRead(row["FilePath"].ToString()))
                    {
                        blob.UploadFromStream(stream, stream.Length, null, null);

                    }
                    if (Convert.ToString(ConfigurationSettings.AppSettings["AccessTier"]) == "Hot")
                    {
                        blob.SetStandardBlobTier(StandardBlobTier.Hot);
                    }
                    else if (Convert.ToString(ConfigurationSettings.AppSettings["AccessTier"]) == "Cool")
                    {
                        blob.SetStandardBlobTier(StandardBlobTier.Cool);
                    }
                    else if (Convert.ToString(ConfigurationSettings.AppSettings["AccessTier"]) == "Archive")
                    {
                        blob.SetStandardBlobTier(StandardBlobTier.Archive);
                    }
                    if (objMonitorBusinessObjects.CheckSumValue == true)
                    {
                        string downloadpath = Convert.ToString(ConfigurationSettings.AppSettings["CheckSumPath"]) + "\\" + filename;
                        LogInfo.RegisterLogInfo("downloadpath   : " + downloadpath, "Azure_Upload", "MonitorBusinessLogic", 1);
                        using (var outputStream = File.Open(downloadpath, FileMode.Create))
                        {
                            blob.DownloadToStream(outputStream, null, null);
                        }
                    }
                    string bloburl = blob.Uri.ToString();
                    LogInfo.RegisterLogInfo("AzureTblName   : " + Convert.ToString(ConfigurationSettings.AppSettings["MetadataTableName"]), "Azure_Upload", "MonitorBusinessLogic", 1);

                    //if (Convert.ToBoolean(ConfigurationSettings.AppSettings["MetadataInsert"]))
                    //{
                    //    SqlConnection con = new SqlConnection(constring);
                    //    con.Open();
                    //    string strSQL = "";
                    //    string strColumns = " (  ";
                    //    string strValues = " VALUES (   ";

                    //    strSQL = "INSERT INTO " + Convert.ToString(ConfigurationSettings.AppSettings["MetadataTableName"]) + " ";

                    //    for (int iCount = 0; iCount < metadata.Rows.Count; iCount++)
                    //    {
                    //        if (iCount == 0)
                    //        {
                    //            string strColumnName = Convert.ToString(metadata.Rows[iCount]["TargetPropName"]);
                    //            string strIndexValue = "";

                    //            try
                    //            {

                    //                if (row[Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"])] != null)
                    //                    strIndexValue = Convert.ToString(row[Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"])]);
                    //            }
                    //            catch (Exception)
                    //            {
                    //            }
                    //            if(strColumnName=="blobpath")
                    //            {
                    //                strIndexValue = bloburl;
                    //            }
                    //            string strType = Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"]).ToUpper();
                    //            strColumns += strColumnName;

                    //            switch (strType)
                    //            {
                    //                case "STRING":
                    //                    if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                        strValues += (" '" + strIndexValue + "' ");
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                case "DATE":
                    //                    {
                    //                        if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                            strValues += (" '" + strIndexValue + "' ");
                    //                        else
                    //                            strValues += ("NULL");
                    //                    }
                    //                    break;
                    //                case "INTEGER":
                    //                    if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                        strValues += (" " + strIndexValue.Replace(',', '.') + " ");
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                case "BOOLEAN":
                    //                    if (strIndexValue != "NULL" && strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                    {
                    //                        bool bValue = Convert.ToBoolean(strIndexValue);
                    //                        strIndexValue = Convert.ToString(bValue);
                    //                        strValues += (" " + strIndexValue + " ");
                    //                    }
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                default:
                    //                    strValues += (" " + strIndexValue + " ");
                    //                    break;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            string strColumnName = Convert.ToString(metadata.Rows[iCount]["TargetPropName"]);
                    //            string strIndexValue = "";

                    //            try
                    //            {
                    //                if (row[Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"])] != null)
                    //                    strIndexValue = Convert.ToString(row[Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"])]);
                    //            }
                    //            catch (Exception)
                    //            {
                    //            }
                    //            if (strColumnName == "blobpath")
                    //            {
                    //                strIndexValue = bloburl;
                    //            }
                    //            string strType = Convert.ToString(metadata.Rows[iCount]["TargetPropDataType"]).ToUpper();
                    //            strColumns += ", ";
                    //            strValues += ", ";
                    //            strColumns += strColumnName;

                    //            switch (strType)
                    //            {
                    //                case "STRING":
                    //                    if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                        strValues += (" '" + strIndexValue + "' ");
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                case "DATE":
                    //                    {
                    //                        if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                            strValues += (" '" + strIndexValue + "' ");
                    //                        else
                    //                            strValues += ("NULL");
                    //                    }
                    //                    break;
                    //                case "INTEGER":
                    //                    if (strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                        strValues += (" " + strIndexValue.Replace(',', '.') + " ");
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                case "BOOLEAN":
                    //                    if (strIndexValue != "NULL" && strIndexValue != null && !strIndexValue.Trim().Equals(""))
                    //                    {
                    //                        bool bValue = Convert.ToBoolean(strIndexValue);
                    //                        strIndexValue = Convert.ToString(bValue);
                    //                        strValues += (" " + strIndexValue + " ");
                    //                    }
                    //                    else
                    //                        strValues += ("NULL");
                    //                    break;
                    //                default:
                    //                    strValues += (" " + strIndexValue + " ");
                    //                    break;
                    //            }
                    //        }
                    //    }
                    //    strColumns += " ) ";
                    //    strValues += " ) ";
                    //    strSQL += (strColumns + strValues);

                    //    LogInfo.RegisterLogInfo("strSQL   : " + strSQL, "Azure_Upload", "MonitorBusinessLogic", 1);
                    //    //String query = "INSERT INTO dbo.agreementtbl (Account_Number,Document_Class,Completion_Date) VALUES (" + 100001 + ",'Agreement','3/26/2021');";
                    //    SqlCommand cmd = new SqlCommand(strSQL, con);
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    uploadDocument = true;
                    UpdateStatus(constring, "Migrated", Convert.ToString(row["DOCUMENTID"]), "", DocumentClass, FromDate, ToDate, bloburl, "", "", "", "", "");
                    return uploadDocument;
                }
                else
                {
                    LogInfo.RegisterLogInfo("AzureSqlConnection Failed", "Azure_Upload", "MonitorBusinessLogic", 1);
                    UpdateStatus(constring, "Failed", Convert.ToString(row["DOCUMENTID"]), "AzureSqlConnection Failed", DocumentClass, FromDate, ToDate, "", "", "", "", "", "");
                    return uploadDocument;
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "Azure_Upload", "MonitorBusinessLogic", 1);
                LogInfo.RegisterLogInfo("Error:" + ex.StackTrace, "Azure_Upload", "MonitorBusinessLogic", 1);
                UpdateStatus(constring, "Failed", Convert.ToString(row["DOCUMENTID"]), ex.Message, DocumentClass, FromDate, ToDate, "", "", "", "", "", "");
                return uploadDocument;
            }

        }


        public List<string> WriteContentElementToFile(IDocument doc, String path, string docid)
        {
            List<string> st = new List<string>();
            try
            {
                if (doc.ContentElements.Count > 0)
                {
                    IContentElementList elements = doc.ContentElements;
                    for (int i = 0; i < doc.ContentElements.Count; i++)
                    {
                        IContentTransfer element = (IContentTransfer)elements[i];
                        string exts = Path.GetExtension(Path.Combine(path, element.RetrievalName));
                        string filename = Path.Combine(path, doc.Properties["ID"].ToString().Trim('{', '}') + exts);
                        Stream stream1 = element.AccessContentStream();
                        double size = writeContent(stream1, filename);
                        st.Add(filename);
                        LogInfo.RegisterLogInfo("Mime Type : " + element.ContentType, "WriteContentElementToFile", "", 1);
                    }
                }
                else
                {
                    st = WriteContentToFile(doc, path);
                }
                return st;
            }
            catch (Exception ex)
            {
                st.Clear();
                return null;
            }
        }
        //public bool CreateDocument(string classID, DataTable dtMetaData, DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects, string DOCUMENTID)
        //{
        //    MonitorBusinessObjects.docSearchID = "";
        //    bool CreateDocument = false;
        //    string guid = DOCUMENTID;
        //    if (objMonitorBusinessObjects.P8_DOC_IDFlagValue == true)
        //    {
        //        guid = dRow["P8_DOC_ID"].ToString();
        //    }
        //    try
        //    {
        //        IDocument SourceFEMDoc = null;
        //        if (fnLogonold(objMonitorBusinessObjects.MtomUrl, objMonitorBusinessObjects.FemUserName, objMonitorBusinessObjects.FemPassword, objMonitorBusinessObjects.ObjectStore))
        //        {
        //            LogInfo.RegisterLogInfo("Source FileNet Connection Success", "CreateDocument", "MonitorBusinessLogic", 1);

        //            if (guid.Contains("-"))
        //            {
        //                LogInfo.RegisterLogInfo("Fetching Document Object From Source FileNet for " + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                SourceFEMDoc = Factory.Document.FetchInstance(FileNetController.OLDISTOP8objCEOS, guid, null);
        //                LogInfo.RegisterLogInfo("Fetched Document Object From Source FileNet for " + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //            }
        //            else
        //            {
        //                guid = "";
        //                LogInfo.RegisterLogInfo("Checking Guid in Source FileNet for" + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                string str_sql = ConfigurationSettings.AppSettings["P8SearchQuery"].ToString().Replace("@@", Convert.ToString(DOCUMENTID));
        //                SearchScope mySearch = new SearchScope(FileNetController.OLDISTOP8objCEOS);
        //                SearchSQL sqlObject = new SearchSQL(str_sql);
        //                IRepositoryRowSet rowSet = mySearch.FetchRows(sqlObject, null, null, true);
        //                if (rowSet.IsEmpty() == false)
        //                {
        //                    foreach (IRepositoryRow rr in rowSet)
        //                    {
        //                        guid = rr.Properties["Id"].ToString();
        //                        LogInfo.RegisterLogInfo("Guid Found in Source FileNet for" + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                    }
        //                }
        //                if (guid != "")
        //                {
        //                    LogInfo.RegisterLogInfo("Fetching Document Object From Source FileNet for " + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                    SourceFEMDoc = Factory.Document.FetchInstance(FileNetController.OLDISTOP8objCEOS, guid, null);
        //                    LogInfo.RegisterLogInfo("Fetched Document Object From Source FileNet for " + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                }
        //            }
        //            if (SourceFEMDoc != null)
        //            {
        //                if (true)
        //                {

        //                    LogInfo.RegisterLogInfo("Create PropertyFilter for annotations", "CreateDocument", "MonitorBusinessLogic", 1);

        //                    // Create PropertyFilter for annotations.
        //                    PropertyFilter pf = new PropertyFilter();
        //                    pf.AddIncludeProperty(new FilterElement(null, null, null, PropertyNames.ANNOTATIONS, null));

        //                    // Get document.
        //                    IDocument docAnnotations = Factory.Document.FetchInstance(FileNetController.OLDISTOP8objCEOS, guid, pf);
        //                    // Get IAnnotationSet from document.
        //                    // Iterate IAnnotationSet and print property values of each annotation.
        //                    IAnnotationSet annSet = docAnnotations.Annotations;
        //                    System.Collections.IEnumerator annSetIter = annSet.GetEnumerator();
        //                    IAnnotation annObject = null;

        //                    LogInfo.RegisterLogInfo("Before checksum", "CreateDocument", "MonitorBusinessLogic", 1);

        //                    IContentElementList Checksumelements = SourceFEMDoc.ContentElements;

        //                    LogInfo.RegisterLogInfo(SourceFEMDoc.ContentElements.Count.ToString(), "CreateDocument", "MonitorBusinessLogic", 1);

        //                    for (int i = 0; i < SourceFEMDoc.ContentElements.Count; i++)
        //                    {
        //                        IContentTransfer Checksumelement = (IContentTransfer)Checksumelements[i];
        //                        Stream stream = Checksumelement.AccessContentStream();
        //                        if (objMonitorBusinessObjects.CheckSumValue == true)
        //                        {
        //                        using (var md5 = MD5.Create())
        //                        {
        //                            MonitorBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
        //                            LogInfo.RegisterLogInfo("Stream Assigned", "CreateDocument", "MonitorBusinessLogic", 1);
        //                        }

        //                            //objMonitorDataAccess.UPdateChecksumbefore(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksubefore, Convert.ToString(dRow["DOCUMENTID"]), Checksumelement.RetrievalName);
        //                            objMonitorDataAccess.UPdateChecksumbeforeSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksubefore, Convert.ToString(dRow["DOCUMENTID"]), Checksumelement.RetrievalName);
        //                            LogInfo.RegisterLogInfo("CheckSum before inserted successfully", "CreateDocument", "MonitorBusinessLogic", 1);
        //                        }
        //                    }
        //                    if (fnLogon(objMonitorBusinessObjects.MtomUrl2, objMonitorBusinessObjects.FemUserName2, objMonitorBusinessObjects.FemPassword2, objMonitorBusinessObjects.ObjectStore2))
        //                    {
        //                        LogInfo.RegisterLogInfo("Destination FileNet Connection Success", "CreateDocument", "MonitorBusinessLogic", 1);
        //                        IContentElementList elements = SourceFEMDoc.ContentElements;
        //                        for (int i = 0; i < SourceFEMDoc.ContentElements.Count; i++)
        //                        {
        //                            IContentTransfer element = (IContentTransfer)elements[i];
        //                            Stream stream1 = element.AccessContentStream();
        //                            // bool UploadImageToFn = false;
        //                            //creating object to IContentElementList
        //                            IContentElementList docContents;
        //                            //Creating CreateList for DocContents
        //                            docContents = Factory.ContentElement.CreateList();
        //                            //creating IContentTransfer Object
        //                            IContentTransfer doc;
        //                            //Crating instance to ContentTransefer Object
        //                            doc = Factory.ContentTransfer.CreateInstance();
        //                            //reading input file Using Stream Reader
        //                            doc.SetCaptureSource(stream1);
        //                            //assigning MimeType
        //                            doc.ContentType = element.ContentType;
        //                            doc.RetrievalName = element.RetrievalName;
        //                            docContents.Add(doc);
        //                            if (fnLogon(objMonitorBusinessObjects.MtomUrl2, objMonitorBusinessObjects.FemUserName2, objMonitorBusinessObjects.FemPassword2, objMonitorBusinessObjects.ObjectStore2))
        //                            {
        //                                LogInfo.RegisterLogInfo("Destination FileNet Connection Success", "CreateDocument", "MonitorBusinessLogic", 1);

        //                                if (SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Workover" || SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Completion" || SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Drilling")
        //                                {
        //                                    classID = ConfigurationSettings.AppSettings["OperationsIERClass"].ToString();
        //                                }
        //                                else if (SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Regulatory" || SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Legal")
        //                                {
        //                                    classID = ConfigurationSettings.AppSettings["RegulatoryIERClass"].ToString();
        //                                }
        //                                else if (SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "FormationEvaluation" || SourceFEMDoc.Properties[objMonitorBusinessObjects.Category].ToString() == "Production")
        //                                {
        //                                    classID = ConfigurationSettings.AppSettings["FormationEvaluationIERClass"].ToString();
        //                                }
        //                                IDocument docObj = Factory.Document.CreateInstance(FileNetController.ISTOP8objCEOS, classID, new Id(guid));
        //                                docObj.ContentElements = docContents;
        //                                for (int j = 0; j < dtMetaData.Rows.Count; j++)
        //                                {
        //                                    // Fem Prop name should not be empty which means it should be mapped 
        //                                    //in template designer screen
        //                                    if (Convert.ToString(dtMetaData.Rows[j]["TargetPropName"]) != "")
        //                                    {
        //                                        LogInfo.RegisterLogInfo("Getting Property Value for :  " + Convert.ToString(dtMetaData.Rows[j]["TargetPropName"]), "CreateDocument : BOOLEAN", "MonitorBusinessLogic", 1);

        //                                        if (SourceFEMDoc.Properties[Convert.ToString(dtMetaData.Rows[j]["SrcFEMSYMBName"])] != null && SourceFEMDoc.Properties[Convert.ToString(dtMetaData.Rows[j]["SrcFEMSYMBName"])] != "")
        //                                        {
        //                                            docObj.Properties[Convert.ToString(dtMetaData.Rows[j]["TargetPropName"])] = SourceFEMDoc.Properties[Convert.ToString(dtMetaData.Rows[j]["SrcFEMSYMBName"])];
        //                                            LogInfo.RegisterLogInfo("property assigning for " + Convert.ToString(dtMetaData.Rows[j]["TargetPropName"]), "CreateDocument", "MonitorBusinessLogic", 1);
        //                                        }
        //                                        else
        //                                        {
        //                                            if (Convert.ToString(dtMetaData.Rows[j]["TargetPropName"]) == "DocumentTitle")
        //                                            {
        //                                                LogInfo.RegisterLogInfo("Document Title is Null, Setting Doc Id as Document Title", "CreateDocument", "MonitorBusinessLogic", 1);
        //                                                docObj.Properties[Convert.ToString(dtMetaData.Rows[j]["TargetPropName"])] = DOCUMENTID.ToString();
        //                                                LogInfo.RegisterLogInfo("Setting Doc Id as Document Title completed " + DOCUMENTID.ToString(), "CreateDocument", "MonitorBusinessLogic", 1);
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                                docObj.Checkin(AutoClassify.DO_NOT_AUTO_CLASSIFY, CheckinType.MAJOR_VERSION);
        //                                // Creating the document in the CE
        //                                docObj.Save(RefreshMode.REFRESH);
        //                                MonitorBusinessObjects.docSearchID = Convert.ToString(docObj.Id);
        //                                LogInfo.RegisterLogInfo("Document Commited Successfully - Object ID :" + Convert.ToString(dRow["DOCUMENTID"]), "CreateDocument", "MonitorBusinessLogic", 1);
        //                                //Add code for folder filling
        //                                while (annSetIter.MoveNext())
        //                                {
        //                                    annObject = (IAnnotation)annSetIter.Current;
        //                                    if (annObject.ContentElements.Count > 0)
        //                                    {
        //                                        // Create property filter for document's content elements, 
        //                                        // which are needed to get element sequence numbers that identify elements.
        //                                        PropertyFilter pf1 = new PropertyFilter();
        //                                        pf1.AddIncludeProperty(new FilterElement(null, null, null, PropertyNames.CONTENT_ELEMENTS, null));

        //                                        // Fetch Document object.
        //                                        IDocument doc1 = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, guid, pf1);

        //                                        // Get element sequence number of 1st content element of the document.
        //                                        IContentElementList docContentList = doc1.ContentElements;
        //                                        int elementSequenceNumber = (int)((IContentElement)docContentList[0]).ElementSequenceNumber;

        //                                        // Create the annotation.
        //                                        IAnnotation annObject1 = Factory.Annotation.CreateInstance(FileNetController.ISTOP8objCEOS, "Annotation");

        //                                        //Set the Document object to which the annotation applies on the annotation.
        //                                        annObject1.AnnotatedObject = doc1;

        //                                        // Specify the document's ContentElement to which the annotation applies.
        //                                        // The ContentElement is identified by its element sequence number.
        //                                        annObject1.AnnotatedContentElement = elementSequenceNumber;

        //                                        // Set annotation's DescriptiveText property.
        //                                        annObject1.DescriptiveText = annObject.DescriptiveText;

        //                                        int seq = int.Parse(annObject.AnnotatedContentElement.ToString());

        //                                        // Create ContentTransfer and ContentElementList objects for the annotation.

        //                                        IContentTransfer ctObject = Factory.ContentTransfer.CreateInstance();
        //                                        IContentElementList annContentList = Factory.ContentTransfer.CreateList();
        //                                        ctObject.SetCaptureSource(annObject.AccessContentStream(seq));

        //                                        // Add ContentTransfer object to list and set the list on the annotation.
        //                                        annContentList.Add(ctObject);
        //                                        annObject1.ContentElements = annContentList;
        //                                        annObject1.Save(RefreshMode.REFRESH);
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    LogInfo.RegisterLogInfo("Document Class Name Missmatch" + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                    string messgae = "Document Class Name Missmatch, Src Doc Class is " + SourceFEMDoc.ClassDescription.SymbolicName.ToString();
        //                    //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                    UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                    return CreateDocument;
        //                }
        //            }
        //            else
        //            {
        //                LogInfo.RegisterLogInfo("Guid Not Found in Source FileNet for" + Convert.ToString(dRow["DOCUMENTID"]) + " : " + guid, "CreateDocument", "MonitorBusinessLogic", 1);
        //                string messgae = "GUID Not found in Source FileNet for " + Convert.ToString(dRow["DOCUMENTID"]);
        //                //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                return CreateDocument;
        //            }
        //        }
        //        if (MonitorBusinessObjects.docSearchID != "")
        //        {
        //            return CreateDocument = true;
        //        }
        //        else
        //        {
        //            return CreateDocument = false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.Message.Length > 999)
        //        {
        //            LogInfo.RegisterLogInfo("Error:" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
        //            LogInfo.RegisterLogInfo("Error:" + ex.StackTrace, "CreateDocument", "MonitorBusinessLogic", 1);
        //            string messgae = ex.Message.Substring(0, 950);
        //            if (messgae.Contains("The update or insert failed due to an attempt to create a duplicate value in a unique index"))
        //            {
        //                MonitorBusinessObjects.docSearchID = guid;
        //               // UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae + "uploading document to P8 Process Failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae + "uploading document to P8 Process Failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //            }
        //            else
        //            {
        //                //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae + "uploading document to P8 Process Failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //                UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), messgae + "uploading document to P8 Process Failed", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //            }
        //            return CreateDocument;
        //        }
        //        else
        //        {
        //            LogInfo.RegisterLogInfo("Error:" + ex.Message, "CreateDocument", "MonitorBusinessLogic", 1);
        //            LogInfo.RegisterLogInfo("Error:" + ex.StackTrace, "CreateDocument", "MonitorBusinessLogic", 1);
        //            //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //            UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
        //            return CreateDocument;
        //        }
        //    }
        //}
        ////download file to local folder
        //public List<string> WriteContentElementToFile(IDocument doc, String path)
        //{
        //    List<string> st = new List<string>();
        //    try
        //    {
        //        if (doc.ContentElements.Count > 0)
        //        {
        //            IContentElementList elements = doc.ContentElements;
        //            for (int i = 0; i < doc.ContentElements.Count; i++)
        //            {
        //                IContentTransfer element = (IContentTransfer)elements[i];
        //                string filename = Path.Combine(path, element.RetrievalName);
        //                Stream stream1 = element.AccessContentStream();
        //                double size = writeContent(stream1, filename);
        //                st.Add(filename);
        //                LogInfo.RegisterLogInfo("Mime Type : " + element.ContentType, "WriteContentElementToFile", "", 1);
        //            }
        //        }
        //        else
        //        {
        //            st = WriteContentToFile(doc, path);
        //        }
        //        return st;
        //    }
        //    catch (Exception ex)
        //    {
        //        st.Clear();
        //        return null;
        //    }
        //}

        public List<string> WriteContentToFile(IDocument doc, String path)
        {
            try
            {
                List<string> st = new List<string>();
                String fileName = "";
                fileName = doc.Name + "." + "tif";
                String file = Path.Combine(path, fileName);

                FileStream fs = new FileStream(file, FileMode.CreateNew);
                BinaryWriter bw = new BinaryWriter(fs);
                Stream s = doc.AccessContentStream(0);
                byte[] data = new byte[s.Length];
                s.Read(data, 0, data.Length);
                bw.Write(data);
                st.Add(file);
                try
                {
                    s.Close();
                    bw.Close();
                    fs.Close();
                }
                catch (Exception ex)
                {
                    st.Clear();
                }
                return st;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        //newly added code
        public static IReferentialContainmentRelationship FileContainable(IObjectStore os, IContainable c, String folder)
        {
            IFolder f = Factory.Folder.FetchInstance(os, folder, null);
            IReferentialContainmentRelationship rcr = null;
            if (c is IDocument)
                rcr = f.File((IDocument)c, AutoUniqueName.AUTO_UNIQUE, ((IDocument)c).Name, DefineSecurityParentage.DO_NOT_DEFINE_SECURITY_PARENTAGE);
            else
                rcr = f.File((ICustomObject)c, AutoUniqueName.AUTO_UNIQUE, ((ICustomObject)c).Name, DefineSecurityParentage.DO_NOT_DEFINE_SECURITY_PARENTAGE);
            return rcr;
        }

        /// <summary>
        /// Find File Types
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <summary>
        /// Find File Types
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string FindFileType(string fileName)
        {
            try
            {

                FileInfo CurFInfo = new FileInfo(fileName);
                if (CurFInfo.Extension.ToUpper() == ".PDF")
                {
                    return "application/pdf";
                }
                else if (CurFInfo.Extension.ToUpper() == ".DOC" || CurFInfo.Extension.ToUpper() == ".DOCX")
                {
                    return "application/msword";
                }
                else if (CurFInfo.Extension.ToUpper() == ".XLS" || CurFInfo.Extension.ToUpper() == ".XLSX")
                {
                    return "application/vnd.ms-excel";
                }
                else if (CurFInfo.Extension.ToUpper() == ".TIF" || CurFInfo.Extension.ToUpper() == ".TIFF")
                {
                    return "image/tiff";
                }
                else if (CurFInfo.Extension.ToUpper() == ".PPT" || CurFInfo.Extension.ToUpper() == ".PPTX" || CurFInfo.Extension.ToUpper() == ".PPS" || CurFInfo.Extension.ToUpper() == ".PPSX")
                {
                    return "application/vnd.ms-powerpoint";
                }
                else if (CurFInfo.Extension.ToUpper() == ".MSG")
                {
                    return "application/vnd.ms-outlook";
                }
                else if (CurFInfo.Extension.ToUpper() == ".TXT" || CurFInfo.Extension.ToUpper() == ".RPT" || CurFInfo.Extension.ToUpper() == ".AFI" || CurFInfo.Extension.ToUpper() == ".RPF" || CurFInfo.Extension.ToUpper() == ".RTF")
                {
                    return "text/plain";
                }
                else if (CurFInfo.Extension.ToUpper() == ".HTML" || CurFInfo.Extension.ToUpper() == ".HTM")
                {
                    return "text/html";
                }
                else if (CurFInfo.Extension.ToUpper() == ".JPG" || CurFInfo.Extension.ToUpper() == ".JPEG")
                {
                    return "image/jpeg";
                }
                else if (CurFInfo.Extension.ToUpper() == ".BMP")
                {
                    return "image/bmp";
                }
                else if (CurFInfo.Extension.ToUpper() == ".XML")
                {
                    return "text/xml";
                }
                else if (CurFInfo.Extension.ToUpper() == ".GIF")
                {
                    return "image/gif";
                }
                else if (CurFInfo.Extension.ToUpper() == ".PS")
                {
                    return "application/postscript";
                }


                return GetMimeType(fileName);
            }
            catch (Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FindFileType", "MonitorBusinessLogic", 1);
                return null;
            }
        }
        /// <summary>
        /// Get MimeType
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>

        public static string GetMimeType(string fileName)
        {
            string mimeType = "";
            string sExt;
            try
            {
                sExt = Path.GetExtension(fileName).ToLower();
                RegistryKey regkey = Registry.ClassesRoot.OpenSubKey(sExt);
                if ((regkey != null) && (regkey.GetValue("Content Type") != null))
                {
                    mimeType = regkey.GetValue("Content Type").ToString();
                }
            }
            catch
            {
            }
            if (mimeType == string.Empty)
            {
                return "application/octet-stream";
            }
            else
            {
                return mimeType;
            }

        }
        /// <summary>
        /// FetchResultRowSet
        /// </summary>
        /// <param name="select"></param>
        /// <param name="from"></param>
        /// <param name="where"></param>
        /// <param name="os"></param>
        /// <param name="rows"></param>
        /// <returns></returns>
        public static IRepositoryRowSet FetchResultRowSet(String select, String from, String where, IObjectStore os, int rows)
        {
            try
            {
                SearchSQL sq = new SearchSQL();
                SearchScope ss = new SearchScope(os);
                sq.SetSelectList(select);
                sq.SetFromClauseInitialValue(from, null, false);
                if (!(where.Equals("")))
                    sq.SetWhereClause(where);
                if (!(rows == 0))

                    sq.SetMaxRecords(rows);
                IRepositoryRowSet rrs = ss.FetchRows(sq, null, null, null);

                return rrs;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateContentElementList", "MonitorBusinessLogic", 1);
                return null;
                // throw;
            }
        }
        /// <summary>
        /// GetRowPropertiesNameandValues
        /// </summary>
        /// <param name="ie"></param>
        /// <returns></returns>
        public static DataTable GetRowPropertiesNameandValues(IEnumerator ie)
        {
            try
            {
                DataTable dt = new DataTable();
                List<string> lst = new List<string>();//,"DateCreated"

                lst.Add("ID");
                //  lst.Add("DDID");

                ArrayList names = new ArrayList();
                ArrayList value = new ArrayList();
                bool firstTime = true;

                // loop for many rows
                while (ie.MoveNext())
                {
                    IRepositoryRow rr = (IRepositoryRow)ie.Current;
                    IProperties prop = rr.Properties;
                    IEnumerator ie1 = prop.GetEnumerator();
                    while (ie1.MoveNext())
                    {

                        IProperty p = (IProperty)ie1.Current;

                        String name = p.GetPropertyName().ToUpper();

                        if (lst.Contains(name))
                        {
                            if (firstTime)
                            {
                                // create Columns
                                DataColumn col = new DataColumn(Convert.ToString(name));
                                col.DataType = typeof(string);
                                dt.Columns.Add(col);
                                names.Add(name);
                            }

                            value.Add(p.GetObjectValue());
                        }

                    }

                    firstTime = false;
                    // create rows data
                    row = dt.NewRow();
                    for (int i = 0; i < value.Count; i++)
                    {
                        row[i] = value[i];
                    }
                    dt.Rows.Add(row);
                    value.Clear();
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {

                        string a = dt.Rows[i][j] + ",";
                    }
                    // sqlcommd
                }
                return dt;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetRowPropertiesNameandValues", "MonitorBusinessLogic", 1);
                return null;
                // throw;
            }

        }
        /// <summary>
        /// Converting string to Hex
        /// </summary>
        /// <param name="asciiString"></param>
        /// <returns></returns>
        public static string ConvertStringToHex(string asciiString)
        {
            try
            {
                StringBuilder sbString = new StringBuilder();

                foreach (char c in asciiString)
                {
                    int tmp = c;
                    sbString.Append("00" + String.Format("{0:x2}", (uint)System.Convert.ToUInt32(tmp.ToString())));
                }
                return Convert.ToString(sbString).ToUpper();
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "ConvertStringToHex", "MonitorBusinessLogic", 1);
                return "";

            }

        }
        /// <summary>
        /// CreateContentElementList
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
       // public static IContentElementList CreateContentElementList(List<string> fpath, string Mtype)
        public static IContentElementList CreateContentElementList(string fpath, string Mtype)
        {
            try
            {
                IContentElementList cel = null;

                cel = Factory.ContentElement.CreateList();

                //foreach (string item in fpath)
                //{
                    IContentTransfer ct = CreateContentTransfer(fpath, Mtype);

                    cel.Add(ct);
                //}

                //  cel.Add(ct1);
                return cel;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateContentElementList", "MonitorBusinessLogic", 1);
                return null;
                //throw;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        //public static string ExtractExtension(string guid)
        //{
        //    FileNetController objFileNetController = new FileNetController();
        //    //-------------------------------------------------
        //    // newly added Code for File Extension 
        //    //Begin
        //    string filename = "";
        //    if (objFileNetController.fnLogonOld(Convert.ToString(ConfigurationSettings.AppSettings["OLDMTOMURL"]), Convert.ToString(ConfigurationSettings.AppSettings["OLDUNAME"]), Convert.ToString(ConfigurationSettings.AppSettings["OLDPSWD"]), Convert.ToString(ConfigurationSettings.AppSettings["OLDOBJSTORE"])))
        //    {

        //        try
        //        {

        //            IDocument doc2 = Factory.Document.FetchInstance(FileNetController.OLDISTOP8objCEOS, guid, null);
        //            IContentElementList elements = doc2.ContentElements;
        //            for (int i = 0; i < doc2.ContentElements.Count; i++)
        //            {
        //                IContentTransfer element = (IContentTransfer)elements[i];
        //                filename = element.RetrievalName.ToString();

        //            }
        //           // doc2 = null;
        //        }
        //        catch (Exception ex)
        //        {

        //            LogInfo.RegisterLogInfo("Document extension Retrival from FileNet Failed" + ex.Message, "ExtractExtension", "MonitorBusinessLogic", 1);
        //            return null;
        //        }

        //    }

        //    return Path.GetExtension(filename);
        //    // End
        //    //------------------------------------------------//
        //}

        /// <summary>
        /// CreateContentTransfer
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static IContentTransfer CreateContentTransfer(string filePath, string mtype)
        {
            try
            {
                IContentTransfer ct = null;

                byte[] contentBytes = ReadContentFromFile(filePath);
                if (contentBytes != null)
                {
                    ct = Factory.ContentTransfer.CreateInstance();
                    Stream s = new MemoryStream(contentBytes);
                    ct.SetCaptureSource(s);
                    if (mtype == "")
                    {
                        ct.ContentType = FindFileType(filePath);
                    }
                    else
                    {
                        ct.ContentType = mtype;
                    }

                    //    ct.ContentType = FindFileType(filePath);  //GetMimeType(Path.GetFileName(filePath));
                    ct.RetrievalName = Path.GetFileName(filePath);
                }

                return ct;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "CreateContentTransfer", "MonitorBusinessLogic", 1);
                return null;
                //throw;
            }

        }
        /// <summary>
        /// ReadContentFromFile
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static byte[] ReadContentFromFile(string filePath)
        {
            try
            {
                return File.ReadAllBytes(filePath);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetDirectoryName", "MonitorBusinessLogic", 1);
                return null;
                //throw;
            }


        }
        /// <summary>
        /// FEM Login
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="username"></param>
        /// <param name="pwd"></param>
        /// <param name="osname"></param>
        /// <returns></returns>
        public bool fnLogon(string uri, string username, string pwd, string osname)
        {
            return objFileNetController.fnLogon(uri, username, pwd, osname);
        }

        public bool fnLogonold(string uri, string username, string pwd, string osname)
        {
            return objFileNetController.fnLogonOld(uri, username, pwd, osname);
        }

        private string GenerateMetadataPdf(DataTable dtMetaData, DataRow dRow, string docId)
        {
            string filePath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), docId + ".pdf");
            
            var tableDataList = new System.Collections.Generic.List<string[]>();
            tableDataList.Add(new[] { "Property Name", "Property Value" });

            for (int i = 0; i < dtMetaData.Rows.Count; i++)
            {
                string propName = Convert.ToString(dtMetaData.Rows[i]["TargetPropName"]);
                string propVal = "";
                try
                {
                    string sourcePropName = Convert.ToString(dtMetaData.Rows[i]["SorcePropName"]);
                    if (dRow.Table.Columns.Contains(sourcePropName) && dRow[sourcePropName] != DBNull.Value)
                    {
                        propVal = Convert.ToString(dRow[sourcePropName]);
                    }
                }
                catch { }

                tableDataList.Add(new[] { propName, propVal });
            }

            string[][] tableData = tableDataList.ToArray();

            const int startX = 50;
            const int startY = 750;
            const int bottomMargin = 50;
            const int fontSize = 12;
            const int lineHeight = 15;
            const int leftPadding = 10;
            const int charWidth = 5;

            int[] colWidths = { 180, 300 };

            const string BeginText = "BT\n";
            const string EndText = "ET\n";
            string SetFont = string.Format("/F1 {0} Tf\n", fontSize);
            const string MoveTextFmt = "1 0 0 1 {0} {1} Tm\n";
            const string ShowTextFmt = "({0}) Tj\n";

            var pageContents = new System.Collections.Generic.List<string>();
            var currentPage = new System.Text.StringBuilder();
            int y = startY;
            int pageCount = 0;

            foreach (var row in tableData)
            {
                var wrappedRow = new System.Collections.Generic.List<System.Collections.Generic.List<string>>();
                for (int col = 0; col < row.Length; col++)
                {
                    string cell = row[col] ?? "";
                    cell = cell.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
                    
                    int maxChars = (colWidths[col] - leftPadding * 7) / charWidth;
                    if (maxChars <= 0) maxChars = 1;
                    
                    var lines = new System.Collections.Generic.List<string>();
                    for (int i = 0; i < cell.Length; i += maxChars)
                    {
                        int len = Math.Min(maxChars, cell.Length - i);
                        lines.Add(cell.Substring(i, len));
                    }
                    if (lines.Count == 0) lines.Add("");
                    wrappedRow.Add(lines);
                }

                int rowLines = 0;
                foreach (var c in wrappedRow) { if (c.Count > rowLines) rowLines = c.Count; }
                int rowHeight = rowLines * lineHeight;

                if (y - rowHeight < bottomMargin)
                {
                    pageContents.Add(currentPage.ToString());
                    currentPage.Clear();
                    y = startY;
                    pageCount++;
                }

                int x = startX;
                for (int col = 0; col < wrappedRow.Count; col++)
                {
                    int cellWidth = colWidths[col];

                    currentPage.AppendFormat("{0} {1} {2} {3} re S\n", x, y - rowHeight, cellWidth, rowHeight);

                    for (int line = 0; line < wrappedRow[col].Count; line++)
                    {
                        int textY = y - (line + 1) * lineHeight + 3;
                        int textX = x + leftPadding;

                        currentPage.Append(BeginText);
                        currentPage.Append(SetFont);
                        currentPage.AppendFormat(MoveTextFmt, textX, textY);
                        currentPage.AppendFormat(ShowTextFmt, wrappedRow[col][line]);
                        currentPage.Append(EndText);
                    }

                    x += cellWidth;
                }

                y -= rowHeight;
            }

            pageContents.Add(currentPage.ToString());
            pageCount++;

            using (var fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
            using (var writer = new System.IO.BinaryWriter(fs, System.Text.Encoding.ASCII))
            {
                var offsets = new System.Collections.Generic.List<long>();

                Action<string> writeLine = (s) =>
                {
                    var b = System.Text.Encoding.ASCII.GetBytes(s + "\n");
                    writer.Write(b);
                };

                writeLine("%PDF-1.4");
                writeLine("%\xE2\xE3\xCF\xD3");

                offsets.Add(fs.Position);
                writeLine("1 0 obj");
                writeLine("<< /Type /Catalog /Pages 2 0 R >>");
                writeLine("endobj");

                offsets.Add(fs.Position);
                writeLine("2 0 obj");
                writer.Write(System.Text.Encoding.ASCII.GetBytes("<< /Type /Pages /Kids ["));
                for (int i = 0; i < pageCount; i++)
                {
                    int pageObjId = 3 + i * 2;
                    writer.Write(System.Text.Encoding.ASCII.GetBytes($"{pageObjId} 0 R "));
                }
                writer.Write(System.Text.Encoding.ASCII.GetBytes($"] /Count {pageCount} >>\n"));
                writeLine("endobj");

                int fontObjId = 3 + pageCount * 2;
                int objIndex = 3;
                for (int i = 0; i < pageCount; i++)
                {
                    int pageObjId = objIndex;
                    int contentObjId = objIndex + 1;

                    offsets.Add(fs.Position);
                    writeLine($"{pageObjId} 0 obj");
                    writeLine($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents {contentObjId} 0 R /Resources << /Font << /F1 {fontObjId} 0 R >> >> >>");
                    writeLine("endobj");

                    offsets.Add(fs.Position);
                    string content = pageContents[i] ?? "";
                    var contentBytes = System.Text.Encoding.ASCII.GetBytes(content);

                    writeLine($"{contentObjId} 0 obj");
                    writeLine($"<< /Length {contentBytes.Length} >>");
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("stream\n"));
                    if (contentBytes.Length > 0) writer.Write(contentBytes);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("\nendstream\n"));
                    writeLine("endobj");

                    objIndex += 2;
                }

                offsets.Add(fs.Position);
                writeLine($"{fontObjId} 0 obj");
                writeLine("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>");
                writeLine("endobj");

                long xrefPos = fs.Position;
                writeLine("xref");
                writeLine($"0 {offsets.Count + 1}");
                writeLine("0000000000 65535 f ");
                foreach (var off in offsets)
                {
                    writeLine($"{off.ToString("D10")} 00000 n ");
                }

                writeLine("trailer");
                writeLine($"<< /Size {offsets.Count + 1} /Root 1 0 R >>");
                writeLine("startxref");
                writeLine(xrefPos.ToString());
                writeLine("%%EOF");
                writer.Flush();
            }

            return filePath;
        }

    }
}
