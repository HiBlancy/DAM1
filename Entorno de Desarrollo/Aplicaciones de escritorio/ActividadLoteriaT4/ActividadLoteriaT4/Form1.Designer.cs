namespace ActividadLoteriaT4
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
            this.lblTexto = new System.Windows.Forms.Label();
            this.txtBnum1 = new System.Windows.Forms.TextBox();
            this.txtBnum2 = new System.Windows.Forms.TextBox();
            this.btnComprobar = new System.Windows.Forms.Button();
            this.txtBnum3 = new System.Windows.Forms.TextBox();
            this.txtBnum4 = new System.Windows.Forms.TextBox();
            this.txtBnum5 = new System.Windows.Forms.TextBox();
            this.txtBnum6 = new System.Windows.Forms.TextBox();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTexto
            // 
            this.lblTexto.AutoSize = true;
            this.lblTexto.Location = new System.Drawing.Point(261, 93);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(245, 20);
            this.lblTexto.TabIndex = 0;
            this.lblTexto.Text = "Ingrese aqui su numero de loteria";
            // 
            // txtBnum1
            // 
            this.txtBnum1.Location = new System.Drawing.Point(159, 156);
            this.txtBnum1.Name = "txtBnum1";
            this.txtBnum1.Size = new System.Drawing.Size(60, 26);
            this.txtBnum1.TabIndex = 1;
            this.txtBnum1.TextChanged += new System.EventHandler(this.txtBnum1_TextChanged);
            // 
            // txtBnum2
            // 
            this.txtBnum2.Location = new System.Drawing.Point(238, 156);
            this.txtBnum2.Name = "txtBnum2";
            this.txtBnum2.Size = new System.Drawing.Size(60, 26);
            this.txtBnum2.TabIndex = 2;
            // 
            // btnComprobar
            // 
            this.btnComprobar.Location = new System.Drawing.Point(159, 225);
            this.btnComprobar.Name = "btnComprobar";
            this.btnComprobar.Size = new System.Drawing.Size(165, 42);
            this.btnComprobar.TabIndex = 3;
            this.btnComprobar.Text = "Comprobar";
            this.btnComprobar.UseVisualStyleBackColor = true;
            this.btnComprobar.Click += new System.EventHandler(this.btnComprobar_Click);
            // 
            // txtBnum3
            // 
            this.txtBnum3.Location = new System.Drawing.Point(315, 156);
            this.txtBnum3.Name = "txtBnum3";
            this.txtBnum3.Size = new System.Drawing.Size(60, 26);
            this.txtBnum3.TabIndex = 4;
            // 
            // txtBnum4
            // 
            this.txtBnum4.Location = new System.Drawing.Point(390, 157);
            this.txtBnum4.Name = "txtBnum4";
            this.txtBnum4.Size = new System.Drawing.Size(60, 26);
            this.txtBnum4.TabIndex = 5;
            // 
            // txtBnum5
            // 
            this.txtBnum5.Location = new System.Drawing.Point(461, 157);
            this.txtBnum5.Name = "txtBnum5";
            this.txtBnum5.Size = new System.Drawing.Size(60, 26);
            this.txtBnum5.TabIndex = 6;
            // 
            // txtBnum6
            // 
            this.txtBnum6.Location = new System.Drawing.Point(533, 157);
            this.txtBnum6.Name = "txtBnum6";
            this.txtBnum6.Size = new System.Drawing.Size(60, 26);
            this.txtBnum6.TabIndex = 7;
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(418, 225);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(148, 42);
            this.btnReiniciar.TabIndex = 8;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.txtBnum6);
            this.Controls.Add(this.txtBnum5);
            this.Controls.Add(this.txtBnum4);
            this.Controls.Add(this.txtBnum3);
            this.Controls.Add(this.btnComprobar);
            this.Controls.Add(this.txtBnum2);
            this.Controls.Add(this.txtBnum1);
            this.Controls.Add(this.lblTexto);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.TextBox txtBnum1;
        private System.Windows.Forms.TextBox txtBnum2;
        private System.Windows.Forms.Button btnComprobar;
        private System.Windows.Forms.TextBox txtBnum3;
        private System.Windows.Forms.TextBox txtBnum4;
        private System.Windows.Forms.TextBox txtBnum5;
        private System.Windows.Forms.TextBox txtBnum6;
        private System.Windows.Forms.Button btnReiniciar;
    }
}

