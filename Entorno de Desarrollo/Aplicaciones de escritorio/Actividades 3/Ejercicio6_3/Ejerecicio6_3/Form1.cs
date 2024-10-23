namespace Ejerecicio6_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            // Crear un generador de num aleatorios
            Random rand = new Random();

            int paloNumero = rand.Next(1, 5); // Genera un num entre 1 y 4
            string palo = "";

            // Convertir el num en palo
            switch (paloNumero)
            {
                case 1:
                    palo = "Corazón";
                    break;
                case 2:
                    palo = "Diamante";
                    break;
                case 3:
                    palo = "Trébol";
                    break;
                case 4:
                    palo = "Pica";
                    break;
            }

            int valorNumero = rand.Next(1, 14); // Genera un num entre 1 y 13
            string valor = "";

            // Convertir el num en valor de carta
            switch (valorNumero)
            {
                case 1:
                    valor = "As";
                    break;
                case 11:
                    valor = "J";
                    break;
                case 12:
                    valor = "Q";
                    break;
                case 13:
                    valor = "K";
                    break;
                default:
                    valor = valorNumero.ToString(); //num del 2 al 10
                    break;
            }

            // Mostrar el resultado 
            lblCarta.Text = $"Carta: {valor} de {palo}";
        }
    }
}
