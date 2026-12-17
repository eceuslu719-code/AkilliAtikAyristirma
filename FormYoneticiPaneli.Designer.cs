
namespace AkilliAtikAyristirma
{
    partial class FormYoneticiPaneli
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblYoneticiBaslik = new Label();
            dgvKategoriler = new DataGridView();
            lblKategoriAdi = new Label();
            btnKategoriEkle = new Button();
            cmbKategori = new ComboBox();
            lblOtomatikRenk = new Label();
            lblOtomatikAciklama = new Label();
            txtOtomatikRenk = new TextBox();
            txtOtomatikAciklama = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).BeginInit();
            SuspendLayout();
            // 
            // lblYoneticiBaslik
            // 
            lblYoneticiBaslik.AutoSize = true;
            lblYoneticiBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblYoneticiBaslik.ForeColor = Color.DarkGreen;
            lblYoneticiBaslik.Location = new Point(30, 20);
            lblYoneticiBaslik.Name = "lblYoneticiBaslik";
            lblYoneticiBaslik.Size = new Size(382, 46);
            lblYoneticiBaslik.TabIndex = 0;
            lblYoneticiBaslik.Text = "Atık Kategori Yönetimi";
            // 
            // dgvKategoriler
            // 
            dgvKategoriler.AllowUserToAddRows = false;
            dgvKategoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKategoriler.BackgroundColor = Color.White;
            dgvKategoriler.ColumnHeadersHeight = 29;
            dgvKategoriler.EnableHeadersVisualStyles = false;
            dgvKategoriler.GridColor = Color.LightGray;
            dgvKategoriler.Location = new Point(30, 85);
            dgvKategoriler.Name = "dgvKategoriler";
            dgvKategoriler.ReadOnly = true;
            dgvKategoriler.RowHeadersVisible = false;
            dgvKategoriler.RowHeadersWidth = 51;
            dgvKategoriler.Size = new Size(900, 250);
            dgvKategoriler.TabIndex = 1;
            dgvKategoriler.CellContentClick += dgvKategoriler_CellContentClick;
            // 
            // lblKategoriAdi
            // 
            lblKategoriAdi.AutoSize = true;
            lblKategoriAdi.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKategoriAdi.ForeColor = Color.DarkGreen;
            lblKategoriAdi.Location = new Point(30, 365);
            lblKategoriAdi.Name = "lblKategoriAdi";
            lblKategoriAdi.Size = new Size(112, 23);
            lblKategoriAdi.TabIndex = 2;
            lblKategoriAdi.Text = "Kategori Adı";
            // 
            // btnKategoriEkle
            // 
            btnKategoriEkle.BackColor = Color.DarkGreen;
            btnKategoriEkle.FlatStyle = FlatStyle.Flat;
            btnKategoriEkle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKategoriEkle.ForeColor = Color.White;
            btnKategoriEkle.Location = new Point(150, 495);
            btnKategoriEkle.Name = "btnKategoriEkle";
            btnKategoriEkle.Size = new Size(180, 42);
            btnKategoriEkle.TabIndex = 8;
            btnKategoriEkle.Text = "Kategori Ekle";
            btnKategoriEkle.UseVisualStyleBackColor = false;
            btnKategoriEkle.Click += btnKategoriEkle_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.White;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            cmbKategori.ForeColor = Color.DarkGreen;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(150, 357);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 33);
            cmbKategori.TabIndex = 9;
            // 
            // lblOtomatikRenk
            // 
            lblOtomatikRenk.AutoSize = true;
            lblOtomatikRenk.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOtomatikRenk.ForeColor = Color.DarkGreen;
            lblOtomatikRenk.Location = new Point(30, 421);
            lblOtomatikRenk.Name = "lblOtomatikRenk";
            lblOtomatikRenk.Size = new Size(99, 23);
            lblOtomatikRenk.TabIndex = 10;
            lblOtomatikRenk.Text = "Kutu Rengi";
            lblOtomatikRenk.Click += label1_Click;
            // 
            // lblOtomatikAciklama
            // 
            lblOtomatikAciklama.AutoSize = true;
            lblOtomatikAciklama.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOtomatikAciklama.ForeColor = Color.DarkGreen;
            lblOtomatikAciklama.Location = new Point(30, 466);
            lblOtomatikAciklama.Name = "lblOtomatikAciklama";
            lblOtomatikAciklama.Size = new Size(84, 23);
            lblOtomatikAciklama.TabIndex = 11;
            lblOtomatikAciklama.Text = "Açıklama";
            // 
            // txtOtomatikRenk
            // 
            txtOtomatikRenk.BackColor = Color.White;
            txtOtomatikRenk.BorderStyle = BorderStyle.FixedSingle;
            txtOtomatikRenk.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtOtomatikRenk.ForeColor = Color.DarkGreen;
            txtOtomatikRenk.Location = new Point(150, 414);
            txtOtomatikRenk.Name = "txtOtomatikRenk";
            txtOtomatikRenk.ReadOnly = true;
            txtOtomatikRenk.Size = new Size(125, 30);
            txtOtomatikRenk.TabIndex = 12;
            // 
            // txtOtomatikAciklama
            // 
            txtOtomatikAciklama.BackColor = Color.White;
            txtOtomatikAciklama.BorderStyle = BorderStyle.FixedSingle;
            txtOtomatikAciklama.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            txtOtomatikAciklama.ForeColor = Color.DarkGreen;
            txtOtomatikAciklama.Location = new Point(150, 459);
            txtOtomatikAciklama.Name = "txtOtomatikAciklama";
            txtOtomatikAciklama.ReadOnly = true;
            txtOtomatikAciklama.Size = new Size(125, 30);
            txtOtomatikAciklama.TabIndex = 13;
            // 
            // FormYoneticiPaneli
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Honeydew;
            ClientSize = new Size(982, 603);
            Controls.Add(txtOtomatikAciklama);
            Controls.Add(txtOtomatikRenk);
            Controls.Add(lblOtomatikAciklama);
            Controls.Add(lblOtomatikRenk);
            Controls.Add(cmbKategori);
            Controls.Add(lblYoneticiBaslik);
            Controls.Add(dgvKategoriler);
            Controls.Add(lblKategoriAdi);
            Controls.Add(btnKategoriEkle);
            Name = "FormYoneticiPaneli";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yönetici Paneli";
            ((System.ComponentModel.ISupportInitialize)dgvKategoriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblYoneticiBaslik;
        private System.Windows.Forms.DataGridView dgvKategoriler;
        private System.Windows.Forms.Label lblKategoriAdi;
        private System.Windows.Forms.Button btnKategoriEkle;
        private ComboBox cmbKategori;
        private Label lblOtomatikRenk;
        private Label lblOtomatikAciklama;
        private TextBox txtOtomatikRenk;
        private TextBox txtOtomatikAciklama;
    }
}
