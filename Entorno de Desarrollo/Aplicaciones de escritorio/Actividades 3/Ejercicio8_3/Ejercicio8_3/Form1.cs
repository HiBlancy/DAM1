namespace Ejercicio8_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPiedra_Click(object sender, EventArgs e)
        {
             Jugar("piedra");
        }

        private void btnPapel_Click(object sender, EventArgs e)
        {
            Jugar("papel");
        }

        private void btnTijera_Click(object sender, EventArgs e)
        {
            Jugar("tijera");
        }

        private void Jugar(string eleccionJugador)
        {
            // Elección de la computadora al azar
            string[] opciones = { "piedra", "papel", "tijera" };
            Random rand = new Random();
            int indexComputadora = rand.Next(opciones.Length);
            string eleccionComputadora = opciones[indexComputadora];

            // Determinar el resultado
            string resultado = DeterminarGanador(eleccionJugador, eleccionComputadora);

            // Mostrar el resultado
            lblResultado.Text = $"Jugador: {eleccionJugador}. Computadora: {eleccionComputadora}. {resultado}";
        }

        private string DeterminarGanador(string jugador, string computadora)
        {
            if (jugador == computadora)
            {
                return "Empate";
            }
            else if ((jugador == "piedra" && computadora == "tijera") ||
                     (jugador == "papel" && computadora == "piedra") ||
                     (jugador == "tijera" && computadora == "papel"))
            {
                return "Jugador gana";
            }
            else
            {
                return "Jugador pierde";
            }
        }
    }
}
