namespace Ejercicio7_3
{
    public partial class Form1 : Form
    {
        // Combinacion correcta
        private string combinacionCorrecta = "321";
        // Almacen de la combinacion del usuario
        private string combinacionIngresada = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            combinacionIngresada = "";
            lbl1.Text = "";
            btn1.Enabled = true;
            btn2.Enabled = true;
            btn3.Enabled = true;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            AgregarNumero("1");
            btn1.Enabled = false; // Desactiva el botón
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            AgregarNumero("2");
            btn2.Enabled = false; // Desactiva el botón
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            AgregarNumero("3");
            btn3.Enabled = false; // Desactiva el botón
        }

        private void AgregarNumero(string numero)
        {
            combinacionIngresada += numero;

            // Verifica si la combinación ingresada es correcta
            if (combinacionIngresada.Length == 3)
            {
                if (combinacionIngresada == combinacionCorrecta)
                {
                    lbl1.Text = "Has acertado";
                }
                else
                {
                    lbl1.Text = "Incorrecta";
                }
            }
        }
    }
}
