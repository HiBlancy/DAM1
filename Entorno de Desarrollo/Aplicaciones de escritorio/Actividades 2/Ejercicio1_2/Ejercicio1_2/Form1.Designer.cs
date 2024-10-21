namespace Ejercicio1_2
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
            bt1 = new Button();
            bt2 = new Button();
            bt3 = new Button();
            lbl1 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            SuspendLayout();
            // 
            // bt1
            // 
            bt1.Location = new Point(502, 138);
            bt1.Name = "bt1";
            bt1.Size = new Size(112, 34);
            bt1.TabIndex = 0;
            bt1.Text = "1";
            bt1.UseVisualStyleBackColor = true;
            bt1.Click += bt1_Click;
            // 
            // bt2
            // 
            bt2.Location = new Point(502, 203);
            bt2.Name = "bt2";
            bt2.RightToLeft = RightToLeft.No;
            bt2.Size = new Size(112, 34);
            bt2.TabIndex = 1;
            bt2.Text = "2";
            bt2.UseVisualStyleBackColor = true;
            bt2.Click += bt2_Click;
            // 
            // bt3
            // 
            bt3.Location = new Point(502, 271);
            bt3.Name = "bt3";
            bt3.Size = new Size(112, 34);
            bt3.TabIndex = 2;
            bt3.Text = "3";
            bt3.UseVisualStyleBackColor = true;
            bt3.Click += bt3_Click;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(185, 143);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(24, 25);
            lbl1.TabIndex = 3;
            lbl1.Text = "A";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(185, 208);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(22, 25);
            lbl2.TabIndex = 4;
            lbl2.Text = "B";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(185, 280);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(23, 25);
            lbl3.TabIndex = 5;
            lbl3.Text = "C";
            lbl3.Click += lbl3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl3);
            Controls.Add(lbl2);
            Controls.Add(lbl1);
            Controls.Add(bt3);
            Controls.Add(bt2);
            Controls.Add(bt1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bt1;
        private Button bt2;
        private Button bt3;
        private Label lbl1;
        private Label lbl2;
        private Label lbl3;
    }
}
