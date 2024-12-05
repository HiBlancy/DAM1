namespace Ejercicio6_2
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
            this.gbDtosPersonales = new System.Windows.Forms.GroupBox();
            this.dtpFechaNaciminento = new System.Windows.Forms.DateTimePicker();
            this.txtbApellidos = new System.Windows.Forms.TextBox();
            this.txtbNombre = new System.Windows.Forms.TextBox();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.gbDatosEmpresa = new System.Windows.Forms.GroupBox();
            this.txtbSalario = new System.Windows.Forms.TextBox();
            this.cbComerciales = new System.Windows.Forms.CheckBox();
            this.nudComerciales = new System.Windows.Forms.NumericUpDown();
            this.cbProduccion = new System.Windows.Forms.CheckBox();
            this.nudProduccion = new System.Windows.Forms.NumericUpDown();
            this.cbMantenimiento = new System.Windows.Forms.CheckBox();
            this.nudMantenimiento = new System.Windows.Forms.NumericUpDown();
            this.cbAdministracion = new System.Windows.Forms.CheckBox();
            this.lblPersCargo = new System.Windows.Forms.Label();
            this.cbSalario = new System.Windows.Forms.ComboBox();
            this.nudAdministracion = new System.Windows.Forms.NumericUpDown();
            this.lblSalario = new System.Windows.Forms.Label();
            this.dtpFechaIncor = new System.Windows.Forms.DateTimePicker();
            this.lblFechaIconrporacion = new System.Windows.Forms.Label();
            this.hbCalculos = new System.Windows.Forms.GroupBox();
            this.btnCalcularBonificacion = new System.Windows.Forms.Button();
            this.btnCalcularPresentaciones = new System.Windows.Forms.Button();
            this.CalcularAntiguedad = new System.Windows.Forms.Button();
            this.btnCalcularEdad = new System.Windows.Forms.Button();
            this.pbImagen = new System.Windows.Forms.PictureBox();
            this.btnSeleccionarImagen = new System.Windows.Forms.Button();
            this.gbDtosPersonales.SuspendLayout();
            this.gbDatosEmpresa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComerciales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProduccion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMantenimiento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdministracion)).BeginInit();
            this.hbCalculos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // gbDtosPersonales
            // 
            this.gbDtosPersonales.Controls.Add(this.dtpFechaNaciminento);
            this.gbDtosPersonales.Controls.Add(this.txtbApellidos);
            this.gbDtosPersonales.Controls.Add(this.txtbNombre);
            this.gbDtosPersonales.Controls.Add(this.lblFechaNacimiento);
            this.gbDtosPersonales.Controls.Add(this.lblApellidos);
            this.gbDtosPersonales.Controls.Add(this.lblNombre);
            this.gbDtosPersonales.Location = new System.Drawing.Point(12, 22);
            this.gbDtosPersonales.Name = "gbDtosPersonales";
            this.gbDtosPersonales.Size = new System.Drawing.Size(328, 117);
            this.gbDtosPersonales.TabIndex = 0;
            this.gbDtosPersonales.TabStop = false;
            this.gbDtosPersonales.Text = "Datos Personales";
            // 
            // dtpFechaNaciminento
            // 
            this.dtpFechaNaciminento.Location = new System.Drawing.Point(115, 86);
            this.dtpFechaNaciminento.Name = "dtpFechaNaciminento";
            this.dtpFechaNaciminento.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaNaciminento.TabIndex = 5;
            // 
            // txtbApellidos
            // 
            this.txtbApellidos.Location = new System.Drawing.Point(115, 54);
            this.txtbApellidos.Name = "txtbApellidos";
            this.txtbApellidos.Size = new System.Drawing.Size(200, 20);
            this.txtbApellidos.TabIndex = 4;
            // 
            // txtbNombre
            // 
            this.txtbNombre.Location = new System.Drawing.Point(115, 25);
            this.txtbNombre.Name = "txtbNombre";
            this.txtbNombre.Size = new System.Drawing.Size(200, 20);
            this.txtbNombre.TabIndex = 3;
            this.txtbNombre.TextChanged += new System.EventHandler(this.txtbNombre_TextChanged);
            // 
            // lblFechaNacimiento
            // 
            this.lblFechaNacimiento.AutoSize = true;
            this.lblFechaNacimiento.Location = new System.Drawing.Point(13, 92);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(96, 13);
            this.lblFechaNacimiento.TabIndex = 2;
            this.lblFechaNacimiento.Text = "Fecha Nacimiento:";
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(13, 57);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(52, 13);
            this.lblApellidos.TabIndex = 1;
            this.lblApellidos.Text = "Apellidos:";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(13, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // gbDatosEmpresa
            // 
            this.gbDatosEmpresa.Controls.Add(this.txtbSalario);
            this.gbDatosEmpresa.Controls.Add(this.cbComerciales);
            this.gbDatosEmpresa.Controls.Add(this.nudComerciales);
            this.gbDatosEmpresa.Controls.Add(this.cbProduccion);
            this.gbDatosEmpresa.Controls.Add(this.nudProduccion);
            this.gbDatosEmpresa.Controls.Add(this.cbMantenimiento);
            this.gbDatosEmpresa.Controls.Add(this.nudMantenimiento);
            this.gbDatosEmpresa.Controls.Add(this.cbAdministracion);
            this.gbDatosEmpresa.Controls.Add(this.lblPersCargo);
            this.gbDatosEmpresa.Controls.Add(this.cbSalario);
            this.gbDatosEmpresa.Controls.Add(this.nudAdministracion);
            this.gbDatosEmpresa.Controls.Add(this.lblSalario);
            this.gbDatosEmpresa.Controls.Add(this.dtpFechaIncor);
            this.gbDatosEmpresa.Controls.Add(this.lblFechaIconrporacion);
            this.gbDatosEmpresa.Location = new System.Drawing.Point(13, 163);
            this.gbDatosEmpresa.Name = "gbDatosEmpresa";
            this.gbDatosEmpresa.Size = new System.Drawing.Size(327, 213);
            this.gbDatosEmpresa.TabIndex = 1;
            this.gbDatosEmpresa.TabStop = false;
            this.gbDatosEmpresa.Text = "Datos Empresa";
            // 
            // txtbSalario
            // 
            this.txtbSalario.Location = new System.Drawing.Point(253, 77);
            this.txtbSalario.Name = "txtbSalario";
            this.txtbSalario.ReadOnly = true;
            this.txtbSalario.Size = new System.Drawing.Size(61, 20);
            this.txtbSalario.TabIndex = 5;
            // 
            // cbComerciales
            // 
            this.cbComerciales.AutoSize = true;
            this.cbComerciales.Location = new System.Drawing.Point(144, 162);
            this.cbComerciales.Name = "cbComerciales";
            this.cbComerciales.Size = new System.Drawing.Size(83, 17);
            this.cbComerciales.TabIndex = 17;
            this.cbComerciales.Text = "Comerciales";
            this.cbComerciales.UseVisualStyleBackColor = true;
            this.cbComerciales.CheckedChanged += new System.EventHandler(this.cbComerciales_CheckedChanged);
            // 
            // nudComerciales
            // 
            this.nudComerciales.Location = new System.Drawing.Point(253, 161);
            this.nudComerciales.Name = "nudComerciales";
            this.nudComerciales.Size = new System.Drawing.Size(34, 20);
            this.nudComerciales.TabIndex = 16;
            this.nudComerciales.ValueChanged += new System.EventHandler(this.nudComerciales_ValueChanged);
            // 
            // cbProduccion
            // 
            this.cbProduccion.AutoSize = true;
            this.cbProduccion.Location = new System.Drawing.Point(144, 185);
            this.cbProduccion.Name = "cbProduccion";
            this.cbProduccion.Size = new System.Drawing.Size(80, 17);
            this.cbProduccion.TabIndex = 15;
            this.cbProduccion.Text = "Produccion";
            this.cbProduccion.UseVisualStyleBackColor = true;
            this.cbProduccion.CheckedChanged += new System.EventHandler(this.cbProduccion_CheckedChanged);
            // 
            // nudProduccion
            // 
            this.nudProduccion.Location = new System.Drawing.Point(253, 184);
            this.nudProduccion.Name = "nudProduccion";
            this.nudProduccion.Size = new System.Drawing.Size(34, 20);
            this.nudProduccion.TabIndex = 14;
            this.nudProduccion.ValueChanged += new System.EventHandler(this.nudProduccion_ValueChanged);
            // 
            // cbMantenimiento
            // 
            this.cbMantenimiento.AutoSize = true;
            this.cbMantenimiento.Location = new System.Drawing.Point(144, 139);
            this.cbMantenimiento.Name = "cbMantenimiento";
            this.cbMantenimiento.Size = new System.Drawing.Size(95, 17);
            this.cbMantenimiento.TabIndex = 13;
            this.cbMantenimiento.Text = "Mantenimiento";
            this.cbMantenimiento.UseVisualStyleBackColor = true;
            this.cbMantenimiento.CheckedChanged += new System.EventHandler(this.cbMantenimiento_CheckedChanged);
            // 
            // nudMantenimiento
            // 
            this.nudMantenimiento.Location = new System.Drawing.Point(253, 138);
            this.nudMantenimiento.Name = "nudMantenimiento";
            this.nudMantenimiento.Size = new System.Drawing.Size(34, 20);
            this.nudMantenimiento.TabIndex = 12;
            this.nudMantenimiento.ValueChanged += new System.EventHandler(this.nudMantenimiento_ValueChanged);
            // 
            // cbAdministracion
            // 
            this.cbAdministracion.AutoSize = true;
            this.cbAdministracion.Location = new System.Drawing.Point(144, 116);
            this.cbAdministracion.Name = "cbAdministracion";
            this.cbAdministracion.Size = new System.Drawing.Size(94, 17);
            this.cbAdministracion.TabIndex = 11;
            this.cbAdministracion.Text = "Administracion";
            this.cbAdministracion.UseVisualStyleBackColor = true;
            this.cbAdministracion.CheckedChanged += new System.EventHandler(this.cbAdministracion_CheckedChanged);
            // 
            // lblPersCargo
            // 
            this.lblPersCargo.AutoSize = true;
            this.lblPersCargo.Location = new System.Drawing.Point(15, 117);
            this.lblPersCargo.Name = "lblPersCargo";
            this.lblPersCargo.Size = new System.Drawing.Size(93, 13);
            this.lblPersCargo.TabIndex = 10;
            this.lblPersCargo.Text = "Personas a cargo:";
            // 
            // cbSalario
            // 
            this.cbSalario.FormattingEnabled = true;
            this.cbSalario.Items.AddRange(new object[] {
            "Empleado",
            "Jefe de Departamento",
            "Director"});
            this.cbSalario.Location = new System.Drawing.Point(75, 77);
            this.cbSalario.Name = "cbSalario";
            this.cbSalario.Size = new System.Drawing.Size(161, 21);
            this.cbSalario.TabIndex = 9;
            this.cbSalario.SelectedIndexChanged += new System.EventHandler(this.cbSalario_SelectedIndexChanged);
            // 
            // nudAdministracion
            // 
            this.nudAdministracion.Location = new System.Drawing.Point(253, 115);
            this.nudAdministracion.Name = "nudAdministracion";
            this.nudAdministracion.Size = new System.Drawing.Size(34, 20);
            this.nudAdministracion.TabIndex = 8;
            this.nudAdministracion.ValueChanged += new System.EventHandler(this.nudAdministracion_ValueChanged);
            // 
            // lblSalario
            // 
            this.lblSalario.AutoSize = true;
            this.lblSalario.Location = new System.Drawing.Point(12, 80);
            this.lblSalario.Name = "lblSalario";
            this.lblSalario.Size = new System.Drawing.Size(42, 13);
            this.lblSalario.TabIndex = 7;
            this.lblSalario.Text = "Salario:";
            // 
            // dtpFechaIncor
            // 
            this.dtpFechaIncor.Location = new System.Drawing.Point(120, 31);
            this.dtpFechaIncor.Name = "dtpFechaIncor";
            this.dtpFechaIncor.Size = new System.Drawing.Size(200, 20);
            this.dtpFechaIncor.TabIndex = 6;
            this.dtpFechaIncor.ValueChanged += new System.EventHandler(this.dtpFechaIncor_ValueChanged);
            // 
            // lblFechaIconrporacion
            // 
            this.lblFechaIconrporacion.AutoSize = true;
            this.lblFechaIconrporacion.Location = new System.Drawing.Point(6, 37);
            this.lblFechaIconrporacion.Name = "lblFechaIconrporacion";
            this.lblFechaIconrporacion.Size = new System.Drawing.Size(108, 13);
            this.lblFechaIconrporacion.TabIndex = 0;
            this.lblFechaIconrporacion.Text = "Fecha Incorporacion:";
            // 
            // hbCalculos
            // 
            this.hbCalculos.Controls.Add(this.btnCalcularBonificacion);
            this.hbCalculos.Controls.Add(this.btnCalcularPresentaciones);
            this.hbCalculos.Controls.Add(this.CalcularAntiguedad);
            this.hbCalculos.Controls.Add(this.btnCalcularEdad);
            this.hbCalculos.Location = new System.Drawing.Point(414, 163);
            this.hbCalculos.Name = "hbCalculos";
            this.hbCalculos.Size = new System.Drawing.Size(250, 213);
            this.hbCalculos.TabIndex = 2;
            this.hbCalculos.TabStop = false;
            this.hbCalculos.Text = "Calculos";
            // 
            // btnCalcularBonificacion
            // 
            this.btnCalcularBonificacion.Location = new System.Drawing.Point(30, 162);
            this.btnCalcularBonificacion.Name = "btnCalcularBonificacion";
            this.btnCalcularBonificacion.Size = new System.Drawing.Size(135, 43);
            this.btnCalcularBonificacion.TabIndex = 3;
            this.btnCalcularBonificacion.Text = "Calcular Bonificacion";
            this.btnCalcularBonificacion.UseVisualStyleBackColor = true;
            this.btnCalcularBonificacion.Click += new System.EventHandler(this.btnCalcularBonificacion_Click);
            // 
            // btnCalcularPresentaciones
            // 
            this.btnCalcularPresentaciones.Location = new System.Drawing.Point(30, 114);
            this.btnCalcularPresentaciones.Name = "btnCalcularPresentaciones";
            this.btnCalcularPresentaciones.Size = new System.Drawing.Size(135, 43);
            this.btnCalcularPresentaciones.TabIndex = 2;
            this.btnCalcularPresentaciones.Text = "Calcular Presentaciones";
            this.btnCalcularPresentaciones.UseVisualStyleBackColor = true;
            this.btnCalcularPresentaciones.Click += new System.EventHandler(this.btnCalcularPresentaciones_Click);
            // 
            // CalcularAntiguedad
            // 
            this.CalcularAntiguedad.Location = new System.Drawing.Point(30, 65);
            this.CalcularAntiguedad.Name = "CalcularAntiguedad";
            this.CalcularAntiguedad.Size = new System.Drawing.Size(135, 43);
            this.CalcularAntiguedad.TabIndex = 1;
            this.CalcularAntiguedad.Text = "Calcular Antiguedad";
            this.CalcularAntiguedad.UseVisualStyleBackColor = true;
            this.CalcularAntiguedad.Click += new System.EventHandler(this.CalcularAntiguedad_Click);
            // 
            // btnCalcularEdad
            // 
            this.btnCalcularEdad.Location = new System.Drawing.Point(30, 22);
            this.btnCalcularEdad.Name = "btnCalcularEdad";
            this.btnCalcularEdad.Size = new System.Drawing.Size(135, 37);
            this.btnCalcularEdad.TabIndex = 0;
            this.btnCalcularEdad.Text = "Calcular Edad";
            this.btnCalcularEdad.UseVisualStyleBackColor = true;
            this.btnCalcularEdad.Click += new System.EventHandler(this.btnCalcularEdad_Click);
            // 
            // pbImagen
            // 
            this.pbImagen.Location = new System.Drawing.Point(526, 22);
            this.pbImagen.Name = "pbImagen";
            this.pbImagen.Size = new System.Drawing.Size(138, 127);
            this.pbImagen.TabIndex = 3;
            this.pbImagen.TabStop = false;
            // 
            // btnSeleccionarImagen
            // 
            this.btnSeleccionarImagen.Location = new System.Drawing.Point(384, 67);
            this.btnSeleccionarImagen.Name = "btnSeleccionarImagen";
            this.btnSeleccionarImagen.Size = new System.Drawing.Size(122, 37);
            this.btnSeleccionarImagen.TabIndex = 4;
            this.btnSeleccionarImagen.Text = "Seleccionar Imagen";
            this.btnSeleccionarImagen.UseVisualStyleBackColor = true;
            this.btnSeleccionarImagen.Click += new System.EventHandler(this.btnSeleccionarImagen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(691, 404);
            this.Controls.Add(this.btnSeleccionarImagen);
            this.Controls.Add(this.pbImagen);
            this.Controls.Add(this.hbCalculos);
            this.Controls.Add(this.gbDatosEmpresa);
            this.Controls.Add(this.gbDtosPersonales);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbDtosPersonales.ResumeLayout(false);
            this.gbDtosPersonales.PerformLayout();
            this.gbDatosEmpresa.ResumeLayout(false);
            this.gbDatosEmpresa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudComerciales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudProduccion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMantenimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdministracion)).EndInit();
            this.hbCalculos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbDtosPersonales;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtbApellidos;
        private System.Windows.Forms.TextBox txtbNombre;
        private System.Windows.Forms.DateTimePicker dtpFechaNaciminento;
        private System.Windows.Forms.GroupBox gbDatosEmpresa;
        private System.Windows.Forms.Label lblFechaIconrporacion;
        private System.Windows.Forms.DateTimePicker dtpFechaIncor;
        private System.Windows.Forms.NumericUpDown nudAdministracion;
        private System.Windows.Forms.Label lblSalario;
        private System.Windows.Forms.CheckBox cbAdministracion;
        private System.Windows.Forms.Label lblPersCargo;
        private System.Windows.Forms.ComboBox cbSalario;
        private System.Windows.Forms.CheckBox cbComerciales;
        private System.Windows.Forms.NumericUpDown nudComerciales;
        private System.Windows.Forms.CheckBox cbProduccion;
        private System.Windows.Forms.NumericUpDown nudProduccion;
        private System.Windows.Forms.CheckBox cbMantenimiento;
        private System.Windows.Forms.NumericUpDown nudMantenimiento;
        private System.Windows.Forms.GroupBox hbCalculos;
        private System.Windows.Forms.Button btnCalcularEdad;
        private System.Windows.Forms.Button btnCalcularBonificacion;
        private System.Windows.Forms.Button btnCalcularPresentaciones;
        private System.Windows.Forms.Button CalcularAntiguedad;
        private System.Windows.Forms.PictureBox pbImagen;
        private System.Windows.Forms.Button btnSeleccionarImagen;
        private System.Windows.Forms.TextBox txtbSalario;
    }
}

