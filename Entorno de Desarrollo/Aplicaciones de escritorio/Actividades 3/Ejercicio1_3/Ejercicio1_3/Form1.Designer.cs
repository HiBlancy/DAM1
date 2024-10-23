namespace Ejercicio1_3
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
            btnChange = new Button();
            txtA = new TextBox();
            txtB = new TextBox();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(217, 79);
            label1.Name = "label1";
            label1.Size = new Size(336, 25);
            label1.TabIndex = 0;
            label1.Text = "Pulsa el boton para cambiar el contenido";
            // 
            // btnChange
            // 
            btnChange.Location = new Point(334, 247);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(112, 34);
            btnChange.TabIndex = 1;
            btnChange.Text = "< - >";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // txtA
            // 
            txtA.Location = new Point(95, 249);
            txtA.Name = "txtA";
            txtA.Size = new Size(150, 31);
            txtA.TabIndex = 2;
            // 
            // txtB
            // 
            txtB.Location = new Point(522, 249);
            txtB.Name = "txtB";
            txtB.Size = new Size(150, 31);
            txtB.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(95, 209);
            label2.Name = "label2";
            label2.Size = new Size(70, 25);
            label2.TabIndex = 4;
            label2.Text = "Texto A";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(522, 209);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 5;
            label3.Text = "Texto B";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(btnChange);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnChange;
        private TextBox txtA;
        private TextBox txtB;
        private Label label2;
        private Label label3;
    }
}
