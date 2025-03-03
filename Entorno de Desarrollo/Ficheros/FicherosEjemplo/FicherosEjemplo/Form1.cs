namespace FicherosEjemplo
{
    public partial class Form1 : Form
    {

        private String rutaEscritura;
        private String rutaLectura;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            String nombre = txtNombre.Text;
            String anotaciones = txtAnotaciones.Text;
            double notaFinal = (double)nudNotaFinal.Value;

            AlumnoModel miAlumno = new AlumnoModel(nombre, anotaciones, notaFinal);

            if (sfdGuardar.ShowDialog() == DialogResult.OK)
            {
                rutaEscritura = sfdGuardar.FileName;

                if (rutaEscritura == null)
                {
                    MessageBox.Show("mal");
                }
                else
                {
                    //CrateText en vez del AppentText para borrar lo escrito y substiturlo
                    StreamWriter salida = File.AppendText(rutaEscritura);
                    salida.WriteLine(miAlumno.Nombre + ";" + miAlumno.Anotaciones + ";" + miAlumno.NotaFinal);
                    salida.Close();
                }
            }

            limpiar();
        }

        private void limpiar()
        {
            txtNombre.Clear();
            txtAnotaciones.Clear();
            nudNotaFinal.Value = 0;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (ofdCargar.ShowDialog() == DialogResult.OK)
            {
                rutaLectura = ofdCargar.FileName;

                if (rutaLectura == null)
                {
                    MessageBox.Show("MAL");
                }
                else
                {
                    StreamReader entrada = File.OpenText(rutaLectura);
                    String linea = entrada.ReadLine();

                    while (linea != null)
                    {
                        String[] trocitos = linea.Split(';');
                        String nombre = trocitos[0];
                        String anotaciones = trocitos[1];

                        double notaFinal = double.Parse(trocitos[2]);

                        AlumnoModel miAlumno = new AlumnoModel(nombre, anotaciones, notaFinal);

                        txtNombre.Text = miAlumno.Nombre;
                        txtAnotaciones.Text = miAlumno.Anotaciones;
                        nudNotaFinal.Value = (decimal)miAlumno.NotaFinal;

                        linea = entrada.ReadLine();
                    }
                    entrada.Close();
                }
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            //directorios o carpetas
            String[] directorios = Directory.GetDirectories(txtRuta.Text);
            for(int i = 0; i < directorios.Length; i++)
            {
                String[] trocitos = directorios[i].Split('\\');
                int ultimaPosicion = trocitos.Length - 1;
                String nombre = trocitos[ultimaPosicion];
                txtCarpetas.AppendText(directorios[i] + "\r\n");
            }

            //archivos
            String[] archivos = Directory.GetFiles(txtRuta.Text);
            for(int i = 0; i < archivos.Length; i++)
            {
                txtArchivos.AppendText(archivos[i] + "\r\n");
            }
        }
    }
}
