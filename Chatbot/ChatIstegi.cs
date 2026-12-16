using System.Text.Json.Serialization;

namespace Chatbot
{
    // Ollama'ya gönderilen POST isteğinin JSON gövdesi.
    public class ChatIstegi
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "";

        [JsonPropertyName("messages")]
        public List<Mesaj> Mesajlar { get; set; } = new List<Mesaj>();

        // false olunca cevap parça parça değil, tek seferde geliyor.
        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }
}
