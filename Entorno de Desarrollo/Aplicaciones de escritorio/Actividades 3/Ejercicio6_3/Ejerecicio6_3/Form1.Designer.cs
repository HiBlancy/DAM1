namespace Ejerecicio6_3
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
            lblCarta = new Label();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(101, 80);
            btn1.Name = "btn1";
            btn1.Size = new Size(209, 34);
            btn1.TabIndex = 0;
            btn1.Text = "Dame una carta";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // lblCarta
            // 
            lblCarta.AutoSize = true;
            lblCarta.Location = new Point(165, 141);
            lblCarta.Name = "lblCarta";
            lblCarta.Size = new Size(0, 25);
            lblCarta.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCarta);
            Controls.Add(btn1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private Label lblCarta;
    }
}
