namespace FicherosTeoria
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
            btnPulsa = new Button();
            txtLineas = new TextBox();
            ofd1 = new OpenFileDialog();
            SuspendLayout();
            // 
            // btnPulsa
            // 
            btnPulsa.Location = new Point(75, 60);
            btnPulsa.Name = "btnPulsa";
            btnPulsa.Size = new Size(112, 34);
            btnPulsa.TabIndex = 0;
            btnPulsa.Text = "Pulsa";
            btnPulsa.UseVisualStyleBackColor = true;
            btnPulsa.Click += btnPulsa_Click;
            // 
            // txtLineas
            // 
            txtLineas.Location = new Point(222, 49);
            txtLineas.Multiline = true;
            txtLineas.Name = "txtLineas";
            txtLineas.Size = new Size(545, 365);
            txtLineas.TabIndex = 1;
            // 
            // ofd1
            // 
            ofd1.FileName = "ofd1";
            ofd1.InitialDirectory = "C:\\Users\\IevaRituma\\Desktop\\DAM\\Entorno de Desarrollo\\Ficheros";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtLineas);
            Controls.Add(btnPulsa);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPulsa;
        private TextBox txtLineas;
        private OpenFileDialog ofd1;
    }
}
