using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JuegoPooo
{
    public class Personaje
    {
        public string Nombre { get; set; }
        public int VidaMaxima { get; }
        public int VidaActual { get; protected set; }
        protected int Ataque { get; set; }

        public Personaje(string nombre, int vida, int ataque)
        {
            Nombre = nombre;
            VidaMaxima = vida;
            VidaActual = vida;
            Ataque = ataque;
        }

        public virtual int Atacar()
        {
            return Ataque;
        }

        public void RecibirDaño(int cantidad)
        {
            if (cantidad <= 0) return;
            VidaActual = Math.Max(0, VidaActual - cantidad);
        }

        internal void RecibirDanio(int danio)
        {
            throw new NotImplementedException();
        }

        public bool EstaVivo => VidaActual > 0;
    }
}
