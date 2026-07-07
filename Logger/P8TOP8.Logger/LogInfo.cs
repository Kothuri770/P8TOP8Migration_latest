using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Configuration;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace P8TOP8.Logger
{
  public static  class LogInfo
    {
      /// <summary>
      /// Register Log
      /// </summary>
      /// <param name="_sMessage"></param>
      /// <param name="_sSource"></param>
      /// <param name="_sCaption"></param>
      /// <param name="_iLogOption"></param>
      public static void RegisterLogInfo(string _sMessage, string _sSource, string _sCaption, int _iLogOption)
      {
          //iLogOptions
          //------------------------------------
          //0 - No Log Recorded, only Displayed
          //1 - No Log Displayed, only Recorded
          //2 - Both Log Recorded and Displayed
          //------------------------------------
          string sMessage = _sMessage;
          string sSource = _sSource;
          string sCaption = _sCaption;
          int iLogOption = _iLogOption;

          try
          {
              //Creating Stream writer object
              StreamWriter objWriter = default(StreamWriter);
              //getting logfolder Path
              string logfolderPath = Path.GetDirectoryName(Application.ExecutablePath) + "\\LOG" + "/" + DateTime.Now.ToString("ddMMyyyy");
              string LogFile = logfolderPath + "/" + "AppErr" + DateTime.Now.ToString("ddMMyyyy") + ".Log";
              //creating fileinfo object
              FileInfo fi = new FileInfo(LogFile);
              //checking already log file exist or not
              if (File.Exists(LogFile))
              {
                  //Checking logfile size 
                  if (fi.Length > 524288)
                  {
                      string[] _files = Directory.GetFiles(logfolderPath + "/");
                      //Renaming existing Log file
                      Microsoft.VisualBasic.FileIO.FileSystem.RenameFile(LogFile, "AppErr" + DateTime.Now.ToString("ddMMyyyy") + "_" + _files.Length + ".Log");

                  }
              }

              if (iLogOption == 1 | iLogOption == 2)
              {

                  if (!File.Exists(LogFile))
                  {
                      if (!Directory.Exists(Path.GetDirectoryName(LogFile)))
                      {
                          try
                          {
                              Directory.CreateDirectory(Path.GetDirectoryName(LogFile));
                          }
                          catch (Exception ex)
                          {

                              return;
                          }
                      }
                      try
                      {
                          objWriter = File.CreateText(LogFile);
                      }
                      catch (Exception ex)
                      {

                          return;
                      }
                  }
                  else
                  {
                      objWriter = File.AppendText(LogFile);
                  }
                  //objWriter.WriteLine(System.DateTime.Now.ToString() + " - " + sMessage + (!string.IsNullOrEmpty(sSource.Trim()) ? " - " + sSource : "-" + sCaption));



                  objWriter.WriteLine(System.DateTime.Now.ToString(ConfigurationSettings.AppSettings["DateFormatforLog"]) + " - " + sMessage + (!string.IsNullOrEmpty(sSource.Trim()) ? " ====:" + sSource : "") + "====" + sCaption);
                  objWriter.Flush();
                  objWriter.Close();
                  objWriter = null;
              }

              if (iLogOption == 0 | iLogOption == 2)
              {
                  MessageBox.Show(sSource + ControlChars.CrLf + sMessage, sCaption, MessageBoxButtons.OK);
              }
          }
          catch (Exception ex)
          {
              if (sCaption != "Exception")
              {
                  System.Threading.Thread.Sleep(50);
                  RegisterLogInfo(sMessage, sSource, "Exception", iLogOption);
              }
          }
      }
    }
}
