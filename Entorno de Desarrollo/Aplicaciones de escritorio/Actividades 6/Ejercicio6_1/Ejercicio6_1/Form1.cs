using System.DirectoryServices.ActiveDirectory;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Ejercicio6_1
{
    public partial class Form1 : Form
    {
        public float precio;
        public Form1()
        {
            InitializeComponent();
            precio = 8;
            ActualizarPrecio();
        }

        private void lbl1_Click(object sender, EventArgs e)
        {

        }

        private void btnHamb_Click(object sender, EventArgs e)
        {
            FormHamburguesa formHamburguesa = new FormHamburguesa();
            if (formHamburguesa.ShowDialog() == DialogResult.OK)
            {
                // Verifica las selecciones después de que el formulario se haya cerrado
                if (formHamburguesa.rbTernera.Checked || formHamburguesa.rbVegana.Checked)
                {
                    MessageBox.Show("Esta opción tiene un coste adicional de 1€.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    precio += 1;
                    ActualizarPrecio();
                }
            }
        }

        private void btnPan_Click(object sender, EventArgs e)
        {
            FormPan formPan = new FormPan();
            formPan.Show();
        }

        private void btnPatatas_Click(object sender, EventArgs e)
        {
            FormPatatas formPatatas = new FormPatatas();
            if (formPatatas.ShowDialog() == DialogResult.OK)
            {
                if (formPatatas.rbCaseras.Checked)
                {
                    MessageBox.Show("Esta opción tiene un coste adicional de 1€.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    precio += 1;
                    ActualizarPrecio();
                }
            }
        }

        private void btnBebida_Click(object sender, EventArgs e)
        {
            FormBebidas formBebidas = new FormBebidas();
            formBebidas.Show();
        }

        private float descuento = 0;

        private void btnReparto_Click(object sender, EventArgs e)
        {
            FormReparto formReparto = new FormReparto();
            if (formReparto.ShowDialog() == DialogResult.OK)
            {
                if (formReparto.rbRecogida.Checked)
                {
                    descuento = precio * 0.2f;
                    ActualizarPrecio();
                }
            }
        }

        private void cbHambDoble_CheckedChanged(object sender, EventArgs e)
        {
            if (cbHambDoble.Checked)
            {
                precio += 2;
            }
            else
            {
                precio -= 2;
            }

            ActualizarPrecio();
        }

        private void cbExtraQueso_CheckedChanged(object sender, EventArgs e)
        {
            if (cbExtraQueso.Checked)
            {
                precio += 0.5f;
            }
            else
            {
                precio -= 0.5f;
            }

            ActualizarPrecio();
        }

        private void cbExtraPatata_CheckedChanged(object sender, EventArgs e)
        {
            if (cbExtraPatata.Checked)
            {
                precio += 1;
            }
            else
            {
                precio -= 1;
            }

            ActualizarPrecio();
        }

        private void txtbPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private float cantidadKetchup = 0;
        private float cantidadBarbacoa = 0;
        private float cantidadMostaza = 0;

        private void nudKetchup_ValueChanged(object sender, EventArgs e)
        {
            cantidadKetchup = (float)nudKetchup.Value * 0.5f;
            ActualizarPrecio();
        }

        private void nudBarbacoa_ValueChanged(object sender, EventArgs e)
        {
            cantidadBarbacoa = (float)nudBarbacoa.Value * 0.5f;
            ActualizarPrecio();
        }

        private void nudMostaza_ValueChanged(object sender, EventArgs e)
        {
            cantidadMostaza = (float)nudMostaza.Value * 0.5f;
            ActualizarPrecio();
        }

        public void ActualizarPrecio()
        {
            float precioSalsas = cantidadMostaza + cantidadKetchup + cantidadBarbacoa;

            float precioTotal = precio + precioSalsas - descuento;

            txtbPrecio.Text = precioTotal.ToString("F2");
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            float ivaPrecio = precio * 0.21f;

            txtbIVA.Text = ivaPrecio.ToString("F2");

            float precioFinal = precio + ivaPrecio;

            txtbPVP.Text = precioFinal.ToString("F2");
        }
    }
}
