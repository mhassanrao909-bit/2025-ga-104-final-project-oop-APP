using System;
using System.Collections.Generic;
using System.IO;
using ElectricityBillManagementSystem.Interfaces;
namespace ElectricityBillManagementSystem.Helpers
{
    // file based logger
    public class Logger : ILogger
    {
        private LinkedList<string> _logEntries;
        private readonly string _logFilePath;
        private readonly int _maxEntries = 1000;
        private static Logger _instance;
        public static Logger Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Logger();
                return _instance;
            }
        }
        public Logger()
        {
            _logEntries = new LinkedList<string>();
            _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_log.txt");
        }
        public void LogInfo(string message)
        {
            WriteToFile("INFO", message);
        }
        public void LogError(string message, Exception ex)
        {
            string errorMsg = $"{message} | Exception: {ex?.Message} | StackTrace: {ex?.StackTrace}";
            WriteToFile("ERROR", errorMsg);
        }
        public void LogWarning(string message)
        {
            WriteToFile("WARNING", message);
        }
        public void LogDebug(string message)
        {
            WriteToFile("DEBUG", message);
        }
        public List<string> GetRecentLogs(int count = 50)
        {
            List<string> recent = new List<string>();
            var node = _logEntries.Last;
            int i = 0;
            while (node != null && i < count)
            {
                recent.Add(node.Value);
                node = node.Previous;
                i++;
            }
            return recent;
        }
        // write log entry to file
        private void WriteToFile(string level, string message)
        {
            try
            {
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                _logEntries.AddLast(logEntry);
                if (_logEntries.Count > _maxEntries)
                    _logEntries.RemoveFirst();
                File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}
