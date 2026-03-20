namespace JuegoPooo
{
    partial class BatallaBoss
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAtacar = new Button();
            btnCurar = new Button();
            btnEspecial = new Button();
            btnPiedad = new Button();
            lblJugador = new Label();
            label1 = new Label();
            pbVidaJugador = new ProgressBar();
            pbVidaBoss = new ProgressBar();
            lblVidaBoss = new Label();
            lblEnemigo = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnAtacar
            // 
            btnAtacar.BackColor = Color.Sienna;
            btnAtacar.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnAtacar.ForeColor = Color.SandyBrown;
            btnAtacar.Location = new Point(35, 337);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(201, 70);
            btnAtacar.TabIndex = 17;
            btnAtacar.Text = "Atacar";
            btnAtacar.UseVisualStyleBackColor = false;
            btnAtacar.Click += btnAtacar_Click;
            // 
            // btnCurar
            // 
            btnCurar.BackColor = Color.Sienna;
            btnCurar.Cursor = Cursors.Hand;
            btnCurar.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnCurar.ForeColor = Color.SandyBrown;
            btnCurar.Location = new Point(277, 337);
            btnCurar.Name = "btnCurar";
            btnCurar.Size = new Size(201, 70);
            btnCurar.TabIndex = 20;
            btnCurar.Text = "Curar";
            btnCurar.UseVisualStyleBackColor = false;
            btnCurar.Click += btnCurar_Click;
            // 
            // btnEspecial
            // 
            btnEspecial.BackColor = Color.Sienna;
            btnEspecial.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnEspecial.ForeColor = Color.SandyBrown;
            btnEspecial.Location = new Point(526, 337);
            btnEspecial.Name = "btnEspecial";
            btnEspecial.Size = new Size(201, 70);
            btnEspecial.TabIndex = 19;
            btnEspecial.Text = "Especial";
            btnEspecial.UseVisualStyleBackColor = false;
            btnEspecial.Click += btnEspecial_Click;
            // 
            // btnPiedad
            // 
            btnPiedad.BackColor = Color.Sienna;
            btnPiedad.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnPiedad.ForeColor = Color.SandyBrown;
            btnPiedad.Location = new Point(773, 337);
            btnPiedad.Name = "btnPiedad";
            btnPiedad.Size = new Size(201, 70);
            btnPiedad.TabIndex = 22;
            btnPiedad.Text = "Piedad";
            btnPiedad.UseVisualStyleBackColor = false;
            btnPiedad.Click += btnPiedad_Click;
            // 
            // lblJugador
            // 
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            lblJugador.Location = new Point(35, 30);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(0, 31);
            lblJugador.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightCyan;
            label1.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label1.Location = new Point(35, 73);
            label1.Name = "label1";
            label1.Size = new Size(118, 31);
            label1.TabIndex = 25;
            label1.Text = "Tu Vida:";
            // 
            // pbVidaJugador
            // 
            pbVidaJugador.BackColor = SystemColors.ActiveCaption;
            pbVidaJugador.ForeColor = Color.LightCyan;
            pbVidaJugador.Location = new Point(159, 73);
            pbVidaJugador.Name = "pbVidaJugador";
            pbVidaJugador.Size = new Size(206, 31);
            pbVidaJugador.TabIndex = 24;
            // 
            // pbVidaBoss
            // 
            pbVidaBoss.BackColor = Color.Aquamarine;
            pbVidaBoss.ForeColor = Color.Orange;
            pbVidaBoss.Location = new Point(661, 73);
            pbVidaBoss.Name = "pbVidaBoss";
            pbVidaBoss.Size = new Size(328, 31);
            pbVidaBoss.TabIndex = 27;
            pbVidaBoss.Tag = "Vida: 250, Ataque: 5-25";
            // 
            // lblVidaBoss
            // 
            lblVidaBoss.AutoSize = true;
            lblVidaBoss.BackColor = Color.LemonChiffon;
            lblVidaBoss.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            lblVidaBoss.Location = new Point(459, 73);
            lblVidaBoss.Name = "lblVidaBoss";
            lblVidaBoss.Size = new Size(185, 31);
            lblVidaBoss.TabIndex = 26;
            lblVidaBoss.Text = "Vida Enemigo:";
            // 
            // lblEnemigo
            // 
            lblEnemigo.AutoSize = true;
            lblEnemigo.BackColor = Color.LemonChiffon;
            lblEnemigo.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            lblEnemigo.Location = new Point(459, 30);
            lblEnemigo.Name = "lblEnemigo";
            lblEnemigo.Size = new Size(121, 31);
            lblEnemigo.TabIndex = 28;
            lblEnemigo.Text = "Enemigo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.LemonChiffon;
            label4.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label4.Location = new Point(881, 30);
            label4.Name = "label4";
            label4.Size = new Size(107, 31);
            label4.TabIndex = 29;
            label4.Text = "Jomvet";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2026_03_19_at_8_40_29_AM__1__removebg_preview;
            pictureBox1.Location = new Point(385, 123);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(229, 194);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // BatallaBoss
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.descarga__2__jpg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1000, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(lblEnemigo);
            Controls.Add(pbVidaBoss);
            Controls.Add(lblVidaBoss);
            Controls.Add(label1);
            Controls.Add(pbVidaJugador);
            Controls.Add(lblJugador);
            Controls.Add(btnPiedad);
            Controls.Add(btnCurar);
            Controls.Add(btnEspecial);
            Controls.Add(btnAtacar);
            Name = "BatallaBoss";
            Text = "BatallaBoss";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAtacar;
        private Button btnCurar;
        private Button btnEspecial;
        private Button btnPiedad;
        private Label lblJugador;
        private Label label1;
        private ProgressBar pbVidaJugador;
        private ProgressBar pbVidaBoss;
        private Label lblVidaBoss;
        private Label lblEnemigo;
        private Label label4;
        private PictureBox pictureBox1;
    }
}