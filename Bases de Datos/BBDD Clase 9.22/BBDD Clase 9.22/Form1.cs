using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Clase_9._22
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clases.CConexion objetoConexion = new Clases.CConexion();
            objetoConexion.establecerConexion();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            //BBDD_Clase_9.clases.Calumnos objetoAlumnos = new BBDD_Clase_9.clases.Calumnos();
            //objetoAlumnos.guardarAlumnos(txtbNombre, txtbApellidos);
        }
    }
}
