namespace ProyectoNotas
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
            this.rbOrdenarApellido = new System.Windows.Forms.RadioButton();
            this.rbAlumnosAprobados = new System.Windows.Forms.RadioButton();
            this.rbAlumnosSuspendidos = new System.Windows.Forms.RadioButton();
            this.gbGrupo = new System.Windows.Forms.GroupBox();
            this.txtNotaFinal = new System.Windows.Forms.TextBox();
            this.lblNotaFinal = new System.Windows.Forms.Label();
            this.nud3 = new System.Windows.Forms.NumericUpDown();
            this.nud2 = new System.Windows.Forms.NumericUpDown();
            this.nud1 = new System.Windows.Forms.NumericUpDown();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtbApellido = new System.Windows.Forms.TextBox();
            this.lblEvaluaciones = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lbLista = new System.Windows.Forms.ListBox();
            this.lblArchivo = new System.Windows.Forms.Label();
            this.txtArchivo = new System.Windows.Forms.TextBox();
            this.btnAbrir = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.ofdAbrir = new System.Windows.Forms.OpenFileDialog();
            this.sfdGuardar = new System.Windows.Forms.SaveFileDialog();
            this.gbGrupo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).BeginInit();
            this.SuspendLayout();
            // 
            // rbOrdenarApellido
            // 
            this.rbOrdenarApellido.AutoSize = true;
            this.rbOrdenarApellido.Location = new System.Drawing.Point(31, 28);
            this.rbOrdenarApellido.Name = "rbOrdenarApellido";
            this.rbOrdenarApellido.Size = new System.Drawing.Size(179, 24);
            this.rbOrdenarApellido.TabIndex = 0;
            this.rbOrdenarApellido.TabStop = true;
            this.rbOrdenarApellido.Text = "Ordenar por Apellido";
            this.rbOrdenarApellido.UseVisualStyleBackColor = true;
            this.rbOrdenarApellido.CheckedChanged += new System.EventHandler(this.rbOrdenarApellido_CheckedChanged);
            // 
            // rbAlumnosAprobados
            // 
            this.rbAlumnosAprobados.AutoSize = true;
            this.rbAlumnosAprobados.Location = new System.Drawing.Point(291, 28);
            this.rbAlumnosAprobados.Name = "rbAlumnosAprobados";
            this.rbAlumnosAprobados.Size = new System.Drawing.Size(178, 24);
            this.rbAlumnosAprobados.TabIndex = 1;
            this.rbAlumnosAprobados.TabStop = true;
            this.rbAlumnosAprobados.Text = "Alumnos Aprobados";
            this.rbAlumnosAprobados.UseVisualStyleBackColor = true;
            this.rbAlumnosAprobados.CheckedChanged += new System.EventHandler(this.rbAlumnosAprobados_CheckedChanged);
            // 
            // rbAlumnosSuspendidos
            // 
            this.rbAlumnosSuspendidos.AutoSize = true;
            this.rbAlumnosSuspendidos.Location = new System.Drawing.Point(580, 28);
            this.rbAlumnosSuspendidos.Name = "rbAlumnosSuspendidos";
            this.rbAlumnosSuspendidos.Size = new System.Drawing.Size(193, 24);
            this.rbAlumnosSuspendidos.TabIndex = 2;
            this.rbAlumnosSuspendidos.TabStop = true;
            this.rbAlumnosSuspendidos.Text = "Alumnos Suspendidos";
            this.rbAlumnosSuspendidos.UseVisualStyleBackColor = true;
            this.rbAlumnosSuspendidos.CheckedChanged += new System.EventHandler(this.rbAlumnosSuspendidos_CheckedChanged);
            // 
            // gbGrupo
            // 
            this.gbGrupo.Controls.Add(this.txtNotaFinal);
            this.gbGrupo.Controls.Add(this.lblNotaFinal);
            this.gbGrupo.Controls.Add(this.nud3);
            this.gbGrupo.Controls.Add(this.nud2);
            this.gbGrupo.Controls.Add(this.nud1);
            this.gbGrupo.Controls.Add(this.lbl3);
            this.gbGrupo.Controls.Add(this.lbl2);
            this.gbGrupo.Controls.Add(this.lbl1);
            this.gbGrupo.Controls.Add(this.txtNombre);
            this.gbGrupo.Controls.Add(this.txtbApellido);
            this.gbGrupo.Controls.Add(this.lblEvaluaciones);
            this.gbGrupo.Controls.Add(this.lblNombre);
            this.gbGrupo.Controls.Add(this.lblApellidos);
            this.gbGrupo.Location = new System.Drawing.Point(347, 97);
            this.gbGrupo.Name = "gbGrupo";
            this.gbGrupo.Size = new System.Drawing.Size(399, 296);
            this.gbGrupo.TabIndex = 3;
            this.gbGrupo.TabStop = false;
            // 
            // txtNotaFinal
            // 
            this.txtNotaFinal.Location = new System.Drawing.Point(151, 243);
            this.txtNotaFinal.Name = "txtNotaFinal";
            this.txtNotaFinal.ReadOnly = true;
            this.txtNotaFinal.Size = new System.Drawing.Size(100, 26);
            this.txtNotaFinal.TabIndex = 12;
            // 
            // lblNotaFinal
            // 
            this.lblNotaFinal.AutoSize = true;
            this.lblNotaFinal.Location = new System.Drawing.Point(26, 249);
            this.lblNotaFinal.Name = "lblNotaFinal";
            this.lblNotaFinal.Size = new System.Drawing.Size(102, 20);
            this.lblNotaFinal.TabIndex = 11;
            this.lblNotaFinal.Text = "NOTA FINAL";
            // 
            // nud3
            // 
            this.nud3.DecimalPlaces = 2;
            this.nud3.Location = new System.Drawing.Point(276, 186);
            this.nud3.Name = "nud3";
            this.nud3.Size = new System.Drawing.Size(65, 26);
            this.nud3.TabIndex = 10;
            // 
            // nud2
            // 
            this.nud2.DecimalPlaces = 2;
            this.nud2.Location = new System.Drawing.Point(151, 186);
            this.nud2.Name = "nud2";
            this.nud2.Size = new System.Drawing.Size(65, 26);
            this.nud2.TabIndex = 9;
            // 
            // nud1
            // 
            this.nud1.DecimalPlaces = 2;
            this.nud1.Location = new System.Drawing.Point(34, 186);
            this.nud1.Name = "nud1";
            this.nud1.Size = new System.Drawing.Size(65, 26);
            this.nud1.TabIndex = 8;
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Location = new System.Drawing.Point(296, 153);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(18, 20);
            this.lbl3.TabIndex = 7;
            this.lbl3.Text = "3";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Location = new System.Drawing.Point(174, 153);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(18, 20);
            this.lbl2.TabIndex = 6;
            this.lbl2.Text = "2";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Location = new System.Drawing.Point(64, 153);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(18, 20);
            this.lbl1.TabIndex = 5;
            this.lbl1.Text = "1";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(190, 58);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 26);
            this.txtNombre.TabIndex = 4;
            // 
            // txtbApellido
            // 
            this.txtbApellido.Location = new System.Drawing.Point(26, 58);
            this.txtbApellido.Name = "txtbApellido";
            this.txtbApellido.Size = new System.Drawing.Size(100, 26);
            this.txtbApellido.TabIndex = 3;
            // 
            // lblEvaluaciones
            // 
            this.lblEvaluaciones.AutoSize = true;
            this.lblEvaluaciones.Location = new System.Drawing.Point(25, 112);
            this.lblEvaluaciones.Name = "lblEvaluaciones";
            this.lblEvaluaciones.Size = new System.Drawing.Size(103, 20);
            this.lblEvaluaciones.TabIndex = 2;
            this.lblEvaluaciones.Text = "Evaluaciones";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(186, 22);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(65, 20);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre";
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(26, 22);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(73, 20);
            this.lblApellidos.TabIndex = 0;
            this.lblApellidos.Text = "Apellidos";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(347, 409);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(192, 43);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "AÑADIR";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnMod
            // 
            this.btnMod.Location = new System.Drawing.Point(570, 410);
            this.btnMod.Name = "btnMod";
            this.btnMod.Size = new System.Drawing.Size(192, 42);
            this.btnMod.TabIndex = 5;
            this.btnMod.Text = "MODIFICAR";
            this.btnMod.UseVisualStyleBackColor = true;
            this.btnMod.Click += new System.EventHandler(this.btnMod_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(457, 458);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(192, 39);
            this.btnEliminar.TabIndex = 6;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // lbLista
            // 
            this.lbLista.FormattingEnabled = true;
            this.lbLista.ItemHeight = 20;
            this.lbLista.Location = new System.Drawing.Point(31, 97);
            this.lbLista.Name = "lbLista";
            this.lbLista.Size = new System.Drawing.Size(282, 304);
            this.lbLista.TabIndex = 7;
            this.lbLista.SelectedIndexChanged += new System.EventHandler(this.lbLista_SelectedIndexChanged);
            // 
            // lblArchivo
            // 
            this.lblArchivo.AutoSize = true;
            this.lblArchivo.Location = new System.Drawing.Point(47, 508);
            this.lblArchivo.Name = "lblArchivo";
            this.lblArchivo.Size = new System.Drawing.Size(83, 20);
            this.lblArchivo.TabIndex = 13;
            this.lblArchivo.Text = "ARCHIVO";
            // 
            // txtArchivo
            // 
            this.txtArchivo.Location = new System.Drawing.Point(139, 505);
            this.txtArchivo.Name = "txtArchivo";
            this.txtArchivo.ReadOnly = true;
            this.txtArchivo.Size = new System.Drawing.Size(100, 26);
            this.txtArchivo.TabIndex = 13;
            // 
            // btnAbrir
            // 
            this.btnAbrir.Location = new System.Drawing.Point(72, 543);
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Size = new System.Drawing.Size(192, 43);
            this.btnAbrir.TabIndex = 14;
            this.btnAbrir.Text = "ABRIR";
            this.btnAbrir.UseVisualStyleBackColor = true;
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(281, 543);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(192, 43);
            this.btnGuardar.TabIndex = 15;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // ofdAbrir
            // 
            this.ofdAbrir.InitialDirectory = "C:\\Users\\IevaRituma\\Desktop\\DAM\\Entorno de Desarrollo\\Ficheros";
            // 
            // sfdGuardar
            // 
            this.sfdGuardar.InitialDirectory = "C:\\Users\\IevaRituma\\Desktop\\DAM\\Entorno de Desarrollo\\Ficheros";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 677);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnAbrir);
            this.Controls.Add(this.txtArchivo);
            this.Controls.Add(this.lblArchivo);
            this.Controls.Add(this.lbLista);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnMod);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.gbGrupo);
            this.Controls.Add(this.rbAlumnosSuspendidos);
            this.Controls.Add(this.rbAlumnosAprobados);
            this.Controls.Add(this.rbOrdenarApellido);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbGrupo.ResumeLayout(false);
            this.gbGrupo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbOrdenarApellido;
        private System.Windows.Forms.RadioButton rbAlumnosAprobados;
        private System.Windows.Forms.RadioButton rbAlumnosSuspendidos;
        private System.Windows.Forms.GroupBox gbGrupo;
        private System.Windows.Forms.NumericUpDown nud3;
        private System.Windows.Forms.NumericUpDown nud2;
        private System.Windows.Forms.NumericUpDown nud1;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtbApellido;
        private System.Windows.Forms.Label lblEvaluaciones;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtNotaFinal;
        private System.Windows.Forms.Label lblNotaFinal;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.ListBox lbLista;
        private System.Windows.Forms.Label lblArchivo;
        private System.Windows.Forms.TextBox txtArchivo;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.OpenFileDialog ofdAbrir;
        private System.Windows.Forms.SaveFileDialog sfdGuardar;
    }
}

