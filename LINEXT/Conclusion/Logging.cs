using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINEXT.ContourOperations;

namespace LINEXT.Conclusion
{
    public class Logging
    {
        // Helper method to log messages with timestamps
        public static void LogWithTimestamp(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            //Console.WriteLine($"[{timestamp}] {message}");
        }
    }
}
