using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tevek
{
    public class Teve
    {
        public string fajta { get; set; }
        public string szin { get; set; }
        public int eletkor { get; set; }
        public double teherbiras { get; set; }

        public Teve(string fajta, string szin, int eletkor, double teherbiras)
        {
            this.fajta = fajta;
            this.szin = szin;
            this.eletkor = eletkor;
            this.teherbiras = teherbiras;   
        }
        public Teve(string[] data)
        {
            this.fajta = data[0];
            this.szin = data[1];
            this.eletkor = int.Parse(data[2]);
            this.teherbiras = double.Parse(data[3]);
        }
        public Teve() { }
    }
}
