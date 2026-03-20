using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Enemigo : Personaje
    {
        public Enemigo() : base("Enemigo", 120, 20)
        {
        }

        public virtual int Atacar()
        {
            return Ataque;
        }
    }
}
