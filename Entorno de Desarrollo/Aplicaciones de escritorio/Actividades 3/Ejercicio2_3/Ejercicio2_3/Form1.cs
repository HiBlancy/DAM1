namespace Ejercicio2_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCombina_Click(object sender, EventArgs e)
        {
            string temp1 = txtPalabra1.Text;
            string temp2 = txtPalabra2.Text;

            txtResultado.Text = temp1 + temp2;
        }
    }
}
