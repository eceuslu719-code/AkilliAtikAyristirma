
namespace AkilliAtik.Core
{
    public abstract class TemelVarlik
    {
        private int id;
        private string ad;

        public int Id
        {
            get { return id; }
            set
            {
                if (value >= 0)
                    id = value;
            }
        }

        public string Ad
        {
            get { return ad; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    ad = value;
            }
        }

        public TemelVarlik()
        {
            id = 0;
            ad = "Bilinmiyor";
        }

        public TemelVarlik(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }

        public abstract string BilgiGetir();

        public virtual string TurBilgisiGetir()
        {
            return "Genel varlık";
        }
    }
}
