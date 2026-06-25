using System.IO;
using UnityEngine;

namespace CNL
{
    public static class ConfigLoader
    {
        private const string CONFIG_PATH = "Configs/Console/config.cfg";

        public static BufferConfig LoadConfig()
        {
            var path = Path.Combine(Application.streamingAssetsPath, CONFIG_PATH);

            if (!File.Exists(path))
            {
                SaveConfig(BufferConfig.Default);
                return BufferConfig.Default;
            }

            string ini = File.ReadAllText(path);

            var config = BufferConfigSerializer.FromIni(ini);

            return config;
        }

        public static void SaveConfig(BufferConfig bufferConfig)
        {
            var path = Path.Combine(Application.streamingAssetsPath, CONFIG_PATH);
            var dir = Path.GetDirectoryName(path);

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string ini = BufferConfigSerializer.ToIni(bufferConfig);

            File.WriteAllText(path, ini);
        }
    }
}