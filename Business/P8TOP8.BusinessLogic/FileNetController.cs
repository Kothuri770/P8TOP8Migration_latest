using System.Windows.Forms;

namespace P8TOP8.BusinessLogic
{
    using FileNet.Api.Admin;
    using FileNet.Api.Collection;
    using FileNet.Api.Core;
    using FileNet.Api.Exception;
    using FileNet.Api.Meta;
    using FileNet.Api.Util;
    using Microsoft.Web.Services3.Security.Tokens;
    using P8TOP8.BusinessObjects;
    using P8TOP8.Logger;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Security.Policy;
    using System.Text;
    using System.Text.RegularExpressions;
        using System.Xml;
    using System.Xml.Linq;

    /// <summary>
    /// This class provides static and non static methods to make API calls to Content Engine.
    /// </summary>
    public class FileNetController
    {
        //destination
        public static IConnection ISTOP8objCECon;
        public static IDomain ISTOP8objCEDom;
        public static IObjectStore ISTOP8objCEOS;
     
        //source
        public static IConnection OLDISTOP8objCECon;
        public static IDomain OLDISTOP8objCEDom;
        public static IObjectStore OLDISTOP8objCEOS;     


        public static IFixedStorageArea Fixedstoragearea;
        public static IFileStorageArea Filestoragearea;

       
        /// <summary>
        ///  IConnection interface is an instance of FileNet API which will connect to CE with some parameters 
        /// </summary>
        IConnection con;

        /// <summary>
        ///  IDomain interface is an instance of FileNet API which will fetch Current CE domain by passing IConnction Interface instance Parameters 
        /// </summary>
        IDomain domain;
        XmlDocument xmlDocument;
        /// <summary>
        ///  List of object store names in CE
        /// </summary>
        public static List<string> objectStore = new List<string>();

        /// <summary>
        ///  List of document class in CE
        /// </summary>
        public static List<string> DOCUMENTCLASS = new List<string>();

        /// <summary>
        ///  List of FemURLs in CE
        /// </summary>
        public static List<string> FemURLs = new List<string>();
        public static List<string> lstDOCUMENTCLASS = new List<string>();
        TreeView treeView1 = new TreeView();
        /// <summary>
        /// Authenticating to Content Engine
        /// </summary>
        /// <param name="url">CE MTOM URL</param>
        /// <param name="username">CE USER Name</param>
        /// <param name="password">CE Password (Should be decoded format)</param>
        /// <returns>returns true for successful CE connection else false</returns>
        public bool Connection(string url, string username, string password)
        {
            try
            {
                if (url.ToUpper().Contains("HTTPS"))
                {
                    //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "Your Oauth token");

                    // System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                }
                UsernameToken token = new UsernameToken(username, password, PasswordOption.SendPlainText);
                UserContext.SetProcessSecurityToken(token);

            }
            catch (Exception exe)
            {
                LogInfo.RegisterLogInfo("Error :" + exe.Message, "Connection", "FileNetControllers", 1);
            }
            // Method which return true when object store is fetched which means we are successfully connected to CE  
            return objectstore(url);
        }

        /// <summary>
        /// Send acknowledgement to CE which will check  whether CE is successfully connected or not   
        /// </summary>
        /// <param name="url">CE MTOM URL</param>
        /// <returns>returns true for successful creation of object class instance else false</returns>
        public bool objectstore(string url)
        {
            // Initially were maintaining bool variable as false when method object store returns true isvalid variable is true  
            bool isvalid = false;
            try
            {

                // Fetching IConncetion interface by passing URL
                con = Factory.Connection.GetConnection(url);
                // Fetching Domain class form factory class by passing IConnection interface
                domain = Factory.Domain.FetchInstance(con, null, null);
                // IObjectStoreSet is interface which contain all object store details of CE 
                IObjectStoreSet Objstore = domain.ObjectStores;
                isvalid = true;
            }
            catch (Exception exe)
            {
                LogInfo.RegisterLogInfo("Error :" + exe.Message, "objectstore", "FileNetControllers", 1);
                isvalid = false;
            }

            return isvalid;

        }

        /// <summary>
        ///  This method is a interface of CE API which will return IObjectStore interface
        /// </summary>
        /// <param name="name">Os name</param>
        /// <returns>IObjectStore interface</returns>
        public IObjectStore FetchOS(String name)
        {
            try
            {
                IObjectStore os = Factory.ObjectStore.FetchInstance(domain, name, null);
                return os;
            }
            catch (Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchOS", "FileNetControllers", 1);
                return null;
                //throw;
            }
            // IObject Store is an interface, creating an instance by fetching domain and object store name
          
        }

        /// <summary>
        ///  This method is a interface of CE API which will return IClassDescriptionSet interface
        /// </summary>
        /// <param name="objstore">object store name of CE</param>
        /// <returns>returns IClassDescriptionSet interface</returns>
        public IClassDescriptionSet classdes(string objstore)
        {
            try
            {
                // IObject Store is an interface, creating an instance by fetching domain and object store name
                IObjectStore os = Factory.ObjectStore.FetchInstance(domain, objstore, null);
                // IClassDescriptionSet is an interface, creating an instance by fetching object store instance
                // IClassDescriptionSet will contain all details of Document class of CE
                IClassDescriptionSet classDesSet = os.ClassDescriptions;
                return classDesSet;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "classdes", "FileNetControllers", 1);
                return null;
                //throw;
            }
          
        }

        /// <summary>
        ///  This method is a interface of CE API which will return IPropertyDescriptionList interface
        /// </summary>
        /// <param name="objstore">object store name of CE</param>
        /// <param name="prop">Property Name of particular class</param>
        /// <returns></returns>
        public IPropertyDescriptionList propertyclass(string objstore, string prop)
        {
            try
            {
                // IObject Store is an interface, creating an instance by fetching domain and object store name
                IObjectStore objset = Factory.ObjectStore.FetchInstance(domain, objstore, null);
                // IClassDescription is an interface, creating an instance by fetching object store instance and document class name            
                IClassDescription clasDesc = Factory.ClassDescription.FetchInstance(objset, prop, null);
                // IPropertyDescriptionList is an interface, creating an instance by fetching object store instance            
                IPropertyDescriptionList pl = clasDesc.PropertyDescriptions;
                return pl;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "propertyclass", "FileNetControllers", 1);
                return null;
                //throw;
            }
          
        }

