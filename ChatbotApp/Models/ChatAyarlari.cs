namespace ChatbotApp.Models
{
    public class ChatAyarlari
    {
        public string SunucuAdresi { get; set; } = new UriBuilder("http", "localhost", 11434).Uri.ToString().TrimEnd('/');

        public string ModelAdi { get; set; } = "qwen2.5:3b";

        public int ZamanAsimiSaniye { get; set; } = 90;

        public string SistemTalimati { get; set; } = "Sen yardımcı, nazik ve Türkçe konuşan bir üniversite ders asistanısın. Yanıtlarını kısa, açık ve anlaşılır ver.";
    }
}
