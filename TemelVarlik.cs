using System;
using System.Collections.Generic;

using System.Text;

namespace AkilliAtikAyristirma
{
    public class TemelVarlik
    {
        public int Id { get; set; }
        public string Ad { get; set; }

        public TemelVarlik()
        {
           
        }

        public TemelVarlik(int id, string ad)
        {
            Id = id;
            Ad = ad;
        }


    }
}
