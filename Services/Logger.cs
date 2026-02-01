using System;
using System.IO;

namespace Lunch.Services
{
    public static class Logger
    {
        private static string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_log.txt");

        public static void Log(string message)
        {
            try
            {
                string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";
                File.AppendAllText(LogPath, logLine);
            }
            catch 
            {
                // Si falla el log, no podemos hacer mucho más
            }
        }

        public static void LogError(Exception ex, string context)
        {
            Log($"ERROR [{context}]: {ex.Message}\nStack Trace: {ex.StackTrace}");
        }
    }
}