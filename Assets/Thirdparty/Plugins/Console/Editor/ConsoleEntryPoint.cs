using UnityEditor;
using UnityEngine;

namespace CNL
{
    internal class ConsoleEntryPoint
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void InitRuntime()
        {
            Init();
        }

        [InitializeOnLoadMethod]
        public static void InitEditor()
        {
            Init();
        }

        private static void Init()
        {
            var logBuffer = CreateBuffer();
            var logger = CreateLogger(logBuffer);

            Console.Initialize(logger);
            UnityLogListener.Initilize();
        }

        private static LogBuffer CreateBuffer()
        {
            var config = ConfigLoader.LoadConfig();

            return new LogBuffer(config);
        }

        private static Logger CreateLogger(LogBuffer logBuffer)
        {
            return new Logger(logBuffer);
        }
    }
}
