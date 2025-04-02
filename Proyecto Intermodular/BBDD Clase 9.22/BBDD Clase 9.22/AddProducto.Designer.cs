namespace BBDD_Clase_9._22
{
    partial class AddProducto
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
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtPaisFundacion = new System.Windows.Forms.TextBox();
            this.txtAnoFundacion = new System.Windows.Forms.TextBox();
            this.txtNombreProducto = new System.Windows.Forms.TextBox();
            this.lblPaisFundacion = new System.Windows.Forms.Label();
            this.lblAnoFundacion = new System.Windows.Forms.Label();
            this.lblNombreMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(388, 279);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 25);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(261, 279);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(85, 25);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            // 
            // txtPaisFundacion
            // 
            this.txtPaisFundacion.Location = new System.Drawing.Point(14, 210);
            this.txtPaisFundacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtPaisFundacion.Name = "txtPaisFundacion";
            this.txtPaisFundacion.Size = new System.Drawing.Size(133, 20);
            this.txtPaisFundacion.TabIndex = 13;
            // 
            // txtAnoFundacion
            // 
            this.txtAnoFundacion.Location = new System.Drawing.Point(14, 160);
            this.txtAnoFundacion.Margin = new System.Windows.Forms.Padding(2);
            this.txtAnoFundacion.Name = "txtAnoFundacion";
            this.txtAnoFundacion.Size = new System.Drawing.Size(133, 20);
            this.txtAnoFundacion.TabIndex = 12;
            // 
            // txtNombreProducto
            // 
            this.txtNombreProducto.Location = new System.Drawing.Point(14, 76);
            this.txtNombreProducto.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreProducto.Name = "txtNombreProducto";
            this.txtNombreProducto.Size = new System.Drawing.Size(133, 20);
            this.txtNombreProducto.TabIndex = 11;
            // 
            // lblPaisFundacion
            // 
            this.lblPaisFundacion.AutoSize = true;
            this.lblPaisFundacion.Location = new System.Drawing.Point(11, 187);
            this.lblPaisFundacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPaisFundacion.Name = "lblPaisFundacion";
            this.lblPaisFundacion.Size = new System.Drawing.Size(80, 13);
            this.lblPaisFundacion.TabIndex = 10;
            this.lblPaisFundacion.Text = "Pais fundación:";
            // 
            // lblAnoFundacion
            // 
            this.lblAnoFundacion.AutoSize = true;
            this.lblAnoFundacion.Location = new System.Drawing.Point(11, 138);
            this.lblAnoFundacion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAnoFundacion.Name = "lblAnoFundacion";
            this.lblAnoFundacion.Size = new System.Drawing.Size(94, 13);
            this.lblAnoFundacion.TabIndex = 9;
            this.lblAnoFundacion.Text = "Año de fundación:";
            this.lblAnoFundacion.Click += new System.EventHandler(this.lblAnoFundacion_Click);
            // 
            // lblNombreMarca
            // 
            this.lblNombreMarca.AutoSize = true;
            this.lblNombreMarca.Location = new System.Drawing.Point(11, 54);
            this.lblNombreMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(107, 13);
            this.lblNombreMarca.TabIndex = 8;
            this.lblNombreMarca.Text = "Nombre del Producto";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(11, 9);
            this.lblMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(106, 13);
            this.lblMarca.TabIndex = 16;
            this.lblMarca.Text = "MARCA DROPDOW";
            // 
            // AddProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(513, 360);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtPaisFundacion);
            this.Controls.Add(this.txtAnoFundacion);
            this.Controls.Add(this.txtNombreProducto);
            this.Controls.Add(this.lblPaisFundacion);
            this.Controls.Add(this.lblAnoFundacion);
            this.Controls.Add(this.lblNombreMarca);
            this.Name = "AddProducto";
            this.Text = "AddProducto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txtPaisFundacion;
        private System.Windows.Forms.TextBox txtAnoFundacion;
        private System.Windows.Forms.TextBox txtNombreProducto;
        private System.Windows.Forms.Label lblPaisFundacion;
        private System.Windows.Forms.Label lblAnoFundacion;
        private System.Windows.Forms.Label lblNombreMarca;
        private System.Windows.Forms.Label lblMarca;
    }
}