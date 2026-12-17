using System.Text;
using System.Text.Json;
using ChatbotApp.Models;

namespace ChatbotApp.Services
{
    public class AyarYonetici
    {
        private readonly string _ayarDosyaYolu;
        private static readonly JsonSerializerOptions JsonSecenekleri = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public AyarYonetici(string? ayarDosyaYolu = null)
        {
            _ayarDosyaYolu = string.IsNullOrWhiteSpace(ayarDosyaYolu)
                ? Path.Combine(AppContext.BaseDirectory, "appsettings.json")
                : ayarDosyaYolu;
        }

        public ChatAyarlari Yukle()
        {
            ChatAyarlari varsayilan = new ChatAyarlari();

            if (!File.Exists(_ayarDosyaYolu))
            {
                return varsayilan;
            }

            try
            {
                string icerik = File.ReadAllText(_ayarDosyaYolu, Encoding.UTF8);
                ChatAyarlari? okunan = JsonSerializer.Deserialize<ChatAyarlari>(icerik, JsonSecenekleri);
                if (okunan == null)
                {
                    return varsayilan;
                }

                if (string.IsNullOrWhiteSpace(okunan.SunucuAdresi) || !Uri.TryCreate(okunan.SunucuAdresi, UriKind.Absolute, out _))
                {
                    okunan.SunucuAdresi = varsayilan.SunucuAdresi;
                }
                else
                {
                    okunan.SunucuAdresi = okunan.SunucuAdresi.Trim().TrimEnd('/');
                }

                if (string.IsNullOrWhiteSpace(okunan.ModelAdi))
                {
                    okunan.ModelAdi = varsayilan.ModelAdi;
                }

                if (okunan.ZamanAsimiSaniye < 5 || okunan.ZamanAsimiSaniye > 300)
                {
                    okunan.ZamanAsimiSaniye = varsayilan.ZamanAsimiSaniye;
                }

                okunan.SistemTalimati ??= string.Empty;

                return okunan;
            }
            catch
            {
                return varsayilan;
            }
        }

        public void Kaydet(ChatAyarlari ayarlar)
        {
            if (ayarlar == null)
            {
                throw new ArgumentNullException(nameof(ayarlar));
            }

            string json = JsonSerializer.Serialize(ayarlar, JsonSecenekleri);
            File.WriteAllText(_ayarDosyaYolu, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
    }
}
