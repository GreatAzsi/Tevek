using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tevek
{
    public class FileManager
    {
        public FileManager() { }
        public List<Teve> BeolvasTeveket(string file)
        {
            List<Teve> tevek = new List<Teve>();
            string[] lines = File.ReadAllLines(file);
            foreach (string line in lines)
            {
                string[] data = line.Split(';');
                Teve teve = new Teve(data);
                tevek.Add(teve);
            }
            return tevek;
        }
    }
}
