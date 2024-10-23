namespace Ejercicio4_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bttMedia_Click(object sender, EventArgs e)
        {
            double calificacion1 = double.Parse(txtNota1.Text);
            double calificacion2 = double.Parse(txtNota2.Text);

            // Calcular el promedio con decimales
            double promedio = (calificacion1 + calificacion2) / 2.0;

            // Mostrar el promedio en la etiqueta con decimales
            lbResultado.Text = "El promedio es: " + promedio.ToString("F2"); // Formato con 2 decimales
        }
    }
 }
