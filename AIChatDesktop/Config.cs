using System.IO;
using System.Text.Json;

namespace AIChatDesktop
{
    public class Config
    {
        private readonly static JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
        };

        public const string FileName = "config.json";

        /// <summary>
        /// llama server網址
        /// </summary>
        public string OllamaUrl { get; set; } = "http://localhost:11434";

        /// <summary>
        /// 使用模型
        /// </summary>
        public string ModelName { get; set; } = "gemma4:e2b";

        /// <summary>
        /// 儲存
        /// </summary>
        public void Save() 
            => File.WriteAllText(FileName, JsonSerializer.Serialize(this, _options));
    }
}
