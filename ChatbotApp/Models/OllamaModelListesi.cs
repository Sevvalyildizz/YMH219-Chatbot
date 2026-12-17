using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    public class OllamaModelListesi
    {
        [JsonPropertyName("models")]
        public List<OllamaModelBilgisi> Modeller { get; set; } = new List<OllamaModelBilgisi>();
    }

    public class OllamaModelBilgisi
    {
        [JsonPropertyName("name")]
        public string Ad { get; set; } = string.Empty;
    }
}
