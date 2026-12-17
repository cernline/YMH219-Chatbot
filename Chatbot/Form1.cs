namespace Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi servis = new ChatServisi();

        public Form1()
        {
            InitializeComponent();
            lblModel.Text = "Model: " + ChatServisi.Model;
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();

            MesajEkle("Siz", metin, Color.RoyalBlue);
            txtMesaj.Clear();

            // Cevap beklenirken ikinci mesaj gönderilmesin diye kontroller kapatılıyor.
            ArayuzuKilitle(true);
            lblDurum.Text = "Durum: Bot yazıyor...";

            string cevap = await servis.GonderAsync(metin);
            MesajEkle("Bot", cevap, Color.SeaGreen);

            lblDurum.Text = "Durum: Hazır";
            ArayuzuKilitle(false);
            txtMesaj.Focus();
        }

        private void ArayuzuKilitle(bool kilitli)
        {
            btnGonder.Enabled = !kilitli;
            txtMesaj.Enabled = !kilitli;
        }

        private void MesajEkle(string gonderen, string metin, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.AppendText(gonderen + ": ");
            rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
            rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);
            rtbSohbet.ScrollToCaret();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            servis.Dispose();
        }
    }
}
