using System.Collections.Generic;

using Newtonsoft.Json.Linq;

namespace Persistence
{
    public class SaveData
    {
        public string Version { get; set; }
        public Dictionary<string, JToken> Data { get; set; } = new();

        public SaveData(string version)
        {
            Version = version;
        }
    }
}