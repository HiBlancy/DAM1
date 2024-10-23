namespace Ejercicio9_3
{
    public partial class Form1 : Form
    {

        private int total = 0;  // Total acumulado
        private string operacion = "";  // Operación actual
        public Form1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, EventArgs e)
        {
            // Convertir el botón presionado en un objeto Button
            Button button = (Button)sender;

            // Determinar el nombre del botón presionado
            switch (button.Name)
            {
                case "btn0":
                case "btn1":
                case "btn2":
                case "btn3":
                case "btn4":
                case "btn5":
                case "btn6":
                case "btn7":
                case "btn8":
                case "btn9":
                    txtMath.Text += button.Text; // Agregar el dígito a la pantalla
                    break;

                case "btnPlus":
                    if (int.TryParse(txtMath.Text, out int numeroSuma))
                    {
                        total += numeroSuma; // Sumar al total
                        txtMath.Text = ""; // Limpiar pantalla para el siguiente número
                        operacion = "+"; // Guardar la operación
                    }
                    break;

                case "btnMinus":
                    if (int.TryParse(txtMath.Text, out int numeroResta))
                    {
                        total += numeroResta; // Sumar al total
                        txtMath.Text = ""; // Limpiar pantalla para el siguiente número
                        operacion = "-"; // Guardar la operación
                    }
                    break;

                case "btnEqual":
                    if (int.TryParse(txtMath.Text, out int numeroIgual))
                    {
                        if (operacion == "+")
                        {
                            total += numeroIgual; // Sumar al total
                        }
                        else if (operacion == "-")
                        {
                            total -= numeroIgual; // Restar del total
                        }
                    }
                    // Mostrar total en la pantalla
                    txtMath.Text = total.ToString();
                    break;

                case "btnBorrar":
                    txtMath.Text = ""; // Limpiar pantalla
                    total = 0; // Restablecer total a cero
                    operacion = ""; // Limpiar operación actual
                    break;

                case "btnMultiplicacion":
                    if (int.TryParse(txtMath.Text, out int numeroMultiplicacion))
                    {
                        total = (total == 0) ? numeroMultiplicacion : total * numeroMultiplicacion; // Multiplicar al total
                        txtMath.Text = ""; // Limpiar pantalla para el siguiente número
                        operacion = "*"; // Guardar la operación
                    }
                    break;

                case "btnDivision":
                    if (int.TryParse(txtMath.Text, out int numeroDivision) && numeroDivision != 0)
                    {
                        total = (total == 0) ? numeroDivision : total / numeroDivision; // Dividir el total
                        txtMath.Text = ""; // Limpiar pantalla para el siguiente número
                        operacion = "/"; // Guardar la operación
                    }
                    else if (numeroDivision == 0)
                    {
                        MessageBox.Show("No se puede dividir por cero."); // Mensaje de error
                    }
                    break;
            }
        }
    }
}
