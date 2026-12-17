
using System;
using System.Windows.Forms;
using AkilliAtik.Core;

namespace AkilliAtikAyristirma
{
    public partial class FormYoneticiPaneli : Form
    {
        private AtikYonetimi yonetim = new AtikYonetimi();
        private int sonrakiId = 1;

        public FormYoneticiPaneli()
        {
            InitializeComponent();

            cmbKategori.Items.Add("Plastik");
            cmbKategori.Items.Add("Kağıt");
            cmbKategori.Items.Add("Cam");
            cmbKategori.Items.Add("Metal");
            cmbKategori.Items.Add("Tekstil");
            cmbKategori.Items.Add("Pil");

            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.SelectedIndex = -1;

            txtOtomatikRenk.ReadOnly = true;
            txtOtomatikAciklama.ReadOnly = true;

            cmbKategori.SelectedIndexChanged += cmbKategori_SelectedIndexChanged;

            dgvKategoriler.AutoGenerateColumns = true;
            dgvKategoriler.DataBindingComplete += (s, e) =>
            {
                if (dgvKategoriler.Columns["Id"] != null)
                    dgvKategoriler.Columns["Id"].Visible = false;

                if (dgvKategoriler.Columns["Ad"] != null)
                    dgvKategoriler.Columns["Ad"].Visible = false;
            };

            
        }

        private void KategoriEkle(string ad, string renk, string aciklama)
        {
            AtikKategori kategori =
                new AtikKategori(sonrakiId, ad, renk, aciklama);

            yonetim.KategoriEkle(kategori);
            sonrakiId++;
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedItem == null)
            {
                txtOtomatikRenk.Clear();
                txtOtomatikAciklama.Clear();
                return;
            }

            string ad = cmbKategori.SelectedItem.ToString();

            switch (ad)
            {
                case "Plastik":
                    txtOtomatikRenk.Text = "Sarı";
                    txtOtomatikAciklama.Text = "Plastik ambalajlar";
                    break;

                case "Kağıt":
                    txtOtomatikRenk.Text = "Mavi";
                    txtOtomatikAciklama.Text = "Kağıt ve karton";
                    break;

                case "Cam":
                    txtOtomatikRenk.Text = "Yeşil";
                    txtOtomatikAciklama.Text = "Cam şişe ve kavanoz";
                    break;

                case "Metal":
                    txtOtomatikRenk.Text = "Gri";
                    txtOtomatikAciklama.Text = "Metal ambalajlar";
                    break;

                case "Tekstil":
                    txtOtomatikRenk.Text = "Mor";
                    txtOtomatikAciklama.Text = "Eski kıyafetler";
                    break;

                case "Pil":
                    txtOtomatikRenk.Text = "Kırmızı";
                    txtOtomatikAciklama.Text = "Atık piller";
                    break;
            }
        }

        private void btnKategoriEkle_Click(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.");
                return;
            }

            string ad = cmbKategori.SelectedItem.ToString();
            string renk = txtOtomatikRenk.Text;
            string aciklama = txtOtomatikAciklama.Text;

           

            KategoriEkle(ad, renk, aciklama);

            dgvKategoriler.DataSource = null;
            dgvKategoriler.DataSource = yonetim.Kategoriler;

            cmbKategori.SelectedIndex = -1;

            MessageBox.Show("Kategori başarıyla eklendi.");
        }

        private void dgvKategoriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
