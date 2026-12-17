using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    public class ChatIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("messages")]
        public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }
}
