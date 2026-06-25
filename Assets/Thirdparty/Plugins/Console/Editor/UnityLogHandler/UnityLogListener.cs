using UnityEngine;

namespace CNL
{
    internal static class UnityLogListener
    {
        private static bool _initialized;

        public static void Initilize()
        {
            if (_initialized) return;
            _initialized = true;

            Application.logMessageReceived += LogMessageReceivedHandler;
        }

        private static void LogMessageReceivedHandler(string condition, string stackTrace, UnityEngine.LogType type)
        {
            Console.Logger.LogFormat(ConvertLogType(type),
                                     condition,
                                     "Unity",
                                     -1,
                                     string.Empty,
                                     stackTrace);
        }

        private static LogType ConvertLogType(UnityEngine.LogType type)
        {
            switch (type)
            {
                case UnityEngine.LogType.Log: 
                    return LogType.Log;
                case UnityEngine.LogType.Error:
                    return LogType.Error;
                case UnityEngine.LogType.Warning:
                    return LogType.Warning;
                case UnityEngine.LogType.Assert:
                    return LogType.Warning;
                case UnityEngine.LogType.Exception:
                    return LogType.Exception;
                default:
                    return LogType.Log;
            }
        }
    }
}