using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract_11_3_Giniyatullina
{
    internal class Robot
    {
        public int kollife;
        public int getlife()
        {
            return kollife;
        }
        public void Min(int a)
        {
            kollife = a / 2;
        }

        public void kol(int a, int k)
        {
            int lost = a - k;
            if (lost >= a / 2)
            {
                kollife += 30;
            }
            else if (lost >= a * 0.3)
            {
                kollife += 20;
            }
        }
    }
}
