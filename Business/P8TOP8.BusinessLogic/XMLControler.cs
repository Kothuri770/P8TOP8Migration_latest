using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Data;
using System.IO;
using System.Collections;
using P8TOP8.BusinessObjects;
using P8TOP8.Logger;
namespace P8TOP8.BusinessLogic
{
    /// <summary>
    /// 
    /// </summary>
    public class XMLControler
    {
        /// <summary>
        /// 
        /// </summary>

        ConfigurationBusinessObjects objConfigurationBusinessObjects = new ConfigurationBusinessObjects();
        public string xmlFileName = Path.Combine(Path.GetDirectoryName(System.AppDomain.CurrentDomain.BaseDirectory), @"ISTOP8Config.XML");
        /// <summary>
        /// 
        /// </summary>
        public XMLControler()
        {
            try
            {


                if (!File.Exists(xmlFileName))
                {

                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(xmlFileName, true))
                    {
                        file.WriteLine("<ISTOP8Config><SQL><HostName></HostName><DatabaseName></DatabaseName><UserName></UserName><Password></Password><DataSourceDesc></DataSourceDesc><PortNumber></PortNumber></SQL><FileNet><MTOMURL></MTOMURL><FEMUserName></FEMUserName><FEMPassword></FEMPassword><ObjectStore></ObjectStore><MTOMURL2></MTOMURL2><FEMUserName2></FEMUserName2><FEMPassword2></FEMPassword2><ObjectStore2></ObjectStore2></FileNet></ISTOP8Config>");
                        file.Dispose();
                    }

                }
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "XMLControler", "XMLControler", 1);
                //throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlFileName"></param>
        /// <param name="RootNodeName"></param>
        /// <param name="NodeName"></param>
        /// <param name="value"></param>


        /// <summary>
        /// 
        /// </summary>
        /// <param name="RootNodeName"></param>
        /// <param name="NodeName"></param>
        /// <param name="value"></param>
        public void writeXmlData(string xmlName, string RootNodeName, ConfigurationBusinessObjects objConfigurationBusinessObjects)
        {
            try
            {
                XmlDocument xml = new XmlDocument();
                try
                {
                    xml.Load(xmlName);
                }
                catch
                {
                    // If file is missing or invalid, create minimal structure
                    xml.LoadXml("<ISTOP8Config></ISTOP8Config>");
                }

                XmlNodeList xnList = xml.SelectNodes(RootNodeName);
                if (xnList == null || xnList.Count == 0)
                {
                    string[] parts = RootNodeName.Split('/');
                    if (parts.Length == 2)
                    {
                        XmlNode root = xml.SelectSingleNode(parts[0]);
                        if (root == null)
                        {
                            root = xml.CreateElement(parts[0]);
                            xml.AppendChild(root);
                        }
                        XmlNode newNode = xml.CreateElement(parts[1]);
                        root.AppendChild(newNode);
                        xnList = xml.SelectNodes(RootNodeName);
                    }
                }

                foreach (XmlNode xn in xnList)
                {
                    try
                    {
                        if (objConfigurationBusinessObjects.SourceSystem == "Database")
                        {
                            SetNodeValue(xml, xn, "HostName", objConfigurationBusinessObjects.HostName);
                            SetNodeValue(xml, xn, "DatabaseName", objConfigurationBusinessObjects.DatabaseName);
                            SetNodeValue(xml, xn, "UserName", objConfigurationBusinessObjects.UserName);
                            SetNodeValue(xml, xn, "Password", objConfigurationBusinessObjects.Password);
                            SetNodeValue(xml, xn, "DataSourceDesc", objConfigurationBusinessObjects.DataSourceDesc);
                            SetNodeValue(xml, xn, "PortNumber", objConfigurationBusinessObjects.PortNumber);
                        }
                        else
                        {
                            SetNodeValue(xml, xn, "MTOMURL", objConfigurationBusinessObjects.MtomUrl);
                            SetNodeValue(xml, xn, "FEMUserName", objConfigurationBusinessObjects.FemUserName);
                            SetNodeValue(xml, xn, "FEMPassword", objConfigurationBusinessObjects.FemPassword);
                            SetNodeValue(xml, xn, "ObjectStore", objConfigurationBusinessObjects.ObjectStore);
                            SetNodeValue(xml, xn, "MTOMURL2", objConfigurationBusinessObjects.MtomUrl2);
                            SetNodeValue(xml, xn, "FEMUserName2", objConfigurationBusinessObjects.FemUserName2);
                            SetNodeValue(xml, xn, "FEMPassword2", objConfigurationBusinessObjects.FemPassword2);
                            SetNodeValue(xml, xn, "ObjectStore2", objConfigurationBusinessObjects.ObjectStore2);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "writeXmlData", "XMLControler", 1);
                    }
                }
                xml.Save(xmlFileName);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "writeXmlData", "XMLControler", 1);
            }
        }

