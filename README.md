# YMH219-Chatbot

Bilgisayarda yerel çalışan bir büyük dil modeline (LLM) bağlanıp kullanıcıyla sohbet eden Windows Forms uygulaması. Kullanıcı mesajını yazıp gönderiyor, uygulama mesajı Ollama servisine iletiyor ve modelin cevabını sohbet ekranında gösteriyor. Konuşma geçmişi tutulduğu için bot önceki mesajları dikkate alarak cevap veriyor.

YMH219 Nesne Tabanlı Programlama dersi ödevi olarak hazırlandı.

## Kullanılan Teknolojiler

- C#
- .NET 8 (Windows Forms)
- Visual Studio 2022
- `HttpClient`: Ollama servisine POST isteği gönderme
- `async` / `await`: cevap beklenirken arayüzün donmaması
- `System.Text.Json`: isteğin JSON'a çevrilmesi ve cevabın çözümlenmesi
- [Ollama](https://ollama.com): modeli bilgisayarda çalıştıran araç
- Harici NuGet paketi kullanılmadı.

### Model Tercihi

Bulut tabanlı bir API yerine yerel çalışan Ollama ve `gemma3:4b` modeli kullanıldı. Ücretsiz olduğu, API anahtarı istemediği ve yazılan mesajlar bilgisayarın dışına çıkmadığı için tercih edildi. Anahtar kullanılmadığından depoda gizli tutulması gereken bir bilgi yok.

İstek `http://localhost:11434/api/chat` adresine şu biçimde gönderiliyor:
```json
{
  "model": "gemma3:4b",
  "messages": [
    { "role": "user", "content": "Merhaba" }
  ],
  "stream": false
}
```

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com/download) programını indirip kurun.
2. Komut satırında modeli indirin (yaklaşık 3,3 GB, bir kez yapılması yeterli):
   ```
   ollama pull gemma3:4b
   ```
3. Depoyu indirin:
   ```
   git clone https://github.com/cernline/YMH219-Chatbot.git
   ```
4. `Chatbot.sln` dosyasını Visual Studio ile açıp F5 ile çalıştırın.

Komut satırından çalıştırmak için (.NET 8 SDK gerekli):
```
cd YMH219-Chatbot
dotnet run --project Chatbot
```

Uygulama çalışırken Ollama'nın açık olması gerekiyor. Model indirildikten sonra internet bağlantısı gerekmiyor.

## Uygulamanın Özellikleri

- Mesaj yazılıp **Gönder** butonuyla ya da Enter tuşuyla gönderiliyor, botun cevabı sohbet ekranında görünüyor
- Konuşma geçmişi `List<Mesaj>` içinde tutuluyor ve her istekte modele gönderiliyor, böylece bot önceki mesajların bağlamını koruyor
- Cevap beklenirken butonlar kapatılıyor ve "Bot yazıyor..." yazısı gösteriliyor, form donmuyor
- Ollama kapalıysa, model indirilmemişse ya da cevap 2 dakikayı aşarsa anlaşılır bir hata mesajı gösteriliyor; uygulama kapanmıyor ve yazılan mesaj kutuya geri konuyor
- Boş mesaj gönderilmiyor
- **Sohbeti Temizle** butonu hem ekranı hem konuşma geçmişini siliyor

Kullanılan sınıflar:

| Sınıf | Görevi |
|---|---|
| `ChatServisi` | Konuşma geçmişini tutuyor, Ollama'ya istek gönderip cevabı döndürüyor; hataları `ChatHatasi` olarak bildiriyor |
| `Mesaj` | Konuşmadaki bir mesaj: rol (`user` / `assistant`) ve içerik |
| `ChatIstegi` | Gönderilen isteğin JSON gövdesi |
| `ChatCevabi`, `CevapMesaji` | Servisten dönen JSON'un kullanılan alanları |
| `ChatHatasi` | Kullanıcıya gösterilecek mesajı taşıyan özel hata sınıfı |
| `Form1` | Arayüz: mesaj gönderme, sohbeti ve durumu gösterme |

## Ekran Görüntüleri

Sohbet; bot son soruda ilk mesajda söylenen bilgileri kullanıyor:

![Sohbet](screenshots/sohbet.png)

Ollama kapalıyken gösterilen hata mesajı:

![Bağlantı hatası](screenshots/baglanti_hatasi.png)

## Bilinen Sınırlamalar

- Model ilk mesajda belleğe yüklendiği için ilk cevap daha geç geliyor. Hız bilgisayarın donanımına bağlı.
- `gemma3:4b` küçük bir model; yanlış ya da eksik bilgi verebilir, önemli bilgiler kontrol edilmeli.
- Çok uzun konuşmalarda model en eski mesajları dikkate almayabilir; bu durumda sohbet temizlenip yeniden başlanabilir.
- Cevap parça parça değil, tamamlandığında tek seferde gösteriliyor. Kalın yazı gibi biçim işaretleri düz metin olarak görünüyor.
- Sohbet dosyaya kaydedilmiyor, uygulama kapanınca siliniyor.

Uygulama yalnızca eğitim amacıyla hazırlandı.

## Öğrenci Bilgileri

- **Ad Soyad:** Ceren Çam
- **Öğrenci No:** 250541073
