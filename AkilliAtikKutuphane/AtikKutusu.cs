using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AkilliAtik.Core
{
    public class AtikKutusu : TemelVarlik
    {
        private string konum;
        private double kapasite;
        private string atikTuru;

        public string Konum
        {
            get { return konum; }
            set { konum = value; }
        }

        public double Kapasite
        {
            get { return kapasite; }
            set
            {
                if (value > 0)
                    kapasite = value;
            }
        }

        public string AtikTuru
        {
            get { return atikTuru; }
            set { atikTuru = value; }
        }

        public AtikKutusu() : base()
        {
            konum = "Belirtilmedi";
            kapasite = 1;
            atikTuru = "Genel Atık";
        }

        public AtikKutusu(int id, string ad,
                          string konum, double kapasite,
                          string atikTuru)
            : base(id, ad)
        {
            Konum = konum;
            Kapasite = kapasite;
            AtikTuru = atikTuru;
        }

        public override string BilgiGetir()
        {
            return KutuBilgisi();
        }

        public override string TurBilgisiGetir()
        {
            return "Atık Kutusu";
        }

        public string KutuBilgisi()
        {
            return Ad +
                   "\nKonum: " + Konum +
                   "\nKapasite: " + Kapasite +
                   "\nAtık Türü: " + AtikTuru;
        }
    }
}
