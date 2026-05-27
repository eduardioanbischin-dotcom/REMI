using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace REMI
{
   public class Discard
    {
        private List<Piese> dis=new List<Piese>();
       public List<Piese> getdis() { return dis; }
        public Discard() { dis = new List<Piese>(); }
        public void arunca(Piese piesa)
        {
            
            dis.Add(piesa);
            
        }
    }
}
