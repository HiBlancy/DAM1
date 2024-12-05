namespace Ejercicio6_2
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
            lb1 = new Label();
            lb2 = new Label();
            lb3 = new Label();
            lb4 = new Label();
            lb5 = new Label();
            lb6 = new Label();
            lb7 = new Label();
            lb8 = new Label();
            lb9 = new Label();
            lb10 = new Label();
            txtNumero = new TextBox();
            btnBorrar = new Button();
            SuspendLayout();
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.Location = new Point(94, 67);
            lb1.Name = "lb1";
            lb1.Size = new Size(22, 25);
            lb1.TabIndex = 0;
            lb1.Text = "1";
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.Location = new Point(94, 121);
            lb2.Name = "lb2";
            lb2.Size = new Size(22, 25);
            lb2.TabIndex = 1;
            lb2.Text = "2";
            // 
            // lb3
            // 
            lb3.AutoSize = true;
            lb3.Location = new Point(94, 179);
            lb3.Name = "lb3";
            lb3.Size = new Size(22, 25);
            lb3.TabIndex = 2;
            lb3.Text = "3";
            // 
            // lb4
            // 
            lb4.AutoSize = true;
            lb4.Location = new Point(94, 244);
            lb4.Name = "lb4";
            lb4.Size = new Size(22, 25);
            lb4.TabIndex = 3;
            lb4.Text = "4";
            // 
            // lb5
            // 
            lb5.AutoSize = true;
            lb5.Location = new Point(219, 67);
            lb5.Name = "lb5";
            lb5.Size = new Size(22, 25);
            lb5.TabIndex = 4;
            lb5.Text = "5";
            // 
            // lb6
            // 
            lb6.AutoSize = true;
            lb6.Location = new Point(219, 121);
            lb6.Name = "lb6";
            lb6.Size = new Size(22, 25);
            lb6.TabIndex = 5;
            lb6.Text = "6";
            // 
            // lb7
            // 
            lb7.AutoSize = true;
            lb7.Location = new Point(219, 179);
            lb7.Name = "lb7";
            lb7.Size = new Size(22, 25);
            lb7.TabIndex = 6;
            lb7.Text = "7";
            // 
            // lb8
            // 
            lb8.AutoSize = true;
            lb8.Location = new Point(219, 244);
            lb8.Name = "lb8";
            lb8.Size = new Size(22, 25);
            lb8.TabIndex = 7;
            lb8.Text = "8";
            // 
            // lb9
            // 
            lb9.AutoSize = true;
            lb9.Location = new Point(345, 67);
            lb9.Name = "lb9";
            lb9.Size = new Size(22, 25);
            lb9.TabIndex = 8;
            lb9.Text = "9";
            // 
            // lb10
            // 
            lb10.AutoSize = true;
            lb10.Location = new Point(345, 121);
            lb10.Name = "lb10";
            lb10.Size = new Size(22, 25);
            lb10.TabIndex = 9;
            lb10.Text = "0";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(151, 323);
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(150, 31);
            txtNumero.TabIndex = 10;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(356, 243);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(112, 34);
            btnBorrar.TabIndex = 11;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBorrar);
            Controls.Add(txtNumero);
            Controls.Add(lb10);
            Controls.Add(lb9);
            Controls.Add(lb8);
            Controls.Add(lb7);
            Controls.Add(lb6);
            Controls.Add(lb5);
            Controls.Add(lb4);
            Controls.Add(lb3);
            Controls.Add(lb2);
            Controls.Add(lb1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb1;
        private Label lb2;
        private Label lb3;
        private Label lb4;
        private Label lb5;
        private Label lb6;
        private Label lb7;
        private Label lb8;
        private Label lb9;
        private Label lb10;
        private TextBox txtNumero;
        private Button btnBorrar;
    }
}
