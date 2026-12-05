using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.SesCikar
{
    public class Ordek : Hayvanlar
    {
        public Ordek() 
        {
            this.tür = "Ördek";
        }
        public override string SesCikar()
        {
            return "Vak Vak Vak";
        }
    }
}
