using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace AkilliAtik.Core
{
    public class AtikYonetimi
    {
        private List<AtikKategori> kategoriler;
        private List<TemelVarlik> varliklar;

        public List<AtikKategori> Kategoriler
        {
            get { return kategoriler; }
            private set { kategoriler = value; }
        }

        public AtikYonetimi()
        {
            Kategoriler = new List<AtikKategori>();
            varliklar = new List<TemelVarlik>();
        }

        // Mevcut kategori metotları
        public void KategoriEkle(AtikKategori kategori)
        {
            if (kategori != null)
                Kategoriler.Add(kategori);
        }

        public void KategoriGuncelle(AtikKategori yeniKategori)
        {
            if (yeniKategori == null)
                return;

            for (int i = 0; i < Kategoriler.Count; i++)
            {
                if (Kategoriler[i].KategoriId == yeniKategori.KategoriId)
                {
                    Kategoriler[i] = yeniKategori;
                    return;
                }
            }
        }

        public void KategoriSil(int kategoriId)
        {
            Kategoriler.RemoveAll(
                k => k.KategoriId == kategoriId
            );
        }

        public AtikKategori KategoriBul(int kategoriId)
        {
            return Kategoriler.Find(
                k => k.KategoriId == kategoriId
            );
        }

        // Polimorfizm
        public void VarlikEkle(TemelVarlik varlik)
        {
            if (varlik != null)
                varliklar.Add(varlik);
        }

        public List<string> TumVarlikBilgileriniGetir()
        {
            List<string> bilgiler = new List<string>();

            foreach (TemelVarlik varlik in varliklar)
            {
                bilgiler.Add(varlik.BilgiGetir());
            }

            return bilgiler;
        }

        public List<string> TurBilgileriniGetir()
        {
            List<string> bilgiler = new List<string>();

            foreach (TemelVarlik varlik in varliklar)
            {
                bilgiler.Add(varlik.TurBilgisiGetir());
            }

            return bilgiler;
        }
    }
}



