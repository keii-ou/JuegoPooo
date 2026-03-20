using JuegoPooo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JuegoPooo
{
    public partial class BatallaBoss : Form
    {
        public Personaje personajeSeleccionado { get; }
        private System.Windows.Forms.Timer timerCooldown;
        private int segundosRestantes = 0;


        public BatallaBoss(Personaje personajeSeleccionado)
        {
            InitializeComponent();

            this.personajeSeleccionado = personajeSeleccionado ?? throw new ArgumentNullException(nameof(personajeSeleccionado));


            lblJugador.Text = this.personajeSeleccionado.Nombre;

            pbVidaJugador.Maximum = Math.Max(1, this.personajeSeleccionado.VidaMaxima);
            pbVidaJugador.Minimum = 0;
            pbVidaJugador.Value = Math.Min(pbVidaJugador.Maximum, Math.Max(0, this.personajeSeleccionado.VidaActual));

            pbVidaBoss.Maximum = 1000;
            pbVidaBoss.Minimum = 0;
            pbVidaBoss.Value = 1000;

            timerCooldown = new System.Windows.Forms.Timer();
            timerCooldown.Interval = 1000;
            timerCooldown.Tick += TimerCooldown_Tick;
        }


        private void TimerCooldown_Tick(object sender, EventArgs e)
        {
            segundosRestantes--;
            if (segundosRestantes > 0)
            {
                btnCurar.Text = $"Esperar ({segundosRestantes}s)";
            }
            else
            {
                timerCooldown.Stop();
                btnCurar.Enabled = true;
                btnCurar.Text = "Curar";
            }
        }


        public BatallaBoss()
        {
            InitializeComponent();
        }


        private void btnAtacar_Click(object sender, EventArgs e)
        {
            int daño = personajeSeleccionado.Atacar();
            pbVidaBoss.Value = Math.Max(0, pbVidaBoss.Value - daño);

            int dañoEnemigo = new Random().Next(15, 25);
            pbVidaJugador.Value = Math.Max(0, pbVidaJugador.Value - dañoEnemigo);
            VerificarEstadoBatalla();
        }


        private void btnEspecial_Click(object sender, EventArgs e)
        {
            int especial = personajeSeleccionado.Atacar() * 2;
            pbVidaBoss.Value = Math.Max(0, pbVidaBoss.Value - especial);

            int dañoEnemigo = new Random().Next(25, 35);
            pbVidaJugador.Value = Math.Max(0, pbVidaJugador.Value - dañoEnemigo);
            VerificarEstadoBatalla();
        }


        private void btnCurar_Click(object sender, EventArgs e)
        {
            pbVidaJugador.Value = Math.Min(pbVidaJugador.Maximum, pbVidaJugador.Value + 20);

            btnCurar.Enabled = false;
            segundosRestantes = 5;
            btnCurar.Text = $"Esperar ({segundosRestantes}s)";
            timerCooldown.Start();
        }


        private void RegresarAlMenuPrincipal()
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }


        private void VerificarEstadoBatalla()
        {
            if (pbVidaJugador.Value <= 0)
            {
                MessageBox.Show("¡Has sido derrotado!", "Derrota", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                RegresarAlMenuPrincipal();
                this.Close();
            }
            else if (pbVidaBoss.Value <= 0)
            {
                MessageBox.Show("Has vencido al vaquero mas salvaje de este reino", "Victoria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                RegresarAlMenuPrincipal();
                this.Close();
            }
        }


        private void btnPiedad_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Guaf, guaf!!!", "Guaf", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RegresarAlMenuPrincipal();
        }


    }
}
