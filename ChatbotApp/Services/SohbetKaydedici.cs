using System.Text;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services
{
    public class SohbetKaydedici
    {
        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public void Kaydet(IEnumerable<Mesaj> gecmis, string dosyaYolu, string modelAdi)
        {
            if (gecmis == null)
            {
                throw new ArgumentNullException(nameof(gecmis));
            }

            if (string.IsNullOrWhiteSpace(dosyaYolu))
            {
                throw new ArgumentException("Kayıt dosya yolu boş olamaz.", nameof(dosyaYolu));
            }

            List<Mesaj> liste = gecmis.ToList();
            string uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();

            if (uzanti == ".json")
            {
                string json = JsonSerializer.Serialize(liste, JsonSecenekleri);
                File.WriteAllText(dosyaYolu, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
                return;
            }

            StringBuilder metin = new StringBuilder();
            metin.AppendLine("YMH219 - Ollama LLM Sohbet Geçmişi");
            metin.AppendLine($"Tarih : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            metin.AppendLine($"Model : {modelAdi}");
            metin.AppendLine(new string('-', 50));
            metin.AppendLine();

            foreach (Mesaj m in liste)
            {
                string gonderen = m.Rol == "user" ? "Sen" : "Bot";
                metin.AppendLine($"[{m.Zaman:HH:mm}] {gonderen}:");
                metin.AppendLine(m.Icerik);
                metin.AppendLine();
            }

            File.WriteAllText(dosyaYolu, metin.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public List<Mesaj> Yukle(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException($"Sohbet dosyası bulunamadı: {dosyaYolu}", dosyaYolu);
            }

            string icerik = File.ReadAllText(dosyaYolu, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(icerik))
            {
                throw new InvalidDataException("Seçilen dosya boş.");
            }

            try
            {
                List<Mesaj>? mesajlar = JsonSerializer.Deserialize<List<Mesaj>>(icerik, JsonSecenekleri);
                if (mesajlar == null)
                {
                    throw new InvalidDataException("Dosyada geçerli sohbet geçmişi bulunamadı.");
                }

                List<Mesaj> gecerli = mesajlar
                    .Where(m => m != null && !string.IsNullOrWhiteSpace(m.Icerik) && (m.Rol == "user" || m.Rol == "assistant"))
                    .ToList();

                if (gecerli.Count == 0)
                {
                    throw new InvalidDataException("Dosyada yüklenebilecek geçerli mesaj bulunamadı.");
                }

                return gecerli;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Seçilen JSON dosyası geçersiz veya bozuk.", ex);
            }
        }
    }
}
