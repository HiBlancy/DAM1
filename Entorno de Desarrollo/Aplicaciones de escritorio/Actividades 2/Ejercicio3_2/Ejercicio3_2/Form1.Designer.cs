namespace Ejercicio3_2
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
            txtTitulo = new TextBox();
            txtComentarios = new TextBox();
            btn1 = new Button();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(79, 63);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(60, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "Titulo:";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(79, 168);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(113, 25);
            lbl2.TabIndex = 1;
            lbl2.Text = "Comentarios";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(208, 65);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(362, 31);
            txtTitulo.TabIndex = 2;
            // 
            // txtComentarios
            // 
            txtComentarios.Location = new Point(208, 213);
            txtComentarios.Multiline = true;
            txtComentarios.Name = "txtComentarios";
            txtComentarios.Size = new Size(383, 146);
            txtComentarios.TabIndex = 3;
            // 
            // btn1
            // 
            btn1.Location = new Point(585, 384);
            btn1.Name = "btn1";
            btn1.Size = new Size(112, 34);
            btn1.TabIndex = 4;
            btn1.Text = "Confirmar";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn1);
            Controls.Add(txtComentarios);
            Controls.Add(txtTitulo);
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
        private TextBox txtTitulo;
        private TextBox txtComentarios;
        private Button btn1;
    }
}
