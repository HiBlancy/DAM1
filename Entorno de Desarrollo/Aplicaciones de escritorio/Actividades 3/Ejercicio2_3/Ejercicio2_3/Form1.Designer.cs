namespace Ejercicio2_3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtPalabra1 = new TextBox();
            txtPalabra2 = new TextBox();
            btnCombina = new Button();
            txtResultado = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 41);
            label1.Name = "label1";
            label1.Size = new Size(79, 25);
            label1.TabIndex = 0;
            label1.Text = "Palabra1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(271, 41);
            label2.Name = "label2";
            label2.Size = new Size(79, 25);
            label2.TabIndex = 1;
            label2.Text = "Palabra2";
            // 
            // txtPalabra1
            // 
            txtPalabra1.Location = new Point(24, 129);
            txtPalabra1.Name = "txtPalabra1";
            txtPalabra1.Size = new Size(150, 31);
            txtPalabra1.TabIndex = 2;
            // 
            // txtPalabra2
            // 
            txtPalabra2.Location = new Point(231, 129);
            txtPalabra2.Name = "txtPalabra2";
            txtPalabra2.Size = new Size(150, 31);
            txtPalabra2.TabIndex = 3;
            // 
            // btnCombina
            // 
            btnCombina.Location = new Point(151, 218);
            btnCombina.Name = "btnCombina";
            btnCombina.Size = new Size(112, 34);
            btnCombina.TabIndex = 4;
            btnCombina.Text = "Combina";
            btnCombina.UseVisualStyleBackColor = true;
            btnCombina.Click += btnCombina_Click;
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(127, 313);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(150, 31);
            txtResultado.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtResultado);
            Controls.Add(btnCombina);
            Controls.Add(txtPalabra2);
            Controls.Add(txtPalabra1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPalabra1;
        private TextBox txtPalabra2;
        private Button btnCombina;
        private TextBox txtResultado;
    }
}
