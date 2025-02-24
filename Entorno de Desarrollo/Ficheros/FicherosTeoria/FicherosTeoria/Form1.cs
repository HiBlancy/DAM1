namespace FicherosTeoria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPulsa_Click(object sender, EventArgs e)
        {
            //StreamWriter flujoSalida = File.CreateText(@"C:\Users\IevaRituma\Desktop\DAM\Entorno de Desarrollo\Ficheros\Mi Archivo.txt");

            //flujoSalida.WriteLine("Este archivo");
            //flujoSalida.WriteLine("contiene 3");
            //flujoSalida.WriteLine("lineas de texto");

            ////flujoSalida.Write("Este archivo contiene 3 lineas de texto");

            //flujoSalida.Close();

            //StreamReader flujoEntrada = File.OpenText(@"C:\Users\IevaRituma\Desktop\DAM\Entorno de Desarrollo\Ficheros\Mi Archivo.txt");

            //String linea;
            //linea = flujoEntrada.ReadLine();
            //while(linea != null)
            //{
            //    txtLineas.AppendText(linea + "\r\n");
            //    linea = flujoEntrada.ReadLine();
            //}

            //flujoEntrada.Close();


            //---------------

            /*
            bool encontrado = false;

            StreamReader flujoEntradaBusqueda = File.OpenText(@"C:\Users\IevaRituma\Desktop\DAM\Entorno de Desarrollo\Ficheros\Notas.txt");

            String lineaBusqueda;
            lineaBusqueda = flujoEntradaBusqueda.ReadLine();
            while (lineaBusqueda != null)
            {
                String[] trocitos = lineaBusqueda.Split(',');
                if (trocitos[0] == "Ricardo Sornosa")
                {
                    encontrado = true;
                }
                lineaBusqueda = flujoEntradaBusqueda.ReadLine();
            }
            if (!encontrado)
            {
                MessageBox.Show("No se ha encontrado");
            }
            flujoEntradaBusqueda.Close();
            */

        }
    }
}
