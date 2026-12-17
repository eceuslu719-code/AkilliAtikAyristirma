
using System;
using System.Windows.Forms;

namespace AkilliAtikAyristirma
{
    public partial class FrmGeriDonusum : Form
    {
        public FrmGeriDonusum()
        {
            InitializeComponent();

            cmbKaegori.Items.Add("Plastik");
            cmbKaegori.Items.Add("Kağıt");
            cmbKaegori.Items.Add("Cam");
            cmbKaegori.Items.Add("Metal");
            cmbKaegori.Items.Add("Tekstil");
            cmbKaegori.Items.Add("Pil");

            cmbKaegori.SelectedIndex = -1;
        }

        private void bnBilgiGoser_Click(object sender, EventArgs e)
        {
            if (cmbKaegori.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.");
                return;
            }

            string kategori = cmbKaegori.SelectedItem.ToString();

            switch (kategori)
            {
                case "Plastik":
                    rbBilgiler.Text = "Plastik atıkları plastik geri dönüşüm kutusuna atın.";
                    break;

                case "Kağıt":
                    rbBilgiler.Text = "Temiz ve kuru kağıtları kağıt geri dönüşüm kutusuna atın.";
                    break;

                case "Cam":
                    rbBilgiler.Text = "Cam şişe ve kavanozları cam toplama kutusuna bırakın.";
                    break;

                case "Metal":
                    rbBilgiler.Text = "Metal ambalajları metal geri dönüşüm kutusuna atın.";
                    break;

                case "Tekstil":
                    rbBilgiler.Text = "Eski kıyafetleri tekstil toplama noktalarına bırakın.";
                    break;

                case "Pil":
                    rbBilgiler.Text = "Atık pilleri özel pil toplama kutularına bırakın.";
                    break;
            }
        }
    }
}

