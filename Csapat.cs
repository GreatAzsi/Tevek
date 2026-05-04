using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tevek
{
    public class Csapat
    {
        public List<Teve> tevek { get; set; }
        public string nev { get; set; }
        
        
        public Csapat(string nev)
        {
            this.nev = nev;
            this.tevek = new List<Teve>();
        }
        public Csapat() { }

        public void HozzaadTeve(Teve teve)
        {
            this.tevek.Add(teve);
        }
        public double OsszTeherbiras()
        {
            double ossz = 0;
            foreach (Teve teve in this.tevek)
            {
                ossz += teve.teherbiras;
            }
            return ossz;
        }
        public double AtlagEletkor()
        {
            double ossz = 0;
            foreach (Teve teve in this.tevek)
            {
                ossz += teve.eletkor;
            }
            return ossz / this.tevek.Count;
        }
        public Teve LegidosebbTeve()
        {
            Teve legidosebb = this.tevek[0];
            foreach (Teve teve in this.tevek)
            {
                if (teve.eletkor > legidosebb.eletkor)
                {
                    legidosebb = teve;
                }
            }
            return legidosebb;
        }
        public override string ToString()
        {
            return $"{nev}| {tevek}";
        }
    }
}
