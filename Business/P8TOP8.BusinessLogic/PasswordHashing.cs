using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using P8TOP8.BusinessObjects;
using P8TOP8.Logger;
namespace P8TOP8.BusinessLogic
{
    /// <summary>
    /// 
    /// </summary>
    public class PasswordHashing
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sData"></param>
        /// <returns></returns>
        public string EncryptString(string sData)
        {
            string encodedData = "";
            try
            {
                byte[] encData_byte = new byte[sData.Length];

                encData_byte = System.Text.Encoding.UTF32.GetBytes(sData);

                encodedData = Convert.ToBase64String(encData_byte);
            }
            catch (Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "EncryptString", "PasswordHashing", 1);
            } 
            return encodedData; 
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sData"></param>
        /// <returns></returns>
        public  string DecryptString(string sData)
        {
            string result = "";
            try
            {
                System.Text.UTF32Encoding encoder = new System.Text.UTF32Encoding();

                System.Text.Decoder utf32Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(sData);

                int charCount = utf32Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);

                char[] decoded_char = new char[charCount];

                utf32Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);

                result = new String(decoded_char);
            }
            catch(Exception ex)
            {
                LogInfo.RegisterLogInfo("Error :" + ex.Message, "DecryptString", "PasswordHashing", 1);
            } 
            return result;

        }
    }
}
