namespace Ejercicio6_1
{
    partial class FormPan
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
            gbPan = new GroupBox();
            rbCenteno = new RadioButton();
            rbIntegral = new RadioButton();
            rbNormal = new RadioButton();
            btnAceptar = new Button();
            gbPan.SuspendLayout();
            SuspendLayout();
            // 
            // gbPan
            // 
            gbPan.Controls.Add(rbCenteno);
            gbPan.Controls.Add(rbIntegral);
            gbPan.Controls.Add(rbNormal);
            gbPan.Location = new Point(22, 23);
            gbPan.Name = "gbPan";
            gbPan.Size = new Size(186, 105);
            gbPan.TabIndex = 1;
            gbPan.TabStop = false;
            gbPan.Text = "Tipo de pan";
            // 
            // rbCenteno
            // 
            rbCenteno.AutoSize = true;
            rbCenteno.Location = new Point(22, 72);
            rbCenteno.Name = "rbCenteno";
            rbCenteno.Size = new Size(70, 19);
            rbCenteno.TabIndex = 2;
            rbCenteno.TabStop = true;
            rbCenteno.Text = "Centeno";
            rbCenteno.UseVisualStyleBackColor = true;
            // 
            // rbIntegral
            // 
            rbIntegral.AutoSize = true;
            rbIntegral.Location = new Point(22, 47);
            rbIntegral.Name = "rbIntegral";
            rbIntegral.Size = new Size(65, 19);
            rbIntegral.TabIndex = 1;
            rbIntegral.TabStop = true;
            rbIntegral.Text = "Integral";
            rbIntegral.UseVisualStyleBackColor = true;
            // 
            // rbNormal
            // 
            rbNormal.AutoSize = true;
            rbNormal.Location = new Point(22, 22);
            rbNormal.Name = "rbNormal";
            rbNormal.Size = new Size(65, 19);
            rbNormal.TabIndex = 0;
            rbNormal.TabStop = true;
            rbNormal.Text = "Normal";
            rbNormal.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(158, 152);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormPan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(245, 187);
            Controls.Add(btnAceptar);
            Controls.Add(gbPan);
            Name = "FormPan";
            Text = "FormPan";
            gbPan.ResumeLayout(false);
            gbPan.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbPan;
        private RadioButton rbCenteno;
        private RadioButton rbIntegral;
        private RadioButton rbNormal;
        private Button btnAceptar;
    }
}