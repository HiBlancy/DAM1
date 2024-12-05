namespace Ejercicio5_3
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
            btnCaF = new Button();
            btnFaC = new Button();
            label1 = new Label();
            label2 = new Label();
            txtC = new TextBox();
            txtF = new TextBox();
            btn1C = new Button();
            btn1F = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnCaF
            // 
            btnCaF.Location = new Point(93, 39);
            btnCaF.Name = "btnCaF";
            btnCaF.Size = new Size(201, 70);
            btnCaF.TabIndex = 0;
            btnCaF.Text = "Convertir de C a F";
            btnCaF.UseVisualStyleBackColor = true;
            btnCaF.Click += btnCaF_Click;
            // 
            // btnFaC
            // 
            btnFaC.Location = new Point(461, 39);
            btnFaC.Name = "btnFaC";
            btnFaC.Size = new Size(201, 70);
            btnFaC.TabIndex = 1;
            btnFaC.Text = "Convertir de F a C";
            btnFaC.UseVisualStyleBackColor = true;
            btnFaC.Click += btnFaC_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(93, 192);
            label1.Name = "label1";
            label1.Size = new Size(174, 25);
            label1.TabIndex = 2;
            label1.Text = "Grados Centigrados:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 270);
            label2.Name = "label2";
            label2.Size = new Size(159, 25);
            label2.TabIndex = 3;
            label2.Text = "Grados Fahrenheit:";
            // 
            // txtC
            // 
            txtC.Location = new Point(319, 186);
            txtC.Name = "txtC";
            txtC.Size = new Size(150, 31);
            txtC.TabIndex = 4;
            // 
            // txtF
            // 
            txtF.Location = new Point(319, 270);
            txtF.Name = "txtF";
            txtF.Size = new Size(150, 31);
            txtF.TabIndex = 5;
            // 
            // btn1C
            // 
            btn1C.Location = new Point(545, 147);
            btn1C.Name = "btn1C";
            btn1C.Size = new Size(100, 70);
            btn1C.TabIndex = 6;
            btn1C.Text = "+1";
            btn1C.UseVisualStyleBackColor = true;
            btn1C.Click += btn1C_Click;
            // 
            // btn1F
            // 
            btn1F.Location = new Point(545, 247);
            btn1F.Name = "btn1F";
            btn1F.Size = new Size(100, 70);
            btn1F.TabIndex = 7;
            btn1F.Text = "+1";
            btn1F.UseVisualStyleBackColor = true;
            btn1F.Click += btn1F_Click;
            // 
            // button1
            // 
            button1.Location = new Point(301, 356);
            button1.Name = "button1";
            button1.Size = new Size(170, 70);
            button1.TabIndex = 8;
            button1.Text = "Convertir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btn1F);
            Controls.Add(btn1C);
            Controls.Add(txtF);
            Controls.Add(txtC);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnFaC);
            Controls.Add(btnCaF);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCaF;
        private Button btnFaC;
        private Label label1;
        private Label label2;
        private TextBox txtC;
        private TextBox txtF;
        private Button btn1C;
        private Button btn1F;
        private Button button1;
    }
}
