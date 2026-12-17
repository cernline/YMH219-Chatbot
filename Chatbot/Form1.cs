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

            string cevap = await servis.GonderAsync(metin);
            MesajEkle("Bot", cevap, Color.SeaGreen);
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
