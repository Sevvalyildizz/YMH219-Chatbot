# YMH219 - Ollama LLM Sohbet Botu

YMH219 dersi kapsamında geliştirdiğim, yerel **Ollama** servisine HTTP POST istekleri göndererek büyük dil modeliyle (LLM) sohbet eden ve konuşma geçmişini koruyan Windows Forms uygulaması.

Uygulama yasal ve eğitsel amaçlı bir ders asistanı sohbet botu olarak tasarlanmıştır. Tüm HTTP iletişimi, JSON serileştirme/çözümleme ve konuşma bağlamı yönetimi `ChatServisi` sınıfında kapsüllenmiştir; form sınıfı yalnızca kullanıcı arayüzünü yönetir.

## Kullanılan Teknolojiler ve Paketler

- C# / .NET (`net8.0-windows`)
- Windows Forms
- `System.Net.Http` (`HttpClient` — tek örnek olarak yeniden kullanılır, ayarlanabilir `Timeout`)
- `System.Text.Json` (JSON serileştirme ve çözümleme)
- `async` / `await` (donmayan arayüz)
- Harici NuGet paketi kullanılmadı (tüm gerekli sınıflar .NET 8 standart kütüphanesinde yer alır)
- Yerel LLM sunucusu: **Ollama** (`/api/chat` ve `/api/tags` uç noktaları, `stream: false`)

## Tercih Edilen Model Seçeneği ve Gerekçe

- **Seçenek:** Yerel Model (**Ollama** — `http://localhost:11434`)
- **Kullanılan Model:** `qwen2.5:3b` (kodun içine sabitlenmemiştir; `ChatbotApp/appsettings.json` dosyasından ve uygulama arayüzündeki model seçiciden değiştirilebilir)
- **Gerekçe:** Yerel Ollama modeli herhangi bir API anahtarı veya ücret gerektirmez, internet bağlantısına bağımlı olmadan çevrimdışı çalışabilir ve sohbet verileri kullanıcının bilgisayarından dışarı çıkmaz. `qwen2.5:3b` modeli 3 milyar parametreli hafif boyutu sayesinde GPU gerektirmeden standart dizüstü bilgisayar CPU'sunda hızlı yanıt verir ve Türkçe bağlam takibinde başarılıdır.

## Sınıf ve Proje Yapısı

- `Models/Mesaj.cs`: Sohbet mesajı modeli (`role`, `content`, zaman bilgisi).
- `Models/ChatIstegi.cs`: Ollama `/api/chat` POST gövdesi (`model`, `messages`, `stream`).
- `Models/ChatYaniti.cs`: Ollama JSON yanıt modeli (`model`, `message`, `done`, `error`).
- `Models/ChatAyarlari.cs` ve `Models/OllamaModelListesi.cs`: Sunucu adresi, model adı, zaman aşımı, sistem talimatı ve kurulu model listesi sınıfları.
- `Services/AyarYonetici.cs`: `appsettings.json` dosyasını güvenli biçimde okur ve günceller.
- `Services/ChatServisi.cs`: Tek bir `HttpClient` örneğiyle Ollama'ya istek gönderir, `List<Mesaj>` konuşma geçmişini yönetir, hata durumunda yarım kayıt bırakmadan anlaşılır Türkçe hata mesajları üretir.
- `Services/SohbetKaydedici.cs`: Sohbet geçmişini `.json` veya `.txt` olarak kaydeder ve `.json` dosyasından geri yükler.
- `Form1.cs` / `Form1.Designer.cs`: Kullanıcı arayüzü, durum çubuğu geri bildirimi ve kullanıcı etkileşimleri.

## Kurulum ve Çalıştırma

### 1. Ollama Kurulumu ve Model İndirme

