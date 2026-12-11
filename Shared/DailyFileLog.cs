using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security;

namespace LifeSmart.Samples
{
    internal sealed class DailyFileLog
    {
        private readonly string fileName;
        private bool writeFailed;

        public DailyFileLog()
        {
            using (var process = Process.GetCurrentProcess())
            {
                fileName = $"{process.ProcessName}-{process.Id}.log";
            }
        }

        // Called on the form's UI thread after dispatching background events.
        public string Append(string message)
        {
            DateTime now = DateTime.Now;
            string line = $"[{now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}";
            try
            {
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs",
                    now.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
                Directory.CreateDirectory(directory);
                File.AppendAllText(Path.Combine(directory, fileName), line);
                writeFailed = false;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException)
            {
                if (!writeFailed)
                {
                    line += $"[파일 로그 저장 실패] {ex.Message}{Environment.NewLine}";
                }
                writeFailed = true;
            }
            return line;
        }
    }
}
