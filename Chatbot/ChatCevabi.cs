using System.Text.Json.Serialization;

namespace Chatbot
{
    // Ollama'nın döndürdüğü JSON'da kullanılan alan. Diğer alanlar okunmuyor.
    public class ChatCevabi
    {
        [JsonPropertyName("message")]
        public CevapMesaji? Mesaj { get; set; }
    }

    public class CevapMesaji
    {
        [JsonPropertyName("content")]
        public string? Icerik { get; set; }
    }
}
