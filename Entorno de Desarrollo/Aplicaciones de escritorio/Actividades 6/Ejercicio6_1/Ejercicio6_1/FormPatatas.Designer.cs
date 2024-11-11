namespace Ejercicio6_1
{
    partial class FormPatatas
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
            gbPatatas = new GroupBox();
            rbCaseras = new RadioButton();
            rbGajo = new RadioButton();
            rbFrito = new RadioButton();
            btnAceptar = new Button();
            gbPatatas.SuspendLayout();
            SuspendLayout();
            // 
            // gbPatatas
            // 
            gbPatatas.Controls.Add(rbCaseras);
            gbPatatas.Controls.Add(rbGajo);
            gbPatatas.Controls.Add(rbFrito);
            gbPatatas.Location = new Point(36, 31);
            gbPatatas.Name = "gbPatatas";
            gbPatatas.Size = new Size(186, 105);
            gbPatatas.TabIndex = 2;
            gbPatatas.TabStop = false;
            gbPatatas.Text = "Tipo de patatas";
            // 
            // rbCaseras
            // 
            rbCaseras.AutoSize = true;
            rbCaseras.Location = new Point(22, 72);
            rbCaseras.Name = "rbCaseras";
            rbCaseras.Size = new Size(96, 19);
            rbCaseras.TabIndex = 2;
            rbCaseras.TabStop = true;
            rbCaseras.Text = "Caseras (+1€)";
            rbCaseras.UseVisualStyleBackColor = true;
            // 
            // rbGajo
            // 
            rbGajo.AutoSize = true;
            rbGajo.Location = new Point(22, 47);
            rbGajo.Name = "rbGajo";
            rbGajo.Size = new Size(49, 19);
            rbGajo.TabIndex = 1;
            rbGajo.TabStop = true;
            rbGajo.Text = "Gajo";
            rbGajo.UseVisualStyleBackColor = true;
            // 
            // rbFrito
            // 
            rbFrito.AutoSize = true;
            rbFrito.Location = new Point(22, 22);
            rbFrito.Name = "rbFrito";
            rbFrito.Size = new Size(49, 19);
            rbFrito.TabIndex = 0;
            rbFrito.TabStop = true;
            rbFrito.Text = "Frito";
            rbFrito.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(167, 171);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 3;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormPatatas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(254, 206);
            Controls.Add(btnAceptar);
            Controls.Add(gbPatatas);
            Name = "FormPatatas";
            Text = "FormPatatas";
            gbPatatas.ResumeLayout(false);
            gbPatatas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbPatatas;
        private RadioButton rbGajo;
        private RadioButton rbFrito;
        public RadioButton rbCaseras;
        private Button btnAceptar;
    }
}