1. [https://ollama.com/download](https://ollama.com/download) adresinden Windows için Ollama'yı indirip kurun.
2. Terminalde (PowerShell veya Komut İstemi) modeli indirin:
   ```bash
   ollama pull qwen2.5:3b
   ```
3. Ollama servisinin çalıştığından emin olun (sistem tepsisinde açık değilse):
   ```bash
   ollama serve
   ```
4. Kurulu modelleri doğrulamak için:
   ```bash
   ollama list
   ```

### 2. Uygulamayı Derleme ve Çalıştırma

```bash
git clone https://github.com/Sevvalyildizz/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet build YMH219-Chatbot.sln
dotnet run --project ChatbotApp
```

Alternatif olarak `YMH219-Chatbot.sln` dosyasını Visual Studio ile açıp `F5` ile çalıştırabilirsiniz. Farklı bir model veya sunucu adresi kullanmak için `ChatbotApp/appsettings.json` dosyasını düzenleyebilir ya da uygulama üst çubuğundaki model kutusundan kurulu modelleri seçebilirsiniz.

## Uygulamanın Temel Özellikleri

- `TextBox` üzerinden mesaj yazıp **Gönder** butonuyla veya **Enter** tuşuyla gönderme; boş mesajların engellenmesi.
- `RichTextBox` sohbet alanında kullanıcı (`Sen`) ve bot (`Bot`) mesajlarının saat bilgisiyle farklı renk ve biçimde gösterilmesi.
- `List<Mesaj>` koleksiyonunda tutulan konuşma geçmişinin her istekte modele iletilerek bağlamın korunması.
- `async`/`await` ile arayüzün yanıt beklerken donmaması; istek sırasında kontrollerin kilitlenmesi ve durum çubuğunda `Bot yazıyor...` bilgisinin gösterilmesi.
- Eksiksiz hata yönetimi: Ollama kapalıyken, olmayan bir model adı girildiğinde, zaman aşımında, hatalı HTTP durum kodunda veya bozuk JSON yanıtında uygulama çökmeden anlaşılır Türkçe hata mesajı gösterir; başarısız istekte kullanıcı mesajı geçmişe yarım eklenmez.
- **İsteğe bağlı özellikler:** Düzenlenebilir sistem talimatı (varsayılan: üniversite ders asistanı), kurulu Ollama modellerini listeleme ve seçme (`Modelleri Yenile`), sohbet geçmişini `.json`/`.txt` olarak kaydetme ve `.json` dosyasından geri yükleme, **Geçmişi Temizle** butonu ve `/temizle` komutu.

## Ekran Görüntüleri

![Bağlam koruma testi (Adım Ali -> Adım ne?)](screenshots/sohbet-baglam-testi.png)

![Ders asistanı sohbet örneği](screenshots/sohbet-ders-asistani.png)

![Olmayan model hatası ve geçmişin bozulmaması](screenshots/hata-yonetimi.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Yanıtlar `stream: false` ile tek seferde alındığından uzun cevaplarda tüm yanıt tamamlanana kadar `Bot yazıyor...` durumunda beklenir.
- `qwen2.5:3b` yerel CPU üzerinde hızlı çalışan küçük (3B) bir model olduğu için zaman zaman Türkçe eklerde ufak dilbilgisi hataları yapabilir; daha yüksek kalite için bilgisayar donanımına göre daha büyük bir model (`qwen2.5:7b` vb.) seçilebilir.
- Çok uzun sohbetlerde tüm geçmiş her istekte gönderildiği için modelin bağlam penceresi sınırına yaklaşıldığında yanıt süresi uzayabilir; yeni konu için **Geçmişi Temizle** kullanılması önerilir.
- Uygulama yalnızca yerel Ollama `/api/chat` API biçimiyle çalışacak şekilde tasarlanmıştır.
- Test notu: Boş mesaj, Ollama kapalıyken gönderme, olmayan model adı, canlı bağlam testi (`Adım Ali` -> `Adım ne?`), ders sorusu, `Modelleri Yenile` ve `Geçmişi Temizle` canlı çalışan uygulamada test edilmiştir. `Kaydet`/`Yükle` dosya diyalogları, yapay zaman aşımı (Timeout) ve bozuk JSON yanıtı senaryoları kodda ele alınmış ve derlenmiş ancak canlı arayüz otomasyonuyla ayrıca tetiklenmemiştir.

---

Ad-Soyad: Şevval Yıldız - Öğrenci No: 250541025
