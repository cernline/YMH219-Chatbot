using System.Text.Json.Serialization;

namespace Chatbot
{
    // Konuşmadaki tek bir mesaj. Rol, kullanıcı için "user", bot için "assistant".
    public class Mesaj
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; }

        [JsonPropertyName("content")]
        public string Icerik { get; set; }

        public Mesaj(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
