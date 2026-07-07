using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using P8TOP8.DataAccess;
using P8TOP8.BusinessObjects;
using P8TOP8.Logger;
using FileNet.Api.Collection;
using FileNet.Api.Core;
using FileNet.Api.Constants;
using System.IO;
using Microsoft.Win32;
using FileNet.Api.Property;
using System.Configuration;
using System.Security.Cryptography;
using System.Data;
using FileNet.Api.Query;
using System.Collections;


namespace P8TOP8.BusinessLogic
{
    public class MigrationandRemigration
    {
        IDMDesktopClass objIdmdesktop = new IDMDesktopClass();
        MonitorDataAccess objmonitordataaccess = new MonitorDataAccess();
        MonitorBusinessLogic objmonitorbusinesslogic = new MonitorBusinessLogic();
        private static object lockExport = new object();

        public bool ProcessPendingRecordstoP8(DataRow dRow, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            lock (lockExport)
            {
                bool processRecord = false;
                try
                {
                    if (ConfigurationSettings.AppSettings["RemigrationFlag"] == "0")
                    {
                        LogInfo.RegisterLogInfo("RemigrationFlag is 0 :" + Convert.ToString(dRow["DOCUMENTID"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                        try
                        {
                            if (objmonitorbusinesslogic.CreateDocument(Convert.ToString(objMonitorBusinessObjects.dtDocumentClass.Rows[0]["DocumentClass"]), objMonitorBusinessObjects.dtProperties, dRow, objMonitorBusinessObjects, Convert.ToString(dRow["DOCUMENTID"])) == true)
                            {
                                // objmonitorbusinesslogic.UpdateStatus_FileNet(objMonitorBusinessObjects.oracleCS, "Migrated", Convert.ToString(dRow["DOCUMENTID"]), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                                objmonitorbusinesslogic.UpdateStatus(objMonitorBusinessObjects.SqlCS, "Migrated", Convert.ToString(dRow["DOCUMENTID"]), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID, "", "", "", "", "");
                                LogInfo.RegisterLogInfo("Updated Document Status as Migrated - Object ID :" + Convert.ToString(dRow["DOCUMENTID"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);

                                // check config bool condition
                                //if (objMonitorBusinessObjects.CheckSumValue == true)
                                //{
                                //    try
                                //    {
                                //        IDocument expDoc;
                                //        List<string> checksumfilelist;

                                //        if (MonitorBusinessObjects.docSearchID != null)
                                //        {
                                //            expDoc = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, MonitorBusinessObjects.docSearchID, null);
                                //            IContentElementList elements = expDoc.ContentElements;

                                //            for (int i = 0; i < expDoc.ContentElements.Count; i++)
                                //            {
                                //                IContentTransfer element = (IContentTransfer)elements[i];
                                //                Stream stream = element.AccessContentStream();
                                //                using (var md5 = MD5.Create())
                                //                {
                                //                    MonitorBusinessObjects.Checksumafter = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                                //                }
                                //                //objmonitordataaccess.UPdateChecksumAfter(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksumafter, Convert.ToString(dRow["DOCUMENTID"]), element.RetrievalName);
                                //                objmonitordataaccess.UPdateChecksumAfterSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksumafter, Convert.ToString(dRow["DOCUMENTID"]), element.RetrievalName);
                                //            }
                                //            LogInfo.RegisterLogInfo("Document Downloaded successfully from FileNet P8 - Doc ID :" + Convert.ToString(dRow["DOCUMENTID"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                                //        }
                                //        else
                                //        {
                                //            LogInfo.RegisterLogInfo("Document ID Extraction from FileNet P8 Failed - Doc ID :" + Convert.ToString(dRow["DOCUMENTID"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                                //        }
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        LogInfo.RegisterLogInfo("Error :" + ex.Message + " - Doc ID :" + Convert.ToString(dRow["DOCUMENTID"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                                //    }
                                //}
                                return processRecord = true;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogInfo.RegisterLogInfo("Error: Document Migration Failed" + ex.Message, "ProcessDocuments", "Monitor", 1);
                            //objmonitorbusinesslogic.UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "Document Migration Failed: " + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                            objmonitorbusinesslogic.UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "Document Migration Failed: " + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, "", "", "", "", "", "");
                            LogInfo.RegisterLogInfo("Updated Document Status as Failed", "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                            return false;
                        }
                    }
                    if (ConfigurationSettings.AppSettings["RemigrationFlag"] == "1")
                    {
                        LogInfo.RegisterLogInfo("RemigrationFlag is 1 :" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);

                        //if (objMonitorBusinessObjects.CheckSumValue == true)
                        //{
                        //    try
                        //    {
                        //        IDocument expDoc;
                        //        List<string> checksumfilelist;

                        //        //string id = ReturnDocID(objMonitorBusinessObjects, Convert.ToInt32(dRow["F_DOCNUMBER"]));
                        //        // string id = objmonitordataaccess.ReturnDocID(objMonitorBusinessObjects.oracleCS, Convert.ToInt32(dRow["F_DOCNUMBER"]));
                        //        string id = "";
                        //        if (id != "")
                        //        {
                        //            expDoc = Factory.Document.FetchInstance(FileNetController.ISTOP8objCEOS, id, null);

                        //            checksumfilelist = WriteContentElementToFile(expDoc, ConfigurationSettings.AppSettings["CheckSumPath"].ToString());

                        //            for (int chk = 0; chk < checksumfilelist.Count(); chk++)
                        //            {
                        //                LogInfo.RegisterLogInfo("Document Downloaded successfully from FileNet P8 - Doc ID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                        //                ISchecksumAfter(checksumfilelist[chk], Convert.ToString(dRow["F_DOCNUMBER"]), objMonitorBusinessObjects);
                        //            }
                        //            //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Migrated", Convert.ToString(dRow["F_DOCNUMBER"]), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, Convert.ToString(expDoc.Id));
                        //            UpdateStatus(objMonitorBusinessObjects.SqlCS, "Migrated", Convert.ToString(dRow["F_DOCNUMBER"]), "", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, Convert.ToString(expDoc.Id));
                        //            LogInfo.RegisterLogInfo("Updated Document Status as Migrated - Doc ID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                        //        }
                        //        else
                        //        {
                        //            //UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["F_DOCNUMBER"]), "Doc Id not found Remigration Failed.", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                        //            UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["F_DOCNUMBER"]), "Doc Id not found Remigration Failed.", objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                        //            LogInfo.RegisterLogInfo("Document ID Extraction from FileNet P8 Failed - Doc ID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                        //        }

                        //        DeleteCatchFiles(ConfigurationSettings.AppSettings["CheckSumPath"].ToString());
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        LogInfo.RegisterLogInfo("Error :" + ex.Message + " - Doc ID :" + Convert.ToString(dRow["F_DOCNUMBER"]), "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                        //    }
                            return processRecord = true;
                       // }
                    }

                    return processRecord;
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error: Document ReMigration Failed" + ex.Message, "ProcessDocuments", "Monitor", 1);
                    //objmonitorbusinesslogic.UpdateStatus(objMonitorBusinessObjects.oracleCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "Document ReMigration Failed: " + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, MonitorBusinessObjects.docSearchID);
                    objmonitorbusinesslogic.UpdateStatus(objMonitorBusinessObjects.SqlCS, "Failed", Convert.ToString(dRow["DOCUMENTID"]), "Document ReMigration Failed: " + ex.Message, objMonitorBusinessObjects.DocumentClass, objMonitorBusinessObjects.FromDate, objMonitorBusinessObjects.ToDate, "","","","","", "");
                    LogInfo.RegisterLogInfo("Updated Document Status as Failed in Remigration", "ProcessPendingRecordstoP8", "MigrationandRemigration", 1);
                    return false;
                }
            }
            GC.Collect();
            GC.WaitForFullGCComplete();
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


        static DataRow row;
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


        public static DataTable GetRowPropertiesNameandValues(IEnumerator ie)
        {
            try
            {
                DataTable dt = new DataTable();
                List<string> lst = new List<string>();//,"DateCreated"

                lst.Add("ID");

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
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString(), "GetMimeType", "MigrationandRemigration", 1);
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

        public bool UpdateStatus(string sqlServerCS, string methodType, string docNo, string ErrorInfo, string docClass, string fromdate, string todate, string BlobPath, string Mimetype, string size, string folderpath, string filename,string filefullpath)
        {
            try
            {
                //objmonitordataaccess.UpdateStatus(sqlServerCS, methodType, docNo, ErrorInfo, docClass, fromdate, todate, guid);
                objmonitordataaccess.UpdateStatusSql(sqlServerCS, methodType, docNo, ErrorInfo, docClass, fromdate, todate, BlobPath, Mimetype, size, folderpath, filename, filefullpath);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "UpdateStatus", "MigrationandRemigration", 1);

                return false;
            }


            return true;
        }

        public bool ISchecksumbefore(string filename, string fDocNumber, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                using (var md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead(filename))
                    {
                        MonitorBusinessObjects.Checksubefore = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                        //objmonitordataaccess.UPdateChecksumbefore(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksubefore, fDocNumber, Path.GetFileName(filename));
                        objmonitordataaccess.UPdateChecksumbeforeSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksubefore, fDocNumber, Path.GetFileName(filename));
                        stream.Flush();
                        stream.Close();
                        MonitorBusinessObjects.Checksubefore = null;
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

        public bool ISchecksumAfter(string filename, string fDocNumber, MonitorBusinessObjects objMonitorBusinessObjects)
        {
            try
            {
                using (var md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead(filename))
                    {
                        MonitorBusinessObjects.Checksumafter = BitConverter.ToString(md5.ComputeHash(stream)).Replace("-", string.Empty);
                        //objmonitordataaccess.UPdateChecksumAfter(objMonitorBusinessObjects.oracleCS, MonitorBusinessObjects.Checksumafter, fDocNumber, Path.GetFileName(filename));
                        objmonitordataaccess.UPdateChecksumAfterSql(objMonitorBusinessObjects.SqlCS, MonitorBusinessObjects.Checksumafter, fDocNumber, Path.GetFileName(filename));
                        stream.Flush();
                        stream.Close();
                        MonitorBusinessObjects.Checksumafter = null;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString(), "ISchecksumAfter", "MigrationandRemigration", 1);
                return false;
            }

        }

        public string ReturnDocID(MonitorBusinessObjects objMonitorBusinessObjects, int f_DocNum)
        {

            string docId;
            try
            {
                objmonitorbusinesslogic.fnLogon(objMonitorBusinessObjects.MtomUrl, objMonitorBusinessObjects.FemUserName, objMonitorBusinessObjects.FemPassword, objMonitorBusinessObjects.ObjectStore);

                string str_sql = ConfigurationSettings.AppSettings["P8SearchQuery"].ToString().Replace("'doc_Class'", Convert.ToString(objMonitorBusinessObjects.dtDocumentClass.Rows[0]["DocumentClass"])).Replace("@@", Convert.ToString(f_DocNum));

                SearchScope mySearch = new SearchScope(FileNetController.ISTOP8objCEOS);
                SearchSQL sqlObject = new SearchSQL(str_sql);

                IRepositoryRowSet rowSet = mySearch.FetchRows(sqlObject, null, null, true);

                if (rowSet.IsEmpty() == false)
                {
                    foreach (IRepositoryRow rr in rowSet)
                    {
                        docId = rr.Properties["Id"].ToString();
                        return docId;
                    }
                    return null;
                }
                else
                    return null;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message.ToString(), "ReturnDocID", "MigrationandRemigration", 1);
                return null;
            }


        }

        public List<string> WriteContentElementToFile(IDocument doc, String path)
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
                        string filename = Path.Combine(path, element.RetrievalName);
                        Stream stream1 = element.AccessContentStream();
                        double size = writeContent(stream1, filename);
                        st.Add(filename);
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
        private void DeleteCatchFiles(string dirPath)
        {
            if (!Directory.Exists(dirPath))
            {
                return;
            }
            DirectoryInfo Dr = new DirectoryInfo(dirPath);

            foreach (FileInfo cf in Dr.GetFiles())
            {

                try
                {
                    cf.Attributes = FileAttributes.Normal;
                    cf.Delete();
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Unable to delete catch : " + ex.Message, "DeleteCatchFiles", "", 1);
                }
            }
            foreach (DirectoryInfo CurDir in Dr.GetDirectories())
            {
                try
                {
                    foreach (FileInfo cf in CurDir.GetFiles())
                    {
                        cf.Attributes = FileAttributes.Normal;
                        cf.Delete();
                    }
                    foreach (DirectoryInfo subdir in CurDir.GetDirectories())
                    {
                        DeleteCatchFiles(subdir.FullName);
                    }
                    CurDir.Delete(true);
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Unable to delete catch : " + ex.Message, "DeleteCatchFiles", "", 1);
                }
            }

        }

    }
}
