using Newtonsoft.Json;

namespace Utils
{
    public static class StringExtensions
    {
        public static T FromJson<T>(this string json, JsonSerializerSettings settings = null) 
            => JsonConvert.DeserializeObject<T>(json, settings);
        
        public static string ToJson<T>(this T obj, JsonSerializerSettings settings = null) 
            => JsonConvert.SerializeObject(obj, settings); 
    }
}