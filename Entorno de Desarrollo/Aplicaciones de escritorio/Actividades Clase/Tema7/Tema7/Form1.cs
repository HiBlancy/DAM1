namespace Tema7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ventanaHija calculadora = new ventanaHija();
            calculadora.MdiParent = this;  
            calculadora.Show();
        }

        private void tsIconos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Icono");
        }
    }
}
