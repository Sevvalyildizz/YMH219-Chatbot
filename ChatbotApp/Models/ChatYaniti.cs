using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    public class ChatYaniti
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public Mesaj? Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Tamamlandi { get; set; }

        [JsonPropertyName("error")]
        public string? Hata { get; set; }
    }
}
