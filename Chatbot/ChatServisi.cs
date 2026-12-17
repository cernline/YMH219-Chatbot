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

        public ChatServisi()
        {
            istemci = new HttpClient();
            istemci.BaseAddress = new Uri(ServisAdresi);
            // Model ilk istekte belleğe yüklendiği için süre uzun tutuldu.
            istemci.Timeout = TimeSpan.FromMinutes(2);
        }

        public async Task<string> GonderAsync(string metin)
        {
            List<Mesaj> mesajlar = new List<Mesaj> { new Mesaj("user", metin) };
            return await IstekGonderAsync(mesajlar);
        }

        private async Task<string> IstekGonderAsync(List<Mesaj> mesajlar)
        {
            ChatIstegi istek = new ChatIstegi { Model = Model, Mesajlar = mesajlar, Stream = false };
            string govde = JsonSerializer.Serialize(istek);
            using StringContent icerik = new StringContent(govde, Encoding.UTF8, "application/json");

            using HttpResponseMessage yanit = await istemci.PostAsync("api/chat", icerik);
            yanit.EnsureSuccessStatusCode();
            string json = await yanit.Content.ReadAsStringAsync();

            ChatCevabi? cevap = JsonSerializer.Deserialize<ChatCevabi>(json);
            return cevap?.Mesaj?.Icerik?.Trim() ?? "";
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}
