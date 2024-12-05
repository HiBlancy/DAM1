namespace Ejercicio4_3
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
            bttMedia = new Button();
            txtNota1 = new TextBox();
            txtNota2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lbResultado = new Label();
            SuspendLayout();
            // 
            // bttMedia
            // 
            bttMedia.Location = new Point(332, 191);
            bttMedia.Name = "bttMedia";
            bttMedia.Size = new Size(112, 34);
            bttMedia.TabIndex = 0;
            bttMedia.Text = "Media";
            bttMedia.UseVisualStyleBackColor = true;
            bttMedia.Click += bttMedia_Click;
            // 
            // txtNota1
            // 
            txtNota1.Location = new Point(90, 146);
            txtNota1.Name = "txtNota1";
            txtNota1.Size = new Size(150, 31);
            txtNota1.TabIndex = 1;
            // 
            // txtNota2
            // 
            txtNota2.Location = new Point(90, 260);
            txtNota2.Name = "txtNota2";
            txtNota2.Size = new Size(150, 31);
            txtNota2.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(89, 100);
            label1.Name = "label1";
            label1.Size = new Size(126, 25);
            label1.TabIndex = 3;
            label1.Text = "Nota alumno1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(91, 227);
            label2.Name = "label2";
            label2.Size = new Size(131, 25);
            label2.TabIndex = 4;
            label2.Text = "Nota alumno 2";
            // 
            // lbResultado
            // 
            lbResultado.AutoSize = true;
            lbResultado.Location = new Point(555, 196);
            lbResultado.Name = "lbResultado";
            lbResultado.Size = new Size(140, 25);
            lbResultado.TabIndex = 5;
            lbResultado.Text = "El promedio es: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbResultado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNota2);
            Controls.Add(txtNota1);
            Controls.Add(bttMedia);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bttMedia;
        private TextBox txtNota1;
        private TextBox txtNota2;
        private Label label1;
        private Label label2;
        private Label lbResultado;
    }
}
