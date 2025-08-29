using Emgu.CV.Structure;
using Emgu.CV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINEXT.Conclusion
{
    public static class SaveResults
    {
        public static async Task SaveResult(Image<Gray, byte> image, string outputPath)
        {
            try
            {
                await Task.Run(() => image.Save(outputPath));
                Logging.LogWithTimestamp($"Result saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Logging.LogWithTimestamp($"Error saving result: {ex.Message}");
            }
        }

        public static void SaveImage(Image<Gray, byte> imageTop, Image<Gray, byte> imageBottom)
        {
            string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LINEXT_PICS");

            // Ensure the directory exists
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string filename = "/LINEXT_tread_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string format = ".bmp";

            CvInvoke.Imwrite(directory + filename + "_top" + format, imageTop);
            CvInvoke.Imwrite(directory + filename + "_bottom" + format, imageBottom);
        }
    }
}
