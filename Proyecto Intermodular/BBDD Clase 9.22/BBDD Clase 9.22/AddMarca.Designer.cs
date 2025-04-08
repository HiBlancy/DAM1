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
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNombreMarca
            // 
            this.lblNombreMarca.AutoSize = true;
            this.lblNombreMarca.Location = new System.Drawing.Point(9, 18);
            this.lblNombreMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(106, 13);
            this.lblNombreMarca.TabIndex = 0;
            this.lblNombreMarca.Text = "Nombre de la Marca:";
            // 
            // lblAnoFundacion
            // 
            this.lblAnoFundacion.AutoSize = true;
            this.lblAnoFundacion.Location = new System.Drawing.Point(9, 68);
            this.lblAnoFundacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAnoFundacion.Name = "lblAnoFundacion";
            this.lblAnoFundacion.Size = new System.Drawing.Size(94, 13);
            this.lblAnoFundacion.TabIndex = 1;
            this.lblAnoFundacion.Text = "Año de fundación:";
            // 
            // lblPaisFundacion
            // 
            this.lblPaisFundacion.AutoSize = true;
            this.lblPaisFundacion.Location = new System.Drawing.Point(9, 117);
            this.lblPaisFundacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaisFundacion.Name = "lblPaisFundacion";
            this.lblPaisFundacion.Size = new System.Drawing.Size(80, 13);
            this.lblPaisFundacion.TabIndex = 2;
            this.lblPaisFundacion.Text = "Pais fundación:";
            // 
            // txtNombreMarca
            // 
            this.txtNombreMarca.Location = new System.Drawing.Point(12, 40);
            this.txtNombreMarca.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreMarca.Name = "txtNombreMarca";
            this.txtNombreMarca.Size = new System.Drawing.Size(133, 20);
            this.txtNombreMarca.TabIndex = 3;
            // 
            // txtAnoFundacion
            // 
            this.txtAnoFundacion.Location = new System.Drawing.Point(12, 90);
            this.txtAnoFundacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtAnoFundacion.Name = "txtAnoFundacion";
            this.txtAnoFundacion.Size = new System.Drawing.Size(133, 20);
            this.txtAnoFundacion.TabIndex = 4;
            // 
            // txtPaisFundacion
            // 
            this.txtPaisFundacion.Location = new System.Drawing.Point(12, 140);
            this.txtPaisFundacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtPaisFundacion.Name = "txtPaisFundacion";
            this.txtPaisFundacion.Size = new System.Drawing.Size(133, 20);
            this.txtPaisFundacion.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(186, 137);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(85, 25);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(287, 137);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 25);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // AddMarca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 204);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtPaisFundacion);
            this.Controls.Add(this.txtAnoFundacion);
            this.Controls.Add(this.txtNombreMarca);
            this.Controls.Add(this.lblPaisFundacion);
            this.Controls.Add(this.lblAnoFundacion);
            this.Controls.Add(this.lblNombreMarca);
            this.Margin = new System.Windows.Forms.Padding(2);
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
        private System.Windows.Forms.Button btnCancelar;
    }
}