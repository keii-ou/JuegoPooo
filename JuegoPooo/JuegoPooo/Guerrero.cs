using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Guerrero : Personaje
    {
        public Guerrero() : base("Guerrero", 120, 15)
        {
        }
        public int Defensa { get; set; }
        public Guerrero(string nombre, int vida, int ataque, int defensa) : base(nombre, vida, ataque)
        {
            Defensa = defensa;
        }
        public override int Atacar()
        {
            return Ataque + 7;
        }
    }
}
