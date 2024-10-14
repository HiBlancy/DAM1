namespace Ejericio2_5
{
    public partial class Form1 : Form
    {

        int precio = 0;
        public Form1()
        {
            InitializeComponent();

            cbTalla.Items.Add("36");
            cbTalla.Items.Add("38");
            cbTalla.Items.Add("40");
            cbTalla.Items.Add("42");
            cbTalla.Items.Add("44");
        }

        private void cbTalla_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void imgRojo_Click(object sender, EventArgs e)
        {
            precio = 75;
            lblPrecioFinal.Text = precio.ToString();
        }

        private void imgVerde_Click(object sender, EventArgs e)
        {
            precio = 80;
            lblPrecioFinal.Text = precio.ToString();
        }

        private void imgAzul_Click(object sender, EventArgs e)
        {
            precio = 85;
            lblPrecioFinal.Text = precio.ToString();
        }

        private void imgNegro_Click(object sender, EventArgs e)
        {
            precio = 90;
            lblPrecioFinal.Text = precio.ToString();
        }

        private void cbCompostura_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCompostura.Checked)
            {
                precio = precio + 10;
                lblPrecioFinal.Text = precio.ToString();
            }
            else
            {
                precio = precio - 10;
                lblPrecioFinal.Text = precio.ToString();
            }

        }
        private void rbCorreo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCorreo.Checked)
            {
                precio = precio + 5;
                lblPrecioFinal.Text = precio.ToString(); //añadir texto
            }
            else
            {
                precio = precio - 5;
                lblPrecioFinal.Text = precio.ToString();
            }

        }
        private void rbExpress_CheckedChanged(object sender, EventArgs e)
        {
            if (rbExpress.Checked)
            {
                precio = precio + 15;
                lblPrecioFinal.Text = precio.ToString(); //añadir texto
            }
            else
            {
                precio = precio - 15;
                lblPrecioFinal.Text = precio.ToString();
            }
        }

        private void lblPrecioFinal_Click(object sender, EventArgs e)
        {

        }

        private void gbEntrega_Enter(object sender, EventArgs e)
        {

        }
    }
}