        /// <summary>
        /// Designing logical table with fixed column type as string
        /// </summary>
        /// <param name="dt">Out data table instance</param>
        /// <param name="columnNames">array collection of column names</param>
        public static void DataTableskeleton(out DataTable dt, string[] columnNames)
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DataTableskeleton", "FileNetControllers", 1);
            }
        }

        /// <summary>
        /// Bind all object store objects from CE to list collection 
        /// </summary>
        /// <param name="ceurl"> Content Engine URL</param>
        /// <returns>list collection</returns>
        public List<string> getobjectstore(string ceurl)
        {
            List<string> objectStoreDetails = new List<string>();
            try
            {
                con = Factory.Connection.GetConnection(ceurl);
                domain = Factory.Domain.FetchInstance(con, null, null);
                IObjectStoreSet objset = domain.ObjectStores;
                IEnumerator ie = objset.GetEnumerator();
                while (ie.MoveNext())
                {
                    IObjectStore obj = (IObjectStore)ie.Current;
                    objectStoreDetails.Add(obj.SymbolicName);
                }
            }
            catch(Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getobjectstore", "FileNetControllers", 1);
            }

            return objectStoreDetails;
        }

        /// <summary>
        /// Bind all DOCUMENTCLASS  from CE to list collection 
        /// </summary>
        /// <param name="ceurl"> Content Engine URL and object store name</param>
        /// <returns>list collection</returns>
      

        /// <summary>
        /// This method returns list which contains document class names.
        /// </summary>
        /// <param name="url">CE URL</param>
        /// <param name="objectStoreName"></param>
        /// <param name="ClassId"></param>
        /// <returns></returns>
        public List<string> getDOCUMENTCLASS(string url, string objectStoreName, string ClassId)
        {
            try
            {
                con = Factory.Connection.GetConnection(url);
                domain = Factory.Domain.FetchInstance(con, null, null);
                IObjectStore objset = Factory.ObjectStore.FetchInstance(domain, objectStoreName, null);
                //IClassDescriptionSet classDesSet = objset.ClassDescriptions;
                IClassDescription objdes = Factory.ClassDescription.FetchInstance(objset, ClassId, null);
                IClassDescriptionSet objdesset = objdes.ImmediateSubclassDescriptions;
                IEnumerator ie = objdesset.GetEnumerator();

                while (ie.MoveNext())
                {
                    IClassDescription obj1 = (IClassDescription)ie.Current;
                    lstDOCUMENTCLASS.Add(Convert.ToString(obj1.SymbolicName));
                    //ListBox1.Items.Add(obj1.Name.ToString());
                    if (obj1.HasIncludeSubclasses == true)
                    {
                        getDOCUMENTCLASS(url, objectStoreName, Convert.ToString(obj1.SymbolicName));
                    }
                }
            }
            catch(Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getDOCUMENTCLASS", "FileNetControllers", 1);
            }

            lstDOCUMENTCLASS.Sort();
            return lstDOCUMENTCLASS;
        }

        /// <summary>
        /// This method will get all DocClass properties into DataTable 
        /// Till now only 5 docClass properties were taken, if further requirements come to add more properties then modify this particular method 
        /// </summary>
        /// <param name="url">CE MTOM URL</param>
        /// <param name="objectStoreName">object store name of CE</param>
        /// <param name="className">Class name of CE</param>
        /// <returns>returns Data table with </returns>
        ///              
        public DataTable getPropertiesofClasses(string url, string objectStoreName, string className)
        {
            DataTable table = new DataTable();

            DataColumn col1 = new DataColumn("DISPLAYNAME");
            DataColumn col2 = new DataColumn("DESCRIPTION");
            DataColumn col3 = new DataColumn("DATATYPE");
            DataColumn col4 = new DataColumn("LENGTH");
            DataColumn col5 = new DataColumn("DEFAULT VALUE");
            col1.DataType = typeof(string);
            col2.DataType = typeof(string);
            col3.DataType = typeof(string);
            col4.DataType = typeof(string);
            col5.DataType = typeof(string);
            table.Columns.Add(col1);
            table.Columns.Add(col2);
            table.Columns.Add(col3);
            table.Columns.Add(col4);
            table.Columns.Add(col5);
            try
            {

                IConnection con = Factory.Connection.GetConnection(url);
                domain = Factory.Domain.FetchInstance(con, null, null);
                IObjectStore objset = Factory.ObjectStore.FetchInstance(domain, objectStoreName, null);

                IClassDescription clasDesc = Factory.ClassDescription.FetchInstance(objset, className, null);
                IPropertyDescriptionList pl = clasDesc.PropertyDescriptions;

                IEnumerator ie = pl.GetEnumerator();

                while (ie.MoveNext())
                {
                    //DocumentProperty = (IPropertyDescription)ie.Current;

                    IPropertyDescription p = (IPropertyDescription)ie.Current;

                    if (p.IsSystemGenerated != true && p.IsSystemOwned != true && p.IsHidden != true && p.SymbolicName != "SourceDocument" && p.DisplayName != "CmFederatedLockStatus")
                    {

                        DataRow row = table.NewRow();

                        row[col1] = p.SymbolicName;
                        row[col2] = p.DescriptiveText;
                        if (Convert.ToString(p.DataType) == "LONG")
                        {
                            row[col3] = "INTEGER";
                        }
                        else
                        {
                            if (Convert.ToString(p.DataType) == "DOUBLE")
                            {
                                row[col3] = "FLOAT";
                            }
                            else
                            {
                                row[col3] = p.DataType;
                            }
                        }
                        try
                        {
                            // This should not be empty
                            try
                            {

                                IPropertyDescriptionString ips = (IPropertyDescriptionString)ie.Current;

                                row[col4] = Convert.ToString(ips.MaximumLengthString.Value);
                            }
                            catch (Exception ex)
                            {

                                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getPropertiesofClasses", "FileNetControllers", 1);
                            }

                        }
                        catch(Exception ex)
                        {
                            LogInfo.RegisterLogInfo("Error :" + ex.Message, "getPropertiesofClasses", "FileNetControllers", 1);
                            row[col4] = "";
                        }
                        row[col5] = "";
                        table.Rows.Add(row);
                    }
                }
            }
            catch(Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getPropertiesofClasses", "FileNetControllers", 1);
                DataRow row = table.NewRow();

                row[col1] = "";
                row[col2] = "";
                row[col3] = "";
                row[col4] = "";
                row[col5] = "";
                table.Rows.Add(row);
               
            }
          
            table.DefaultView.Sort = "DISPLAYNAME ASC";
            return table;
        }

        /// <summary>
        /// This method will bind FemDetails.xml file with all information taken from FileNet content engine 
        /// Main reason to take FemDetails.xml file is to reduce load on fem engine further operation will be handled by manipulating FemDetails.xml file
        /// To load FemDetails.xml file again there is a button FileNet Sync which will again store missed or newly added objects and document class details again
        /// </summary> 
        public void CheckAtleastOne_CEURL_Exist(string FemXmlPath,string watchFolderCEURL, string UserName, string Password)
        {
            try
            {
                // Checking whither FemDetails.XML exist or not FemDetails.XML will be in installation directory  
                if (File.Exists(FemXmlPath))
                {

                    bindXmlWithMTOMURL(watchFolderCEURL, UserName, Password, FemXmlPath);

                }
                else
                {

                    string xmlSkeleton = "<FEM></FEM>";
                    File.WriteAllText(FemXmlPath, xmlSkeleton);
                    CheckAtleastOne_CEURL_Exist(FemXmlPath, watchFolderCEURL, UserName, Password);
                }
            }
            catch(Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "CheckAtleastOne_CEURL_Exist", "FileNetControllers", 1);
            }

        }

        /// <summary>
        /// This logic will write to FemDetails.xml file which is stored in bin/debug 
        /// 
        /// </summary>
        /// <param name="url">CE MTOM URL </param>
        private void bindXmlWithMTOMURL(string url, string UserName, string Password, string FemXmlPath)
        {
            try
            {
                
                if (Connection(url, UserName, Password))
                {


                    //create new instance of XmlDocument
                    XmlDocument doc = new XmlDocument();

                    //load from file
                    doc.Load(FemXmlPath);
                    XmlNode MTOMURL = doc.CreateNode(XmlNodeType.Element, "MTOMURL", null);
                    XmlNode CEURL = doc.CreateElement("CEURL");
                    CEURL.InnerText = url;
                    XmlNode USERNAME = doc.CreateElement("USERNAME");
                    USERNAME.InnerText = UserName;
                    XmlNode PASSWORD = doc.CreateElement("PASSWORD");
                    PASSWORD.InnerText = Password;

                    MTOMURL.AppendChild(CEURL);
                    MTOMURL.AppendChild(USERNAME);
                    MTOMURL.AppendChild(PASSWORD);

                    XmlNode OBJECTSTOREDETAILS = doc.CreateElement("OBJECTSTOREDETAILS");
                    OBJECTSTOREDETAILS.InnerText = "";
                    List<string> lstObjectStore = new List<string>();
                    lstObjectStore.Clear();
                    lstObjectStore = getobjectstore(url);
                    for (int i = 0; i < lstObjectStore.Count; i++)
                    {
                        XmlNode OBJECTSTORE = doc.CreateElement("OBJECTSTORE");


                        XmlNode NAME = doc.CreateElement("NAME");
                        NAME.InnerText = lstObjectStore[i];
                        OBJECTSTORE.AppendChild(NAME);
                        List<string> lstDocumentClass1 = new List<string>();
                        lstDocumentClass1.Clear();
                        lstDOCUMENTCLASS.Clear();
                        lstDOCUMENTCLASS.Add("Document");
                        lstDocumentClass1 = getDOCUMENTCLASS(url, Convert.ToString(lstObjectStore[i]), "Document");
                        for (int j = 0; j < lstDocumentClass1.Count; j++)
                        {


                            XmlNode DOCUMENTCLASS = doc.CreateElement("DOCUMENTCLASS");


                            XmlNode DOCUMENTNAME = doc.CreateElement("NAME");
                            DOCUMENTNAME.InnerText = lstDocumentClass1[j];
                            DOCUMENTCLASS.AppendChild(DOCUMENTNAME);


                            DataTable dt = getPropertiesofClasses(url, Convert.ToString(lstObjectStore[i]), Convert.ToString(lstDocumentClass1[j]));
                            if (dt.Rows.Count > 0)
                            {

                                for (int k = 0; k < dt.Rows.Count; k++)
                                {
                                    XmlNode PROPERTIES = doc.CreateElement("PROPERTIES");
                                    XmlNode DISPLAYNAME = doc.CreateElement("DISPLAYNAME");
                                    DISPLAYNAME.InnerText = Convert.ToString(dt.Rows[k]["DISPLAYNAME"]);
                                    XmlNode DESCRIPTION = doc.CreateElement("DESCRIPTION");
                                    DESCRIPTION.InnerText = Convert.ToString(dt.Rows[k]["DESCRIPTION"]);
                                    XmlNode DATATYPE = doc.CreateElement("DATATYPE");
                                    DATATYPE.InnerText = Convert.ToString(dt.Rows[k]["DATATYPE"]);
                                    XmlNode LENGTH = doc.CreateElement("LENGTH");
                                    LENGTH.InnerText = Convert.ToString(dt.Rows[k]["LENGTH"]);
                                    XmlNode DEFAULTVALUE = doc.CreateElement("DEFAULTVALUE");
                                    DEFAULTVALUE.InnerText = Convert.ToString(dt.Rows[k]["DEFAULT VALUE"]);
                                    PROPERTIES.AppendChild(DISPLAYNAME);
                                    PROPERTIES.AppendChild(DESCRIPTION);
                                    PROPERTIES.AppendChild(DATATYPE);
                                    PROPERTIES.AppendChild(LENGTH);
                                    PROPERTIES.AppendChild(DEFAULTVALUE);
                                    DOCUMENTCLASS.AppendChild(PROPERTIES);
                                }
                            }

                            OBJECTSTORE.AppendChild(DOCUMENTCLASS);
                        }
                        OBJECTSTOREDETAILS.AppendChild(OBJECTSTORE);


                        MTOMURL.AppendChild(OBJECTSTOREDETAILS);
                    }
                    doc.DocumentElement.AppendChild(MTOMURL);

                    //save back
                    doc.Save(FemXmlPath);
                   

                }
                else
                {
                    throw new Exception("Authentication Failed please try again");
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "bindXmlWithMTOMURL", "FileNetControllers", 1);
               // throw new Exception("Error Message :" + exe.Message);
            }

        }

        /// <summary>
        /// A blue print copy of CE will be generated and reflected to watchfolder.xml 
        /// </summary>
        /// <param name="url">CE MTOM URL</param>
        /// <param name="objectStore">object store name of CE</param>
        private void bindXmlWithMTOMURL_ObjectStore(string url, string objectStore, string UserName, string Password, string FemXmlPath, string FemFolderXmlPath)
        {

            //create new instance of XmlDocument
            XmlDocument doc = new XmlDocument();

            //load from file
            doc.Load(FemXmlPath);


            XmlNode MTOMURL = doc.CreateNode(XmlNodeType.Element, "MTOMURL", null);

            XmlNode CEURL = doc.CreateElement("CEURL");
            CEURL.InnerText = url;
            XmlNode USERNAME = doc.CreateElement("USERNAME");
            USERNAME.InnerText = UserName;
            XmlNode PASSWORD = doc.CreateElement("PASSWORD");
            PASSWORD.InnerText = Password;

            MTOMURL.AppendChild(CEURL);
            MTOMURL.AppendChild(USERNAME);
            MTOMURL.AppendChild(PASSWORD);

            XmlNode OBJECTSTOREDETAILS = doc.CreateElement("OBJECTSTOREDETAILS");
            OBJECTSTOREDETAILS.InnerText = "";
            List<string> lstObjectStore = new List<string>();
            lstObjectStore.Clear();
            lstObjectStore = getobjectstore(url);
            for (int i = 0; i < lstObjectStore.Count; i++)
            {
                XmlNode OBJECTSTORE = doc.CreateElement("OBJECTSTORE");


                XmlNode NAME = doc.CreateElement("NAME");
                NAME.InnerText = lstObjectStore[i];
                OBJECTSTORE.AppendChild(NAME);



                List<string> lstDocumentClass1 = new List<string>();
                lstDocumentClass1.Clear();
                lstDOCUMENTCLASS.Clear();
                lstDOCUMENTCLASS.Add("Document");
                lstDocumentClass1 = getDOCUMENTCLASS(url, Convert.ToString(lstObjectStore[i]), "Document");
                for (int j = 0; j < lstDocumentClass1.Count; j++)
                {


                    XmlNode DOCUMENTCLASS = doc.CreateElement("DOCUMENTCLASS");


                    XmlNode DOCUMENTNAME = doc.CreateElement("NAME");
                    DOCUMENTNAME.InnerText = lstDocumentClass1[j];
                    DOCUMENTCLASS.AppendChild(DOCUMENTNAME);


                    DataTable dt = getPropertiesofClasses(url, Convert.ToString(lstObjectStore[i]), Convert.ToString(lstDocumentClass1[j]));
                    if (dt.Rows.Count > 0)
                    {

                        for (int k = 0; k < dt.Rows.Count; k++)
                        {
                            XmlNode PROPERTIES = doc.CreateElement("PROPERTIES");


                            XmlNode DISPLAYNAME = doc.CreateElement("DISPLAYNAME");
                            DISPLAYNAME.InnerText = Convert.ToString(dt.Rows[k]["DISPLAYNAME"]);
                            XmlNode DESCRIPTION = doc.CreateElement("DESCRIPTION");
                            DESCRIPTION.InnerText = Convert.ToString(dt.Rows[k]["DESCRIPTION"]);
                            XmlNode DATATYPE = doc.CreateElement("DATATYPE");
                            DATATYPE.InnerText = Convert.ToString(dt.Rows[k]["DATATYPE"]);
                            XmlNode LENGTH = doc.CreateElement("LENGTH");
                            LENGTH.InnerText = Convert.ToString(dt.Rows[k]["LENGTH"]);
                            XmlNode DEFAULTVALUE = doc.CreateElement("DEFAULTVALUE");
                            DEFAULTVALUE.InnerText = Convert.ToString(dt.Rows[k]["DEFAULT VALUE"]);
                            PROPERTIES.AppendChild(DISPLAYNAME);
                            PROPERTIES.AppendChild(DESCRIPTION);
                            PROPERTIES.AppendChild(DATATYPE);
                            PROPERTIES.AppendChild(LENGTH);
                            PROPERTIES.AppendChild(DEFAULTVALUE);
                            DOCUMENTCLASS.AppendChild(PROPERTIES);
                        }
                    }


                    OBJECTSTORE.AppendChild(DOCUMENTCLASS);
                }
                OBJECTSTOREDETAILS.AppendChild(OBJECTSTORE);


                MTOMURL.AppendChild(OBJECTSTOREDETAILS);
            }
            doc.DocumentElement.AppendChild(MTOMURL);

            //save back
            doc.Save(FemXmlPath);
        }

        /// <summary>
        /// This method will get all Content Engine URL present in FemDetails.xml file
        /// </summary>
        /// <param name="rootNodeName">Root node name in femconfig.xml file</param>
        /// <param name="noadName">Node name in femconfig.xml file</param>
        /// <returns></returns>
        public static List<string> getFemUrls(string rootNodeName, string noadName, string FemXmlPath)
        {

            try
            {

                XmlDocument xml = new XmlDocument();

                XDocument xmldoc = XDocument.Load(FemXmlPath);

                xml.LoadXml(Convert.ToString(xmldoc));
                XmlNodeList xnList = xml.SelectNodes(rootNodeName);

                foreach (XmlNode xn in xnList)
                {
                    FemURLs.Add(xn.SelectSingleNode(noadName).InnerText);
                }

            }
            catch (Exception ex)
            {
                // throw new Exception("Error " + ex.Message.ToString());

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getFemUrls", "FileNetControllers", 1);

            }
            return FemURLs;

        }


        /// <summary>
        /// Generates folderdetails.xml file which is a blue print of 
        /// </summary>
        public void genarateFolderStructureInXml(string URL, string UserName, string Password, string FolderXmlPath)
        {
            try
            {
                treeView1.Nodes.Clear();
                string path = "/";
                //   /\Files_System
                 
                List<string> objectStore = getobjectstore(URL);

                for (int i = 0; i < objectStore.Count; i++)
                {

                    IObjectStore os = FetchOS(objectStore[i]);
                    FolderUtil.OS = os;
                    try
                    {
                        IFolder root = FolderUtil.FetchFolder(FolderUtil.OS, path);

                        IReferentialContainmentRelationshipSet rcrSet = FolderUtil.GetFolderContainees(root);


                        IFolderSet fs = FolderUtil.GetSubFolders(root);

                        IEnumerator ie1 = fs.GetEnumerator();

                        List<string> lstFolders = new List<string>();
                        while (ie1.MoveNext())
                        {

                            StringBuilder sbChaildNode = new StringBuilder();

                            IFolder f = (IFolder)ie1.Current;

                            string folderName = FolderUtil.GetFolderName(f);

                            if (folderName != "Access Roles" && folderName != "ClbRoles" && folderName != "ClbTeamspace Templates" && folderName != "ClbTeamspace Templates" && folderName != "ClbTeamspaces" && folderName != "Preferences" && folderName != "CodeModules")
                            {
                                lstFolders.Add(folderName);
                            }
                        }


                        if (lstFolders.Count > 0)
                        {
                            TreeNode tm = new TreeNode(objectStore[i]);
                            treeView1.Nodes.Add(tm);
                            creatrtree(tm, lstFolders, objectStore[i]);

                        }


                    }
                    catch (EngineRuntimeException ere)
                    {
                        LogInfo.RegisterLogInfo("Error :" + ere.Message, "genarateFolderStructureInXml", "FileNetControllers", 1);
                    }
                }

                if (File.Exists(FolderXmlPath))
                {
                    File.Delete(FolderXmlPath);
                }

                TreeViewToXml(treeView1, FolderXmlPath);

            }
            catch (Exception exe)
            {

                LogInfo.RegisterLogInfo("Error :" + exe.Message, "genarateFolderStructureInXml", "FileNetControllers", 1);
                //throw new Exception("Error occurred while creating Folder structure xml file :  " + exe.Message);
            }

        }
         

        public void creatrtree(TreeNode parent, List<string> path, string OSname)
        {

            int cp = path.Count();
            for (int k = 0; cp > k; k++)
            {
                TreeNode scn = new TreeNode(Path.GetFileNameWithoutExtension(path[k].ToString()));
                parent.Nodes.Add(scn);
                List<string> getsubdir = new List<string>();
                // Get Sub Folders
                try
                {
                    if (parent.Text != OSname)
                    {
                        getsubdir = getSubFolder(@"/\" + parent.FullPath.Replace(OSname + @"\", "") + @"\" + path[k]); //Directory.GetDirectories(path[k].ToString()).ToList();


                    }
                    else
                    {
                        getsubdir = getSubFolder(@"/\" + path[k]);

                    }


                }
                catch(Exception ex)

                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "creatrtree", "FileNetControllers", 1);

                    getsubdir = getSubFolder(@"/\" + path[k]);
                }

                if (getsubdir.Count() > 0)
                {
                    creatrtree(scn, getsubdir, OSname);
                }
            }


        }

        /// <summary>
        /// Will return sub folder collection
        /// </summary>
        /// <param name="parentFolderName">Parent Folder name in CE</param>
        /// <returns></returns>
        public List<string> getSubFolder(string parentFolderName)
        {
            List<string> folderNames = new List<string>();
            try
            {
                IFolder root = FolderUtil.FetchFolder(FolderUtil.OS, parentFolderName);

                IReferentialContainmentRelationshipSet rcrSet = FolderUtil.GetFolderContainees(root);


                IFolderSet fs = FolderUtil.GetSubFolders(root);
                IEnumerator ie1 = fs.GetEnumerator();
                while (ie1.MoveNext())
                {
                    IFolder f = (IFolder)ie1.Current;
                    string folderName = FolderUtil.GetFolderName(f);
                    if (folderName != "Test" && folderName != "CodeModules" && folderName != "IBM Case Manager")
                    {
                        folderNames.Add(folderName);
                    }
                }

            }
            catch (EngineRuntimeException exe)
            {
                LogInfo.RegisterLogInfo("Error :" + exe.Message, "getSubFolder", "FileNetControllers", 1);

            }
            return folderNames;
        }

        /// <summary>
        /// Binds all object class names in FemDetails.XML
        /// </summary>
        /// <param name="cmbObjectStore">Combo box which will bind all object store names</param>
        public void bindDropDownObjectStore(ComboBox cmbObjectStore, string URL, string FemDetailsXMLFileFullpath)
        {
            try
            {

                XmlDocument xml = new XmlDocument();

                XDocument xmldoc = XDocument.Load(FemDetailsXMLFileFullpath);

                xml.LoadXml(Convert.ToString(xmldoc));
                XmlNodeList xnMTOMURL = xml.SelectNodes("FEM/MTOMURL");
                try
                {
                    foreach (XmlNode xmlURL in xnMTOMURL)
                    {

                        if (xmlURL.SelectSingleNode("CEURL").InnerText == URL)
                        {
                            XmlNodeList xnObjectStores = xmlURL.SelectNodes("OBJECTSTOREDETAILS/OBJECTSTORE");
                            cmbObjectStore.Items.Clear();
                            foreach (XmlNode xnObjectStore in xnObjectStores)
                            {
                                cmbObjectStore.Items.Add(xnObjectStore.SelectSingleNode("NAME").InnerText);
                            }
                        }
                    }
                }
                catch (Exception exe)
                {
                    LogInfo.RegisterLogInfo("Error :" + exe.Message, "bindDropDownObjectStore", "FileNetControllers", 1);
                    //   throw new Exception("Error message while binding object store details to drop down Error Message :"+exe.Message);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "bindDropDownObjectStore", "FileNetControllers", 1);
                //  throw new Exception("Error message while binding object store details to drop down Error Message :"+ex.Message);
            }
        }

        /// <summary>
        /// Binds all Document class names in FemDetails.XML
        /// </summary>
        /// <param name="objectStoreName">object store name in CE</param>
        /// <param name="cmbDocumentClass">Combo box which will bind document class with respect to object store name</param>
        public  void bindDropDownDocumentStore(string objectStoreName, ComboBox cmbDocumentClass, string URL, string FemDetailsXMLFileFullpath)
        {
            try
            {
                XmlDocument xml = new XmlDocument();
                XDocument xmldoc = XDocument.Load(FemDetailsXMLFileFullpath);

                xml.LoadXml(Convert.ToString(xmldoc));
                XmlNodeList xnMTOMURL = xml.SelectNodes("FEM/MTOMURL");

                foreach (XmlNode xmlURL in xnMTOMURL)
                {

                    if (xmlURL.SelectSingleNode("CEURL").InnerText == URL)
                    {
                        XmlNodeList xnObjectStores = xmlURL.SelectNodes("OBJECTSTOREDETAILS/OBJECTSTORE");
                        foreach (XmlNode xnObjectStore in xnObjectStores)
                        {
                            if (xnObjectStore.SelectSingleNode("NAME").InnerText == objectStoreName)
                            {

                                XmlNodeList xnDocClassNames = xnObjectStore.SelectNodes("DOCUMENTCLASS");
                                cmbDocumentClass.Items.Clear();
                                foreach (XmlNode xnClassName in xnDocClassNames)
                                {
                                    cmbDocumentClass.Items.Add(xnClassName.SelectSingleNode("NAME").InnerText);
                                }
                            }

                        }
                    }
                }
            }
            catch(Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "bindDropDownDocumentStore", "FileNetControllers", 1);
            }

        }

        /// <summary>
        /// This method will return logical data table contains rows and columns which will bind to first grid in frmTemplateDesigner.cs
        /// </summary>
        /// <param name="objectStoreName">Object store name in CE</param>
        /// <param name="DocumentClass">Document class name in CE</param>
        /// <returns>Data Table</returns>
        public  DataTable bindClassProperties(string url,string objectStoreName, string DocumentClass, string FemDetailsXMLFileFullpath)
        {

            DataTable table = new DataTable();
            DataColumn col1 = new DataColumn("DISPLAYNAME");
            DataColumn col2 = new DataColumn("DESCRIPTION");
            DataColumn col3 = new DataColumn("DATATYPE");
            DataColumn col4 = new DataColumn("LENGTH");
            DataColumn col5 = new DataColumn("DEFAULT VALUE");

            col1.DataType = typeof(string);
            col2.DataType = typeof(string);
            col3.DataType = typeof(string);
            col4.DataType = typeof(string);
            col5.DataType = typeof(string);
            table.Columns.Add(col1);
            table.Columns.Add(col2);
            table.Columns.Add(col3);
            table.Columns.Add(col4);
            table.Columns.Add(col5);

            try
            {

                XmlDocument xml = new XmlDocument();

                XDocument xmldoc = XDocument.Load(FemDetailsXMLFileFullpath);
 
                xml.LoadXml(Convert.ToString(xmldoc));
                XmlNodeList xnMTOMURL = xml.SelectNodes("FEM/MTOMURL");

                foreach (XmlNode xmlURL in xnMTOMURL)
                {

                    if (xmlURL.SelectSingleNode("CEURL").InnerText == url)
                    {
                        XmlNodeList xnObjectStores = xmlURL.SelectNodes("OBJECTSTOREDETAILS/OBJECTSTORE");
                        foreach (XmlNode xnObjectStore in xnObjectStores)
                        {
                            if (xnObjectStore.SelectSingleNode("NAME").InnerText == objectStoreName)
                            {

                                XmlNodeList xnDocClassNames = xnObjectStore.SelectNodes("DOCUMENTCLASS");
                                foreach (XmlNode xnClassName in xnDocClassNames)
                                {
                                    if (xnClassName.SelectSingleNode("NAME").InnerText == DocumentClass)
                                    {
                                        XmlNodeList xmlProperties = xnClassName.SelectNodes("PROPERTIES");
                                        foreach (XmlNode xnProp in xmlProperties)
                                        {
                                            DataRow row = table.NewRow();

                                            row[col1] = xnProp.SelectSingleNode("DISPLAYNAME").InnerText;
                                            row[col2] = xnProp.SelectSingleNode("DESCRIPTION").InnerText;
                                            row[col3] = xnProp.SelectSingleNode("DATATYPE").InnerText;
                                            row[col4] = xnProp.SelectSingleNode("LENGTH").InnerText;
                                            row[col5] = xnProp.SelectSingleNode("DEFAULTVALUE").InnerText;
                                            table.Rows.Add(row);
                                        }

                                    }
                                }

                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "bindClassProperties", "FileNetControllers", 1);
                //throw new Exception("Error " + ex.Message.ToString());
            }

            return table;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool GenerateXML(string XMLName,string URL,string UserName,string Password)
        {
            try
            {
                bool IsValid = false;
                string FolderPath = "FEMXML";
                FileNetController objFC = new FileNetController();
                // Create folder name FEMXML
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }
                // Genarate XML file 
                if (File.Exists(Path.Combine(FolderPath, XMLName + ".XML")))
                {
                    File.Delete(Path.Combine(FolderPath, XMLName + ".XML"));
                }

                //if (File.Exists(Path.Combine(FolderPath, XMLName + "_Folder.XML")))
                //{
                //    File.Delete(Path.Combine(FolderPath, XMLName + "_Folder.XML"));
                //}

                objFC.CheckAtleastOne_CEURL_Exist(Path.Combine(FolderPath, XMLName + ".XML"), URL, UserName, Password);

                if (!File.Exists(Path.Combine(FolderPath, XMLName + ".XML")) && !File.Exists(Path.Combine(FolderPath, XMLName + "_Folder.XML")))
                {
                    throw new Exception("FEM xml was not created");

                    if (File.Exists(Path.Combine(FolderPath, XMLName + ".XML")))
                    {
                        File.Delete(Path.Combine(FolderPath, XMLName + ".XML"));
                    }

                    if (File.Exists(Path.Combine(FolderPath, XMLName + "_Folder.XML")))
                    {
                        File.Delete(Path.Combine(FolderPath, XMLName + "_Folder.XML"));
                    }
                    IsValid = false;
                }
                else
                {
                    IsValid = true;
                }
                FolderPath = null;
                objFC = null;
                GC.Collect();
                return IsValid;
            }
            catch (Exception  ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GenerateXML", "FileNetControllers", 1);
                return false;
                //throw;
            }
           
        }

        #region Export

    

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treeView"></param>
        /// <param name="path"></param>
        public void TreeViewToXml(TreeView treeView, String path)
        {
            try
            {
                xmlDocument = new XmlDocument();
                xmlDocument.AppendChild(xmlDocument.CreateElement("FolderConfig"));
                XmlRekursivExport(xmlDocument.DocumentElement, treeView.Nodes);
                xmlDocument.Save(path);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "TreeViewToXml", "FileNetControllers", 1);
                
               // throw;
            }
           
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="treeView"></param>
        public void XmlToTreeView(String path, TreeView treeView)
        {
            try
            {
                xmlDocument = new XmlDocument();

                xmlDocument.Load(path);
                treeView.Nodes.Clear();
                XmlRekursivImport(treeView.Nodes, xmlDocument.DocumentElement.ChildNodes);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlToTreeView", "FileNetControllers", 1);
                //throw;
            }
           
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeElement"></param>
        /// <param name="treeNodeCollection"></param>
        /// <returns></returns>
        private XmlNode XmlRekursivExport(XmlElement nodeElement, TreeNodeCollection treeNodeCollection)
        {

            XmlElement xmlNode = null;

            XmlElement xmlMainNode = null;
            //  xmlMainNode = xmlDocument.CreateElement("OSFolderStructure");
            foreach (TreeNode treeNode in treeNodeCollection)
            {
                xmlMainNode = xmlDocument.CreateElement("ObjectStore");

                try
                {
                    xmlNode = xmlDocument.CreateElement("Name");
                    //  xmlNode.SetAttribute ("Value=",treeNode.Text);
                    // xmlNode.Value = treeNode.Text;
                    xmlNode.InnerText = Regex.Replace(treeNode.Text, @"[&]", "&amp");// treeNode.Text;
                }
                catch(Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport", "FileNetControllers", 1);
                }



                if (nodeElement != null)
                    xmlMainNode.AppendChild(xmlNode);
                nodeElement.AppendChild(xmlMainNode);
                if (treeNode.Nodes.Count > 0)
                {
                    XmlRekursivExport1(xmlMainNode, treeNode.Nodes, treeNode.Text);
                }
            }
            return xmlNode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeElement"></param>
        /// <param name="treeNodeCollection"></param>
        /// <param name="VALUE"></param>
        /// <returns></returns>
        private XmlNode XmlRekursivExport1(XmlElement nodeElement, TreeNodeCollection treeNodeCollection, string VALUE)
        {

            try
            {

          
            XmlElement xmlNode = null;

            XmlElement xmlMainNode = null;
            xmlMainNode = xmlDocument.CreateElement("Folders");
            xmlMainNode.SetAttribute("VALUE", VALUE);
            //nodeElement.AppendChild(xmlMainNode);
            foreach (TreeNode treeNode in treeNodeCollection)
            {

                //  xmlNode = xmlDocument.CreateElement("mits" + treeNode.Text.TrimStart().TrimEnd().Replace("&", "specialcharacters").Replace(" ", "MITS"));
                try
                {
                    xmlNode = xmlDocument.CreateElement("FolderName");
                    //  xmlNode.SetAttribute("Value=", treeNode.Text);
                    // xmlNode.Value = treeNode.Text;
                    xmlNode.InnerText = Regex.Replace(treeNode.Text, @"[&]", "&amp");// treeNode.Text;
                }
                catch(Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport1", "FileNetControllers", 1);
                }
                try
                {
                    if (nodeElement != null)
                        xmlMainNode.AppendChild(xmlNode);
                    nodeElement.AppendChild(xmlMainNode);

                }
                catch(Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport1", "FileNetControllers", 1);

                }



                if (treeNode.Nodes.Count > 0)
                {
                    XmlRekursivExport2(xmlMainNode, treeNode.Nodes, treeNode.Text);
                }
            }
            return xmlNode;
            }
            catch (Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport1", "FileNetControllers", 1);
                return null;
               // throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nodeElement"></param>
        /// <param name="treeNodeCollection"></param>
        /// <param name="VALUE"></param>
        /// <returns></returns>
        private XmlNode XmlRekursivExport2(XmlElement nodeElement, TreeNodeCollection treeNodeCollection, string VALUE)
        {
            XmlElement xmlNode = null;

            XmlElement xmlMainNode = null;



            xmlMainNode = xmlDocument.CreateElement("SubFolders");
            //  xmlMainNode.SetAttribute("VALUE", VALUE);
            foreach (TreeNode treeNode in treeNodeCollection)
            {
                //  xmlNode = xmlDocument.CreateElement("mits" + treeNode.Text.TrimStart().TrimEnd().Replace("&", "specialcharacters").Replace(" ", "MITS"));
                try
                {
                    xmlNode = xmlDocument.CreateElement("FolderName");
                    // xmlNode.SetAttribute("Value=", treeNode.Text);
                    // xmlNode.Value = treeNode.Text;
                    xmlNode.InnerText = Regex.Replace(treeNode.Text, @"[&]", "&amp");// treeNode.Text;
                }
                catch(Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport2", "FileNetControllers", 1);
                }
                try
                {
                    if (nodeElement != null)
                        xmlMainNode.AppendChild(xmlNode);
                    nodeElement.AppendChild(xmlMainNode);
                }
                catch(Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivExport2", "FileNetControllers", 1);
                }



                if (treeNode.Nodes.Count > 0)
                {
                    XmlRekursivExport2(xmlMainNode, treeNode.Nodes, treeNode.Text);
                }
            }
            return xmlNode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="elem"></param>
        /// <param name="xmlNodeList"></param>
        private void XmlRekursivImport(TreeNodeCollection elem, XmlNodeList xmlNodeList)
        {
            try
            {
                TreeNode treeNode;
                foreach (XmlNode myXmlNode in xmlNodeList)
                {
                    // treeNode = new TreeNode(myXmlNode.Attributes["value"].Value);
                    treeNode = new TreeNode(myXmlNode.InnerText.ToString());

                    if (myXmlNode.ChildNodes.Count > 0)
                    {
                        XmlRekursivImport(treeNode.Nodes, myXmlNode.ChildNodes);
                    }
                    elem.Add(treeNode);
                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "XmlRekursivImport", "FileNetControllers", 1);
               // throw;
            }
         
        }

      


        #endregion


        /// <summary>
        /// Content Engine Login
        /// </summary>
        /// <param name="uri"></param>
        /// <param name="username"></param>
        /// <param name="pwd"></param>
        /// <param name="osname"></param>
        /// <returns></returns>
        public bool fnLogon(string uri, string username, string pwd, string osname)
        {
            bool fnLogon = false;

            UsernameToken vUserToken = default(UsernameToken);
            try
            {
                if (uri.ToUpper().Contains("HTTPS"))
                {
                    //ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "Your Oauth token");

                    // System.Net.ServicePointManager.ServerCertificateValidationCallback = (senderX, certificate, chain, sslPolicyErrors) => { return true; };
                }

                vUserToken = new UsernameToken(username, pwd, PasswordOption.SendPlainText);
                UserContext.SetProcessSecurityToken(vUserToken);
                //getting Connection using URL
                ISTOP8objCECon = Factory.Connection.GetConnection(uri);
                //Getting Domain Name using connection
                ISTOP8objCEDom = Factory.Domain.GetInstance(ISTOP8objCECon, null);
                //Getting Object Store Name
                ISTOP8objCEOS = Factory.ObjectStore.FetchInstance(ISTOP8objCEDom, osname, null);
                   fnLogon = true;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "fnLogon", "", 1);

            }
            return fnLogon;
        }

        public  IDocument FetchDocByID(IObjectStore os, String id)
        {
            Id ID = new Id(id);
            IDocument doc = Factory.Document.FetchInstance(os, ID, null);

           
            return doc;
        }

        public  void WriteContentToFile(IDocument doc, String path)
        {

            String fileName = doc.Id.ToString();
            String file = Path.Combine(path, fileName);
            try
            {
                FileStream fs = new FileStream(file, FileMode.CreateNew);
                BinaryWriter bw = new BinaryWriter(fs);
                Stream s = doc.AccessContentStream(0);
                byte[] data = new byte[s.Length];
                s.Read(data, 0, data.Length);
                s.Close();
                bw.Write(data);
                bw.Close();
                fs.Close();
            }
            catch (Exception e)
            {
                System.Console.WriteLine(e.StackTrace);
            }
        }

        public bool fnLogonOld(string uri, string username, string pwd, string osname)
        {
            bool fnLogon = false;

            UsernameToken vUserToken = default(UsernameToken);
            try
            {
                vUserToken = new UsernameToken(username, pwd, PasswordOption.SendPlainText);
                UserContext.SetProcessSecurityToken(vUserToken);
                //getting Connection using URL
                OLDISTOP8objCECon = Factory.Connection.GetConnection(uri);
                //Getting Domain Name using connection
                OLDISTOP8objCEDom = Factory.Domain.GetInstance(OLDISTOP8objCECon, null);
                //Getting Object Store Name
                OLDISTOP8objCEOS = Factory.ObjectStore.FetchInstance(OLDISTOP8objCEDom, osname, null);
                fnLogon = true;
                return fnLogon;
            }
            catch (Exception ex)
            {
                MonitorBusinessObjects.ErrorInfo = ex.Message;
                LogInfo.RegisterLogInfo("Error:" + ex.Message, "fnLogonOld", "", 1);
                return fnLogon;

            }
          
        }  

    }
}
