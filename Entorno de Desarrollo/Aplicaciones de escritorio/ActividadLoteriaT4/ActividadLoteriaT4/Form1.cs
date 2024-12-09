using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ActividadLoteriaT4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtBnum1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnComprobar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener los números ingresados por el usuario
                int[] numerosUsuario = ObtenerNumerosUsuario();

                // Generar la combinación ganadora
                int[] combinacionGanadora = GenerarCombinacionGanadora();

                // Mostrar los resultados
                MessageBox.Show($"Tus números son: {string.Join(", ", numerosUsuario)}", "Tus Números");
                MessageBox.Show($"La combinación ganadora es: {string.Join(", ", combinacionGanadora)}", "Combinación Ganadora");

                // Calcular los aciertos
                int aciertos = CalcularAciertos(numerosUsuario, combinacionGanadora);

                // Mostrar el número de aciertos
                MessageBox.Show($"¡Has acertado {aciertos} número(s)!", "Resultado");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        private int[] ObtenerNumerosUsuario()
        {
            TextBox[] textBoxes = {txtBnum1, txtBnum2, txtBnum3, txtBnum4, txtBnum5, txtBnum6 };
            int[] numerosUsuario = new int[6];

            for (int i = 0; i < textBoxes.Length; i++)
            {
                if (!int.TryParse(textBoxes[i].Text, out int numero) || numero < 1 || numero > 49)
                {
                    throw new Exception($"El valor en el espacio {i + 1} no es válido. Ingresa un número entre 1 y 49.");
                }

                if (numerosUsuario.Contains(numero))
                {
                    throw new Exception($"El número {numero} está repetido. Por favor, ingresa números únicos.");
                }

                numerosUsuario[i] = numero;
            }

            Array.Sort(numerosUsuario);
            return numerosUsuario;
        }

        private int[] GenerarCombinacionGanadora()
        {
            int[] combinacionGanadora = new int[6];
            Random random = new Random();
            int indice = 0;

            while (indice < 6)
            {
                int numeroAleatorio = random.Next(1, 50); // Generar números entre 1 y 49

                 if (!combinacionGanadora.Contains(numeroAleatorio))
                 {
                     combinacionGanadora[indice] = numeroAleatorio;
                     indice++;
                 }
            }

            Array.Sort(combinacionGanadora); // Ordenar de menor a mayor
            return combinacionGanadora;
        }

        private int CalcularAciertos(int[] numerosUsuario, int[] combinacionGanadora)
        {
            return numerosUsuario.Count(numero => combinacionGanadora.Contains(numero));
        }

        private void btnReiniciar_Click_1(object sender, EventArgs e)
        {
            // Limpiar los TextBoxes
            TextBox[] textBoxes = { txtBnum1, txtBnum2, txtBnum3, txtBnum4, txtBnum5, txtBnum6 };

            foreach (var textBox in textBoxes)
            {
                textBox.Clear();
            }
        }
    }
}