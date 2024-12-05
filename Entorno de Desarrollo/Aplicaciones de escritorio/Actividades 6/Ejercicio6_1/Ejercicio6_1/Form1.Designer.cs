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
            nudMostaza = new NumericUpDown();
            nudBarbacoa = new NumericUpDown();
            nudKetchup = new NumericUpDown();
            lblMostaza = new Label();
            lblBarbacoa = new Label();
            lblKetchup = new Label();
            btnReparto = new Button();
            btnCalcular = new Button();
            lblPrecio = new Label();
            lblIVA = new Label();
            lblPvp = new Label();
            txtbPrecio = new TextBox();
            txtbIVA = new TextBox();
            txtbPVP = new TextBox();
            gbOpcionesExtra.SuspendLayout();
            gbSalsas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMostaza).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBarbacoa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKetchup).BeginInit();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            lbl1.Location = new Point(18, 17);
            lbl1.Margin = new Padding(2, 0, 2, 0);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(179, 25);
            lbl1.TabIndex = 0;
            lbl1.Text = "Menú básico (8€):";
            lbl1.Click += lbl1_Click;
            // 
            // btnHamb
            // 
            btnHamb.Location = new Point(18, 51);
            btnHamb.Margin = new Padding(2);
            btnHamb.Name = "btnHamb";
            btnHamb.Size = new Size(93, 40);
            btnHamb.TabIndex = 1;
            btnHamb.Text = "Hamburgesa";
            btnHamb.UseVisualStyleBackColor = true;
            btnHamb.Click += btnHamb_Click;
            // 
            // btnPan
            // 
            btnPan.Location = new Point(134, 51);
            btnPan.Margin = new Padding(2);
            btnPan.Name = "btnPan";
            btnPan.Size = new Size(93, 40);
            btnPan.TabIndex = 2;
            btnPan.Text = "Pan";
            btnPan.UseVisualStyleBackColor = true;
            btnPan.Click += btnPan_Click;
            // 
            // btnPatatas
            // 
            btnPatatas.Location = new Point(251, 51);
            btnPatatas.Margin = new Padding(2);
            btnPatatas.Name = "btnPatatas";
            btnPatatas.Size = new Size(93, 40);
            btnPatatas.TabIndex = 3;
            btnPatatas.Text = "Patatas";
            btnPatatas.UseVisualStyleBackColor = true;
            btnPatatas.Click += btnPatatas_Click;
            // 
            // btnBebida
            // 
            btnBebida.Location = new Point(364, 51);
            btnBebida.Margin = new Padding(2);
            btnBebida.Name = "btnBebida";
            btnBebida.Size = new Size(93, 40);
            btnBebida.TabIndex = 4;
            btnBebida.Text = "Bebida";
            btnBebida.UseVisualStyleBackColor = true;
            btnBebida.Click += btnBebida_Click;
            // 
            // gbOpcionesExtra
            // 
            gbOpcionesExtra.Controls.Add(cbExtraPatata);
            gbOpcionesExtra.Controls.Add(cbExtraQueso);
            gbOpcionesExtra.Controls.Add(cbHambDoble);
            gbOpcionesExtra.Location = new Point(18, 100);
            gbOpcionesExtra.Margin = new Padding(2);
            gbOpcionesExtra.Name = "gbOpcionesExtra";
            gbOpcionesExtra.Padding = new Padding(2);
            gbOpcionesExtra.Size = new Size(195, 109);
            gbOpcionesExtra.TabIndex = 5;
            gbOpcionesExtra.TabStop = false;
            gbOpcionesExtra.Text = "Opciones extra/adicionales:";
            // 
            // cbExtraPatata
            // 
            cbExtraPatata.AutoSize = true;
            cbExtraPatata.Location = new Point(16, 82);
            cbExtraPatata.Margin = new Padding(2);
            cbExtraPatata.Name = "cbExtraPatata";
            cbExtraPatata.Size = new Size(140, 19);
            cbExtraPatata.TabIndex = 2;
            cbExtraPatata.Text = "Extra de patatas (+1€)";
            cbExtraPatata.UseVisualStyleBackColor = true;
            cbExtraPatata.CheckedChanged += cbExtraPatata_CheckedChanged;
            // 
            // cbExtraQueso
            // 
            cbExtraQueso.AutoSize = true;
            cbExtraQueso.Location = new Point(16, 56);
            cbExtraQueso.Margin = new Padding(2);
            cbExtraQueso.Name = "cbExtraQueso";
            cbExtraQueso.Size = new Size(143, 19);
            cbExtraQueso.TabIndex = 1;
            cbExtraQueso.Text = "Extra de queso (+0,5€)";
            cbExtraQueso.UseVisualStyleBackColor = true;
            cbExtraQueso.CheckedChanged += cbExtraQueso_CheckedChanged;
            // 
            // cbHambDoble
            // 
            cbHambDoble.AutoSize = true;
            cbHambDoble.Location = new Point(16, 29);
            cbHambDoble.Margin = new Padding(2);
            cbHambDoble.Name = "cbHambDoble";
            cbHambDoble.Size = new Size(158, 19);
            cbHambDoble.TabIndex = 0;
            cbHambDoble.Text = "Hamburgesa doble (+2€)";
            cbHambDoble.UseVisualStyleBackColor = true;
            cbHambDoble.CheckedChanged += cbHambDoble_CheckedChanged;
            // 
            // gbSalsas
            // 
            gbSalsas.Controls.Add(nudMostaza);
            gbSalsas.Controls.Add(nudBarbacoa);
            gbSalsas.Controls.Add(nudKetchup);
            gbSalsas.Controls.Add(lblMostaza);
            gbSalsas.Controls.Add(lblBarbacoa);
            gbSalsas.Controls.Add(lblKetchup);
            gbSalsas.Location = new Point(272, 103);
            gbSalsas.Margin = new Padding(2);
            gbSalsas.Name = "gbSalsas";
            gbSalsas.Padding = new Padding(2);
            gbSalsas.Size = new Size(185, 100);
            gbSalsas.TabIndex = 6;
            gbSalsas.TabStop = false;
            gbSalsas.Text = "Salsas (+0,5€ cada una)";
            // 
            // nudMostaza
            // 
            nudMostaza.Location = new Point(92, 71);
            nudMostaza.Margin = new Padding(2);
            nudMostaza.Name = "nudMostaza";
            nudMostaza.Size = new Size(49, 23);
            nudMostaza.TabIndex = 5;
            nudMostaza.ValueChanged += nudMostaza_ValueChanged;
            // 
            // nudBarbacoa
            // 
            nudBarbacoa.Location = new Point(92, 46);
            nudBarbacoa.Margin = new Padding(2);
            nudBarbacoa.Name = "nudBarbacoa";
            nudBarbacoa.Size = new Size(49, 23);
            nudBarbacoa.TabIndex = 4;
            nudBarbacoa.ValueChanged += nudBarbacoa_ValueChanged;
            // 
            // nudKetchup
            // 
            nudKetchup.Location = new Point(92, 21);
            nudKetchup.Margin = new Padding(2);
            nudKetchup.Name = "nudKetchup";
            nudKetchup.Size = new Size(49, 23);
            nudKetchup.TabIndex = 3;
            nudKetchup.ValueChanged += nudKetchup_ValueChanged;
            // 
            // lblMostaza
            // 
            lblMostaza.AutoSize = true;
            lblMostaza.Location = new Point(20, 73);
            lblMostaza.Margin = new Padding(2, 0, 2, 0);
            lblMostaza.Name = "lblMostaza";
            lblMostaza.Size = new Size(57, 15);
            lblMostaza.TabIndex = 2;
            lblMostaza.Text = "Mostaza: ";
            // 
            // lblBarbacoa
            // 
            lblBarbacoa.AutoSize = true;
            lblBarbacoa.Location = new Point(20, 48);
            lblBarbacoa.Margin = new Padding(2, 0, 2, 0);
            lblBarbacoa.Name = "lblBarbacoa";
            lblBarbacoa.Size = new Size(62, 15);
            lblBarbacoa.TabIndex = 1;
            lblBarbacoa.Text = "Barbacoa: ";
            // 
            // lblKetchup
            // 
            lblKetchup.AutoSize = true;
            lblKetchup.Location = new Point(20, 22);
            lblKetchup.Margin = new Padding(2, 0, 2, 0);
            lblKetchup.Name = "lblKetchup";
            lblKetchup.Size = new Size(57, 15);
            lblKetchup.TabIndex = 0;
            lblKetchup.Text = "Ketchup: ";
            // 
            // btnReparto
            // 
            btnReparto.Location = new Point(193, 222);
            btnReparto.Margin = new Padding(2);
            btnReparto.Name = "btnReparto";
            btnReparto.Size = new Size(108, 35);
            btnReparto.TabIndex = 7;
            btnReparto.Text = "Reparto";
            btnReparto.UseVisualStyleBackColor = true;
            btnReparto.Click += btnReparto_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(48, 284);
            btnCalcular.Margin = new Padding(2);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(116, 43);
            btnCalcular.TabIndex = 8;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(278, 277);
            lblPrecio.Margin = new Padding(2, 0, 2, 0);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(43, 15);
            lblPrecio.TabIndex = 9;
            lblPrecio.Text = "Precio:";
            // 
            // lblIVA
            // 
            lblIVA.AutoSize = true;
            lblIVA.Location = new Point(279, 305);
            lblIVA.Margin = new Padding(2, 0, 2, 0);
            lblIVA.Name = "lblIVA";
            lblIVA.Size = new Size(60, 15);
            lblIVA.TabIndex = 10;
            lblIVA.Text = "IVA (21%):";
            // 
            // lblPvp
            // 
            lblPvp.AutoSize = true;
            lblPvp.Location = new Point(279, 334);
            lblPvp.Margin = new Padding(2, 0, 2, 0);
            lblPvp.Name = "lblPvp";
            lblPvp.Size = new Size(31, 15);
            lblPvp.TabIndex = 11;
            lblPvp.Text = "PVP:";
            // 
            // txtbPrecio
            // 
            txtbPrecio.Location = new Point(346, 269);
            txtbPrecio.Name = "txtbPrecio";
            txtbPrecio.ReadOnly = true;
            txtbPrecio.Size = new Size(100, 23);
            txtbPrecio.TabIndex = 12;
            txtbPrecio.TextChanged += txtbPrecio_TextChanged;
            // 
            // txtbIVA
            // 
            txtbIVA.Location = new Point(346, 298);
            txtbIVA.Name = "txtbIVA";
            txtbIVA.ReadOnly = true;
            txtbIVA.Size = new Size(100, 23);
            txtbIVA.TabIndex = 13;
            // 
            // txtbPVP
            // 
            txtbPVP.Location = new Point(346, 327);
            txtbPVP.Name = "txtbPVP";
            txtbPVP.ReadOnly = true;
            txtbPVP.Size = new Size(100, 23);
            txtbPVP.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(512, 400);
            Controls.Add(txtbPVP);
            Controls.Add(txtbIVA);
            Controls.Add(txtbPrecio);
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
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            gbOpcionesExtra.ResumeLayout(false);
            gbOpcionesExtra.PerformLayout();
            gbSalsas.ResumeLayout(false);
            gbSalsas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMostaza).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBarbacoa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKetchup).EndInit();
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
        private TextBox txtbPrecio;
        private TextBox txtbIVA;
        private TextBox txtbPVP;
    }
}
