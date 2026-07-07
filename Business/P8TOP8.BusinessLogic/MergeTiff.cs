using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
namespace P8TOP8.BusinessLogic
{
    class MergeTiff
    {
        private const string TIFF_CODEC = "image/tiff";
        private const string TIFF_FILE_EXTENSION = ".tiff";
        private const long ENCODING_SCHEME = (long)EncoderValue.CompressionCCITT4;

        private ImageCodecInfo GetCodecInfo(string codec)
        {
            ImageCodecInfo codecInfo = null;


            try
            {

           
            foreach (ImageCodecInfo info in ImageCodecInfo.GetImageEncoders())
            {
                if (info.MimeType == codec)
                {
                    codecInfo = info;
                    break;
                }
            }
            }
            catch
            {

                
            }




            return codecInfo;
        }

        public void ConvertToMultiPageTiff(List<string> fileNames, string outputFileName)
        {
            try
            {


                ImageCodecInfo codecInfo = GetCodecInfo(TIFF_CODEC);

                EncoderParameters encoderParams = new EncoderParameters(2);
                encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.SaveFlag, (long)EncoderValue.MultiFrame);
                encoderParams.Param[1] = new EncoderParameter(System.Drawing.Imaging.Encoder.Compression, ENCODING_SCHEME);

                Image image = Image.FromFile(fileNames[0]);

                if (!Directory.Exists(Path.GetDirectoryName(outputFileName)))
                {

                    Directory.CreateDirectory(Path.GetDirectoryName(outputFileName));
                }

                if (File.Exists(outputFileName))
                {
                    File.Delete(outputFileName);
                    image.Save(outputFileName, codecInfo, encoderParams);
                }
                else
                {
                    image.Save(outputFileName, codecInfo, encoderParams);
                }

                encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.SaveFlag, (long)EncoderValue.FrameDimensionPage);
                FrameDimension frameDim = new FrameDimension(image.FrameDimensionsList[0]);

                for (int i = 1; i < image.GetFrameCount(frameDim); i++)
                {
                    image.SelectActiveFrame(frameDim, i);
                    image.SaveAdd(image, encoderParams);
                }

                Image[] images = new Image[fileNames.Count - 1];
                for (int i = 1; i < fileNames.Count; i++)
                {
                    images[i - 1] = Image.FromFile(fileNames[i]);
                    frameDim = new FrameDimension(images[i - 1].FrameDimensionsList[0]);

                    for (int j = 0; j < images[i - 1].GetFrameCount(frameDim); j++)
                    {
                        images[i - 1].SelectActiveFrame(frameDim, j);
                        image.SaveAdd(images[i - 1], encoderParams);
                    }
                }
                image.Dispose();
            }
            catch 
            {

              
            }
        }

    }
}
