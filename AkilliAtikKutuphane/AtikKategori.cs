using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AkilliAtik.Core
{
    public class AtikKategori : TemelVarlik
    {
        private string kategoriRenk;
        private string kategoriAciklama;

        public string KategoriRenk
        {
            get { return kategoriRenk; }
            set { kategoriRenk = value; }
        }

        public string KategoriAciklama
        {
            get { return kategoriAciklama; }
            set { kategoriAciklama = value; }
        }

        public int KategoriId
        {
            get { return Id; }
            set { Id = value; }
        }

        public string KategoriAd
        {
            get { return Ad; }
            set { Ad = value; }
        }

        public AtikKategori() : base()
        {
            kategoriRenk = "";
            kategoriAciklama = "";
        }

        public AtikKategori(int id, string ad,
                            string renk, string aciklama)
            : base(id, ad)
        {
            KategoriRenk = renk;
            KategoriAciklama = aciklama;
        }

        public override string BilgiGetir()
        {
            return KategoriBilgi();
        }

        public override string TurBilgisiGetir()
        {
            return "Atık Kategorisi";
        }

        public string KategoriBilgi()
        {
            return KategoriAd +
                   "\nRenk: " + KategoriRenk +
                   "\nAçıklama: " + KategoriAciklama;
        }
    }
}

