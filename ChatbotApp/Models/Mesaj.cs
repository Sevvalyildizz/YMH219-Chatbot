using System.Text.Json.Serialization;

namespace ChatbotApp.Models
{
    public class Mesaj
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = string.Empty;

        [JsonIgnore]
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj()
        {
        }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }
    }
}
