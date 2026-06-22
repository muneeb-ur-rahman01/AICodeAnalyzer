
using System.Text.Json;

namespace AICodeAnalyzer.Common.Utilities
{
    public class JsonUtility
    {
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public static string Serialize<T>(T obj)

        {
            return JsonSerializer.Serialize(obj, options);

        }

        public static T? Deserialize<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json, options);
        }
    }
}
