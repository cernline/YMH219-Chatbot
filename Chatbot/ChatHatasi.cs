namespace Chatbot
{
    // Servisle ilgili sorunlar forma bu tiple iletiliyor. Message kullanıcıya gösterilecek metin.
    public class ChatHatasi : Exception
    {
        public ChatHatasi(string mesaj) : base(mesaj)
        {
        }

        public ChatHatasi(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
