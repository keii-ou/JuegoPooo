using JuegoPooo;
using System;
using System.Windows.Forms;
using System.Drawing;   

namespace JuegoPooo
{
    public partial class Batalla : Form
    {
        public Personaje personajeSeleccionado { get; }

        private System.Windows.Forms.Timer timerCooldown;
        private int segundosRestantes = 0;

        int enemigosDerrotados = 0; 
        bool esBoss = false;    


        public Batalla(Personaje personajeSeleccionado)
        {
            InitializeComponent();

            this.personajeSeleccionado = personajeSeleccionado ?? throw new ArgumentNullException(nameof(personajeSeleccionado));


            lblJugador.Text = this.personajeSeleccionado.Nombre;

            pbVidaJugador.Maximum = Math.Max(1, this.personajeSeleccionado.VidaMaxima);
            pbVidaJugador.Value = Math.Min(pbVidaJugador.Maximum, Math.Max(0, this.personajeSeleccionado.VidaActual));
            pbVidaEnemigo.Maximum = 500;
            pbVidaEnemigo.Value = 500;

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


        private void btnCurar_Click(object sender, EventArgs e)
        {
            pbVidaJugador.Value = Math.Min(pbVidaJugador.Maximum, pbVidaJugador.Value + 20);

            btnCurar.Enabled = false;
            segundosRestantes = 1;
            btnCurar.Text = $"Esperar ({segundosRestantes}s)";
            timerCooldown.Start();

            VerificarEstadoBatalla();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int daño = personajeSeleccionado.Atacar();
            pbVidaEnemigo.Value = Math.Max(0, pbVidaEnemigo.Value - daño);

            int dañoEnemigo = new Random().Next(5, 15);
            pbVidaJugador.Value = Math.Max(0, pbVidaJugador.Value - dañoEnemigo);

            VerificarEstadoBatalla();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            int especial = personajeSeleccionado.Atacar() * 2;
            pbVidaEnemigo.Value = Math.Max(0, pbVidaEnemigo.Value - especial);

            int dañoEnemigo = new Random().Next(15, 25);
            pbVidaJugador.Value = Math.Max(0, pbVidaJugador.Value - dañoEnemigo);

            VerificarEstadoBatalla();
        }


        private void VerificarEstadoBatalla()
        {
            if (pbVidaJugador.Value <= 0)
            {
                MessageBox.Show("¡Has sido derrotado!", "Derrota", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                RegresarAlMenuPrincipal();

            }
            else if (pbVidaEnemigo.Value <= 0)
            {
                enemigosDerrotados++;
                MessageBox.Show($"¡Has ganado! Llevas {enemigosDerrotados} derrotados!", "Victoria", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ReiniciarBatalla();

                  if (enemigosDerrotados == 3 && !esBoss)
                {
                    MessageBox.Show("¡El Jefe ha llegado a buscarte!", "Pelea!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    esBoss = true;
                    BatallaBoss jefe = new BatallaBoss(this.personajeSeleccionado);
                    jefe.Show();
                    this.Close();

                }
            }
        }


        private void btnPiedad_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nos volveremos a ver, Heroe...", "Piedad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RegresarAlMenuPrincipal();
        }
        private void ReiniciarBatalla()
        {
            pbVidaJugador.Value = pbVidaJugador.Maximum;
            pbVidaEnemigo.Value = pbVidaEnemigo.Maximum;
           
        }  
        
        
        private void RegresarAlMenuPrincipal()
        { 
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }


    }
}
