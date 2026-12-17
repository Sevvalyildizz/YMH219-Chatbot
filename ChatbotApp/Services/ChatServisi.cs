using System.Net;
using System.Text;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services
{
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly List<Mesaj> _gecmis = new List<Mesaj>();
        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        private bool _disposed;

        public string SunucuAdresi { get; }

        public string ModelAdi { get; set; }

        public string SistemTalimati { get; set; }

        public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi(ChatAyarlari ayarlar)
        {
            if (ayarlar == null)
            {
                throw new ArgumentNullException(nameof(ayarlar));
            }

            SunucuAdresi = ayarlar.SunucuAdresi.Trim().TrimEnd('/');
            ModelAdi = ayarlar.ModelAdi.Trim();
            SistemTalimati = ayarlar.SistemTalimati ?? string.Empty;

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(SunucuAdresi + "/"),
                Timeout = TimeSpan.FromSeconds(Math.Clamp(ayarlar.ZamanAsimiSaniye, 5, 300))
            };
        }

        public async Task<Mesaj> MesajGonderAsync(string kullaniciMetni)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMetni))
            {
                throw new ArgumentException("Boş mesaj gönderilemez.", nameof(kullaniciMetni));
            }

            if (string.IsNullOrWhiteSpace(ModelAdi))
            {
                throw new InvalidOperationException("Kullanılacak model adı boş olamaz. Lütfen geçerli bir model adı seçin.");
            }

            Mesaj yeniKullaniciMesaji = new Mesaj("user", kullaniciMetni.Trim());
            List<Mesaj> istekMesajlari = IstekMesajListesiHazirla(yeniKullaniciMesaji);

            ChatIstegi istek = new ChatIstegi
            {
                Model = ModelAdi.Trim(),
                Mesajlar = istekMesajlari,
                Stream = false
            };

            string istekJson = JsonSerializer.Serialize(istek, JsonSecenekleri);
            using StringContent govde = new StringContent(istekJson, Encoding.UTF8, "application/json");

            HttpResponseMessage yanitMesaji;
            try
            {
                yanitMesaji = await _httpClient.PostAsync("api/chat", govde);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException(
                    $"Ollama servisine ({SunucuAdresi}) bağlanılamadı. Ollama'nın açık olduğundan emin olun.",
                    ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new TimeoutException(
                    "İstek zaman aşımına uğradı. Model yanıt vermekte gecikti, lütfen tekrar deneyin.",
                    ex);
            }

            using (yanitMesaji)
            {
                string yanitJson = await yanitMesaji.Content.ReadAsStringAsync();

                if (!yanitMesaji.IsSuccessStatusCode)
                {
                    string hataMesaji = HttpHataMesajiOlustur(yanitMesaji.StatusCode, yanitJson);
                    throw new InvalidOperationException(hataMesaji);
                }

                ChatYaniti? chatYaniti;
                try
                {
                    chatYaniti = JsonSerializer.Deserialize<ChatYaniti>(yanitJson, JsonSecenekleri);
                }
                catch (JsonException ex)
                {
                    throw new InvalidDataException("Servisten gelen JSON yanıtı çözümlenemedi.", ex);
                }

                if (chatYaniti == null)
                {
                    throw new InvalidDataException("Servisten boş yanıt alındı.");
                }

                if (!string.IsNullOrWhiteSpace(chatYaniti.Hata))
                {
                    throw new InvalidOperationException($"Model servisi hata döndürdü: {chatYaniti.Hata}");
                }

                if (chatYaniti.Mesaj == null || string.IsNullOrWhiteSpace(chatYaniti.Mesaj.Icerik))
                {
                    throw new InvalidDataException("Model geçerli bir metin yanıtı üretmedi.");
                }

                Mesaj botMesaji = new Mesaj("assistant", chatYaniti.Mesaj.Icerik.Trim());

                _gecmis.Add(yeniKullaniciMesaji);
                _gecmis.Add(botMesaji);

                return botMesaji;
            }
        }

        public async Task<List<string>> KuruluModelleriGetirAsync()
        {
            HttpResponseMessage yanitMesaji;
            try
            {
                yanitMesaji = await _httpClient.GetAsync("api/tags");
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException(
                    $"Ollama servisine ({SunucuAdresi}) erişilemedi. Ollama kapalı olabilir.",
                    ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new TimeoutException("Model listesi alınırken zaman aşımı oluştu.", ex);
            }

            using (yanitMesaji)
            {
                string yanitJson = await yanitMesaji.Content.ReadAsStringAsync();
                if (!yanitMesaji.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        $"Model listesi alınamadı (HTTP {(int)yanitMesaji.StatusCode}).");
                }

                try
                {
                    OllamaModelListesi? liste = JsonSerializer.Deserialize<OllamaModelListesi>(yanitJson, JsonSecenekleri);
                    if (liste?.Modeller == null)
                    {
                        return new List<string>();
                    }

                    return liste.Modeller
                        .Where(m => !string.IsNullOrWhiteSpace(m.Ad))
                        .Select(m => m.Ad.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                }
                catch (JsonException ex)
                {
                    throw new InvalidDataException("Model listesi JSON verisi çözümlenemedi.", ex);
                }
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public void GecmisiYukle(IEnumerable<Mesaj> mesajlar)
        {
            if (mesajlar == null)
            {
                throw new ArgumentNullException(nameof(mesajlar));
            }

            _gecmis.Clear();
            foreach (Mesaj m in mesajlar)
            {
                if (m == null || string.IsNullOrWhiteSpace(m.Rol) || string.IsNullOrWhiteSpace(m.Icerik))
                {
                    continue;
                }

                if (m.Rol == "user" || m.Rol == "assistant")
                {
                    _gecmis.Add(new Mesaj(m.Rol, m.Icerik.Trim()) { Zaman = m.Zaman });
                }
            }
        }

        private List<Mesaj> IstekMesajListesiHazirla(Mesaj yeniKullaniciMesaji)
        {
            List<Mesaj> liste = new List<Mesaj>();

            if (!string.IsNullOrWhiteSpace(SistemTalimati))
            {
                liste.Add(new Mesaj("system", SistemTalimati.Trim()));
            }

            liste.AddRange(_gecmis);
            liste.Add(yeniKullaniciMesaji);

            return liste;
        }

        private string HttpHataMesajiOlustur(HttpStatusCode durumKodu, string yanitGovdesi)
        {
            string? servisHatasi = null;
            if (!string.IsNullOrWhiteSpace(yanitGovdesi))
            {
                try
                {
                    ChatYaniti? hataNesnesi = JsonSerializer.Deserialize<ChatYaniti>(yanitGovdesi, JsonSecenekleri);
                    servisHatasi = hataNesnesi?.Hata;
                }
                catch
                {
                }
            }

            if (durumKodu == HttpStatusCode.NotFound ||
                (!string.IsNullOrWhiteSpace(servisHatasi) && servisHatasi.Contains("not found", StringComparison.OrdinalIgnoreCase)))
            {
                return $"'{ModelAdi}' modeli Ollama üzerinde bulunamadı. Terminalde 'ollama pull {ModelAdi}' komutuyla indirip tekrar deneyin.";
            }

            if (!string.IsNullOrWhiteSpace(servisHatasi))
            {
                return $"Ollama servisi hata döndürdü (HTTP {(int)durumKodu}): {servisHatasi}";
            }

            return $"Servisten beklenmeyen HTTP yanıtı alındı: {(int)durumKodu} ({durumKodu}).";
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
        }
    }
}
