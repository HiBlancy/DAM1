namespace Tema6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MessageBoxButtons bottonesParaElMensaje = MessageBoxButtons.YesNoCancel; //viene default con 3 opciones 
            MessageBoxIcon iconoParaEleMensaje = MessageBoxIcon.Error; //icono en el mensaje
            MessageBoxDefaultButton pretederminado = MessageBoxDefaultButton.Button2; //el que se pinte
            MessageBoxOptions opciones = MessageBoxOptions.RightAlign;

            //inicializar
            MessageBox.Show("Hola", 
                "Mensaje de bienvenida", 
                bottonesParaElMensaje, 
                iconoParaEleMensaje, 
                pretederminado,
                opciones);

            Form2 ventanaNueva = new Form2();

            //Ejectar como no modal
            ventanaNueva.Show();

            ////Ejectar como modal
            //ventanaNueva.ShowDialog();

            //Ventana de acerca de
            AboutBox1 acercaDe = new AboutBox1();
            acercaDe.Show();

            ColorDialog color = new ColorDialog();
            color.ShowDialog();
            FolderBrowserDialog folder = new FolderBrowserDialog();
            folder.ShowDialog();
            FontDialog font = new FontDialog();
            font.ShowDialog();
            //PageSetupDialog pageSetup = new PageSetupDialog();
            //pageSetup.ShowDialog();
            PrintDialog printDialog = new PrintDialog();
            printDialog.ShowDialog();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
