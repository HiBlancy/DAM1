namespace Ejercicio6_1
{
    partial class FormBebidas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbBebida = new GroupBox();
            rbCerveza = new RadioButton();
            rbAgua = new RadioButton();
            rbLimon = new RadioButton();
            rbNarnaja = new RadioButton();
            rbCola = new RadioButton();
            btnAceptar = new Button();
            gbBebida.SuspendLayout();
            SuspendLayout();
            // 
            // gbBebida
            // 
            gbBebida.Controls.Add(rbCerveza);
            gbBebida.Controls.Add(rbAgua);
            gbBebida.Controls.Add(rbLimon);
            gbBebida.Controls.Add(rbNarnaja);
            gbBebida.Controls.Add(rbCola);
            gbBebida.Location = new Point(34, 32);
            gbBebida.Name = "gbBebida";
            gbBebida.Size = new Size(186, 157);
            gbBebida.TabIndex = 3;
            gbBebida.TabStop = false;
            gbBebida.Text = "Tipo de bebida";
            // 
            // rbCerveza
            // 
            rbCerveza.AutoSize = true;
            rbCerveza.Location = new Point(22, 125);
            rbCerveza.Name = "rbCerveza";
            rbCerveza.Size = new Size(66, 19);
            rbCerveza.TabIndex = 4;
            rbCerveza.TabStop = true;
            rbCerveza.Text = "Cerveza";
            rbCerveza.UseVisualStyleBackColor = true;
            // 
            // rbAgua
            // 
            rbAgua.AutoSize = true;
            rbAgua.Location = new Point(22, 97);
            rbAgua.Name = "rbAgua";
            rbAgua.Size = new Size(53, 19);
            rbAgua.TabIndex = 3;
            rbAgua.TabStop = true;
            rbAgua.Text = "Agua";
            rbAgua.UseVisualStyleBackColor = true;
            // 
            // rbLimon
            // 
            rbLimon.AutoSize = true;
            rbLimon.Location = new Point(22, 72);
            rbLimon.Name = "rbLimon";
            rbLimon.Size = new Size(59, 19);
            rbLimon.TabIndex = 2;
            rbLimon.TabStop = true;
            rbLimon.Text = "Limon";
            rbLimon.UseVisualStyleBackColor = true;
            // 
            // rbNarnaja
            // 
            rbNarnaja.AutoSize = true;
            rbNarnaja.Location = new Point(22, 47);
            rbNarnaja.Name = "rbNarnaja";
            rbNarnaja.Size = new Size(66, 19);
            rbNarnaja.TabIndex = 1;
            rbNarnaja.TabStop = true;
            rbNarnaja.Text = "Narnaja";
            rbNarnaja.UseVisualStyleBackColor = true;
            // 
            // rbCola
            // 
            rbCola.AutoSize = true;
            rbCola.Location = new Point(22, 22);
            rbCola.Name = "rbCola";
            rbCola.Size = new Size(49, 19);
            rbCola.TabIndex = 0;
            rbCola.TabStop = true;
            rbCola.Text = "Cola";
            rbCola.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(165, 205);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormBebidas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(252, 240);
            Controls.Add(btnAceptar);
            Controls.Add(gbBebida);
            Name = "FormBebidas";
            Text = "FormBebidas";
            gbBebida.ResumeLayout(false);
            gbBebida.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbBebida;
        private RadioButton rbLimon;
        private RadioButton rbNarnaja;
        private RadioButton rbCola;
        private RadioButton rbCerveza;
        private RadioButton rbAgua;
        private Button btnAceptar;
    }
}