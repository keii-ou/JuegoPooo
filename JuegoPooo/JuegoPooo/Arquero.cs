using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Arquero : Personaje
    {
        public Arquero() : base("Arquero", 100, 18)
        {
        }
        public int Velocidad { get; set; }

        public Arquero(string nombre, int vida, int ataque, int velocidad) : base(nombre, vida, ataque)
        {
            Velocidad = velocidad;
        }
    }
}
