namespace Tema5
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
            components = new System.ComponentModel.Container();
            dtpFecha = new DateTimePicker();
            mcFecha = new MonthCalendar();
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            lblContador = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(23, 12);
            dtpFecha.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(300, 31);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // mcFecha
            // 
            mcFecha.Location = new Point(23, 55);
            mcFecha.Name = "mcFecha";
            mcFecha.TabIndex = 1;
            mcFecha.DateChanged += mcFecha_DateChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(23, 320);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 118);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // lblContador
            // 
            lblContador.AutoSize = true;
            lblContador.Location = new Point(292, 57);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(59, 25);
            lblContador.TabIndex = 3;
            lblContador.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblContador);
            Controls.Add(pictureBox1);
            Controls.Add(mcFecha);
            Controls.Add(dtpFecha);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFecha;
        private MonthCalendar mcFecha;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private Label lblContador;
    }
}
