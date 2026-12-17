
namespace AkilliAtikAyristirma
{
    partial class FrmAtikAyristir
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

        private void InitializeComponent()
        {
            lblAikSec = new Label();
            cmbAikuru = new ComboBox();
            bnSiniflandir = new Button();
            lblSonucBaslik = new Label();
            lblSonuc = new Label();
            SuspendLayout();
            // lblAikSec
            lblAikSec.AutoSize = true;
            lblAikSec.Font = new Font("Segoe UI", 11F);
            lblAikSec.Location = new Point(40, 40);
            lblAikSec.Name = "lblAikSec";
            lblAikSec.Size = new Size(150, 25);
            lblAikSec.Text = "Atık ürünü seçiniz";
            lblAikSec.Click += label1_Click;
            // cmbAikuru
            cmbAikuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAikuru.Font = new Font("Segoe UI", 11F);
            cmbAikuru.Location = new Point(40, 80);
            cmbAikuru.Name = "cmbAikuru";
            cmbAikuru.Size = new Size(300, 30);
            // bnSiniflandir
            bnSiniflandir.BackColor = Color.DarkGreen;
            bnSiniflandir.ForeColor = Color.White;
            bnSiniflandir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            bnSiniflandir.Location = new Point(40, 130);
            bnSiniflandir.Name = "bnSiniflandir";
            bnSiniflandir.Size = new Size(200, 45);
            bnSiniflandir.Text = "Atığı Sınıflandır";
            bnSiniflandir.UseVisualStyleBackColor = false;
            bnSiniflandir.Click += bnSiniflandir_Click;
            // lblSonucBaslik
            lblSonucBaslik.AutoSize = true;
            lblSonucBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSonucBaslik.Location = new Point(40, 210);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Text = "Ayrıştırma Sonucu";
            // lblSonuc
            lblSonuc.AutoSize = false;
            lblSonuc.Font = new Font("Segoe UI", 11F);
            lblSonuc.Location = new Point(40, 250);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(450, 100);
            lblSonuc.Text = "Henüz atık seçilmedi";
            // FrmAtikAyristir
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(550, 420);
            Controls.Add(lblSonuc);
            Controls.Add(lblSonucBaslik);
            Controls.Add(bnSiniflandir);
            Controls.Add(cmbAikuru);
            Controls.Add(lblAikSec);
            Name = "FrmAtikAyristir";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Atık Ayrıştırma";
            Load += FrmAikAyrisir_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblAikSec;
        private ComboBox cmbAikuru;
        private Button bnSiniflandir;
        private Label lblSonucBaslik;
        private Label lblSonuc;
    }
}
