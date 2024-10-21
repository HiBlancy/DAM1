namespace Ejercicio2_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bt1_Click(object sender, EventArgs e)
        {
            txtNombre.ReadOnly = true;
        }

        private void bt2_Click(object sender, EventArgs e)
        {
            txtApellido.Enabled = false;
        }

        private void bt3_Click(object sender, EventArgs e)
        {
            String textoMayus = txtNotas.Text;
            String asiganrMayus = textoMayus.ToUpper();
            txtNotas.Text = asiganrMayus;
        }
    }
}
