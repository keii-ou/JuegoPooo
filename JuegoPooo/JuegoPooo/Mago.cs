using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Mago : Personaje
    {
        public Mago() : base("Mago", 80, 25)
        {
        }
        public int Mana { get; set; }
        public Mago(string nombre, int vida, int ataque, int mana) : base(nombre, vida, ataque)
        {
            Mana = mana;
        }
        public override int Atacar()
        {
            return Ataque + 10;
        }
    }
}
