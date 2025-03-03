namespace FicherosEjemplo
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
            btnGuardar = new Button();
            btnCargar = new Button();
            txtNombre = new TextBox();
            nudNotaFinal = new NumericUpDown();
            txtAnotaciones = new TextBox();
            sfdGuardar = new SaveFileDialog();
            ofdCargar = new OpenFileDialog();
            txtRuta = new TextBox();
            btnMostrar = new Button();
            txtCarpetas = new TextBox();
            txtArchivos = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudNotaFinal).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(25, 258);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(112, 34);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(166, 261);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(112, 34);
            btnCargar.TabIndex = 1;
            btnCargar.Text = "CARGAR";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(25, 23);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(318, 31);
            txtNombre.TabIndex = 2;
            // 
            // nudNotaFinal
            // 
            nudNotaFinal.DecimalPlaces = 2;
            nudNotaFinal.Location = new Point(25, 217);
            nudNotaFinal.Name = "nudNotaFinal";
            nudNotaFinal.Size = new Size(318, 31);
            nudNotaFinal.TabIndex = 3;
            // 
            // txtAnotaciones
            // 
            txtAnotaciones.Location = new Point(25, 70);
            txtAnotaciones.Multiline = true;
            txtAnotaciones.Name = "txtAnotaciones";
            txtAnotaciones.Size = new Size(481, 141);
            txtAnotaciones.TabIndex = 4;
            // 
            // sfdGuardar
            // 
            sfdGuardar.InitialDirectory = "C:\\Users\\IevaRituma\\Desktop\\DAM\\Entorno de Desarrollo\\Ficheros";
            // 
            // ofdCargar
            // 
            ofdCargar.FileName = "openFileDialog1";
            ofdCargar.InitialDirectory = "C:\\Users\\IevaRituma\\Desktop\\DAM\\Entorno de Desarrollo\\Ficheros";
            // 
            // txtRuta
            // 
            txtRuta.Location = new Point(27, 306);
            txtRuta.Name = "txtRuta";
            txtRuta.Size = new Size(479, 31);
            txtRuta.TabIndex = 5;
            // 
            // btnMostrar
            // 
            btnMostrar.Location = new Point(27, 353);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(112, 34);
            btnMostrar.TabIndex = 6;
            btnMostrar.Text = "MOSTRAR";
            btnMostrar.UseVisualStyleBackColor = true;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // txtCarpetas
            // 
            txtCarpetas.Location = new Point(27, 404);
            txtCarpetas.Multiline = true;
            txtCarpetas.Name = "txtCarpetas";
            txtCarpetas.ReadOnly = true;
            txtCarpetas.Size = new Size(251, 181);
            txtCarpetas.TabIndex = 7;
            // 
            // txtArchivos
            // 
            txtArchivos.Location = new Point(308, 404);
            txtArchivos.Multiline = true;
            txtArchivos.Name = "txtArchivos";
            txtArchivos.ReadOnly = true;
            txtArchivos.Size = new Size(253, 181);
            txtArchivos.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 597);
            Controls.Add(txtArchivos);
            Controls.Add(txtCarpetas);
            Controls.Add(btnMostrar);
            Controls.Add(txtRuta);
            Controls.Add(txtAnotaciones);
            Controls.Add(nudNotaFinal);
            Controls.Add(txtNombre);
            Controls.Add(btnCargar);
            Controls.Add(btnGuardar);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudNotaFinal).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Button btnCargar;
        private TextBox txtNombre;
        private NumericUpDown nudNotaFinal;
        private TextBox txtAnotaciones;
        private SaveFileDialog sfdGuardar;
        private OpenFileDialog ofdCargar;
        private TextBox txtRuta;
        private Button btnMostrar;
        private TextBox txtCarpetas;
        private TextBox txtArchivos;
    }
}
