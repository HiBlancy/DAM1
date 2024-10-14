namespace ActividadT4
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
            chbInformatica = new CheckBox();
            chbMusica = new CheckBox();
            chbViajes = new CheckBox();
            chbActualidad = new CheckBox();
            rbDam = new RadioButton();
            groupBox1 = new GroupBox();
            rbDaw = new RadioButton();
            Lista = new ListBox();
            cbSistema = new ComboBox();
            nudEdad = new NumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            SuspendLayout();
            // 
            // chbInformatica
            // 
            chbInformatica.AutoSize = true;
            chbInformatica.Location = new Point(18, 44);
            chbInformatica.Name = "chbInformatica";
            chbInformatica.Size = new Size(128, 29);
            chbInformatica.TabIndex = 0;
            chbInformatica.Text = "Informatica";
            chbInformatica.UseVisualStyleBackColor = true;
            chbInformatica.CheckedChanged += chbInformatica_CheckedChanged;
            // 
            // chbMusica
            // 
            chbMusica.AutoSize = true;
            chbMusica.Location = new Point(18, 97);
            chbMusica.Name = "chbMusica";
            chbMusica.Size = new Size(93, 29);
            chbMusica.TabIndex = 1;
            chbMusica.Text = "Musica";
            chbMusica.UseVisualStyleBackColor = true;
            // 
            // chbViajes
            // 
            chbViajes.AutoSize = true;
            chbViajes.Location = new Point(18, 148);
            chbViajes.Name = "chbViajes";
            chbViajes.Size = new Size(83, 29);
            chbViajes.TabIndex = 2;
            chbViajes.Text = "Viajes";
            chbViajes.UseVisualStyleBackColor = true;
            // 
            // chbActualidad
            // 
            chbActualidad.AutoSize = true;
            chbActualidad.Location = new Point(18, 205);
            chbActualidad.Name = "chbActualidad";
            chbActualidad.Size = new Size(122, 29);
            chbActualidad.TabIndex = 3;
            chbActualidad.Text = "Actualidad";
            chbActualidad.UseVisualStyleBackColor = true;
            // 
            // rbDam
            // 
            rbDam.AutoSize = true;
            rbDam.Location = new Point(6, 30);
            rbDam.Name = "rbDam";
            rbDam.Size = new Size(78, 29);
            rbDam.TabIndex = 4;
            rbDam.TabStop = true;
            rbDam.Text = "DAM";
            rbDam.UseVisualStyleBackColor = true;
            rbDam.CheckedChanged += rbDam_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbDaw);
            groupBox1.Controls.Add(rbDam);
            groupBox1.Location = new Point(12, 262);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 150);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ciclo";
            // 
            // rbDaw
            // 
            rbDaw.AutoSize = true;
            rbDaw.Location = new Point(6, 78);
            rbDaw.Name = "rbDaw";
            rbDaw.Size = new Size(78, 29);
            rbDaw.TabIndex = 5;
            rbDaw.TabStop = true;
            rbDaw.Text = "DAW";
            rbDaw.UseVisualStyleBackColor = true;
            // 
            // Lista
            // 
            Lista.FormattingEnabled = true;
            Lista.ItemHeight = 25;
            Lista.Location = new Point(239, 44);
            Lista.Name = "Lista";
            Lista.SelectionMode = SelectionMode.MultiSimple;
            Lista.Size = new Size(180, 129);
            Lista.TabIndex = 6;
            Lista.SelectedIndexChanged += Lista_SelectedIndexChanged;
            // 
            // cbSistema
            // 
            cbSistema.FormattingEnabled = true;
            cbSistema.Location = new Point(239, 201);
            cbSistema.Name = "cbSistema";
            cbSistema.Size = new Size(182, 33);
            cbSistema.TabIndex = 7;
            cbSistema.SelectedIndexChanged += cbSistema_SelectedIndexChanged;
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(491, 44);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(180, 31);
            nudEdad.TabIndex = 8;
            nudEdad.ValueChanged += nudEdad_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(nudEdad);
            Controls.Add(cbSistema);
            Controls.Add(Lista);
            Controls.Add(groupBox1);
            Controls.Add(chbActualidad);
            Controls.Add(chbViajes);
            Controls.Add(chbMusica);
            Controls.Add(chbInformatica);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chbInformatica;
        private CheckBox chbMusica;
        private CheckBox chbViajes;
        private CheckBox chbActualidad;
        private RadioButton rbDam;
        private GroupBox groupBox1;
        private RadioButton rbDaw;
        private ListBox Lista;
        private ComboBox cbSistema;
        private NumericUpDown nudEdad;
    }
}
