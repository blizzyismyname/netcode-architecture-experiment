using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace CNL
{
    public class Logger
    {
        internal readonly LogBuffer LogBuffer;

        internal Logger(LogBuffer logBuffer)
        {
            LogBuffer = logBuffer;
        }

        [Conditional("UNITY_EDITOR")]
        public void Trace(string message, string file, int line, string member)
        {
            var logEntry = CreateLogEntry(
                LogType.Trace, 
                message, 
                file, 
                line, 
                member,
                string.Empty);

            LogBuffer.AddTraceThread(logEntry);
        }

        public void LogFormat(LogType logType, object message, string file, int line, string member, string stackTrace = "")
        {
            var logEntry = CreateLogEntry(
                logType,
                GetString(message), 
                file, 
                line, 
                member,
                stackTrace);

            LogBuffer.AddMainThread(logEntry);
        }

        public void LogFormat(LogType logType, string message, string file, int line, string member, string stackTrace = "")
        {
            var logEntry = CreateLogEntry(
                logType,
                message, 
                file, 
                line, 
                member,
                stackTrace);

            LogBuffer.AddMainThread(logEntry);
        }

        private string GetString(object message)
        {
            if (message == null)
            {
                return "Null";
            }

            if (message is IFormattable formattable)
            {
                return formattable.ToString(null, CultureInfo.InvariantCulture);
            }

            return message.ToString();
        }

        private LogEntry CreateLogEntry(LogType logType, string message, string file, int line, string member, string stackTrace)
        {
            string trace = string.IsNullOrEmpty(stackTrace) ?
                $"{GetFileName(file)}.{member} () (at {file}:{line})" :
                stackTrace;

            return new LogEntry()
            {
                LogType = logType,
                TimeStamp = GetTimeStamp(),
                Caller = GetFileName(file),
                Message = message,
                StackTrace = trace
            };
        }

        private long GetTimeStamp()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        private string GetFileName(string path)
        {
            return Path.GetFileNameWithoutExtension(path);
        }
    }
}