        private void SetNodeValue(XmlDocument doc, XmlNode parentNode, string nodeName, string value)
        {
            if (parentNode == null) return;
            XmlNode childNode = parentNode.SelectSingleNode(nodeName);
            if (childNode == null)
            {
                childNode = doc.CreateElement(nodeName);
                parentNode.AppendChild(childNode);
            }
            childNode.InnerText = value ?? "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="xmlFileName"></param>
        /// <param name="rootNodeName"></param>
        /// <param name="noadName"></param>
        /// <returns></returns>
        public ConfigurationBusinessObjects getXmlData(string xmlName, string rootNodeName, string SourceSystem)
        {

            try
            {

                XmlDocument xml = new XmlDocument();

                XDocument xmldoc = XDocument.Load(xmlName);
                string myXmlString = xmldoc.ToString();

                xml.LoadXml(myXmlString);
                XmlNodeList xnList = xml.SelectNodes(rootNodeName);

                foreach (XmlNode xn in xnList)
                {
                    try
                    {
                        if (SourceSystem == "DB2")
                        {
                            objConfigurationBusinessObjects.HostName = xn.SelectSingleNode("HostName").InnerText;
                            objConfigurationBusinessObjects.PortNumber = xn.SelectSingleNode("PortNumber").InnerText;
                            objConfigurationBusinessObjects.UserId = xn.SelectSingleNode("UserId").InnerText;
                            objConfigurationBusinessObjects.Password = xn.SelectSingleNode("Password").InnerText;
                            objConfigurationBusinessObjects.DatabaseName = xn.SelectSingleNode("DatabaseName").InnerText;
                            objConfigurationBusinessObjects.PortNumber = xn.SelectSingleNode("PortNumber").InnerText;
                        }
                        else
                        {
                            objConfigurationBusinessObjects.MtomUrl = xn.SelectSingleNode("MTOMURL").InnerText;
                            objConfigurationBusinessObjects.FemUserName = xn.SelectSingleNode("FEMUserName").InnerText;
                            objConfigurationBusinessObjects.FemPassword = xn.SelectSingleNode("FEMPassword").InnerText;
                            objConfigurationBusinessObjects.ObjectStore = xn.SelectSingleNode("ObjectStore").InnerText;
                        }

                    }
                    catch (Exception ex)
                    {

                        LogInfo.RegisterLogInfo("Error :" + ex.Message, "getXmlData", "XMLControler", 1);
                    }
                }
                xml = null;
                xmldoc = null;
                myXmlString = null;
                xnList = null;

            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getXmlData", "XMLControler", 1);
            }
            return objConfigurationBusinessObjects;
        }
        /// <summary>
        /// getReposiotryConfigDetails
        /// </summary>
        /// <param name="xmlName"></param>
        /// <param name="rootNode"></param>
        /// <param name="sourceSystem"></param>
        /// <returns></returns>
        public Hashtable getReposiotryConfigDetails(string xmlName, string rootNode, string sourceSystem)
        {
            Hashtable htbl = new Hashtable();
            XmlDocument xml = new XmlDocument();
            XDocument xmldoc = XDocument.Load(xmlName);
            xml.LoadXml(Convert.ToString(xmldoc));
            XmlNodeList xnList = xml.SelectNodes(rootNode);
            foreach (XmlNode xn in xnList)
            {
                try
                {
                    //if (sourceSystem == "Oracle")
                    //{
                    //    htbl.Add("DataSource", xn.SelectSingleNode("DataSource").InnerText);
                    //    htbl.Add("UserName", xn.SelectSingleNode("UserName").InnerText);
                    //    htbl.Add("Password", xn.SelectSingleNode("Password").InnerText);
                    //}
                    if (sourceSystem == "SQL")
                    {
                        htbl.Add("HostName", xn.SelectSingleNode("HostName").InnerText);
                        htbl.Add("DatabaseName", xn.SelectSingleNode("DatabaseName").InnerText);
                        htbl.Add("UserName", xn.SelectSingleNode("UserName").InnerText);
                        htbl.Add("Password", xn.SelectSingleNode("Password").InnerText);
                        htbl.Add("PortNumber", xn.SelectSingleNode("PortNumber").InnerText);

                    }
                    else
                    {
                        htbl.Add("MTOMURL", xn.SelectSingleNode("MTOMURL").InnerText);
                        htbl.Add("FEMUserName", xn.SelectSingleNode("FEMUserName").InnerText);
                        htbl.Add("FEMPassword", xn.SelectSingleNode("FEMPassword").InnerText);
                        htbl.Add("ObjectStore", xn.SelectSingleNode("ObjectStore").InnerText);
                        htbl.Add("MTOMURL2", xn.SelectSingleNode("MTOMURL2").InnerText);
                        htbl.Add("FEMUserName2", xn.SelectSingleNode("FEMUserName2").InnerText);
                        htbl.Add("FEMPassword2", xn.SelectSingleNode("FEMPassword2").InnerText);
                        htbl.Add("ObjectStore2", xn.SelectSingleNode("ObjectStore2").InnerText);
                    }
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "getReposiotryConfigDetails", "XMLControler", 1);
                }
            }
            return htbl;
        }


