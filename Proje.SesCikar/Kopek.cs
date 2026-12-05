using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.SesCikar
{
    public class Kopek : Hayvanlar
    {
        public Kopek()
        {
            this.tür = "Köpek";
        }
        public override string SesCikar()
        {
            return "Hav Hav Hav";
        }
    }
}
