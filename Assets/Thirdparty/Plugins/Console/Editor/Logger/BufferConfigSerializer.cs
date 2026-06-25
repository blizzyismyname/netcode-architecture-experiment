namespace CNL
{
    internal static class BufferConfigSerializer
    {
        public static string ToIni(BufferConfig bufferConfig)
        {
            return $"MainThreadBufferSize={bufferConfig.MainThreadBufferSize}\n" +
                   $"TraceThreadBufferSize={bufferConfig.TraceThreadBufferSize}";
        }

        public static BufferConfig FromIni(string ini)
        {
            var config = new BufferConfig();

            var lines = ini.Split('\n');

            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;

                int eq = line.IndexOf('=');
                if (eq == -1) continue;

                string key = line.Substring(0, eq);
                string val = line.Substring(eq + 1);

                switch (key)
                {
                    case "MainThreadBufferSize":
                        config.MainThreadBufferSize = int.Parse(val);
                        break;
                    case "TraceThreadBufferSize":
                        config.TraceThreadBufferSize = int.Parse(val);
                        break;
                }
            }

            return config;
        }
    }

}