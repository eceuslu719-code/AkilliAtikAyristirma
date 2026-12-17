
namespace AkilliAtikAyristirma
{
    partial class FrmGeriDonusum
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
            this.lblBilgiBaslik = new System.Windows.Forms.Label();
            this.lblKaegoriSec = new System.Windows.Forms.Label();
            this.cmbKaegori = new System.Windows.Forms.ComboBox();
            this.rbBilgiler = new System.Windows.Forms.RichTextBox();
            this.bnBilgiGoser = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblBilgiBaslik
            this.lblBilgiBaslik.AutoSize = true;
            this.lblBilgiBaslik.Location = new System.Drawing.Point(30, 20);
            this.lblBilgiBaslik.Name = "lblBilgiBaslik";
            this.lblBilgiBaslik.Size = new System.Drawing.Size(150, 20);
            this.lblBilgiBaslik.Text = "Geri Dönüşüm Bilgileri";

            // lblKaegoriSec
            this.lblKaegoriSec.AutoSize = true;
            this.lblKaegoriSec.Location = new System.Drawing.Point(30, 65);
            this.lblKaegoriSec.Name = "lblKaegoriSec";
            this.lblKaegoriSec.Size = new System.Drawing.Size(100, 20);
            this.lblKaegoriSec.Text = "Kategori Seç:";

            // cmbKaegori
            this.cmbKaegori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaegori.FormattingEnabled = true;
            this.cmbKaegori.Location = new System.Drawing.Point(150, 62);
            this.cmbKaegori.Name = "cmbKaegori";
            this.cmbKaegori.Size = new System.Drawing.Size(200, 28);

            // rbBilgiler
            this.rbBilgiler.Location = new System.Drawing.Point(30, 150);
            this.rbBilgiler.Name = "rbBilgiler";
            this.rbBilgiler.Size = new System.Drawing.Size(450, 180);

            // bnBilgiGoser
            this.bnBilgiGoser.Location = new System.Drawing.Point(150, 105);
            this.bnBilgiGoser.Name = "bnBilgiGoser";
            this.bnBilgiGoser.Size = new System.Drawing.Size(200, 30);
            this.bnBilgiGoser.Text = "Bilgileri Göster";
            this.bnBilgiGoser.UseVisualStyleBackColor = true;
            this.bnBilgiGoser.Click += new System.EventHandler(this.bnBilgiGoser_Click);

            // FrmGeriDonusum
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 370);
            this.Controls.Add(this.lblBilgiBaslik);
            this.Controls.Add(this.lblKaegoriSec);
            this.Controls.Add(this.cmbKaegori);
            this.Controls.Add(this.rbBilgiler);
            this.Controls.Add(this.bnBilgiGoser);
            this.Name = "FrmGeriDonusum";
            this.Text = "Geri Dönüşüm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBilgiBaslik;
        private System.Windows.Forms.Label lblKaegoriSec;
        private System.Windows.Forms.ComboBox cmbKaegori;
        private System.Windows.Forms.RichTextBox rbBilgiler;
        private System.Windows.Forms.Button bnBilgiGoser;
    }
}
