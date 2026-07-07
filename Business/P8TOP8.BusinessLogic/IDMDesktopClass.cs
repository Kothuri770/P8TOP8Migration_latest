using System.Windows.Forms;
namespace P8TOP8.BusinessLogic
{
    using FileNet.Api.Collection;
    using FileNet.Api.Core;
    using FileNet.Api.Query;
    using FileNet.Api.Util;
    using IDMObjects;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using P8TOP8.BusinessObjects;
    using P8TOP8.DataAccess;
    using P8TOP8.Logger;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Security.Cryptography;
    using System.Text;
        using System.Xml.Linq;
    using static FileNet.Api.Core.Factory;

    public class IDMDesktopClass
    {
        public static IDMObjects.Library fnLibrary;
        #region IDMDesktopClass private variables Declaration

        private Object objMissing = System.Reflection.Missing.Value;
        private static object lockExport = new object();
        private IDMObjects.Document fnDoc;
        public IDMObjects.ObjectSet objSet;
        MonitorDataAccess objMonitorDataAccess = new MonitorDataAccess();
        // MonitorBusinessObjects objmonitorbuisnessobject = new MonitorBusinessObjects();
        //    MonitorDataAccess objMonitorDataAccess = new MonitorDataAccess();
        //  MonitorBusinessLogic objmonitorbusinesslogic = new MonitorBusinessLogic();
        //  MigrationandRemigration MR = new MigrationandRemigration();
        public List<string> checksumfiles = new List<string>();
        public List<string> ExtracedFIlePath = new List<string>();
        #endregion
        /// <summary>
        /// Document Extraction and Saving
        /// </summary>
        /// <param name="argDocid"></param>
        /// <param name="OutPath"></param>
        /// <returns></returns>
        /// 
        FileNetController objFileNetController = new FileNetController();
        public bool fnLogonold(string uri, string username, string pwd, string osname)
        {
            return objFileNetController.fnLogonOld(uri, username, pwd, osname);
        }
        public bool SaveDoc_Extract(DataRow dRow, ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        {
            lock (lockExport)
            {
                bool saveDoc = false;
                string guid = Convert.ToString(dRow["DOCUMENTID"]);
                string searchPattern = $"{guid}*";
                string classID = "";
                try
                {
                    string[] files = Directory.GetFiles(ConfigurationSettings.AppSettings["FilesFolder"].ToString(), searchPattern, SearchOption.AllDirectories);
                    if (files.Length > 0)
                    {
                        string file = files.FirstOrDefault();
                        string Ext = savemimeType(dRow[ConfigurationSettings.AppSettings["Mimetypecolumn"].ToString()].ToString());
                        string destPath = Path.Combine(ConfigurationSettings.AppSettings["ExtractPath"].ToString(), guid + Ext);
                        File.Copy(file, destPath, overwrite: true);
                        UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISImported", Convert.ToString(dRow["documentid"]), "", objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "", "", "", "", "", ConfigurationSettings.AppSettings["ExtractPath"].ToString() + "\\" + guid + Ext);
                        LogInfo.RegisterLogInfo(" Document downloaded :" + Convert.ToString(dRow["documentid"]), "SaveDoc", "IDMDesktopClass", 1);
                        saveDoc = true;
                        return saveDoc;
                    }
                    else
                    {
                        UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISFailed", Convert.ToString(dRow["documentid"]), "No Documents available for id :" + Convert.ToString(dRow["documentid"]) , objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "", "", "", "", "", "");
                        LogInfo.RegisterLogInfo("No Documents available for id :" + Convert.ToString(dRow["documentid"]) + "--" + MonitorBusinessObjects.ErrorInfo, "SaveDoc", "IDMDesktopClass", 1);
                        return saveDoc;

                    }


                }
                catch (Exception ex)
                {
                    UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISFailed", Convert.ToString(dRow["documentid"]), ex.Message , objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "", "", "", "", "","");
                    LogInfo.RegisterLogInfo("Document Failed to Extract :"+ Convert.ToString(dRow["documentid"])+"--" + MonitorBusinessObjects.ErrorInfo, "SaveDoc", "IDMDesktopClass", 1);
                    return saveDoc;
                }
               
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
        public static string savemimeType(string mimetype)
        {
            try
            {
                //FileInfo CurFInfo = new FileInfo(fileName);
                if (mimetype == "application/pdf")
                {
                    return ".pdf";
                }
                else if (mimetype == "image/tiff")
                {
                    return ".tiff";
                }
                else if (mimetype == "image/tif")
                {
                    return ".tif";
                }
                else if (mimetype == "image/bmp")
                {
                    return ".bmp";
                }
                else if (mimetype == "image/gif")
                {
                    return ".gif";
                }
                else if (mimetype == "image/jpeg")
                {
                    return ".jpeg";
                }
                else if (mimetype == "image/png")
                {
                    return ".png";
                }
                else if (mimetype == "text/plain")
                {
                    return ".txt";
                }
                else if (mimetype == "text/xml" || mimetype == "application/atom+xml")
                {
                    return ".xml";
                }
                else if (mimetype == "text/html")
                {
                    return ".html";
                }
                else if (mimetype == "text/richtext" || mimetype == "application/rtf")
                {
                    return ".rtf";
                }
                else if (mimetype == "application/msword" || mimetype == "MSWordDoc")
                {
                    return ".doc";
                }
                else if (mimetype == "application/vnd.ms-excel")
                {
                    return ".xls";
                }
                else if (mimetype == "application/vnd.ms-powerpoint")
                {
                    return ".ppt";
                }
                else if (mimetype == "application/vnd.openxmlformats-officedocument.presentationml.presentation")
                {
                    return ".pptx";
                }
                else if (mimetype == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    return ".xlsx";
                }
                else if (mimetype == "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
                {
                    return ".docx";
                }
                else if (mimetype == "application/x-zip-compressed" || mimetype == "application/zip")
                {
                    return ".zip";
                }
                else if (mimetype == "application/vnd.ibm.afplinedata")
                {
                    return ".AFP";
                }
                else if (mimetype == "mage/vnd.zbrush.pcx" || mimetype == "image/x-pcx")
                {
                    return ".PCX";
                }
                else if (mimetype == "application/java-archive")
                {
                    return ".jar";
                }
                else if (mimetype == "application/vnd.ms-outlook")
                {
                    return ".msg";
                }
                else if (mimetype == "application/vnd.oasis.opendocument.spreadsheet")
                {
                    return ".ods";
                }
                else if (mimetype == "application/vnd.visio")
                {
                    return ".vsd";
                }
                else if (mimetype == "application/x-tar")
                {
                    return ".tar";
                }
                else if (mimetype == "application/x-tar")
                {
                    return ".tar";
                }
                else if (mimetype == "image/vnd.ms-modi")
                {
                    return ".mdi";
                }
                else
                {
                    return mimetype = "";
                }

            }
            catch (Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FindFileType", "MonitorBusinessLogic", 1);
                return null;
            }
        }

        public bool SaveDoc(DataRow dr, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            lock (lockExport)
            {
                bool saveDoc = false;
                try
                {
                    if (HasFnLibLogOn(objMonitorBusinessObjects.ISLibrary, objMonitorBusinessObjects.ISUsername, objMonitorBusinessObjects.ISPassword))
                    {
                        saveDoc = ExtractImage(dr, objMonitorBusinessObjects);
                    }
                    else
                    {
                        //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dr["F_DOCNUMBER"]), "IS Login Failed" + MonitorBusinessObjects.ErrorInfo, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                        LogInfo.RegisterLogInfo("Document Failed to Extract :" + MonitorBusinessObjects.ErrorInfo, "SaveDoc", "IDMDesktopClass", 1);
                    }
                    return saveDoc;
                }
                catch (Exception exe)
                {
                    MonitorBusinessObjects.ErrorInfo = exe.Message;
                    LogInfo.RegisterLogInfo("Error :" + exe.Message, "SaveDoc", "IDMDesktopClass", 1);
                    return false;
                }
            }
        }

        /// <summary>
        /// IS Image Extraction 
        /// </summary>
        /// <param name="dr"></param>
        /// <returns></returns>

        public bool ExtractImage_Extract(DataRow dr, ContentCopyingBusinessObjects objContentCopyingBusinessObjects)
        {
            bool ExtractImage = false;
            try
            {
                ExtracedFIlePath.Clear();
                IDMObjects.idmObjectType fnObjectType = IDMObjects.idmObjectType.idmObjTypeDocument;
                IDMObjects.GenericObject fnGenericObj = fnLibrary.GetObject(fnObjectType, Convert.ToString(dr["F_DOCNUMBER"]), objMissing, objMissing, objMissing);
                fnDoc = (IDMObjects.Document)fnGenericObj;
                fnGenericObj = null;


                // If annotations exist save to database 
                try
                {
                    objSet = fnDoc.GetPageAnnotations(fnDoc.PageCount);
                    int objAntoCnt = objSet.Count;
                    if (objAntoCnt > 0)
                    {
                        DataTable dtDocAnnoTable = new DataTable();
                        XMLControler objXMLController = new XMLControler();
                        objXMLController.DataTableskeleton(out dtDocAnnoTable, new string[] { "F_ANNOTATEDID", "F_BACKCOLOR", "F_BORDER_BACKMODE", "F_BORDER_COLOR", "F_BORDER_STYLE", "F_BORDER_WIDTH", "F_BRUSHCOLOR", "F_CLASSID", "F_CLASSNAME", "F_CREATOR", "F_CUSTOM_BYTES", "F_ENTRYDATE", "F_FONT_BOLD", "F_FONT_ITALIC", "F_FONT_NAME", "F_FONT_SIZE", "F_FONT_STRIKETHROUGH", "F_FONT_UNDERLINE", "F_FORECOLOR", "F_HASBORDER", "F_HEIGHT", "F_ID", "F_LEFT", "F_LINE_COLOR", "F_LINE_WIDTH", "F_MODIFYDATE", "F_MULTIPAGETIFFPAGENUMBER", "F_NAME", "F_PAGENUMBER", "F_POINTS", "F_SUBCLASS", "F_TEXT", "F_TEXT_BACKMODE", "F_TOP", "F_WIDTH", "F_ORDINAL", "F_ROTATION", "F_ARROWHEAD_SIZE", "F_LINE_BACKMODE", "F_LINE_END_X", "F_LINE_END_Y", "F_LINE_START_X", "F_LINE_START_Y", "F_LINE_STYLE" });
                        objXMLController = null;
                        GC.Collect();
                        //dtDocAnnoTable.Columns["DOCANNID"].DataType = typeof(Guid);
                        //dtDocAnnoTable.Columns["DocumentID"].DataType = typeof(Guid);
                        for (int i = 1; i <= objAntoCnt; i++)
                        {
                            List<string> lstProp = new List<string>();
                            IDMObjects.Annotation ants = (IDMObjects.Annotation)objSet[i];
                            for (int cnt = 1; cnt <= ants.Properties.Count; cnt++)
                            {
                                lstProp.Add(ants.Properties[cnt].PropertyDescription.Name);
                            }
                            DataRow row = dtDocAnnoTable.NewRow();

                            for (int cnt = 0; cnt < lstProp.Count; cnt++)
                            {
                                try
                                {
                                    if (lstProp[cnt] == "F_CLASSID" || lstProp[cnt] == "F_CUSTOM_BYTES" || lstProp[cnt] == "F_POINTS")
                                    {
                                        StringBuilder sb = new StringBuilder();
                                        if (lstProp[cnt] == "F_POINTS")
                                        {

                                            byte[] byteArray = ants.Properties[lstProp[cnt]].Value;

                                            for (int pntrCnt = 0; pntrCnt < byteArray.Length; pntrCnt++)
                                            {
                                                sb.Append(byteArray[pntrCnt] + " ");
                                            }

                                        }

                                        row[lstProp[cnt]] = Convert.ToString(sb);
                                    }

                                    else
                                    {
                                        row[lstProp[cnt]] = ants.Properties[lstProp[cnt]].Value;
                                    }

                                }
                                catch (Exception ex)
                                {
                                    ContentCopyingBusinessObjects.ErrorInfo = ex.Message;
                                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "ExtractImage", "IDMDesktopClass", 1);
                                }

                            }
                            dtDocAnnoTable.Rows.Add(row);

                        }
                        //bool hasAnnBulkInserted = objMonitorDataAccess.BulkInsert(dtDocAnnoTable, Convert.ToString(dr["OracleCS"]), "DOCROBO_ANNOTAIONINFO");
                        bool hasAnnBulkInserted = false;
                        if (hasAnnBulkInserted == false)
                        {
                            LogInfo.RegisterLogInfo("Document Annotations Not Inserted DocNumber :" + Convert.ToString(dr["F_DOCNUMBER"]), "ExtractImage", "IDMDesktopClass", 1);
                        }
                        else
                        {
                            LogInfo.RegisterLogInfo("Document Annotations Inserted DocNumber :" + Convert.ToString(dr["F_DOCNUMBER"]), "ExtractImage", "IDMDesktopClass", 1);
                        }
                    }
                }
                catch (Exception exe)
                {
                    ContentCopyingBusinessObjects.ErrorInfo = exe.Message;
                    LogInfo.RegisterLogInfo("Error :" + exe.Message, "ExtractImage", "IDMDesktopClass", 1);
                }

                if (fnDoc.PageCount > 1)
                {
                    for (int i = 1; i <= fnDoc.PageCount; i++)
                    {
                        string fileNm = fnDoc.GetCachedFile(i, "", idmGetCachedFileOptions.idmDocGetOriginalFileName);
                        try
                        {
                            if (!File.Exists(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm))))
                            {
                                File.Copy(fileNm, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)));
                                ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + "_" + i + Path.GetExtension(fileNm)));
                                LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(fileNm), "ExtractImage", "IDMDesktopClass", 1);
                                ExtractImage = true;
                            }
                            else
                            {
                                // Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(Path.Combine(Convert.ToString(dr["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm)));
                                File.SetAttributes(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm)), FileAttributes.Normal);
                                File.Delete(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)));
                                File.Copy(fileNm, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)), true);
                                ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + "_" + i + Path.GetExtension(fileNm)));
                                LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(fileNm), "ExtractImage", "IDMDesktopClass", 1);
                                ExtractImage = true;
                            }
                        }
                        catch (Exception ex)
                        {
                           // UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "Failed", Convert.ToString(dr["F_DOCNUMBER"]), "Document Failed to Copy from Cache" + ex.Message, objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, "");
                            LogInfo.RegisterLogInfo("Document Failed to Copy from Cache :" + ex.Message, "ExtractImage", "IDMDesktopClass", 1);
                            return ExtractImage = false;
                        }
                    }
                }
                else
                {
                    string originalfile = fnDoc.GetCachedFile(fnDoc.PageCount, "", idmGetCachedFileOptions.idmDocGetOriginalFileName);
                    try
                    {
                        if (!File.Exists(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile))))
                        {
                            File.Copy(originalfile, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), true);
                            ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + Path.GetExtension(originalfile)));
                            LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(originalfile), "ExtractImage", "IDMDesktopClass", 1);
                            ExtractImage = true;
                        }
                        else
                        {
                            File.SetAttributes(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), FileAttributes.Normal);
                            File.Delete(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)));
                            File.Copy(originalfile, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), true);
                            ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + Path.GetExtension(originalfile)));
                            ExtractImage = true;
                            LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(originalfile), "ExtractImage", "IDMDesktopClass", 1);
                        }
                    }
                    catch (Exception ex)
                    {
                       // UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISFailed", Convert.ToString(dr["F_DOCNUMBER"]), "Document ISFailed to Copy from Cache" + ex.Message, objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                        LogInfo.RegisterLogInfo("Document ISFailed to Copy from Cache :" + ex.Message, "ExtractImage", "IDMDesktopClass", 1);
                        return ExtractImage = false;
                    }
                }
                fnGenericObj = null;
                GC.Collect();
                fnDoc = null;
                fnLibrary.Logoff();
                return ExtractImage;
            }
            catch (Exception ex)
            {
               // UpdateStatus(objContentCopyingBusinessObjects.oracleCS, "ISFailed", Convert.ToString(dr["F_DOCNUMBER"]), "Extract IS Doc fail" + ex.Message, objContentCopyingBusinessObjects.ISDocClassName, objContentCopyingBusinessObjects.FromDate, objContentCopyingBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                LogInfo.RegisterLogInfo("Error : Document Extraction Failed" + ex.Message + Convert.ToString(dr["F_DOCNUMBER"]), "ExtractImage", "IDMDesktopClass", 1);
                fnLibrary.Logoff();
                return ExtractImage = false;
            }
        }

        public bool ExtractImage(DataRow dr, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            bool ExtractImage = false;
            try
            {
                ExtracedFIlePath.Clear();
                IDMObjects.idmObjectType fnObjectType = IDMObjects.idmObjectType.idmObjTypeDocument;
                IDMObjects.GenericObject fnGenericObj = fnLibrary.GetObject(fnObjectType, Convert.ToString(dr["F_DOCNUMBER"]), objMissing, objMissing, objMissing);
                fnDoc = (IDMObjects.Document)fnGenericObj;
                fnGenericObj = null;
                if (fnDoc.PageCount > 1)
                {
                    for (int i = 1; i <= fnDoc.PageCount; i++)
                    {
                        string fileNm = fnDoc.GetCachedFile(i, "", idmGetCachedFileOptions.idmDocGetOriginalFileName);
                        try
                        {
                            if (!File.Exists(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm))))
                            {
                                File.Copy(fileNm, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)));
                                ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + "_" + i + Path.GetExtension(fileNm)));
                                LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(fileNm), "ExtractImage", "IDMDesktopClass", 1);
                                ExtractImage = true;
                            }
                            else
                            {
                                // Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(Path.Combine(Convert.ToString(dr["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm)));
                                File.SetAttributes(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(fileNm)), FileAttributes.Normal);
                                File.Delete(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)));
                                File.Copy(fileNm, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + "_" + i + Path.GetExtension(fileNm)), true);
                                ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + "_" + i + Path.GetExtension(fileNm)));
                                LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(fileNm), "ExtractImage", "IDMDesktopClass", 1);
                                ExtractImage = true;
                            }
                        }
                        catch (Exception ex)
                        {
                           // UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dr["F_DOCNUMBER"]), "Document Failed to Copy from Cache" + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, "");
                            LogInfo.RegisterLogInfo("Document Failed to Copy from Cache :" + ex.Message, "ExtractImage", "IDMDesktopClass", 1);
                            return ExtractImage = false;
                        }
                    }
                }
                else
                {
                    string originalfile = fnDoc.GetCachedFile(fnDoc.PageCount, "", idmGetCachedFileOptions.idmDocGetOriginalFileName);
                    try
                    {
                        if (!File.Exists(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile))))
                        {
                            File.Copy(originalfile, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), true);
                            ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + Path.GetExtension(originalfile)));
                            LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(originalfile), "ExtractImage", "IDMDesktopClass", 1);
                            ExtractImage = true;
                        }
                        else
                        {
                            File.SetAttributes(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), FileAttributes.Normal);
                            File.Delete(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)));
                            File.Copy(originalfile, Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Convert.ToString(dr["F_DOCNUMBER"]) + Path.GetExtension(originalfile)), true);
                            ExtracedFIlePath.Add(Path.Combine(Convert.ToString(ConfigurationSettings.AppSettings["ExtractPath"]), Path.GetFileNameWithoutExtension(Convert.ToString(dr["F_DOCNUMBER"])) + Path.GetExtension(originalfile)));
                            ExtractImage = true;
                            LogInfo.RegisterLogInfo("Document Downloaded Successfully from IS" + Path.GetFileName(originalfile), "ExtractImage", "IDMDesktopClass", 1);
                        }
                    }
                    catch (Exception ex)
                    {
                       // UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dr["F_DOCNUMBER"]), "Document Failed to Copy from Cache" + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                        LogInfo.RegisterLogInfo("Document Failed to Copy from Cache :" + ex.Message, "ExtractImage", "IDMDesktopClass", 1);
                        return ExtractImage = false;
                    }
                }
                fnGenericObj = null;
                GC.Collect();
                fnDoc = null;
                fnLibrary.Logoff();
                return ExtractImage;
            }
            catch (Exception ex)
            {
                //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dr["F_DOCNUMBER"]), "Extract IS Doc fail" + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                LogInfo.RegisterLogInfo("Error : Document Extraction Failed" + ex.Message + Convert.ToString(dr["F_DOCNUMBER"]), "ExtractImage", "IDMDesktopClass", 1);
                fnLibrary.Logoff();
                return ExtractImage = false;
            }
        }

        public bool IDMForceLogOFF()
        {
            try
            {
                fnLibrary.Logoff();
                return true;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error : IS Logoff() Failed" + ex.Message, "IDMForceLogOFF", "IDMDesktopClass", 1);
                return false;
            }

        }

        /// <summary>
        /// Authenticationto IS server
        /// </summary>
        /// <param name="libName">IS Library name</param>
        /// <param name="UserName">IS user name</param>
        /// <param name="Password">IS password</param>
        /// <returns></returns>
        public bool HasFnLibLogOn(string libName, string UserName, string Password)
        {
            bool IsValid = false;
            try
            {
                if (fnLibrary == null)
                {

                    fnLibrary = new Library();

                    fnLibrary.SystemType = idmSysTypeOptions.idmSysTypeIS;
                    fnLibrary.Name = libName;

                    try
                    {
                        if (!fnLibrary.GetState(idmLibraryState.idmLibraryLoggedOn))
                        {
                            try
                            {
                                fnLibrary.Logon(UserName, Password, Type.Missing, idmLibraryLogon.idmLogonOptNoUI);
                                IsValid = true;
                            }
                            catch (Exception exe)
                            {
                                MonitorBusinessObjects.ErrorInfo = exe.Message.ToString();
                                LogInfo.RegisterLogInfo("Error :" + exe.Message, "HasFnLibLogOn", "IDMDesktop", 1);
                                IsValid = false;
                            }
                        }
                        else
                        {
                            IsValid = true;
                        }
                    }
                    catch (Exception exe)
                    {
                        MonitorBusinessObjects.ErrorInfo = exe.Message.ToString();
                        LogInfo.RegisterLogInfo("Error :" + exe.Message, "HasFnLibLogOn", "IDMDesktop", 1);
                        IsValid = false;
                    }
                }
                else
                {
                    try
                    {
                        if (!fnLibrary.GetState(idmLibraryState.idmLibraryLoggedOn))
                        {
                            try
                            {
                                fnLibrary.Logon(UserName, Password, Type.Missing, idmLibraryLogon.idmLogonOptNoUI);
                                IsValid = true;
                            }
                            catch (Exception exe)
                            {
                                MonitorBusinessObjects.ErrorInfo = exe.Message.ToString();
                                LogInfo.RegisterLogInfo("Error :" + exe.Message, "HasFnLibLogOn", "IDMDesktop", 1);
                                IsValid = false;
                            }
                        }
                        else
                        {
                            IsValid = true;
                        }
                    }
                    catch (Exception exe)
                    {
                        MonitorBusinessObjects.ErrorInfo = exe.Message.ToString();
                        LogInfo.RegisterLogInfo("Error :" + exe.Message, "HasFnLibLogOn", "IDMDesktop", 1);
                        IsValid = false;
                    }


                }
            }
            catch (Exception exe)
            {
                MonitorBusinessObjects.ErrorInfo = exe.Message.ToString();
                LogInfo.RegisterLogInfo("Error :" + exe.Message, "HasFnLibLogOn", "IDMDesktop", 1);
                IsValid = false;
            }
            return IsValid;
        }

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
        public bool UpdateStatus(string sqlServerCS, string methodType, string docNo, string ErrorInfo, string docClass, string fromdate, string todate, string BlobPath, string Mimetype, string size, string folderpath, string filename,string filefullpath)
        {
            try
            {
                //MonitorDataAccess ObjectMDA = new MonitorDataAccess();
                objMonitorDataAccess.UpdateStatusSql(sqlServerCS, methodType, docNo, ErrorInfo, docClass, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename,filefullpath);
            }
            catch
            {
                LogInfo.RegisterLogInfo("Error while processing business layer", "ProcessDocuments", "Monitor", 1);

                return false;
            }


            return true;
        }

    }
}
