namespace Ejercicio3_3
{
    public partial class Form1 : Form
    {
        string clave = "123clave";
        public Form1()
        {
            InitializeComponent();

            txtClave.UseSystemPasswordChar = true;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (clave == txtClave.Text)
            {
                lbResultado.Text = "correcto";
            }
            else
            {
                lbResultado.Text = "incorrecto";
            }
        }
    }
}
