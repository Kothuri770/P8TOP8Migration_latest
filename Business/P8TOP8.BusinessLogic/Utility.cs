// <copyright file="Utility.cs" company="Microsoft">
//    Copyright 2013 Microsoft Corporation
// 
//    Licensed under the Apache License, Version 2.0 (the "License");
//    you may not use this file except in compliance with the License.
//    You may obtain a copy of the License at
//      http://www.apache.org/licenses/LICENSE-2.0
// 
//    Unless required by applicable law or agreed to in writing, software
//    distributed under the License is distributed on an "AS IS" BASIS,
//    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//    See the License for the specific language governing permissions and
//    limitations under the License.
// </copyright>
// -----------------------------------------------------------------------------------------

namespace Business
{
    using System;
    using Microsoft.Azure;
    using Microsoft.WindowsAzure.Storage;
    using System.Configuration;

    /// <summary>
    /// Utility class for encryption samples.
    /// </summary>
    public static class Utility
    {
        /// <summary>
        /// Creates a storage account object from the connection string specified in the configuration.
        /// </summary>
        /// <returns>The storage account object.</returns>
        public static CloudStorageAccount CreateStorageAccountFromConnectionString()
        {
            string storageConnectionString = Convert.ToString(ConfigurationSettings.AppSettings["storageConnectionString"]);
            CloudStorageAccount storageAccount;
            try
            {
                storageAccount = CloudStorageAccount.Parse(storageConnectionString);
            }
            catch (FormatException)
            {
                throw;
            }
            catch (ArgumentException)
            {
                throw;
            }

            return storageAccount;
        }
    }
}
