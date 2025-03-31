namespace BBDD_Clase_9._22
{
    partial class AddMarca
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
            this.lblNombreMarca = new System.Windows.Forms.Label();
            this.lblAnoFundacion = new System.Windows.Forms.Label();
            this.lblPaisFundacion = new System.Windows.Forms.Label();
            this.txtNombreMarca = new System.Windows.Forms.TextBox();
            this.txtAnoFundacion = new System.Windows.Forms.TextBox();
            this.txtPaisFundacion = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNombreMarca
            // 
            this.lblNombreMarca.AutoSize = true;
            this.lblNombreMarca.Location = new System.Drawing.Point(13, 27);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(155, 20);
            this.lblNombreMarca.TabIndex = 0;
            this.lblNombreMarca.Text = "Nombre de la Marca:";
            // 
            // lblAnoFundacion
            // 
            this.lblAnoFundacion.AutoSize = true;
            this.lblAnoFundacion.Location = new System.Drawing.Point(13, 105);
            this.lblAnoFundacion.Name = "lblAnoFundacion";
            this.lblAnoFundacion.Size = new System.Drawing.Size(138, 20);
            this.lblAnoFundacion.TabIndex = 1;
            this.lblAnoFundacion.Text = "Año de fundación:";
            // 
            // lblPaisFundacion
            // 
            this.lblPaisFundacion.AutoSize = true;
            this.lblPaisFundacion.Location = new System.Drawing.Point(14, 180);
            this.lblPaisFundacion.Name = "lblPaisFundacion";
            this.lblPaisFundacion.Size = new System.Drawing.Size(117, 20);
            this.lblPaisFundacion.TabIndex = 2;
            this.lblPaisFundacion.Text = "Pais fundación:";
            // 
            // txtNombreMarca
            // 
            this.txtNombreMarca.Location = new System.Drawing.Point(18, 62);
            this.txtNombreMarca.Name = "txtNombreMarca";
            this.txtNombreMarca.Size = new System.Drawing.Size(197, 26);
            this.txtNombreMarca.TabIndex = 3;
            // 
            // txtAnoFundacion
            // 
            this.txtAnoFundacion.Location = new System.Drawing.Point(18, 138);
            this.txtAnoFundacion.Name = "txtAnoFundacion";
            this.txtAnoFundacion.Size = new System.Drawing.Size(197, 26);
            this.txtAnoFundacion.TabIndex = 4;
            // 
            // txtPaisFundacion
            // 
            this.txtPaisFundacion.Location = new System.Drawing.Point(18, 216);
            this.txtPaisFundacion.Name = "txtPaisFundacion";
            this.txtPaisFundacion.Size = new System.Drawing.Size(197, 26);
            this.txtPaisFundacion.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(370, 204);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(127, 38);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // AddMarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(618, 314);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtPaisFundacion);
            this.Controls.Add(this.txtAnoFundacion);
            this.Controls.Add(this.txtNombreMarca);
            this.Controls.Add(this.lblPaisFundacion);
            this.Controls.Add(this.lblAnoFundacion);
            this.Controls.Add(this.lblNombreMarca);
            this.Name = "AddMarca";
            this.Text = "AddMarca";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNombreMarca;
        private System.Windows.Forms.Label lblAnoFundacion;
        private System.Windows.Forms.Label lblPaisFundacion;
        private System.Windows.Forms.TextBox txtNombreMarca;
        private System.Windows.Forms.TextBox txtAnoFundacion;
        private System.Windows.Forms.TextBox txtPaisFundacion;
        private System.Windows.Forms.Button btnGuardar;
    }
}