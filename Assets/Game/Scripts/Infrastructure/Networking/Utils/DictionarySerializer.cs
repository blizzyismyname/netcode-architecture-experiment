using System.Collections.Generic;
using Unity.Netcode;

namespace Infrastructure.Networking
{
    internal static class DictionarySerializer
    {
        public static void WriteDictionary(this FastBufferWriter writer, IReadOnlyDictionary<ulong, ulong> dict)
        {
            writer.WriteValueSafe((ushort)dict.Count);
            foreach (var kvp in dict)
            {
                writer.WriteValueSafe(kvp.Key);
                writer.WriteValueSafe(kvp.Value);
            }
        }

        public static bool ReadDictionary(this FastBufferReader reader, out Dictionary<ulong, ulong> dict)
        {
            dict = new Dictionary<ulong, ulong>();
            if (reader.Position + sizeof(ushort) > reader.Length)
                return false;

            reader.ReadValueSafe(out ushort count);
            for (int i = 0; i < count; i++)
            {
                if (reader.Position + sizeof(ulong) * 2 > reader.Length)
                {
                    dict.Clear();
                    return false;
                }

                reader.ReadValueSafe(out ulong key);
                reader.ReadValueSafe(out ulong value);
                dict[key] = value;
            }

            return true;
        }

        public static void WriteKVP(this FastBufferWriter writer, ulong key, ulong value)
        {
            writer.WriteValueSafe(key);
            writer.WriteValueSafe(value);
        }

        public static bool ReadKVP(this FastBufferReader reader, out ulong key, out ulong value)
        {
            key = 0;
            value = 0;
            
            if (reader.Position + sizeof(ulong) * 2 > reader.Length)
                return false;
            
            reader.ReadValueSafe(out key);
            reader.ReadValueSafe(out value);
            
            return true;
        }
    }
}