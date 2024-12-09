using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tema4_POOyArrays
{
    public partial class VentanaPadre : Form
    {

        public Sala[] cine = new Sala[4];
        public VentanaPadre()
        {
            InitializeComponent();
        }

        private void configurarSalasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 ventanaConfigurarSalas = new Form1(cine);
            ventanaConfigurarSalas.MdiParent = this;
            ventanaConfigurarSalas.Show();
        }

        private void venderEntradasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 ventanaVederEntradas = new Form2(cine);
            ventanaVederEntradas.MdiParent = this;
            ventanaVederEntradas.Show();
        }
    }
}
