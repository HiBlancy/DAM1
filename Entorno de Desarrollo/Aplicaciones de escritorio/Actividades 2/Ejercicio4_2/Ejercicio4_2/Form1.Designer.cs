namespace Ejercicio4_2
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
            txtContra = new TextBox();
            btn1 = new Button();
            SuspendLayout();
            // 
            // txtContra
            // 
            txtContra.Location = new Point(328, 157);
            txtContra.MaxLength = 10;
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(150, 31);
            txtContra.TabIndex = 0;
            // 
            // btn1
            // 
            btn1.Location = new Point(328, 268);
            btn1.Name = "btn1";
            btn1.Size = new Size(140, 34);
            btn1.TabIndex = 1;
            btn1.Text = "Comprueba";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn1);
            Controls.Add(txtContra);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtContra;
        private Button btn1;
    }
}
