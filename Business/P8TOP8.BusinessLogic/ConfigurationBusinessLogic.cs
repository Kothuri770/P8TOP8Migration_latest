
namespace P8TOP8.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Collections;
    using P8TOP8.BusinessObjects;
    using P8TOP8.Logger;
    using P8TOP8.DataAccess;
    public class ConfigurationBusinessLogic
    {
        #region Configuration Business Logic objects Declaration
        PasswordHashing objPasswordHashing = new PasswordHashing();
        XMLControler objXMLControler = new XMLControler();
        FileNetController objFileNetController = new FileNetController();
        ConfigurationBusinessObjects objConfigurationBusinessObjects = new ConfigurationBusinessObjects();
        #endregion
        /// <summary>
        /// Encrypting String
        /// </summary>
        /// <param name="encryptText"></param>
        /// <returns></returns>
        public string EncryptString(string encryptText)
        {
            return objPasswordHashing.EncryptString(encryptText);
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

        public bool GetOracleConnection(string strConnectionString)
        {
            OracleServer objOracleServer = new OracleServer();
            return objOracleServer.HasConnection(strConnectionString);
        }
        public bool GetsqlConnection(string strConnectionString)
        {
            SqlServer objSqlServer = new SqlServer();
            return objSqlServer.HasConnection(strConnectionString);
        }
        public bool GetPostgreSQLConnection(string strConnectionString)
        {
            PostgreSQL objPostgreSQLServer = new PostgreSQL();
            return objPostgreSQLServer.HasConnection(strConnectionString);
        }
        /// <summary>
        /// Generating FEM XML
        /// </summary>
        /// <param name="XMLName"></param>
        /// <param name="URL"></param>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public bool GenerateXML(string XMLName, string URL, string UserName, string Password)
        {
            return objFileNetController.GenerateXML(XMLName, URL, UserName, Password);
        }
        /// <summary>
        /// Write Xml
        /// </summary>
        /// <param name="xmlName"></param>
        /// <param name="RootNodeName"></param>
        /// <param name="objConfigurationBusinessObjects"></param>
        public void writeXmlData(string xmlName, string RootNodeName, ConfigurationBusinessObjects objConfigurationBusinessObjects)
        {
            objXMLControler.writeXmlData(xmlName, RootNodeName, objConfigurationBusinessObjects);
        }
        /// <summary>
        /// FEM Connection
        /// </summary>
        /// <param name="url"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool Connection(string url, string username, string password)
        {
            return objFileNetController.Connection(url, username, password);
        }
        /// <summary>
        /// Getting XML Data
        /// </summary>
        /// <param name="xmlName"></param>
        /// <param name="rootNodeName"></param>
        /// <param name="SourceSystem"></param>
        /// <returns></returns>
        public ConfigurationBusinessObjects getXmlData(string xmlName, string rootNodeName, string SourceSystem)
        {
            return objXMLControler.getXmlData(xmlName, rootNodeName, SourceSystem);
        }
        /// <summary>
        /// Get Repository Details
        /// </summary>
        /// <param name="xmlName"></param>
        /// <param name="rootNodeName"></param>
        /// <param name="SourceSystem"></param>
        /// <returns></returns>
        public ConfigurationBusinessObjects getReposiotryConfigDetails(string xmlName, string rootNodeName, string SourceSystem)
        {
            try
            {
                Hashtable hstbl = objXMLControler.getReposiotryConfigDetails(xmlName, rootNodeName, SourceSystem);
                if (SourceSystem == "SQL")
                {
                    objConfigurationBusinessObjects.HostName = Convert.ToString(hstbl["HostName"]);
                    objConfigurationBusinessObjects.DatabaseName = Convert.ToString(hstbl["DatabaseName"]);
                    objConfigurationBusinessObjects.UserName = Convert.ToString(hstbl["UserName"]);
                    objConfigurationBusinessObjects.Password = Convert.ToString(hstbl["Password"]);
                    objConfigurationBusinessObjects.PortNumber = Convert.ToString(hstbl["PortNumber"]);
                }
                else
                {
                    objConfigurationBusinessObjects.MtomUrl = Convert.ToString(hstbl["MTOMURL"]);
                    objConfigurationBusinessObjects.FemUserName = Convert.ToString(hstbl["FEMUserName"]);
                    objConfigurationBusinessObjects.FemPassword = Convert.ToString(hstbl["FEMPassword"]);
                    objConfigurationBusinessObjects.ObjectStore = Convert.ToString(hstbl["ObjectStore"]);
                    objConfigurationBusinessObjects.MtomUrl2 = Convert.ToString(hstbl["MTOMURL2"]);
                    objConfigurationBusinessObjects.FemUserName2 = Convert.ToString(hstbl["FEMUserName2"]);
                    objConfigurationBusinessObjects.FemPassword2 = Convert.ToString(hstbl["FEMPassword2"]);
                    objConfigurationBusinessObjects.ObjectStore2 = Convert.ToString(hstbl["ObjectStore2"]);
                }
                return objConfigurationBusinessObjects;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "getReposiotryConfigDetails", "ConfigurationBusinessLogic", 1);
                return null;
            }
        }
        /// <summary>
        /// Oracle Connection
        /// </summary>
        /// <param name="strConnectionString"></param>
        /// <returns></returns>
    }
}
