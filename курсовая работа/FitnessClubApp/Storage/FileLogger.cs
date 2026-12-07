using System;
using System.IO;
using System.Threading;

namespace FitnessClubApp.Storage
{
    public class FileLogger(string logFilePath = "logs.txt")
    {
        private readonly string _logFilePath = string.IsNullOrWhiteSpace(logFilePath) ? "logs.txt" : logFilePath;
        private readonly Lock _syncRoot = new();

        public void Error(string context, Exception ex)
        {
            ArgumentNullException.ThrowIfNull(ex);

            string entry =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] [{context}] {ex.Message}{Environment.NewLine}" +
                $"{ex}{Environment.NewLine}" +
                new string('-', 60) + Environment.NewLine;

            WriteEntry(entry);
        }

        public void Info(string context, string message)
        {
            string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] [{context}] {message}{Environment.NewLine}";
            WriteEntry(entry);
        }

        private void WriteEntry(string entry)
        {
            lock (_syncRoot)
            {
                File.AppendAllText(_logFilePath, entry);
            }
        }
    }
}