using JuegoPooo;

namespace JuegoPooo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnComenzar_Click(object sender, EventArgs e)
        {
            if (lblSeleccionPersonaje.Text == "Guerrero" || lblSeleccionPersonaje.Text == "Arquero" || lblSeleccionPersonaje.Text == "Mago")
            {
                Personaje personaje = lblSeleccionPersonaje.Text switch
                {
                    "Guerrero" => new Guerrero(),
                    "Arquero" => new Arquero(),
                    "Mago" => new Mago(),
                };

                Batalla batalla = new Batalla(personaje);
                batalla.Show();
                this.Hide();
                Form1 form1 = new Form1();
                form1.Close();

            }
            else
            {
                MessageBox.Show("Seleccione un personaje para poder ir a la batalla");
            }
        }


        private void pbMago_Click(object sender, EventArgs e)
        {
            lblSeleccionPersonaje.Text = "Mago";
        }

        private void pbGuerrero_Click(object sender, EventArgs e)
        {
            lblSeleccionPersonaje.Text = "Guerrero";
        }


        private void pictureBox4_Click(object sender, EventArgs e)
        {
            lblSeleccionPersonaje.Text = "Arquero";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


    }
}
