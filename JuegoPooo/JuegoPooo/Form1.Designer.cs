namespace JuegoPooo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnComenzar = new Button();
            pbGuerrero = new PictureBox();
            pbMago = new PictureBox();
            pbArquero = new PictureBox();
            label5 = new Label();
            lblSeleccionPersonaje = new Label();
            toolTip1 = new ToolTip(components);
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pbGuerrero).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMago).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbArquero).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.SaddleBrown;
            label1.Font = new Font("MV Boli", 16F, FontStyle.Bold);
            label1.ForeColor = Color.SandyBrown;
            label1.Location = new Point(266, 9);
            label1.Name = "label1";
            label1.Size = new Size(421, 41);
            label1.TabIndex = 0;
            label1.Text = "Seleccione a su personaje";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkOrange;
            label2.Font = new Font("MV Boli", 16F, FontStyle.Bold);
            label2.ForeColor = Color.Wheat;
            label2.Location = new Point(106, 294);
            label2.Name = "label2";
            label2.Size = new Size(157, 41);
            label2.TabIndex = 1;
            label2.Text = "Guerrero";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(0, 192, 192);
            label3.Font = new Font("MV Boli", 16F, FontStyle.Bold);
            label3.ForeColor = Color.Bisque;
            label3.Location = new Point(429, 294);
            label3.Name = "label3";
            label3.Size = new Size(100, 41);
            label3.TabIndex = 2;
            label3.Text = "Mago";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DarkOliveGreen;
            label4.Font = new Font("MV Boli", 16F, FontStyle.Bold);
            label4.ForeColor = Color.Bisque;
            label4.Location = new Point(695, 294);
            label4.Name = "label4";
            label4.Size = new Size(143, 41);
            label4.TabIndex = 3;
            label4.Text = "Arquero";
            // 
            // btnComenzar
            // 
            btnComenzar.BackColor = Color.SaddleBrown;
            btnComenzar.Font = new Font("MV Boli", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComenzar.ForeColor = Color.SandyBrown;
            btnComenzar.Location = new Point(376, 429);
            btnComenzar.Name = "btnComenzar";
            btnComenzar.Size = new Size(205, 105);
            btnComenzar.TabIndex = 4;
            btnComenzar.Text = "Comienze la batalla";
            btnComenzar.UseVisualStyleBackColor = false;
            btnComenzar.Click += btnComenzar_Click;
            // 
            // pbGuerrero
            // 
            pbGuerrero.BackColor = Color.Transparent;
            pbGuerrero.Image = Properties.Resources.Guerrero;
            pbGuerrero.Location = new Point(106, 97);
            pbGuerrero.Name = "pbGuerrero";
            pbGuerrero.Size = new Size(169, 179);
            pbGuerrero.SizeMode = PictureBoxSizeMode.StretchImage;
            pbGuerrero.TabIndex = 6;
            pbGuerrero.TabStop = false;
            toolTip1.SetToolTip(pbGuerrero, "Vida: 120\r\nAtaque: 15\r\nAtaque especial: 30");
            pbGuerrero.Click += pbGuerrero_Click;
            // 
            // pbMago
            // 
            pbMago.BackColor = Color.Transparent;
            pbMago.Image = Properties.Resources.Mago;
            pbMago.Location = new Point(396, 97);
            pbMago.Name = "pbMago";
            pbMago.Size = new Size(158, 179);
            pbMago.SizeMode = PictureBoxSizeMode.StretchImage;
            pbMago.TabIndex = 7;
            pbMago.TabStop = false;
            toolTip1.SetToolTip(pbMago, "Vida: 80\r\nAtaque: 25\r\nAtaque especial: 50");
            pbMago.Click += pbMago_Click;
            // 
            // pbArquero
            // 
            pbArquero.BackColor = Color.Transparent;
            pbArquero.Image = Properties.Resources.Arquero;
            pbArquero.Location = new Point(686, 97);
            pbArquero.Name = "pbArquero";
            pbArquero.Size = new Size(165, 179);
            pbArquero.SizeMode = PictureBoxSizeMode.StretchImage;
            pbArquero.TabIndex = 8;
            pbArquero.TabStop = false;
            toolTip1.SetToolTip(pbArquero, "Vida: 100\r\nAtaque: 18\r\nAtaque especial: 36");
            pbArquero.Click += pictureBox4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("MV Boli", 12F, FontStyle.Bold);
            label5.Location = new Point(335, 346);
            label5.Name = "label5";
            label5.Size = new Size(287, 31);
            label5.TabIndex = 9;
            label5.Text = "Personaje Seleccionado";
            // 
            // lblSeleccionPersonaje
            // 
            lblSeleccionPersonaje.Anchor = AnchorStyles.Top;
            lblSeleccionPersonaje.AutoSize = true;
            lblSeleccionPersonaje.BackColor = Color.White;
            lblSeleccionPersonaje.Font = new Font("MV Boli", 10F, FontStyle.Bold);
            lblSeleccionPersonaje.Location = new Point(406, 388);
            lblSeleccionPersonaje.Name = "lblSeleccionPersonaje";
            lblSeleccionPersonaje.Size = new Size(148, 26);
            lblSeleccionPersonaje.TabIndex = 10;
            lblSeleccionPersonaje.Text = "Sin personaje";
            // 
            // button1
            // 
            button1.BackColor = Color.Maroon;
            button1.Font = new Font("Lucida Handwriting", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.NavajoWhite;
            button1.Location = new Point(806, 491);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 11;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Fondo3;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(940, 546);
            Controls.Add(button1);
            Controls.Add(lblSeleccionPersonaje);
            Controls.Add(label5);
            Controls.Add(pbArquero);
            Controls.Add(pbMago);
            Controls.Add(pbGuerrero);
            Controls.Add(btnComenzar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pbGuerrero).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMago).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbArquero).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnComenzar;
        private PictureBox pbGuerrero;
        private PictureBox pbMago;
        private PictureBox pbArquero;
        private Label label5;
        private Label lblSeleccionPersonaje;
        private ToolTip toolTip1;
        private Button button1;
    }
}
