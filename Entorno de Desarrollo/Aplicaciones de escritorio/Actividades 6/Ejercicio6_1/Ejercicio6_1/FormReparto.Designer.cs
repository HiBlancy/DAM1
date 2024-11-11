namespace Ejercicio6_1
{
    partial class FormReparto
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
            gbReparto = new GroupBox();
            rbRecogida = new RadioButton();
            rbDomicilio = new RadioButton();
            btnAceptar = new Button();
            gbReparto.SuspendLayout();
            SuspendLayout();
            // 
            // gbReparto
            // 
            gbReparto.Controls.Add(rbRecogida);
            gbReparto.Controls.Add(rbDomicilio);
            gbReparto.Location = new Point(28, 28);
            gbReparto.Name = "gbReparto";
            gbReparto.Size = new Size(235, 88);
            gbReparto.TabIndex = 4;
            gbReparto.TabStop = false;
            gbReparto.Text = "Tipo de reparto";
            // 
            // rbRecogida
            // 
            rbRecogida.AutoSize = true;
            rbRecogida.Location = new Point(22, 47);
            rbRecogida.Name = "rbRecogida";
            rbRecogida.Size = new Size(180, 19);
            rbRecogida.TabIndex = 1;
            rbRecogida.TabStop = true;
            rbRecogida.Text = "Recogida en Local (-20% dto)";
            rbRecogida.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Location = new Point(22, 22);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(89, 19);
            rbDomicilio.TabIndex = 0;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio ";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(204, 122);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 5;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormReparto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(302, 157);
            Controls.Add(btnAceptar);
            Controls.Add(gbReparto);
            Name = "FormReparto";
            Text = "FormReparto";
            gbReparto.ResumeLayout(false);
            gbReparto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbReparto;
        private RadioButton rbDomicilio;
        private Button btnAceptar;
        public RadioButton rbRecogida;
    }
}