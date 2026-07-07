

using System;
using System.Collections.Generic;
using System.Text;
using FileNet.Api.Core;
using FileNet.Api.Collection;
using P8TOP8.Logger;

namespace P8TOP8.BusinessLogic
{
    //
    // This class provides static methods to make API calls
    // to Content Engine.
    //
    public class FolderUtil
    {
        private static IObjectStore os;

        //
        // Provides the getter and setter for currently
        // selected ObjectStore by the user.
        //
        public static IObjectStore OS
        {
            set
            {
                os = value;
            }
            get
            {
                return os;
            }
        }

        //
        // API call to CE to fetch Folder instance from supplied ObjectStore
        // and path.
        //
        public static IFolder FetchFolder(IObjectStore os, String fPath)
        {
            try
            {

                IFolder f = Factory.Folder.FetchInstance(os, fPath, null);
                return f;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "FetchFolder", "FolderUtil", 1);
                return null;
            }
        }

        //
        // API call to CE to retrieve sub folders of the specified
        // Folder instance.
        //
        public static IFolderSet GetSubFolders(IFolder f)
        {
            try
            {
                IFolderSet fs = f.SubFolders;

                return fs;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetSubFolders", "FolderUtil", 1);
                return null;
                
                //throw;
            }
          
        }

        //
        // API call to CE to retrieve Name property of the specified
        // Folder instance.
        //
        public static String GetFolderName(IFolder f)
        {

            String name = f.Name;

            return name;
        }

        //
        // API call to CE to retrieve containees of specified Folder instance. 
        // It returns ReferentialContainmentRelationshipSet. You can iterate the
        // ReferentialContainmentRelationshipSet  to get ReferentialContainmentRelationship objects,
        // from which Documents and CustomObjects can be retrieved. 
        //
        public static IReferentialContainmentRelationshipSet GetFolderContainees(IFolder f)
        {
            try
            {
                IReferentialContainmentRelationshipSet rcrSet = f.Containees;
                return rcrSet;
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetFolderContainees", "FolderUtil", 1);
                return null;
               // throw;
            }
          
        }

        //
        // API call to Content Engine to retrieve ContainmentName property of 
        // ReferentialContainmentRelationship object.
        //
        public static String GetContainmentName(IReferentialContainmentRelationship rcr)
        {
            try
            {
                String name = rcr.ContainmentName;
                return name;
            }
            catch (Exception ex)
            {

                LogInfo.RegisterLogInfo("Error :" + ex.Message, "GetContainmentName", "FolderUtil", 1);
                return null;
                //throw;
            }
          
        }
    }
}
