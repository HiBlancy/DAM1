
namespace Examen1
{
  partial class EJERCICIO2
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbPrecio = new System.Windows.Forms.Label();
            this.cbDestino = new System.Windows.Forms.ComboBox();
            this.nudPersonas = new System.Windows.Forms.NumericUpDown();
            this.nudDias = new System.Windows.Forms.NumericUpDown();
            this.dtFecha = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbIdayVuelta = new System.Windows.Forms.RadioButton();
            this.rbIda = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chTodo = new System.Windows.Forms.CheckBox();
            this.chExcursion = new System.Windows.Forms.CheckBox();
            this.chCoche = new System.Windows.Forms.CheckBox();
            this.chTraslado = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.pbQR = new System.Windows.Forms.PictureBox();
            this.sfdGuardar = new System.Windows.Forms.SaveFileDialog();
            this.btnGuardarTodo = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudPersonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDias)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbQR)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 52);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Destino:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(538, 52);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Personas:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(90, 135);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha Inicio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(558, 135);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Dias:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(318, 422);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Precio Final:";
            // 
            // lbPrecio
            // 
            this.lbPrecio.AutoSize = true;
            this.lbPrecio.Location = new System.Drawing.Point(464, 422);
            this.lbPrecio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(0, 20);
            this.lbPrecio.TabIndex = 5;
            // 
            // cbDestino
            // 
            this.cbDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDestino.FormattingEnabled = true;
            this.cbDestino.Items.AddRange(new object[] {
            "París",
            "Londres",
            "Roma"});
            this.cbDestino.Location = new System.Drawing.Point(189, 43);
            this.cbDestino.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbDestino.Name = "cbDestino";
            this.cbDestino.Size = new System.Drawing.Size(310, 28);
            this.cbDestino.TabIndex = 6;
            // 
            // nudPersonas
            // 
            this.nudPersonas.Location = new System.Drawing.Point(646, 52);
            this.nudPersonas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nudPersonas.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudPersonas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPersonas.Name = "nudPersonas";
            this.nudPersonas.Size = new System.Drawing.Size(102, 26);
            this.nudPersonas.TabIndex = 7;
            this.nudPersonas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudDias
            // 
            this.nudDias.Location = new System.Drawing.Point(646, 125);
            this.nudDias.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nudDias.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudDias.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDias.Name = "nudDias";
            this.nudDias.Size = new System.Drawing.Size(105, 26);
            this.nudDias.TabIndex = 8;
            this.nudDias.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dtFecha
            // 
            this.dtFecha.Location = new System.Drawing.Point(201, 126);
            this.dtFecha.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtFecha.Name = "dtFecha";
            this.dtFecha.Size = new System.Drawing.Size(298, 26);
            this.dtFecha.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbIdayVuelta);
            this.groupBox1.Controls.Add(this.rbIda);
            this.groupBox1.Location = new System.Drawing.Point(90, 205);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(300, 154);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TIPO VIAJE";
            // 
            // rbIdayVuelta
            // 
            this.rbIdayVuelta.AutoSize = true;
            this.rbIdayVuelta.Location = new System.Drawing.Point(70, 94);
            this.rbIdayVuelta.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbIdayVuelta.Name = "rbIdayVuelta";
            this.rbIdayVuelta.Size = new System.Drawing.Size(118, 24);
            this.rbIdayVuelta.TabIndex = 1;
            this.rbIdayVuelta.TabStop = true;
            this.rbIdayVuelta.Text = "Ida y Vuelta";
            this.rbIdayVuelta.UseVisualStyleBackColor = true;
            // 
            // rbIda
            // 
            this.rbIda.AutoSize = true;
            this.rbIda.Location = new System.Drawing.Point(70, 58);
            this.rbIda.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rbIda.Name = "rbIda";
            this.rbIda.Size = new System.Drawing.Size(57, 24);
            this.rbIda.TabIndex = 0;
            this.rbIda.TabStop = true;
            this.rbIda.Text = "Ida";
            this.rbIda.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chTodo);
            this.groupBox2.Controls.Add(this.chExcursion);
            this.groupBox2.Controls.Add(this.chCoche);
            this.groupBox2.Controls.Add(this.chTraslado);
            this.groupBox2.Location = new System.Drawing.Point(399, 205);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(369, 154);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "EXTRAS";
            // 
            // chTodo
            // 
            this.chTodo.AutoSize = true;
            this.chTodo.Location = new System.Drawing.Point(213, 94);
            this.chTodo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chTodo.Name = "chTodo";
            this.chTodo.Size = new System.Drawing.Size(130, 24);
            this.chTodo.TabIndex = 3;
            this.chTodo.Text = "Todo Incluido";
            this.chTodo.UseVisualStyleBackColor = true;
            // 
            // chExcursion
            // 
            this.chExcursion.AutoSize = true;
            this.chExcursion.Location = new System.Drawing.Point(213, 32);
            this.chExcursion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chExcursion.Name = "chExcursion";
            this.chExcursion.Size = new System.Drawing.Size(104, 24);
            this.chExcursion.TabIndex = 2;
            this.chExcursion.Text = "Excursión";
            this.chExcursion.UseVisualStyleBackColor = true;
            // 
            // chCoche
            // 
            this.chCoche.AutoSize = true;
            this.chCoche.Location = new System.Drawing.Point(32, 94);
            this.chCoche.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chCoche.Name = "chCoche";
            this.chCoche.Size = new System.Drawing.Size(137, 24);
            this.chCoche.TabIndex = 1;
            this.chCoche.Text = "Alquiler Coche";
            this.chCoche.UseVisualStyleBackColor = true;
            // 
            // chTraslado
            // 
            this.chTraslado.AutoSize = true;
            this.chTraslado.Location = new System.Drawing.Point(32, 32);
            this.chTraslado.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chTraslado.Name = "chTraslado";
            this.chTraslado.Size = new System.Drawing.Size(96, 24);
            this.chTraslado.TabIndex = 0;
            this.chTraslado.Text = "Traslado";
            this.chTraslado.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(94, 405);
            this.btnCalcular.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(135, 52);
            this.btnCalcular.TabIndex = 12;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.Location = new System.Drawing.Point(90, 491);
            this.btnReiniciar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(150, 57);
            this.btnReiniciar.TabIndex = 13;
            this.btnReiniciar.Text = "REINICIAR";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(612, 589);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(156, 57);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "GUARDAR";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Visible = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // pbQR
            // 
            this.pbQR.Image = global::Examen1.Properties.Resources.imagenQR;
            this.pbQR.Location = new System.Drawing.Point(612, 405);
            this.pbQR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbQR.Name = "pbQR";
            this.pbQR.Size = new System.Drawing.Size(150, 143);
            this.pbQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbQR.TabIndex = 15;
            this.pbQR.TabStop = false;
            this.pbQR.Visible = false;
            // 
            // btnGuardarTodo
            // 
            this.btnGuardarTodo.Location = new System.Drawing.Point(90, 589);
            this.btnGuardarTodo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGuardarTodo.Name = "btnGuardarTodo";
            this.btnGuardarTodo.Size = new System.Drawing.Size(255, 57);
            this.btnGuardarTodo.TabIndex = 16;
            this.btnGuardarTodo.Text = "GUARDAR DATOS VIAJE";
            this.btnGuardarTodo.UseVisualStyleBackColor = true;
            this.btnGuardarTodo.Click += new System.EventHandler(this.btnGuardarTodo_Click);
            // 
            // EJERCICIO2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 692);
            this.Controls.Add(this.btnGuardarTodo);
            this.Controls.Add(this.pbQR);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnReiniciar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dtFecha);
            this.Controls.Add(this.nudDias);
            this.Controls.Add(this.nudPersonas);
            this.Controls.Add(this.cbDestino);
            this.Controls.Add(this.lbPrecio);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "EJERCICIO2";
            this.Text = "VIAJE";
            ((System.ComponentModel.ISupportInitialize)(this.nudPersonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDias)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbQR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label lbPrecio;
    private System.Windows.Forms.ComboBox cbDestino;
    private System.Windows.Forms.NumericUpDown nudPersonas;
    private System.Windows.Forms.NumericUpDown nudDias;
    private System.Windows.Forms.DateTimePicker dtFecha;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.RadioButton rbIdayVuelta;
    private System.Windows.Forms.RadioButton rbIda;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.CheckBox chTodo;
    private System.Windows.Forms.CheckBox chExcursion;
    private System.Windows.Forms.CheckBox chCoche;
    private System.Windows.Forms.CheckBox chTraslado;
    private System.Windows.Forms.Button btnCalcular;
    private System.Windows.Forms.Button btnReiniciar;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.PictureBox pbQR;
    private System.Windows.Forms.SaveFileDialog sfdGuardar;
    private System.Windows.Forms.Button btnGuardarTodo;
  }
}