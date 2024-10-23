namespace Ejercicio5_3
{
    public partial class Form1 : Form
    {
        private bool convertirCaF = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1C_Click(object sender, EventArgs e)
        {
            double gradosC = double.Parse(txtC.Text);
            gradosC += 1;
            txtC.Text = gradosC.ToString();
        }

        private void btn1F_Click(object sender, EventArgs e)
        {
            double gradosF = double.Parse(txtF.Text);
            gradosF += 1;
            txtF.Text = gradosF.ToString();
        }

        private void btnCaF_Click(object sender, EventArgs e)
        {
            convertirCaF = true;
            txtC.Enabled = true;
            txtF.Enabled = false;
        }

        private void btnFaC_Click(object sender, EventArgs e)
        {
            convertirCaF = false;
            txtC.Enabled = false;
            txtF.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (convertirCaF)
            {
                // Convertir de Centígrados a Fahrenheit
                double gradosC = double.Parse(txtC.Text);
                double gradosF = (gradosC * 9 / 5) + 32;
                txtF.Text = gradosF.ToString("F2"); // Formato con 2 decimales
            }
            else
            {
                // Convertir de Fahrenheit a Centígrados
                double gradosF = double.Parse(txtF.Text);
                double gradosC = (gradosF - 32) * 5 / 9;
                txtC.Text = gradosC.ToString("F2"); // Formato con 2 decimales
            }
        }
    }
}
