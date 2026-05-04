using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tevek
{
    public class Farm
    {
        public List<Csapat> csapatok { get; set; }
        public string nev { get; set; }
        public Farm(List<Csapat> csapatok, string nev)
        {
            this.csapatok = csapatok;
            this.nev = nev;
        }
        public Farm(string nev)
        {
            this.nev = nev;
            this.csapatok = new List<Csapat>();
        }
        public Farm() { }
        public void Hozzaad(Csapat csapat)
        {
            this.csapatok.Add(csapat);
        }
        public int OsszesTeveSzama()
        {
            int ossz = 0;
            foreach (Csapat csapat in this.csapatok)
            {
                ossz += csapat.tevek.Count;
            }
            return ossz;
        }
         public Csapat LegnagyobbTeherbirasuCsapat()
        {
            Csapat legnagyobb = this.csapatok[0];
            foreach (Csapat csapat in this.csapatok)
            {
                if (csapat.OsszTeherbiras() > legnagyobb.OsszTeherbiras())
                {
                    legnagyobb = csapat;
                }
            }
            return legnagyobb;
        }
    }
}
