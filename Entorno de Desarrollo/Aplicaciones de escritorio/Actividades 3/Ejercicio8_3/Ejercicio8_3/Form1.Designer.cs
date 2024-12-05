namespace Ejercicio8_3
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
            btnPiedra = new Button();
            btnPapel = new Button();
            btnTijera = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // btnPiedra
            // 
            btnPiedra.Location = new Point(117, 290);
            btnPiedra.Name = "btnPiedra";
            btnPiedra.Size = new Size(112, 34);
            btnPiedra.TabIndex = 0;
            btnPiedra.Text = "Piedra";
            btnPiedra.UseVisualStyleBackColor = true;
            btnPiedra.Click += btnPiedra_Click;
            // 
            // btnPapel
            // 
            btnPapel.Location = new Point(328, 290);
            btnPapel.Name = "btnPapel";
            btnPapel.Size = new Size(112, 34);
            btnPapel.TabIndex = 1;
            btnPapel.Text = "Papel";
            btnPapel.UseVisualStyleBackColor = true;
            btnPapel.Click += btnPapel_Click;
            // 
            // btnTijera
            // 
            btnTijera.Location = new Point(547, 290);
            btnTijera.Name = "btnTijera";
            btnTijera.Size = new Size(112, 34);
            btnTijera.TabIndex = 2;
            btnTijera.Text = "Tijera";
            btnTijera.UseVisualStyleBackColor = true;
            btnTijera.Click += btnTijera_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(68, 192);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 25);
            lblResultado.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResultado);
            Controls.Add(btnTijera);
            Controls.Add(btnPapel);
            Controls.Add(btnPiedra);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPiedra;
        private Button btnPapel;
        private Button btnTijera;
        private Label lblResultado;
    }
}
