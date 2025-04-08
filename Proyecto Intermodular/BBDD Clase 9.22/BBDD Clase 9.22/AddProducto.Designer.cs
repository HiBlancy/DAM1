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
            this.txtLugar = new System.Windows.Forms.TextBox();
            this.txtTipoProducto = new System.Windows.Forms.TextBox();
            this.txtNombreProducto = new System.Windows.Forms.TextBox();
            this.lblTipoProducto = new System.Windows.Forms.Label();
            this.lblAnoFundacion = new System.Windows.Forms.Label();
            this.lblNombreMarca = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblLugar = new System.Windows.Forms.Label();
            this.lblTipoPiel = new System.Windows.Forms.Label();
            this.txtTipoPiel = new System.Windows.Forms.TextBox();
            this.cbMarca = new System.Windows.Forms.ComboBox();
            this.lblRutina = new System.Windows.Forms.Label();
            this.txtRutina = new System.Windows.Forms.TextBox();
            this.lblCompPrincipal = new System.Windows.Forms.Label();
            this.txtCompPrincipal = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(324, 205);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(85, 25);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(197, 205);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(85, 25);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtLugar
            // 
            this.txtLugar.Location = new System.Drawing.Point(208, 25);
            this.txtLugar.Margin = new System.Windows.Forms.Padding(2);
            this.txtLugar.Name = "txtLugar";
            this.txtLugar.Size = new System.Drawing.Size(133, 20);
            this.txtLugar.TabIndex = 13;
            // 
            // txtTipoProducto
            // 
            this.txtTipoProducto.Location = new System.Drawing.Point(14, 124);
            this.txtTipoProducto.Margin = new System.Windows.Forms.Padding(2);
            this.txtTipoProducto.Name = "txtTipoProducto";
            this.txtTipoProducto.Size = new System.Drawing.Size(133, 20);
            this.txtTipoProducto.TabIndex = 12;
            // 
            // txtNombreProducto
            // 
            this.txtNombreProducto.Location = new System.Drawing.Point(14, 76);
            this.txtNombreProducto.Margin = new System.Windows.Forms.Padding(2);
            this.txtNombreProducto.Name = "txtNombreProducto";
            this.txtNombreProducto.Size = new System.Drawing.Size(133, 20);
            this.txtNombreProducto.TabIndex = 11;
            // 
            // lblTipoProducto
            // 
            this.lblTipoProducto.AutoSize = true;
            this.lblTipoProducto.Location = new System.Drawing.Point(11, 103);
            this.lblTipoProducto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoProducto.Name = "lblTipoProducto";
            this.lblTipoProducto.Size = new System.Drawing.Size(76, 13);
            this.lblTipoProducto.TabIndex = 10;
            this.lblTipoProducto.Text = "Tipo producto:";
            // 
            // lblAnoFundacion
            // 
            this.lblAnoFundacion.Location = new System.Drawing.Point(0, 0);
            this.lblAnoFundacion.Name = "lblAnoFundacion";
            this.lblAnoFundacion.Size = new System.Drawing.Size(100, 23);
            this.lblAnoFundacion.TabIndex = 17;
            // 
            // lblNombreMarca
            // 
            this.lblNombreMarca.AutoSize = true;
            this.lblNombreMarca.Location = new System.Drawing.Point(11, 57);
            this.lblNombreMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNombreMarca.Name = "lblNombreMarca";
            this.lblNombreMarca.Size = new System.Drawing.Size(110, 13);
            this.lblNombreMarca.TabIndex = 8;
            this.lblNombreMarca.Text = "Nombre del Producto:";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(11, 9);
            this.lblMarca.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(40, 13);
            this.lblMarca.TabIndex = 16;
            this.lblMarca.Text = "Marca:";
            // 
            // lblLugar
            // 
            this.lblLugar.AutoSize = true;
            this.lblLugar.Location = new System.Drawing.Point(205, 7);
            this.lblLugar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLugar.Name = "lblLugar";
            this.lblLugar.Size = new System.Drawing.Size(165, 13);
            this.lblLugar.TabIndex = 18;
            this.lblLugar.Text = "Lugar de aplicación del producto:";
            // 
            // lblTipoPiel
            // 
            this.lblTipoPiel.AutoSize = true;
            this.lblTipoPiel.Location = new System.Drawing.Point(205, 57);
            this.lblTipoPiel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTipoPiel.Name = "lblTipoPiel";
            this.lblTipoPiel.Size = new System.Drawing.Size(65, 13);
            this.lblTipoPiel.TabIndex = 20;
            this.lblTipoPiel.Text = "Tipo de piel:";
            // 
            // txtTipoPiel
            // 
            this.txtTipoPiel.Location = new System.Drawing.Point(208, 76);
            this.txtTipoPiel.Margin = new System.Windows.Forms.Padding(2);
            this.txtTipoPiel.Name = "txtTipoPiel";
            this.txtTipoPiel.Size = new System.Drawing.Size(133, 20);
            this.txtTipoPiel.TabIndex = 19;
            // 
            // cbMarca
            // 
            this.cbMarca.FormattingEnabled = true;
            this.cbMarca.Location = new System.Drawing.Point(14, 25);
            this.cbMarca.Name = "cbMarca";
            this.cbMarca.Size = new System.Drawing.Size(133, 21);
            this.cbMarca.TabIndex = 21;
            // 
            // lblRutina
            // 
            this.lblRutina.AutoSize = true;
            this.lblRutina.Location = new System.Drawing.Point(205, 103);
            this.lblRutina.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRutina.Name = "lblRutina";
            this.lblRutina.Size = new System.Drawing.Size(108, 13);
            this.lblRutina.TabIndex = 23;
            this.lblRutina.Text = "Rutina (Día / Noche)";
            // 
            // txtRutina
            // 
            this.txtRutina.Location = new System.Drawing.Point(208, 124);
            this.txtRutina.Margin = new System.Windows.Forms.Padding(2);
            this.txtRutina.Name = "txtRutina";
            this.txtRutina.Size = new System.Drawing.Size(133, 20);
            this.txtRutina.TabIndex = 22;
            // 
            // lblCompPrincipal
            // 
            this.lblCompPrincipal.AutoSize = true;
            this.lblCompPrincipal.Location = new System.Drawing.Point(11, 151);
            this.lblCompPrincipal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCompPrincipal.Name = "lblCompPrincipal";
            this.lblCompPrincipal.Size = new System.Drawing.Size(118, 13);
            this.lblCompPrincipal.TabIndex = 25;
            this.lblCompPrincipal.Text = "Componenete principal:";
            // 
            // txtCompPrincipal
            // 
            this.txtCompPrincipal.Location = new System.Drawing.Point(14, 170);
            this.txtCompPrincipal.Margin = new System.Windows.Forms.Padding(2);
            this.txtCompPrincipal.Name = "txtCompPrincipal";
            this.txtCompPrincipal.Size = new System.Drawing.Size(133, 20);
            this.txtCompPrincipal.TabIndex = 24;
            // 
            // AddProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(422, 243);
            this.Controls.Add(this.lblCompPrincipal);
            this.Controls.Add(this.txtCompPrincipal);
            this.Controls.Add(this.lblRutina);
            this.Controls.Add(this.txtRutina);
            this.Controls.Add(this.cbMarca);
            this.Controls.Add(this.lblTipoPiel);
            this.Controls.Add(this.txtTipoPiel);
            this.Controls.Add(this.lblLugar);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtLugar);
            this.Controls.Add(this.txtTipoProducto);
            this.Controls.Add(this.txtNombreProducto);
            this.Controls.Add(this.lblTipoProducto);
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
        private System.Windows.Forms.TextBox txtLugar;
        private System.Windows.Forms.TextBox txtTipoProducto;
        private System.Windows.Forms.TextBox txtNombreProducto;
        private System.Windows.Forms.Label lblTipoProducto;
        private System.Windows.Forms.Label lblAnoFundacion;
        private System.Windows.Forms.Label lblNombreMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblLugar;
        private System.Windows.Forms.Label lblTipoPiel;
        private System.Windows.Forms.TextBox txtTipoPiel;
        private System.Windows.Forms.ComboBox cbMarca;
        private System.Windows.Forms.Label lblRutina;
        private System.Windows.Forms.TextBox txtRutina;
        private System.Windows.Forms.Label lblCompPrincipal;
        private System.Windows.Forms.TextBox txtCompPrincipal;
    }
}