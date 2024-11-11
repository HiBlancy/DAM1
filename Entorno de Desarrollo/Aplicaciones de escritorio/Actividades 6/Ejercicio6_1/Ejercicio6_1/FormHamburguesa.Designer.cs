namespace Ejercicio6_1
{
    partial class FormHamburguesa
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
            gbHam = new GroupBox();
            rbVegana = new RadioButton();
            rbTernera = new RadioButton();
            rbCerdo = new RadioButton();
            rbPollo = new RadioButton();
            btnAceptar = new Button();
            gbHam.SuspendLayout();
            SuspendLayout();
            // 
            // gbHam
            // 
            gbHam.Controls.Add(rbVegana);
            gbHam.Controls.Add(rbTernera);
            gbHam.Controls.Add(rbCerdo);
            gbHam.Controls.Add(rbPollo);
            gbHam.Location = new Point(12, 12);
            gbHam.Name = "gbHam";
            gbHam.Size = new Size(186, 131);
            gbHam.TabIndex = 0;
            gbHam.TabStop = false;
            gbHam.Text = "Tipo de hamburguesa";
            gbHam.Enter += gbHam_Enter;
            // 
            // rbVegana
            // 
            rbVegana.AutoSize = true;
            rbVegana.Location = new Point(22, 97);
            rbVegana.Name = "rbVegana";
            rbVegana.Size = new Size(94, 19);
            rbVegana.TabIndex = 3;
            rbVegana.TabStop = true;
            rbVegana.Text = "Vegana (+1€)";
            rbVegana.UseVisualStyleBackColor = true;
            // 
            // rbTernera
            // 
            rbTernera.AutoSize = true;
            rbTernera.Location = new Point(22, 72);
            rbTernera.Name = "rbTernera";
            rbTernera.Size = new Size(94, 19);
            rbTernera.TabIndex = 2;
            rbTernera.TabStop = true;
            rbTernera.Text = "Ternera (+1€)";
            rbTernera.UseVisualStyleBackColor = true;
            // 
            // rbCerdo
            // 
            rbCerdo.AutoSize = true;
            rbCerdo.Location = new Point(22, 47);
            rbCerdo.Name = "rbCerdo";
            rbCerdo.Size = new Size(57, 19);
            rbCerdo.TabIndex = 1;
            rbCerdo.TabStop = true;
            rbCerdo.Text = "Cerdo";
            rbCerdo.UseVisualStyleBackColor = true;
            // 
            // rbPollo
            // 
            rbPollo.AutoSize = true;
            rbPollo.Location = new Point(22, 22);
            rbPollo.Name = "rbPollo";
            rbPollo.Size = new Size(52, 19);
            rbPollo.TabIndex = 0;
            rbPollo.TabStop = true;
            rbPollo.Text = "Pollo";
            rbPollo.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(221, 147);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormHamburguesa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(308, 182);
            Controls.Add(btnAceptar);
            Controls.Add(gbHam);
            Name = "FormHamburguesa";
            Text = "FormHamburguesa";
            gbHam.ResumeLayout(false);
            gbHam.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbHam;
        private RadioButton rbPollo;
        private RadioButton rbCerdo;
        private Button btnAceptar;
        public RadioButton rbVegana;
        public RadioButton rbTernera;
    }
}