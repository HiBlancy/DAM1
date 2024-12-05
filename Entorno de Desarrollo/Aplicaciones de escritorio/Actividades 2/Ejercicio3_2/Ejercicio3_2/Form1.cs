namespace Ejercicio3_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(txtComentarios.Text, txtTitulo.Text);
        }
    }
}
