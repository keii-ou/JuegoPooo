namespace JuegoPooo
{
    partial class Batalla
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
            components = new System.ComponentModel.Container();
            lblJugador = new Label();
            pbVidaJugador = new ProgressBar();
            btnEspecial = new Button();
            btnAtacar = new Button();
            label4 = new Label();
            pbVidaEnemigo = new ProgressBar();
            label2 = new Label();
            label1 = new Label();
            lblEnemigo = new Label();
            btnCurar = new Button();
            pictureBox2 = new PictureBox();
            btnPiedad = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblJugador
            // 
            lblJugador.AutoSize = true;
            lblJugador.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            lblJugador.Location = new Point(49, 35);
            lblJugador.Name = "lblJugador";
            lblJugador.Size = new Size(0, 31);
            lblJugador.TabIndex = 1;
            // 
            // pbVidaJugador
            // 
            pbVidaJugador.BackColor = SystemColors.ActiveCaption;
            pbVidaJugador.ForeColor = Color.LightCyan;
            pbVidaJugador.Location = new Point(160, 73);
            pbVidaJugador.Name = "pbVidaJugador";
            pbVidaJugador.Size = new Size(206, 31);
            pbVidaJugador.TabIndex = 5;
            // 
            // btnEspecial
            // 
            btnEspecial.BackColor = Color.Sienna;
            btnEspecial.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnEspecial.ForeColor = Color.SandyBrown;
            btnEspecial.Location = new Point(548, 384);
            btnEspecial.Name = "btnEspecial";
            btnEspecial.Size = new Size(201, 70);
            btnEspecial.TabIndex = 17;
            btnEspecial.Text = "Especial";
            btnEspecial.UseVisualStyleBackColor = false;
            btnEspecial.Click += button2_Click;
            // 
            // btnAtacar
            // 
            btnAtacar.BackColor = Color.Sienna;
            btnAtacar.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnAtacar.ForeColor = Color.SandyBrown;
            btnAtacar.Location = new Point(107, 384);
            btnAtacar.Name = "btnAtacar";
            btnAtacar.Size = new Size(201, 70);
            btnAtacar.TabIndex = 16;
            btnAtacar.Text = "Atacar";
            btnAtacar.UseVisualStyleBackColor = false;
            btnAtacar.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.LemonChiffon;
            label4.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label4.Location = new Point(644, 35);
            label4.Name = "label4";
            label4.Size = new Size(403, 31);
            label4.TabIndex = 15;
            label4.Text = "Dave El mago Magico del Queso";
            // 
            // pbVidaEnemigo
            // 
            pbVidaEnemigo.BackColor = Color.Aquamarine;
            pbVidaEnemigo.ForeColor = Color.Orange;
            pbVidaEnemigo.Location = new Point(719, 73);
            pbVidaEnemigo.Name = "pbVidaEnemigo";
            pbVidaEnemigo.Size = new Size(328, 31);
            pbVidaEnemigo.TabIndex = 13;
            pbVidaEnemigo.Tag = "Vida: 250, Ataque: 5-25";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LemonChiffon;
            label2.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label2.Location = new Point(517, 73);
            label2.Name = "label2";
            label2.Size = new Size(185, 31);
            label2.TabIndex = 12;
            label2.Text = "Vida Enemigo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightCyan;
            label1.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label1.Location = new Point(36, 73);
            label1.Name = "label1";
            label1.Size = new Size(118, 31);
            label1.TabIndex = 11;
            label1.Text = "Tu Vida:";
            // 
            // lblEnemigo
            // 
            lblEnemigo.AutoSize = true;
            lblEnemigo.BackColor = Color.LemonChiffon;
            lblEnemigo.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            lblEnemigo.Location = new Point(517, 35);
            lblEnemigo.Name = "lblEnemigo";
            lblEnemigo.Size = new Size(121, 31);
            lblEnemigo.TabIndex = 10;
            lblEnemigo.Text = "Enemigo:";
            // 
            // btnCurar
            // 
            btnCurar.BackColor = Color.Sienna;
            btnCurar.Cursor = Cursors.Hand;
            btnCurar.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnCurar.ForeColor = Color.SandyBrown;
            btnCurar.Location = new Point(331, 384);
            btnCurar.Name = "btnCurar";
            btnCurar.Size = new Size(201, 70);
            btnCurar.TabIndex = 18;
            btnCurar.Text = "Curar";
            btnCurar.UseVisualStyleBackColor = false;
            btnCurar.Click += btnCurar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = JuegoPooo.Properties.Resources.davethemagicalcheesewizard;
            pictureBox2.Location = new Point(432, 128);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(201, 212);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 20;
            pictureBox2.TabStop = false;
            pictureBox2.Tag = "nose";
            // 
            // btnDatos
            // 
            btnPiedad.BackColor = Color.Sienna;
            btnPiedad.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            btnPiedad.ForeColor = Color.SandyBrown;
            btnPiedad.Location = new Point(769, 384);
            btnPiedad.Name = "btnDatos";
            btnPiedad.Size = new Size(201, 70);
            btnPiedad.TabIndex = 21;
            btnPiedad.Text = "Piedad";
            btnPiedad.UseVisualStyleBackColor = false;
            btnPiedad.Click += btnPiedad_Click;
            // 
            // Batalla
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = JuegoPooo.Properties.Resources.descarga__2__jpg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1093, 540);
            Controls.Add(btnPiedad);
            Controls.Add(pictureBox2);
            Controls.Add(btnCurar);
            Controls.Add(btnEspecial);
            Controls.Add(btnAtacar);
            Controls.Add(pbVidaEnemigo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblEnemigo);
            Controls.Add(pbVidaJugador);
            Controls.Add(lblJugador);
            Controls.Add(label4);
            Name = "Batalla";
            Text = "Batalla";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblJugador;
        private ProgressBar pbVidaJugador;
        private Button btnEspecial;
        private Button btnAtacar;
        private Label label4;
        private ProgressBar pbVidaEnemigo;
        private Label label2;
        private Label label1;
        private Label lblEnemigo;
        private Button btnCurar;
        private PictureBox pictureBox2;
        private Button btnPiedad;
        private ToolTip toolTip1;
    }
}