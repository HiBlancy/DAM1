namespace Tema4_POOyArrays
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblSala = new System.Windows.Forms.Label();
            this.cbSala = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnTerminado = new System.Windows.Forms.Button();
            this.txtbPelicula = new System.Windows.Forms.TextBox();
            this.lblPelicula = new System.Windows.Forms.Label();
            this.nudAforo = new System.Windows.Forms.NumericUpDown();
            this.nudOcupadas = new System.Windows.Forms.NumericUpDown();
            this.lblAforo = new System.Windows.Forms.Label();
            this.lblOcupadas = new System.Windows.Forms.Label();
            this.lblEntrada = new System.Windows.Forms.Label();
            this.rb5 = new System.Windows.Forms.RadioButton();
            this.rb65 = new System.Windows.Forms.RadioButton();
            this.rb8 = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAforo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOcupadas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSala
            // 
            this.lblSala.AutoSize = true;
            this.lblSala.Location = new System.Drawing.Point(27, 32);
            this.lblSala.Name = "lblSala";
            this.lblSala.Size = new System.Drawing.Size(41, 20);
            this.lblSala.TabIndex = 0;
            this.lblSala.Text = "Sala";
            // 
            // cbSala
            // 
            this.cbSala.FormattingEnabled = true;
            this.cbSala.Location = new System.Drawing.Point(126, 29);
            this.cbSala.Name = "cbSala";
            this.cbSala.Size = new System.Drawing.Size(632, 28);
            this.cbSala.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rb8);
            this.groupBox1.Controls.Add(this.rb65);
            this.groupBox1.Controls.Add(this.rb5);
            this.groupBox1.Controls.Add(this.lblEntrada);
            this.groupBox1.Controls.Add(this.lblOcupadas);
            this.groupBox1.Controls.Add(this.lblAforo);
            this.groupBox1.Controls.Add(this.nudOcupadas);
            this.groupBox1.Controls.Add(this.nudAforo);
            this.groupBox1.Controls.Add(this.lblPelicula);
            this.groupBox1.Controls.Add(this.txtbPelicula);
            this.groupBox1.Location = new System.Drawing.Point(31, 83);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(727, 232);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // btnTerminado
            // 
            this.btnTerminado.Location = new System.Drawing.Point(311, 342);
            this.btnTerminado.Name = "btnTerminado";
            this.btnTerminado.Size = new System.Drawing.Size(148, 48);
            this.btnTerminado.TabIndex = 3;
            this.btnTerminado.Text = "Terminado";
            this.btnTerminado.UseVisualStyleBackColor = true;
            this.btnTerminado.Click += new System.EventHandler(this.btnTerminado_Click);
            // 
            // txtbPelicula
            // 
            this.txtbPelicula.Location = new System.Drawing.Point(149, 37);
            this.txtbPelicula.Name = "txtbPelicula";
            this.txtbPelicula.Size = new System.Drawing.Size(542, 26);
            this.txtbPelicula.TabIndex = 0;
            // 
            // lblPelicula
            // 
            this.lblPelicula.AutoSize = true;
            this.lblPelicula.Location = new System.Drawing.Point(37, 43);
            this.lblPelicula.Name = "lblPelicula";
            this.lblPelicula.Size = new System.Drawing.Size(63, 20);
            this.lblPelicula.TabIndex = 1;
            this.lblPelicula.Text = "Pelicula";
            // 
            // nudAforo
            // 
            this.nudAforo.Location = new System.Drawing.Point(149, 102);
            this.nudAforo.Name = "nudAforo";
            this.nudAforo.Size = new System.Drawing.Size(120, 26);
            this.nudAforo.TabIndex = 2;
            // 
            // nudOcupadas
            // 
            this.nudOcupadas.Location = new System.Drawing.Point(149, 168);
            this.nudOcupadas.Name = "nudOcupadas";
            this.nudOcupadas.Size = new System.Drawing.Size(120, 26);
            this.nudOcupadas.TabIndex = 3;
            // 
            // lblAforo
            // 
            this.lblAforo.AutoSize = true;
            this.lblAforo.Location = new System.Drawing.Point(37, 104);
            this.lblAforo.Name = "lblAforo";
            this.lblAforo.Size = new System.Drawing.Size(48, 20);
            this.lblAforo.TabIndex = 4;
            this.lblAforo.Text = "Aforo";
            // 
            // lblOcupadas
            // 
            this.lblOcupadas.AutoSize = true;
            this.lblOcupadas.Location = new System.Drawing.Point(37, 170);
            this.lblOcupadas.Name = "lblOcupadas";
            this.lblOcupadas.Size = new System.Drawing.Size(82, 20);
            this.lblOcupadas.TabIndex = 5;
            this.lblOcupadas.Text = "Ocupadas";
            // 
            // lblEntrada
            // 
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.Location = new System.Drawing.Point(392, 104);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Size = new System.Drawing.Size(66, 20);
            this.lblEntrada.TabIndex = 6;
            this.lblEntrada.Text = "Entrada";
            // 
            // rb5
            // 
            this.rb5.AutoSize = true;
            this.rb5.Location = new System.Drawing.Point(491, 102);
            this.rb5.Name = "rb5";
            this.rb5.Size = new System.Drawing.Size(56, 24);
            this.rb5.TabIndex = 7;
            this.rb5.TabStop = true;
            this.rb5.Text = "5 €";
            this.rb5.UseVisualStyleBackColor = true;
            // 
            // rb65
            // 
            this.rb65.AutoSize = true;
            this.rb65.Location = new System.Drawing.Point(491, 142);
            this.rb65.Name = "rb65";
            this.rb65.Size = new System.Drawing.Size(69, 24);
            this.rb65.TabIndex = 8;
            this.rb65.TabStop = true;
            this.rb65.Text = "6,5 €";
            this.rb65.UseVisualStyleBackColor = true;
            // 
            // rb8
            // 
            this.rb8.AutoSize = true;
            this.rb8.Location = new System.Drawing.Point(491, 186);
            this.rb8.Name = "rb8";
            this.rb8.Size = new System.Drawing.Size(56, 24);
            this.rb8.TabIndex = 9;
            this.rb8.TabStop = true;
            this.rb8.Text = "8 €";
            this.rb8.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTerminado);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbSala);
            this.Controls.Add(this.lblSala);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAforo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOcupadas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSala;
        private System.Windows.Forms.ComboBox cbSala;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rb8;
        private System.Windows.Forms.RadioButton rb65;
        private System.Windows.Forms.RadioButton rb5;
        private System.Windows.Forms.Label lblEntrada;
        private System.Windows.Forms.Label lblOcupadas;
        private System.Windows.Forms.Label lblAforo;
        private System.Windows.Forms.NumericUpDown nudOcupadas;
        private System.Windows.Forms.NumericUpDown nudAforo;
        private System.Windows.Forms.Label lblPelicula;
        private System.Windows.Forms.TextBox txtbPelicula;
        private System.Windows.Forms.Button btnTerminado;
    }
}

