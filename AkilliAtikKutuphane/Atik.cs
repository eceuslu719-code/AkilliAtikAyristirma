using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AkilliAtik.Core
{
    public class Atik : TemelVarlik, IAtikIslemi
    {
        private string atikTuru;
        private double miktar;
        private string aciklama;

        public string AtikTuru
        {
            get { return atikTuru; }
            set { atikTuru = value; }
        }

        public double Miktar
        {
            get { return miktar; }
            set
            {
                if (value >= 0)
                    miktar = value;
            }
        }

        public string Aciklama
        {
            get { return aciklama; }
            set { aciklama = value; }
        }

        public Atik() : base()
        {
            atikTuru = "Belirtilmedi";
            miktar = 0;
            aciklama = "";
        }

        public Atik(int id, string ad, string atikTuru,
                    double miktar, string aciklama)
            : base(id, ad)
        {
            AtikTuru = atikTuru;
            Miktar = miktar;
            Aciklama = aciklama;
        }

        // Abstract metodu ezme (Override)
        public override string BilgiGetir()
        {
            return AtikBilgisi();
        }

        // Mevcut sanal metodu ezme
        public override string TurBilgisiGetir()
        {
            return "Atık: " + AtikTuru;
        }

        // Interface metodu
        public string AtikIslemiYap()
        {
            return Ad + " atığı işlendi.";
        }

        public string AtikBilgisi()
        {
            return Ad +
                   "\nAtık Türü: " + AtikTuru +
                   "\nMiktar: " + Miktar +
                   "\nAçıklama: " + Aciklama;
        }
    }
}
