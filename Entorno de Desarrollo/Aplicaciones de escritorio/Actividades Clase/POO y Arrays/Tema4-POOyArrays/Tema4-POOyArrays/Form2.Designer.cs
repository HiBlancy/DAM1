namespace Tema4_POOyArrays
{
    partial class Form2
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
            this.lblEligeSala = new System.Windows.Forms.Label();
            this.lblIngresosSala = new System.Windows.Forms.Label();
            this.lblButacasLibres = new System.Windows.Forms.Label();
            this.lblPorentajeOcupacion = new System.Windows.Forms.Label();
            this.cbEligeSala = new System.Windows.Forms.ComboBox();
            this.btnVender = new System.Windows.Forms.Button();
            this.btnVaciar = new System.Windows.Forms.Button();
            this.lblIngresosTotales = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblEligeSala
            // 
            this.lblEligeSala.AutoSize = true;
            this.lblEligeSala.Location = new System.Drawing.Point(164, 67);
            this.lblEligeSala.Name = "lblEligeSala";
            this.lblEligeSala.Size = new System.Drawing.Size(80, 20);
            this.lblEligeSala.TabIndex = 0;
            this.lblEligeSala.Text = "Elige Sala";
            // 
            // lblIngresosSala
            // 
            this.lblIngresosSala.AutoSize = true;
            this.lblIngresosSala.Location = new System.Drawing.Point(428, 275);
            this.lblIngresosSala.Name = "lblIngresosSala";
            this.lblIngresosSala.Size = new System.Drawing.Size(107, 20);
            this.lblIngresosSala.TabIndex = 1;
            this.lblIngresosSala.Text = "Ingresos Sala";
            // 
            // lblButacasLibres
            // 
            this.lblButacasLibres.AutoSize = true;
            this.lblButacasLibres.Location = new System.Drawing.Point(141, 275);
            this.lblButacasLibres.Name = "lblButacasLibres";
            this.lblButacasLibres.Size = new System.Drawing.Size(115, 20);
            this.lblButacasLibres.TabIndex = 2;
            this.lblButacasLibres.Text = "Butacas Libres";
            // 
            // lblPorentajeOcupacion
            // 
            this.lblPorentajeOcupacion.Location = new System.Drawing.Point(141, 338);
            this.lblPorentajeOcupacion.Name = "lblPorentajeOcupacion";
            this.lblPorentajeOcupacion.Size = new System.Drawing.Size(85, 20);
            this.lblPorentajeOcupacion.TabIndex = 3;
            this.lblPorentajeOcupacion.Text = "Porentaje Ocupacion";
            // 
            // cbEligeSala
            // 
            this.cbEligeSala.FormattingEnabled = true;
            this.cbEligeSala.Location = new System.Drawing.Point(395, 64);
            this.cbEligeSala.Name = "cbEligeSala";
            this.cbEligeSala.Size = new System.Drawing.Size(121, 28);
            this.cbEligeSala.TabIndex = 4;
            this.cbEligeSala.SelectedIndexChanged += new System.EventHandler(this.cbEligeSala_SelectedIndexChanged);
            // 
            // btnVender
            // 
            this.btnVender.Location = new System.Drawing.Point(138, 151);
            this.btnVender.Name = "btnVender";
            this.btnVender.Size = new System.Drawing.Size(139, 49);
            this.btnVender.TabIndex = 5;
            this.btnVender.Text = "Vender";
            this.btnVender.UseVisualStyleBackColor = true;
            this.btnVender.Click += new System.EventHandler(this.btnVender_Click);
            // 
            // btnVaciar
            // 
            this.btnVaciar.Location = new System.Drawing.Point(386, 151);
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(139, 49);
            this.btnVaciar.TabIndex = 6;
            this.btnVaciar.Text = "Vaciar";
            this.btnVaciar.UseVisualStyleBackColor = true;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
            // 
            // lblIngresosTotales
            // 
            this.lblIngresosTotales.AutoSize = true;
            this.lblIngresosTotales.Location = new System.Drawing.Point(428, 338);
            this.lblIngresosTotales.Name = "lblIngresosTotales";
            this.lblIngresosTotales.Size = new System.Drawing.Size(127, 20);
            this.lblIngresosTotales.TabIndex = 7;
            this.lblIngresosTotales.Text = "Ingresos Totales";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblIngresosTotales);
            this.Controls.Add(this.btnVaciar);
            this.Controls.Add(this.btnVender);
            this.Controls.Add(this.cbEligeSala);
            this.Controls.Add(this.lblPorentajeOcupacion);
            this.Controls.Add(this.lblButacasLibres);
            this.Controls.Add(this.lblIngresosSala);
            this.Controls.Add(this.lblEligeSala);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEligeSala;
        private System.Windows.Forms.Label lblIngresosSala;
        private System.Windows.Forms.Label lblButacasLibres;
        private System.Windows.Forms.Label lblPorentajeOcupacion;
        private System.Windows.Forms.ComboBox cbEligeSala;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Button btnVaciar;
        private System.Windows.Forms.Label lblIngresosTotales;
    }
}