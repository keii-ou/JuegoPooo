using JuegoPooo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Boss : Personaje
    {
        public Boss() : base("Boss", 1000, 30)
        {
        }

        public virtual int Atacar()
        {
            return Ataque;
        }

    }
}
