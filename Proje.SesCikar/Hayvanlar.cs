using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.SesCikar
{
    public abstract class Hayvanlar
    {
        public string tür {  get; set; }
        public string ad {  get; set; }
        public string cins { get; set; }
        public abstract string SesCikar();
        public override string ToString()
        {
            return " Ad:" + ad + " Cins:" + cins;
        }
    }
}
