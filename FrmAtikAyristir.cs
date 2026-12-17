
using System;
using System.Windows.Forms;

namespace AkilliAtikAyristirma
{
    public partial class FrmAtikAyristir : Form
    {
        public FrmAtikAyristir()
        {
            InitializeComponent();

            cmbAikuru.Items.Add("Plastik şişe");
            cmbAikuru.Items.Add("Gazete");
            cmbAikuru.Items.Add("Cam şişe");
            cmbAikuru.Items.Add("Konserve kutusu");
            cmbAikuru.Items.Add("Eski kıyafet");
            cmbAikuru.Items.Add("Pil");

            cmbAikuru.SelectedIndex = -1;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void bnSiniflandir_Click(object sender, EventArgs e)
        {
            if (cmbAikuru.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir atık ürünü seçin.");
                return;
            }

            string atik = cmbAikuru.SelectedItem.ToString();
            string sonuc = "";

            switch (atik)
            {
                case "Plastik şişe":
                    sonuc = "Plastik atık. Uygun plastik ambalaj kutusuna atın.";
                    break;

                case "Gazete":
                    sonuc = "Kağıt atık. Kağıt geri dönüşüm kutusuna atın.";
                    break;

                case "Cam şişe":
                    sonuc = "Cam atık. Cam toplama kutusuna atın.";
                    break;

                case "Konserve kutusu":
                    sonuc = "Metal atık. Metal ambalaj kutusuna atın.";
                    break;

                case "Eski kıyafet":
                    sonuc = "Tekstil atığı. Tekstil toplama kutusuna bırakın.";
                    break;

                case "Pil":
                    sonuc = "Tehlikeli atık. Özel atık pil toplama kutusuna bırakın.";
                    break;
            }

            lblSonuc.Text = sonuc;
        }

        private void FrmAikAyrisir_Load(object sender, EventArgs e)
        {
        }
    }
}
