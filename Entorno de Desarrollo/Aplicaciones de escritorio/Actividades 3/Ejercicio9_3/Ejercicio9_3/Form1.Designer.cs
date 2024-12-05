namespace Ejercicio9_3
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
            btn1 = new Button();
            btn3 = new Button();
            btn9 = new Button();
            btn7 = new Button();
            btn6 = new Button();
            btn8 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn2 = new Button();
            btnEquals = new Button();
            btnPoint = new Button();
            btn0 = new Button();
            btnDivide = new Button();
            btnMulti = new Button();
            btnMinus = new Button();
            btnPlus = new Button();
            txtMath = new TextBox();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(194, 262);
            btn1.Name = "btn1";
            btn1.Size = new Size(55, 50);
            btn1.TabIndex = 0;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Location = new Point(367, 262);
            btn3.Name = "btn3";
            btn3.Size = new Size(55, 50);
            btn3.TabIndex = 1;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.Location = new Point(367, 115);
            btn9.Name = "btn9";
            btn9.Size = new Size(55, 50);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Location = new Point(194, 115);
            btn7.Name = "btn7";
            btn7.Size = new Size(55, 50);
            btn7.TabIndex = 3;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Location = new Point(367, 189);
            btn6.Name = "btn6";
            btn6.Size = new Size(55, 50);
            btn6.TabIndex = 4;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn8
            // 
            btn8.Location = new Point(282, 115);
            btn8.Name = "btn8";
            btn8.Size = new Size(55, 50);
            btn8.TabIndex = 5;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.Location = new Point(282, 189);
            btn5.Name = "btn5";
            btn5.Size = new Size(55, 50);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Location = new Point(194, 189);
            btn4.Name = "btn4";
            btn4.Size = new Size(55, 50);
            btn4.TabIndex = 7;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(282, 262);
            btn2.Name = "btn2";
            btn2.Size = new Size(55, 50);
            btn2.TabIndex = 8;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btnEquals
            // 
            btnEquals.Location = new Point(367, 330);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(55, 50);
            btnEquals.TabIndex = 9;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = true;
            // 
            // btnPoint
            // 
            btnPoint.Location = new Point(282, 330);
            btnPoint.Name = "btnPoint";
            btnPoint.Size = new Size(55, 50);
            btnPoint.TabIndex = 10;
            btnPoint.Text = ".";
            btnPoint.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            btn0.Location = new Point(194, 330);
            btn0.Name = "btn0";
            btn0.Size = new Size(55, 50);
            btn0.TabIndex = 11;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(444, 115);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(55, 50);
            btnDivide.TabIndex = 12;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            // 
            // btnMulti
            // 
            btnMulti.Location = new Point(444, 189);
            btnMulti.Name = "btnMulti";
            btnMulti.Size = new Size(55, 50);
            btnMulti.TabIndex = 13;
            btnMulti.Text = "*";
            btnMulti.UseVisualStyleBackColor = true;
            // 
            // btnMinus
            // 
            btnMinus.Location = new Point(444, 262);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(55, 50);
            btnMinus.TabIndex = 14;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = true;
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(444, 330);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(55, 50);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            // 
            // txtMath
            // 
            txtMath.Location = new Point(194, 30);
            txtMath.Name = "txtMath";
            txtMath.ReadOnly = true;
            txtMath.Size = new Size(300, 31);
            txtMath.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMath);
            Controls.Add(btnPlus);
            Controls.Add(btnMinus);
            Controls.Add(btnMulti);
            Controls.Add(btnDivide);
            Controls.Add(btn0);
            Controls.Add(btnPoint);
            Controls.Add(btnEquals);
            Controls.Add(btn2);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn8);
            Controls.Add(btn6);
            Controls.Add(btn7);
            Controls.Add(btn9);
            Controls.Add(btn3);
            Controls.Add(btn1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private Button btn3;
        private Button btn9;
        private Button btn7;
        private Button btn6;
        private Button btn8;
        private Button btn5;
        private Button btn4;
        private Button btn2;
        private Button btnEquals;
        private Button btnPoint;
        private Button btn0;
        private Button btnDivide;
        private Button btnMulti;
        private Button btnMinus;
        private Button btnPlus;
        private TextBox txtMath;
    }
}
