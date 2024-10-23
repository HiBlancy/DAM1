namespace Ejercicio1_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            // Guardar el texto de la primera caja temporalmente
            string temp = txtA.Text;

            // Intercambiar los valores de las dos cajas de texto
            txtA.Text = txtB.Text;
            txtB.Text = temp;
        }
    }
}
