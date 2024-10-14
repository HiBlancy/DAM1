namespace Tema5
{
    public partial class Form1 : Form
    {
        int contador;
        public Form1()
        {
            InitializeComponent();
            dtpFecha.CustomFormat = "yyyy/MM/dd";
        }

        private void dtpFecha_ValueChanged(object sender, EventArgs e)
        {
            MessageBox.Show("" + dtpFecha.Value);

        }

        private void mcFecha_DateChanged(object sender, DateRangeEventArgs e)
        {
            MessageBox.Show("" + mcFecha.SelectionRange);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Has hecho click en la imagen");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            contador++;
            lblContador.Text = contador.ToString();
        }
    }
}
