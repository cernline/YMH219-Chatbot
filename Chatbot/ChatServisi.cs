using System.Net;
using System.Text;
using System.Text.Json;

namespace Chatbot
{
    // Yerel çalışan Ollama ile konuşan sınıf. Form HTTP ve JSON ayrıntılarını bilmiyor.
    public class ChatServisi : IDisposable
    {
        private const string ServisAdresi = "http://localhost:11434/";
        public const string Model = "gemma3:4b";

        private readonly HttpClient istemci;
        private readonly List<Mesaj> gecmis = new List<Mesaj>();

        public ChatServisi()
        {
            istemci = new HttpClient();
            istemci.BaseAddress = new Uri(ServisAdresi);
            // Model ilk istekte belleğe yüklendiği için süre uzun tutuldu.
            istemci.Timeout = TimeSpan.FromMinutes(2);
        }

        // Model önceki mesajları kendisi hatırlamıyor, bu yüzden her istekte bütün geçmiş gönderiliyor.
        public async Task<string> GonderAsync(string metin)
        {
            Mesaj soru = new Mesaj("user", metin);
            gecmis.Add(soru);

            try
            {
                string cevap = await IstekGonderAsync(gecmis);
                gecmis.Add(new Mesaj("assistant", cevap));
                return cevap;
            }
            catch (ChatHatasi)
            {
                // Cevap alınamayan soru geçmişte kalırsa sonraki cevapları bozar.
                gecmis.Remove(soru);
                throw;
            }
        }

        public void GecmisiTemizle()
        {
            gecmis.Clear();
        }

        private async Task<string> IstekGonderAsync(List<Mesaj> mesajlar)
        {
            ChatIstegi istek = new ChatIstegi { Model = Model, Mesajlar = mesajlar, Stream = false };
            string govde = JsonSerializer.Serialize(istek);
            using StringContent icerik = new StringContent(govde, Encoding.UTF8, "application/json");

            try
            {
                using HttpResponseMessage yanit = await istemci.PostAsync("api/chat", icerik);

                if (yanit.StatusCode == HttpStatusCode.NotFound)
                    throw new ChatHatasi(Model + " modeli bulunamadı. Komut satırında \"ollama pull " + Model + "\" komutunu çalıştırın.");
                if (!yanit.IsSuccessStatusCode)
                    throw new ChatHatasi("Ollama isteği kabul etmedi (HTTP " + (int)yanit.StatusCode + ").");

                string json = await yanit.Content.ReadAsStringAsync();
                ChatCevabi? cevap = JsonSerializer.Deserialize<ChatCevabi>(json);
                string? metin = cevap?.Mesaj?.Icerik;

                if (string.IsNullOrWhiteSpace(metin))
                    throw new ChatHatasi("Model boş bir cevap döndürdü. Tekrar deneyin.");
                return metin.Trim();
            }
            catch (HttpRequestException ex)
            {
                throw new ChatHatasi("Ollama servisine ulaşılamadı. Ollama'nın açık olduğundan emin olun.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new ChatHatasi("Model 2 dakika içinde cevap vermedi. Tekrar deneyin.", ex);
            }
            catch (JsonException ex)
            {
                throw new ChatHatasi("Ollama'dan beklenmeyen bir cevap geldi.", ex);
            }
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}
