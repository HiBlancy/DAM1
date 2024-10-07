namespace ActividadT4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Lista.Items.Add("Gato");
            Lista.Items.Add("Rata");
            Lista.Items.Add("Hurón");
            Lista.Items.Add("Tortuga");
            Lista.Items.Add("Otro");

            cbSistema.Items.Add("Windows");
            cbSistema.Items.Add("MacOS");
            cbSistema.Items.Add("Linux");
            cbSistema.Items.Add("Otros");

            //nudEdad.Increment = 10; //se mueve de 10 en 10
            nudEdad.InterceptArrowKeys = true; //cambiar num con flechas
            nudEdad.Maximum = 200;
            nudEdad.Minimum = -50;
        }

        private void chbInformatica_CheckedChanged(object sender, EventArgs e)
        {
            MessageBox.Show("Ha cambiado el valor");

            if (chbInformatica.Checked)
            {
                chbActualidad.Checked = true;
            }
            else
            {
                chbActualidad.Checked = false;
            }
        }

        private void rbDam_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDam.Checked)
            {
                MessageBox.Show("Tienes Razón");
            }
        }

        private void Lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Lista.SelectedItems.Contains("Otro"))
            {
                MessageBox.Show("tendras que especifiar");
            }
            if (Lista.SelectedIndex == 2)
            {
                MessageBox.Show("3r elemento seleccionado");
            }
        }

        private void cbSistema_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSistema.SelectedIndex == 1)
            {
                MessageBox.Show("seleccionate 2n elemento");
            }
        }

        private void nudEdad_ValueChanged(object sender, EventArgs e)
        {
            if (nudEdad.Value == 23)
            {
                MessageBox.Show("Lo averiguaste");
            }
        }
    }
}
