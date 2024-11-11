namespace Ejercicio6_1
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
            btnHamb = new Button();
            btnPan = new Button();
            btnPatatas = new Button();
            btnBebida = new Button();
            gbOpcionesExtra = new GroupBox();
            cbExtraPatata = new CheckBox();
            cbExtraQueso = new CheckBox();
            cbHambDoble = new CheckBox();
            gbSalsas = new GroupBox();
            lblBarbacoa = new Label();
            lblKetchup = new Label();
            lblMostaza = new Label();
            nudKetchup = new NumericUpDown();
            nudBarbacoa = new NumericUpDown();
            nudMostaza = new NumericUpDown();
            btnReparto = new Button();
            btnCalcular = new Button();
            lblPrecio = new Label();
            lblIVA = new Label();
            lblPvp = new Label();
            gbOpcionesExtra.SuspendLayout();
            gbSalsas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudKetchup).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBarbacoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMostaza).BeginInit();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            lbl1.Location = new Point(25, 29);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(269, 38);
            lbl1.TabIndex = 0;
            lbl1.Text = "Menú básico (8€):";
            lbl1.Click += lbl1_Click;
            // 
            // btnHamb
            // 
            btnHamb.Location = new Point(25, 85);
            btnHamb.Name = "btnHamb";
            btnHamb.Size = new Size(133, 66);
            btnHamb.TabIndex = 1;
            btnHamb.Text = "Hamburgesa";
            btnHamb.UseVisualStyleBackColor = true;
            // 
            // btnPan
            // 
            btnPan.Location = new Point(192, 85);
            btnPan.Name = "btnPan";
            btnPan.Size = new Size(133, 66);
            btnPan.TabIndex = 2;
            btnPan.Text = "Pan";
            btnPan.UseVisualStyleBackColor = true;
            // 
            // btnPatatas
            // 
            btnPatatas.Location = new Point(358, 85);
            btnPatatas.Name = "btnPatatas";
            btnPatatas.Size = new Size(133, 66);
            btnPatatas.TabIndex = 3;
            btnPatatas.Text = "Patatas";
            btnPatatas.UseVisualStyleBackColor = true;
            // 
            // btnBebida
            // 
            btnBebida.Location = new Point(520, 85);
            btnBebida.Name = "btnBebida";
            btnBebida.Size = new Size(133, 66);
            btnBebida.TabIndex = 4;
            btnBebida.Text = "Bebida";
            btnBebida.UseVisualStyleBackColor = true;
            // 
            // gbOpcionesExtra
            // 
            gbOpcionesExtra.Controls.Add(cbExtraPatata);
            gbOpcionesExtra.Controls.Add(cbExtraQueso);
            gbOpcionesExtra.Controls.Add(cbHambDoble);
            gbOpcionesExtra.Location = new Point(25, 166);
            gbOpcionesExtra.Name = "gbOpcionesExtra";
            gbOpcionesExtra.Size = new Size(278, 182);
            gbOpcionesExtra.TabIndex = 5;
            gbOpcionesExtra.TabStop = false;
            gbOpcionesExtra.Text = "Opciones extra/adicionales:";
            // 
            // cbExtraPatata
            // 
            cbExtraPatata.AutoSize = true;
            cbExtraPatata.Location = new Point(23, 137);
            cbExtraPatata.Name = "cbExtraPatata";
            cbExtraPatata.Size = new Size(211, 29);
            cbExtraPatata.TabIndex = 2;
            cbExtraPatata.Text = "Extra de patatas (+1€)";
            cbExtraPatata.UseVisualStyleBackColor = true;
            // 
            // cbExtraQueso
            // 
            cbExtraQueso.AutoSize = true;
            cbExtraQueso.Location = new Point(23, 94);
            cbExtraQueso.Name = "cbExtraQueso";
            cbExtraQueso.Size = new Size(216, 29);
            cbExtraQueso.TabIndex = 1;
            cbExtraQueso.Text = "Extra de queso (+0,5€)";
            cbExtraQueso.UseVisualStyleBackColor = true;
            // 
            // cbHambDoble
            // 
            cbHambDoble.AutoSize = true;
            cbHambDoble.Location = new Point(23, 49);
            cbHambDoble.Name = "cbHambDoble";
            cbHambDoble.Size = new Size(238, 29);
            cbHambDoble.TabIndex = 0;
            cbHambDoble.Text = "Hamburgesa doble (+2€)";
            cbHambDoble.UseVisualStyleBackColor = true;
            // 
            // gbSalsas
            // 
            gbSalsas.Controls.Add(nudMostaza);
            gbSalsas.Controls.Add(nudBarbacoa);
            gbSalsas.Controls.Add(nudKetchup);
            gbSalsas.Controls.Add(lblMostaza);
            gbSalsas.Controls.Add(lblBarbacoa);
            gbSalsas.Controls.Add(lblKetchup);
            gbSalsas.Location = new Point(389, 172);
            gbSalsas.Name = "gbSalsas";
            gbSalsas.Size = new Size(264, 166);
            gbSalsas.TabIndex = 6;
            gbSalsas.TabStop = false;
            gbSalsas.Text = "Salsas (+0,5€ cada una)";
            // 
            // lblBarbacoa
            // 
            lblBarbacoa.AutoSize = true;
            lblBarbacoa.Location = new Point(28, 80);
            lblBarbacoa.Name = "lblBarbacoa";
            lblBarbacoa.Size = new Size(94, 25);
            lblBarbacoa.TabIndex = 1;
            lblBarbacoa.Text = "Barbacoa: ";
            // 
            // lblKetchup
            // 
            lblKetchup.AutoSize = true;
            lblKetchup.Location = new Point(29, 37);
            lblKetchup.Name = "lblKetchup";
            lblKetchup.Size = new Size(85, 25);
            lblKetchup.TabIndex = 0;
            lblKetchup.Text = "Ketchup: ";
            // 
            // lblMostaza
            // 
            lblMostaza.AutoSize = true;
            lblMostaza.Location = new Point(29, 122);
            lblMostaza.Name = "lblMostaza";
            lblMostaza.Size = new Size(88, 25);
            lblMostaza.TabIndex = 2;
            lblMostaza.Text = "Mostaza: ";
            // 
            // nudKetchup
            // 
            nudKetchup.Location = new Point(131, 35);
            nudKetchup.Name = "nudKetchup";
            nudKetchup.Size = new Size(70, 31);
            nudKetchup.TabIndex = 3;
            // 
            // nudBarbacoa
            // 
            nudBarbacoa.Location = new Point(131, 76);
            nudBarbacoa.Name = "nudBarbacoa";
            nudBarbacoa.Size = new Size(70, 31);
            nudBarbacoa.TabIndex = 4;
            // 
            // nudMostaza
            // 
            nudMostaza.Location = new Point(131, 119);
            nudMostaza.Name = "nudMostaza";
            nudMostaza.Size = new Size(70, 31);
            nudMostaza.TabIndex = 5;
            // 
            // btnReparto
            // 
            btnReparto.Location = new Point(276, 370);
            btnReparto.Name = "btnReparto";
            btnReparto.Size = new Size(154, 59);
            btnReparto.TabIndex = 7;
            btnReparto.Text = "Reparto";
            btnReparto.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(69, 473);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(165, 71);
            btnCalcular.TabIndex = 8;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(397, 462);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(64, 25);
            lblPrecio.TabIndex = 9;
            lblPrecio.Text = "Precio:";
            // 
            // lblIVA
            // 
            lblIVA.AutoSize = true;
            lblIVA.Location = new Point(398, 509);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(93, 25);
            lblIVA.TabIndex = 10;
            lblIVA.Text = "IVA (21%):";
            // 
            // lblPvp
            // 
            lblPvp.AutoSize = true;
            lblPvp.Location = new Point(399, 557);
            lblPvp.Name = "lblPvp";
            lblPvp.Size = new Size(47, 25);
            lblPvp.TabIndex = 11;
            lblPvp.Text = "PVP:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(731, 633);
            Controls.Add(lblPvp);
            Controls.Add(lblIVA);
            Controls.Add(lblPrecio);
            Controls.Add(btnCalcular);
            Controls.Add(btnReparto);
            Controls.Add(gbSalsas);
            Controls.Add(gbOpcionesExtra);
            Controls.Add(btnBebida);
            Controls.Add(btnPatatas);
            Controls.Add(btnPan);
            Controls.Add(btnHamb);
            Controls.Add(lbl1);
            Name = "Form1";
            Text = "Form1";
            gbOpcionesExtra.ResumeLayout(false);
            gbOpcionesExtra.PerformLayout();
            gbSalsas.ResumeLayout(false);
            gbSalsas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudKetchup).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBarbacoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMostaza).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Button btnHamb;
        private Button btnPan;
        private Button btnPatatas;
        private Button btnBebida;
        private GroupBox gbOpcionesExtra;
        private CheckBox cbExtraPatata;
        private CheckBox cbExtraQueso;
        private CheckBox cbHambDoble;
        private GroupBox gbSalsas;
        private Label lblBarbacoa;
        private Label lblKetchup;
        private Label lblMostaza;
        private NumericUpDown nudKetchup;
        private NumericUpDown nudMostaza;
        private NumericUpDown nudBarbacoa;
        private Button btnReparto;
        private Button btnCalcular;
        private Label lblPrecio;
        private Label lblIVA;
        private Label lblPvp;
    }
}
