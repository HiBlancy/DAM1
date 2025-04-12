namespace ExamenPrototipo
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
            this.txtNombreTaller = new System.Windows.Forms.TextBox();
            this.lblNombreTaller = new System.Windows.Forms.Label();
            this.nudHoras = new System.Windows.Forms.NumericUpDown();
            this.lblNumHoras = new System.Windows.Forms.Label();
            this.cbCurricular = new System.Windows.Forms.CheckBox();
            this.lbVisualizarTaller = new System.Windows.Forms.ListBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCargar = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.nudHoras)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNombreTaller
            // 
            this.txtNombreTaller.Location = new System.Drawing.Point(13, 43);
            this.txtNombreTaller.Name = "txtNombreTaller";
            this.txtNombreTaller.Size = new System.Drawing.Size(100, 20);
            this.txtNombreTaller.TabIndex = 0;
            // 
            // lblNombreTaller
            // 
            this.lblNombreTaller.AutoSize = true;
            this.lblNombreTaller.Location = new System.Drawing.Point(12, 27);
            this.lblNombreTaller.Name = "lblNombreTaller";
            this.lblNombreTaller.Size = new System.Drawing.Size(69, 13);
            this.lblNombreTaller.TabIndex = 1;
            this.lblNombreTaller.Text = "Nombre taller";
            // 
            // nudHoras
            // 
            this.nudHoras.Location = new System.Drawing.Point(12, 97);
            this.nudHoras.Name = "nudHoras";
            this.nudHoras.Size = new System.Drawing.Size(120, 20);
            this.nudHoras.TabIndex = 2;
            // 
            // lblNumHoras
            // 
            this.lblNumHoras.AutoSize = true;
            this.lblNumHoras.Location = new System.Drawing.Point(12, 79);
            this.lblNumHoras.Name = "lblNumHoras";
            this.lblNumHoras.Size = new System.Drawing.Size(88, 13);
            this.lblNumHoras.TabIndex = 3;
            this.lblNumHoras.Text = "Numero de horas";
            // 
            // cbCurricular
            // 
            this.cbCurricular.AutoSize = true;
            this.cbCurricular.Location = new System.Drawing.Point(15, 141);
            this.cbCurricular.Name = "cbCurricular";
            this.cbCurricular.Size = new System.Drawing.Size(110, 17);
            this.cbCurricular.TabIndex = 4;
            this.cbCurricular.Text = "Temario curricular";
            this.cbCurricular.UseVisualStyleBackColor = true;
            // 
            // lbVisualizarTaller
            // 
            this.lbVisualizarTaller.FormattingEnabled = true;
            this.lbVisualizarTaller.Location = new System.Drawing.Point(197, 27);
            this.lbVisualizarTaller.Name = "lbVisualizarTaller";
            this.lbVisualizarTaller.Size = new System.Drawing.Size(573, 355);
            this.lbVisualizarTaller.TabIndex = 5;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(31, 195);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(94, 35);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(31, 261);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(92, 35);
            this.btnCargar.TabIndex = 7;
            this.btnCargar.Text = "CARGAR";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lbVisualizarTaller);
            this.Controls.Add(this.cbCurricular);
            this.Controls.Add(this.lblNumHoras);
            this.Controls.Add(this.nudHoras);
            this.Controls.Add(this.lblNombreTaller);
            this.Controls.Add(this.txtNombreTaller);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.nudHoras)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombreTaller;
        private System.Windows.Forms.Label lblNombreTaller;
        private System.Windows.Forms.NumericUpDown nudHoras;
        private System.Windows.Forms.Label lblNumHoras;
        private System.Windows.Forms.CheckBox cbCurricular;
        private System.Windows.Forms.ListBox lbVisualizarTaller;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}

