using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CNL
{
    public static class Console
    {
        public static Logger Logger { get; private set; }

        private static bool _initialized = false;

        internal static void Initialize(Logger logger)
        {
            if (_initialized) return;
            _initialized = true;

            Logger = logger;
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogTrace(string message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.Trace(message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void Assert(bool condition,
                                  string message,
                                  [CallerFilePath] string file = "",
                                  [CallerLineNumber] int line = 0,
                                  [CallerMemberName] string member = "")
        {
            if (message == string.Empty || message == null)
                message = "Assertion Failed";

            if (!condition)
                Logger.LogFormat(LogType.Error, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogInfo(string message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Log, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogInfo(object message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Log, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogWarning(string message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Warning, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogWarning(object message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Warning, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogError(string message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Error, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogError(object message,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Error, message, file, line, member);
        }

        [Conditional("UNITY_EDITOR")]
        public static void LogException(Exception exception,
                               [CallerFilePath] string file = "",
                               [CallerLineNumber] int line = 0,
                               [CallerMemberName] string member = "")
        {
            Logger.LogFormat(LogType.Exception, exception.Message, file, line, member, exception.StackTrace);
        }
    }
}