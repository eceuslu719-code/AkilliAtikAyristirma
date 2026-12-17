

namespace AkilliAtik.Core
{
    public class GeriDonusumBilgisi
    {
        // Private alanlar
        private string kategoriAdi;
        private string kurallar;
        private string hazirlamaTalimatı;

        // Kapsülleme
        public string KategoriAdi
        {
            get { return kategoriAdi; }
            set { kategoriAdi = value; }
        }

        public string Kurallar
        {
            get { return kurallar; }
            set { kurallar = value; }
        }

        public string HazirlamaTalimatı
        {
            get { return hazirlamaTalimatı; }
            set { hazirlamaTalimatı = value; }
        }

        // Parametresiz kurucu metot
        public GeriDonusumBilgisi()
        {
            kategoriAdi = "";
            kurallar = "";
            hazirlamaTalimatı = "";
        }

        // Parametreli kurucu metot
        public GeriDonusumBilgisi(
            string kategoriAdi,
            string kurallar,
            string hazirlamaTalimatı)
        {
            KategoriAdi = kategoriAdi;
            Kurallar = kurallar;
            HazirlamaTalimatı = hazirlamaTalimatı;
        }

        // Bilgileri getirme metodu
        public string BilgiGetir()
        {
            return KategoriAdi
                + "\nKurallar: " + Kurallar
                + "\nHazırlama: " + HazirlamaTalimatı;
        }
    }
}

