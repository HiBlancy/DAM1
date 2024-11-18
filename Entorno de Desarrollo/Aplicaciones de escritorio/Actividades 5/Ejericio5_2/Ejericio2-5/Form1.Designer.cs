namespace Ejericio2_5
{
    partial class Entrega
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Entrega));
            imgFinal = new PictureBox();
            lblColor = new Label();
            lblTalla = new Label();
            lblUnidades = new Label();
            lblFecha = new Label();
            lblPrecio = new Label();
            gbEntrega = new GroupBox();
            rbExpress = new RadioButton();
            rbCorreo = new RadioButton();
            rbRecogida = new RadioButton();
            nudUnidades = new NumericUpDown();
            cbTalla = new ComboBox();
            cbCompostura = new CheckBox();
            dtFechaCompra = new DateTimePicker();
            btCompra = new Button();
            imgRojo = new PictureBox();
            imgAzul = new PictureBox();
            imgVerde = new PictureBox();
            imgNegro = new PictureBox();
            lblPrecioFinal = new Label();
            ((System.ComponentModel.ISupportInitialize)imgFinal).BeginInit();
            gbEntrega.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudUnidades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgRojo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgAzul).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgVerde).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imgNegro).BeginInit();
            SuspendLayout();
            // 
            // imgFinal
            // 
            imgFinal.Location = new Point(23, 73);
            imgFinal.Name = "imgFinal";
            imgFinal.Size = new Size(216, 301);
            imgFinal.SizeMode = PictureBoxSizeMode.Zoom;
            imgFinal.TabIndex = 0;
            imgFinal.TabStop = false;
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(274, 36);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(98, 25);
            lblColor.TabIndex = 1;
            lblColor.Text = "Elige color:";
            // 
            // lblTalla
            // 
            lblTalla.AutoSize = true;
            lblTalla.Location = new Point(574, 36);
            lblTalla.Name = "lblTalla";
            lblTalla.Size = new Size(90, 25);
            lblTalla.TabIndex = 2;
            lblTalla.Text = "Elige talla:";
            // 
            // lblUnidades
            // 
            lblUnidades.AutoSize = true;
            lblUnidades.Location = new Point(261, 155);
            lblUnidades.Name = "lblUnidades";
            lblUnidades.Size = new Size(90, 25);
            lblUnidades.TabIndex = 3;
            lblUnidades.Text = "Unidades:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(261, 203);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(152, 25);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha de compra:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI", 12F);
            lblPrecio.Location = new Point(261, 375);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(84, 32);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio:";
            // 
            // gbEntrega
            // 
            gbEntrega.Controls.Add(rbExpress);
            gbEntrega.Controls.Add(rbCorreo);
            gbEntrega.Controls.Add(rbRecogida);
            gbEntrega.Location = new Point(574, 169);
            gbEntrega.Name = "gbEntrega";
            gbEntrega.Size = new Size(202, 137);
            gbEntrega.TabIndex = 7;
            gbEntrega.TabStop = false;
            gbEntrega.Text = "Entrega";
            gbEntrega.Enter += gbEntrega_Enter;
            // 
            // rbExpress
            // 
            rbExpress.AutoSize = true;
            rbExpress.Location = new Point(8, 100);
            rbExpress.Name = "rbExpress";
            rbExpress.Size = new Size(96, 29);
            rbExpress.TabIndex = 2;
            rbExpress.TabStop = true;
            rbExpress.Text = "Express";
            rbExpress.UseVisualStyleBackColor = true;
            rbExpress.CheckedChanged += rbExpress_CheckedChanged;
            // 
            // rbCorreo
            // 
            rbCorreo.AutoSize = true;
            rbCorreo.Location = new Point(7, 65);
            rbCorreo.Name = "rbCorreo";
            rbCorreo.Size = new Size(168, 29);
            rbCorreo.TabIndex = 1;
            rbCorreo.TabStop = true;
            rbCorreo.Text = "Correo ordinario";
            rbCorreo.UseVisualStyleBackColor = true;
            rbCorreo.CheckedChanged += rbCorreo_CheckedChanged;
            // 
            // rbRecogida
            // 
            rbRecogida.AutoSize = true;
            rbRecogida.Location = new Point(7, 30);
            rbRecogida.Name = "rbRecogida";
            rbRecogida.Size = new Size(188, 29);
            rbRecogida.TabIndex = 0;
            rbRecogida.TabStop = true;
            rbRecogida.Text = "Recogida en tienda";
            rbRecogida.UseVisualStyleBackColor = true;
            rbRecogida.CheckedChanged += rbRecogida_CheckedChanged;
            // 
            // nudUnidades
            // 
            nudUnidades.Location = new Point(370, 153);
            nudUnidades.Name = "nudUnidades";
            nudUnidades.Size = new Size(79, 31);
            nudUnidades.TabIndex = 8;
            nudUnidades.ValueChanged += nudUnidades_ValueChanged;
            // 
            // cbTalla
            // 
            cbTalla.FormattingEnabled = true;
            cbTalla.Location = new Point(582, 64);
            cbTalla.Name = "cbTalla";
            cbTalla.Size = new Size(182, 33);
            cbTalla.TabIndex = 9;
            cbTalla.SelectedIndexChanged += cbTalla_SelectedIndexChanged;
            // 
            // cbCompostura
            // 
            cbCompostura.AutoSize = true;
            cbCompostura.Location = new Point(261, 304);
            cbCompostura.Name = "cbCompostura";
            cbCompostura.Size = new Size(137, 29);
            cbCompostura.TabIndex = 10;
            cbCompostura.Text = "Compostura";
            cbCompostura.UseVisualStyleBackColor = true;
            cbCompostura.CheckedChanged += cbCompostura_CheckedChanged;
            // 
            // dtFechaCompra
            // 
            dtFechaCompra.Location = new Point(261, 243);
            dtFechaCompra.Name = "dtFechaCompra";
            dtFechaCompra.Size = new Size(265, 31);
            dtFechaCompra.TabIndex = 11;
            dtFechaCompra.ValueChanged += dtFechaCompra_ValueChanged;
            // 
            // btCompra
            // 
            btCompra.Location = new Point(567, 357);
            btCompra.Name = "btCompra";
            btCompra.Size = new Size(195, 72);
            btCompra.TabIndex = 12;
            btCompra.Text = "Finalizar Compra";
            btCompra.UseVisualStyleBackColor = true;
            // 
            // imgRojo
            // 
            imgRojo.BackColor = Color.Red;
            imgRojo.Image = Properties.Resources.colorrojo;
            imgRojo.Location = new Point(261, 73);
            imgRojo.Name = "imgRojo";
            imgRojo.Size = new Size(70, 43);
            imgRojo.TabIndex = 13;
            imgRojo.TabStop = false;
            imgRojo.Click += imgRojo_Click;
            // 
            // imgAzul
            // 
            imgAzul.BackColor = Color.Blue;
            imgAzul.Image = (Image)resources.GetObject("imgAzul.Image");
            imgAzul.Location = new Point(413, 73);
            imgAzul.Name = "imgAzul";
            imgAzul.Size = new Size(70, 43);
            imgAzul.TabIndex = 14;
            imgAzul.TabStop = false;
            imgAzul.Click += imgAzul_Click;
            // 
            // imgVerde
            // 
            imgVerde.BackColor = Color.DarkGreen;
            imgVerde.Image = (Image)resources.GetObject("imgVerde.Image");
            imgVerde.Location = new Point(337, 73);
            imgVerde.Name = "imgVerde";
            imgVerde.Size = new Size(70, 43);
            imgVerde.TabIndex = 15;
            imgVerde.TabStop = false;
            imgVerde.Click += imgVerde_Click;
            // 
            // imgNegro
            // 
            imgNegro.BackColor = Color.Black;
            imgNegro.Image = (Image)resources.GetObject("imgNegro.Image");
            imgNegro.Location = new Point(489, 73);
            imgNegro.Name = "imgNegro";
            imgNegro.Size = new Size(70, 43);
            imgNegro.TabIndex = 16;
            imgNegro.TabStop = false;
            imgNegro.Click += imgNegro_Click;
            // 
            // lblPrecioFinal
            // 
            lblPrecioFinal.AutoSize = true;
            lblPrecioFinal.Font = new Font("Segoe UI", 12F);
            lblPrecioFinal.Location = new Point(345, 375);
            lblPrecioFinal.Name = "lblPrecioFinal";
            lblPrecioFinal.Size = new Size(27, 32);
            lblPrecioFinal.TabIndex = 17;
            lblPrecioFinal.Text = "0";
            lblPrecioFinal.Click += lblPrecioFinal_Click;
            // 
            // Entrega
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPrecioFinal);
            Controls.Add(imgNegro);
            Controls.Add(imgVerde);
            Controls.Add(imgAzul);
            Controls.Add(imgRojo);
            Controls.Add(btCompra);
            Controls.Add(dtFechaCompra);
            Controls.Add(cbCompostura);
            Controls.Add(cbTalla);
            Controls.Add(nudUnidades);
            Controls.Add(gbEntrega);
            Controls.Add(lblPrecio);
            Controls.Add(lblFecha);
            Controls.Add(lblUnidades);
            Controls.Add(lblTalla);
            Controls.Add(lblColor);
            Controls.Add(imgFinal);
            Name = "Entrega";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)imgFinal).EndInit();
            gbEntrega.ResumeLayout(false);
            gbEntrega.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudUnidades).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgRojo).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgAzul).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgVerde).EndInit();
            ((System.ComponentModel.ISupportInitialize)imgNegro).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox imgFinal;
        private Label lblColor;
        private Label lblTalla;
        private Label lblUnidades;
        private Label lblFecha;
        private Label lblPrecio;
        private GroupBox gbEntrega;
        private RadioButton rbExpress;
        private RadioButton rbCorreo;
        private RadioButton rbRecogida;
        private NumericUpDown nudUnidades;
        private ComboBox cbTalla;
        private CheckBox cbCompostura;
        private DateTimePicker dtFechaCompra;
        private Button btCompra;
        private PictureBox imgRojo;
        private PictureBox imgAzul;
        private PictureBox imgVerde;
        private PictureBox imgNegro;
        private Label lblPrecioFinal;
    }
}
