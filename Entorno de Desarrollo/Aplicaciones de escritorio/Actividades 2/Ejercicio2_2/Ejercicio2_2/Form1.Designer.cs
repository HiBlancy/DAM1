namespace Ejercicio2_2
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
            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl4 = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtNotas = new TextBox();
            txtContra = new TextBox();
            bt1 = new Button();
            bt2 = new Button();
            bt3 = new Button();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(100, 81);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(78, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "Nombre";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(100, 154);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(78, 25);
            lbl2.TabIndex = 1;
            lbl2.Text = "Apellido";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(100, 227);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(59, 25);
            lbl3.TabIndex = 2;
            lbl3.Text = "Notas";
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(100, 297);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(101, 25);
            lbl4.TabIndex = 3;
            lbl4.Text = "Contraseña";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(273, 76);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 4;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(273, 151);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(150, 31);
            txtApellido.TabIndex = 5;
            // 
            // txtNotas
            // 
            txtNotas.Location = new Point(273, 227);
            txtNotas.Name = "txtNotas";
            txtNotas.Size = new Size(150, 31);
            txtNotas.TabIndex = 6;
            // 
            // txtContra
            // 
            txtContra.Location = new Point(273, 297);
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(150, 31);
            txtContra.TabIndex = 7;
            // 
            // bt1
            // 
            bt1.Location = new Point(581, 81);
            bt1.Name = "bt1";
            bt1.Size = new Size(136, 34);
            bt1.TabIndex = 8;
            bt1.Text = "Solo lectura";
            bt1.UseVisualStyleBackColor = true;
            bt1.Click += bt1_Click;
            // 
            // bt2
            // 
            bt2.Location = new Point(591, 151);
            bt2.Name = "bt2";
            bt2.Size = new Size(112, 34);
            bt2.TabIndex = 9;
            bt2.Text = "Desactivar";
            bt2.UseVisualStyleBackColor = true;
            bt2.Click += bt2_Click;
            // 
            // bt3
            // 
            bt3.Location = new Point(591, 227);
            bt3.Name = "bt3";
            bt3.Size = new Size(112, 34);
            bt3.TabIndex = 10;
            bt3.Text = "Mayusculas";
            bt3.UseVisualStyleBackColor = true;
            bt3.Click += bt3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bt3);
            Controls.Add(bt2);
            Controls.Add(bt1);
            Controls.Add(txtContra);
            Controls.Add(txtNotas);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lbl4);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label lbl2;
        private Label lbl3;
        private Label lbl4;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtNotas;
        private TextBox txtContra;
        private Button bt1;
        private Button bt2;
        private Button bt3;
    }
}
