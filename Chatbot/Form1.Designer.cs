namespace Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblModel = new Label();
            btnTemizle = new Button();
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            lblDurum = new Label();
            SuspendLayout();
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(12, 17);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(55, 20);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model:";
            //
            // btnTemizle
            //
            btnTemizle.Location = new Point(498, 10);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(150, 34);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Sohbeti Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            //
            // rtbSohbet
            //
            rtbSohbet.BackColor = SystemColors.Window;
            rtbSohbet.Location = new Point(12, 52);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(636, 400);
            rtbSohbet.TabIndex = 2;
            rtbSohbet.Text = "";
            //
            // txtMesaj
            //
            txtMesaj.Location = new Point(12, 468);
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(514, 27);
            txtMesaj.TabIndex = 0;
            //
            // btnGonder
            //
            btnGonder.Location = new Point(538, 464);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(110, 34);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 508);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(100, 20);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Durum: Hazır";
            //
            // Form1
            //
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 540);
            Controls.Add(lblDurum);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(rtbSohbet);
            Controls.Add(btnTemizle);
            Controls.Add(lblModel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sohbet Botu";
            FormClosed += Form1_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblModel;
        private Button btnTemizle;
        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Label lblDurum;
    }
}
