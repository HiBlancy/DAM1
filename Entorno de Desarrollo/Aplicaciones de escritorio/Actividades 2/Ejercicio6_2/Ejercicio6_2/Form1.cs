namespace Ejercicio6_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            lb1.MouseHover += new EventHandler(Label_MouseHover);
            lb2.MouseHover += new EventHandler(Label_MouseHover);
            lb3.MouseHover += new EventHandler(Label_MouseHover);
            lb4.MouseHover += new EventHandler(Label_MouseHover);
            lb5.MouseHover += new EventHandler(Label_MouseHover);
            lb6.MouseHover += new EventHandler(Label_MouseHover);
            lb7.MouseHover += new EventHandler(Label_MouseHover);
            lb8.MouseHover += new EventHandler(Label_MouseHover);
            lb9.MouseHover += new EventHandler(Label_MouseHover);
            lb10.MouseHover += new EventHandler(Label_MouseHover);
        }

        private void Label_MouseHover(object sender, EventArgs e)
        {
            Label etiqueta = sender as Label;  // Convertir el objeto sender a Label
            txtNumero.Text += etiqueta.Text;   // Añadir el número al cuadro de texto
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtNumero.Clear();
        }
    }
}
