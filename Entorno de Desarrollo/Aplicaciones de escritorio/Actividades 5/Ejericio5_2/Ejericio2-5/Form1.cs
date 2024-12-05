using Ejericio2_5.Properties;

namespace Ejericio2_5
{
    public partial class Entrega : Form
    {

        private double precio = 0;
        private double precioConDescuento = 0;
        private bool descuentoActivo = false;
        public Entrega()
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
            imgFinal.Image = Resources.rojo;
        }

        private void imgVerde_Click(object sender, EventArgs e)
        {
            precio = 80;
            imgFinal.Image = Resources.verde;
        }

        private void imgAzul_Click(object sender, EventArgs e)
        {

            imgFinal.Image = Resources.azul;
        }

        private void imgNegro_Click(object sender, EventArgs e)
        {
            precio = 90;
            imgFinal.Image = Resources.negro;
        }

        private void cbCompostura_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCompostura.Checked)
            {
                precio += 10;
            }
            else
            {
                precio -= 10;
            }
            lblPrecioFinal.Text = precio.ToString();
        }
        private void rbCorreo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCorreo.Checked)
            {
                precio += 5;
                MessageBox.Show("El paquete se encargará en 10 dias laborales");
            }
            else
            {
                precio -= 5;
            }
            lblPrecioFinal.Text = precio.ToString();
        }
        private void rbExpress_CheckedChanged(object sender, EventArgs e)
        {
            if (rbExpress.Checked)
            {
                precio += 15;
                MessageBox.Show("El paquete se encargará en 24 horas");
            }
            else
            {
                precio -= 15;
            }
            lblPrecioFinal.Text = precio.ToString();
        }

        private void lblPrecioFinal_Click(object sender, EventArgs e)
        {

        }

        private void gbEntrega_Enter(object sender, EventArgs e)
        {

        }

        private void rbRecogida_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void nudUnidades_ValueChanged(object sender, EventArgs e)
        {
            if (cbCompostura.Checked)
            {
                precio = ((precio + 10) * Convert.ToDouble(nudUnidades.Value));
            }
            else
            {
                precio = precio * Convert.ToDouble(nudUnidades.Value);
            }
        }

        private void dtFechaCompra_ValueChanged(object sender, EventArgs e)
        {
            if((dtFechaCompra.Value.Day > 7 && dtFechaCompra.Value.Month == 1) && 
                (dtFechaCompra.Value.Day <= 31 && dtFechaCompra.Value.Month == 1))
            {
                if(!descuentoActivo)
                {
                    precioConDescuento = precio * 0.85;
                    descuentoActivo = true;
                    lblPrecioFinal.Text = precioConDescuento.ToString();
                }               
            }
            else
            {
                if(descuentoActivo)
                {
                    descuentoActivo = false;
                    lblPrecioFinal.Text = precio.ToString();
                }           
            }
            
        }
    }
}
