using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FightSim
{
    internal class Postac
    {
        public string imie;
        public int punktyZycia = 100;

        public void OtrzymajObrazenia(int obrazenia)
        {
            punktyZycia = punktyZycia - obrazenia;
            return;
        }

        public void Atakuj(Postac cel, int silaAtaku)
        {
            punktyZycia = punktyZycia - silaAtaku;
            return;
        }
    }
}
