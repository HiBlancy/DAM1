namespace Pruebas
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
            this.lbTextoPrincipal = new System.Windows.Forms.Label();
            this.btnDontClickIt = new System.Windows.Forms.Button();
            this.cbMarcar = new System.Windows.Forms.CheckBox();
            this.cbNombre = new System.Windows.Forms.ComboBox();
            this.imgFoto = new System.Windows.Forms.PictureBox();
            this.rbMarcame = new System.Windows.Forms.RadioButton();
            this.txtTexto = new System.Windows.Forms.TextBox();
            this.lbTextoPrueba = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.imgFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // lbTextoPrincipal
            // 
            this.lbTextoPrincipal.AutoSize = true;
            this.lbTextoPrincipal.BackColor = System.Drawing.SystemColors.Control;
            this.lbTextoPrincipal.Cursor = System.Windows.Forms.Cursors.No;
            this.lbTextoPrincipal.Font = new System.Drawing.Font("MS Gothic", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTextoPrincipal.ForeColor = System.Drawing.Color.Firebrick;
            this.lbTextoPrincipal.Location = new System.Drawing.Point(42, 32);
            this.lbTextoPrincipal.Name = "lbTextoPrincipal";
            this.lbTextoPrincipal.Size = new System.Drawing.Size(255, 33);
            this.lbTextoPrincipal.TabIndex = 0;
            this.lbTextoPrincipal.Text = "Texto del label";
            this.lbTextoPrincipal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDontClickIt
            // 
            this.btnDontClickIt.BackColor = System.Drawing.Color.SkyBlue;
            this.btnDontClickIt.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDontClickIt.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnDontClickIt.Location = new System.Drawing.Point(46, 73);
            this.btnDontClickIt.Name = "btnDontClickIt";
            this.btnDontClickIt.Size = new System.Drawing.Size(251, 54);
            this.btnDontClickIt.TabIndex = 1;
            this.btnDontClickIt.Text = "No hagas click aqui :)\r\n";
            this.btnDontClickIt.UseVisualStyleBackColor = false;
            this.btnDontClickIt.Click += new System.EventHandler(this.btnDontClickIt_Click);
            // 
            // cbMarcar
            // 
            this.cbMarcar.AutoSize = true;
            this.cbMarcar.Location = new System.Drawing.Point(651, 73);
            this.cbMarcar.Name = "cbMarcar";
            this.cbMarcar.Size = new System.Drawing.Size(113, 24);
            this.cbMarcar.TabIndex = 2;
            this.cbMarcar.Text = "checkBox1";
            this.cbMarcar.UseVisualStyleBackColor = true;
            this.cbMarcar.CheckedChanged += new System.EventHandler(this.cbMarcar_CheckedChanged);
            // 
            // cbNombre
            // 
            this.cbNombre.FormattingEnabled = true;
            this.cbNombre.Location = new System.Drawing.Point(651, 103);
            this.cbNombre.Name = "cbNombre";
            this.cbNombre.Size = new System.Drawing.Size(121, 28);
            this.cbNombre.TabIndex = 3;
            this.cbNombre.SelectedIndexChanged += new System.EventHandler(this.cbNombre_SelectedIndexChanged);
            // 
            // imgFoto
            // 
            this.imgFoto.Location = new System.Drawing.Point(23, 245);
            this.imgFoto.Name = "imgFoto";
            this.imgFoto.Size = new System.Drawing.Size(754, 205);
            this.imgFoto.TabIndex = 4;
            this.imgFoto.TabStop = false;
            // 
            // rbMarcame
            // 
            this.rbMarcame.AutoSize = true;
            this.rbMarcame.Location = new System.Drawing.Point(651, 12);
            this.rbMarcame.Name = "rbMarcame";
            this.rbMarcame.Size = new System.Drawing.Size(126, 24);
            this.rbMarcame.TabIndex = 5;
            this.rbMarcame.TabStop = true;
            this.rbMarcame.Text = "radioButton1";
            this.rbMarcame.UseVisualStyleBackColor = true;
            this.rbMarcame.CheckedChanged += new System.EventHandler(this.rbMarcame_CheckedChanged);
            // 
            // txtTexto
            // 
            this.txtTexto.Location = new System.Drawing.Point(651, 41);
            this.txtTexto.Name = "txtTexto";
            this.txtTexto.Size = new System.Drawing.Size(100, 26);
            this.txtTexto.TabIndex = 6;
            this.txtTexto.TextChanged += new System.EventHandler(this.txtTexto_TextChanged);
            // 
            // lbTextoPrueba
            // 
            this.lbTextoPrueba.AutoSize = true;
            this.lbTextoPrueba.Location = new System.Drawing.Point(133, 154);
            this.lbTextoPrueba.Name = "lbTextoPrueba";
            this.lbTextoPrueba.Size = new System.Drawing.Size(0, 20);
            this.lbTextoPrueba.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbTextoPrueba);
            this.Controls.Add(this.txtTexto);
            this.Controls.Add(this.rbMarcame);
            this.Controls.Add(this.imgFoto);
            this.Controls.Add(this.cbNombre);
            this.Controls.Add(this.cbMarcar);
            this.Controls.Add(this.btnDontClickIt);
            this.Controls.Add(this.lbTextoPrincipal);
            this.Name = "Form1";
            this.Opacity = 0.8D;
            this.Text = "Test";
            ((System.ComponentModel.ISupportInitialize)(this.imgFoto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbTextoPrincipal;
        private System.Windows.Forms.Button btnDontClickIt;
        private System.Windows.Forms.CheckBox cbMarcar;
        private System.Windows.Forms.ComboBox cbNombre;
        private System.Windows.Forms.PictureBox imgFoto;
        private System.Windows.Forms.RadioButton rbMarcame;
        private System.Windows.Forms.TextBox txtTexto;
        private System.Windows.Forms.Label lbTextoPrueba;
    }
}