        public Hashtable getReposiotryConfigDetailsIS(string xmlName, string rootNode, string sourceSystem)
        {
            Hashtable htbl = new Hashtable();
            XmlDocument xml = new XmlDocument();
            XDocument xmldoc = XDocument.Load(xmlName);
            xml.LoadXml(Convert.ToString(xmldoc));
            XmlNodeList xnList = xml.SelectNodes(rootNode);
            foreach (XmlNode xn in xnList)
            {
                try
                {
                    if (sourceSystem == "DB2")
                    {
                        htbl.Add("HostName", xn.SelectSingleNode("HostName").InnerText);
                        htbl.Add("PortNumber", xn.SelectSingleNode("PortNumber").InnerText);
                        htbl.Add("UserId", xn.SelectSingleNode("UserId").InnerText);
                        htbl.Add("Password", xn.SelectSingleNode("Password").InnerText);
                        htbl.Add("DatabaseName", xn.SelectSingleNode("DatabaseName").InnerText);
                    }
                    else
                    {
                        htbl.Add("MTOMURL", xn.SelectSingleNode("MTOMURL").InnerText);
                        htbl.Add("FEMUserName", xn.SelectSingleNode("FEMUserName").InnerText);
                        htbl.Add("FEMPassword", xn.SelectSingleNode("FEMPassword").InnerText);
                        htbl.Add("ObjectStore", xn.SelectSingleNode("ObjectStore").InnerText);
                    }
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "getReposiotryConfigDetails", "XMLControler", 1);
                }
            }
            return htbl;
        }
        /// <summary>
        /// DataTableskeleton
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
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DataTableskeleton", "XMLControler", 1);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootNode"></param>
        /// <param name="subnode"></param>
        /// <param name="nodeval"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public Hashtable getDocRoboReposiotryConfigDetails(string rootNode, string subnode, string nodeval, int type)
        {
            Hashtable htbl = new Hashtable();
            XmlDocument xml = new XmlDocument();
            XDocument xmldoc = XDocument.Load(xmlFileName);
            xml.LoadXml(Convert.ToString(xmldoc));
            XmlNodeList xnList = xml.SelectNodes(rootNode);
            foreach (XmlNode xn in xnList)
            {
                try
                {
                    XmlNodeList xnJobList = xn.SelectNodes(subnode);
                    foreach (XmlNode configDetails in xnJobList)
                    {

                        try
                        {
                            switch (type)
                            {
                                case 0:
                                    if (configDetails.SelectSingleNode("ISName").InnerText == nodeval)
                                    {
                                        htbl.Add("ConnectionString", configDetails.SelectSingleNode("ConnectionString").InnerText);
                                        htbl.Add("UserName", configDetails.SelectSingleNode("UserName").InnerText);
                                        htbl.Add("Password", configDetails.SelectSingleNode("Password").InnerText);
                                        htbl.Add("DataSourceDesc", configDetails.SelectSingleNode("DataSourceDesc").InnerText);
                                        htbl.Add("ServerName", configDetails.SelectSingleNode("ServerName").InnerText);
                                        htbl.Add("DocumentClass", configDetails.SelectSingleNode("DocumentClass").InnerText);
                                        htbl.Add("Library", configDetails.SelectSingleNode("Library").InnerText);
                                        htbl.Add("AdminID", configDetails.SelectSingleNode("AdminID").InnerText);
                                        htbl.Add("AdminPassword", configDetails.SelectSingleNode("AdminPassword").InnerText);

                                    }
                                    break;

                                case 1:
                                    if (configDetails.SelectSingleNode("CSName").InnerText == nodeval)
                                    {
                                        htbl.Add("ConnectionString", configDetails.SelectSingleNode("ConnectionString").InnerText);
                                        htbl.Add("UserName", configDetails.SelectSingleNode("UserName").InnerText);
                                        htbl.Add("Password", configDetails.SelectSingleNode("Password").InnerText);
                                        htbl.Add("DataSourceDesc", configDetails.SelectSingleNode("DataSourceDesc").InnerText);
                                        htbl.Add("ServerName", configDetails.SelectSingleNode("ServerName").InnerText);
                                        htbl.Add("DocumentClass", configDetails.SelectSingleNode("DocumentClass").InnerText);
                                        htbl.Add("AdminID", configDetails.SelectSingleNode("AdminID").InnerText);
                                        htbl.Add("AdminPassword", configDetails.SelectSingleNode("AdminPassword").InnerText);

                                    }
                                    break;

                                case 2:
                                    if (configDetails.SelectSingleNode("FileNetName").InnerText == nodeval)
                                    {
                                        htbl.Add("ConnectionString", configDetails.SelectSingleNode("ConnectionString").InnerText);
                                        htbl.Add("UserName", configDetails.SelectSingleNode("UserName").InnerText);
                                        htbl.Add("Password", configDetails.SelectSingleNode("Password").InnerText);
                                        htbl.Add("ObjectStore", configDetails.SelectSingleNode("ObjectStore").InnerText);
                                        //htbl.Add("DocClass", configDetails.SelectSingleNode("DocClass").InnerText);
                                        //htbl.Add("FolderPath", configDetails.SelectSingleNode("FolderPath").InnerText);  
                                    }
                                    break;

                                default:
                                    break;
                            }

                        }
                        catch (Exception ex)
                        {
                            LogInfo.RegisterLogInfo("Error :" + ex.Message, "getDocRoboReposiotryConfigDetails", "XMLControler", 1);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogInfo.RegisterLogInfo("Error :" + ex.Message, "getDocRoboReposiotryConfigDetails", "XMLControler", 1);
                }

            }
            return htbl;
        }
    }
}
