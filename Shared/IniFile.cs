using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LifeSmart.Samples
{
    /// <summary>
    /// 샘플 프로그램의 입력값을 INI 파일로 저장하고 다시 읽습니다.
    /// </summary>
    internal static class IniFile
    {
        public static Dictionary<string, string> Load(string path)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return values;
            }

            foreach (string rawLine in File.ReadAllLines(path, Encoding.UTF8))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith(";", StringComparison.Ordinal) || line.StartsWith("#", StringComparison.Ordinal))
                {
                    continue;
                }

                if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
                {
                    continue;
                }

                int separator = line.IndexOf('=');
                if (separator <= 0)
                {
                    continue;
                }

                string key = line.Substring(0, separator).Trim();
                string value = line.Substring(separator + 1);
                if (key.Length == 0)
                {
                    continue;
                }

                values[key] = value;
            }

            return values;
        }

        public static void Save(string path, string section, IEnumerable<KeyValuePair<string, string>> values)
        {
            var builder = new StringBuilder();
            builder.Append('[').Append(section).Append(']').AppendLine();
            foreach (KeyValuePair<string, string> pair in values)
            {
                builder.Append(pair.Key).Append('=').Append(Sanitize(pair.Value)).AppendLine();
            }

            File.WriteAllText(path, builder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }

        public static string Get(Dictionary<string, string> values, string key)
        {
            if (values != null && values.TryGetValue(key, out string value))
            {
                return value;
            }

            return null;
        }

        private static string Sanitize(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            return value.Replace("\r", string.Empty).Replace("\n", string.Empty);
        }
    }
}
