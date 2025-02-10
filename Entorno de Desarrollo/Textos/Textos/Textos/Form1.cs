using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Textos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string nombre = "Nombre basico";
            string nombreConcatendado = "Nombre" + " " + "Concatenado";

            //da numero para ver la cantidad de caracteres que hay (los espacios tambien cuentan)
            int numeroLetras = nombre.Length;

            //busca la letra s, y si hay varios? que saca
            int dondeEstaLaS = nombre.IndexOf("s"); 
            int dondeEstaElEspacio = nombre.IndexOf(" ");

            //el substring no pilla el ultimo valor
            string nombrePrimera = nombre.Substring(0, dondeEstaElEspacio);

            //cambiar el string, pero y si hay varios?
            nombre = nombre.Replace("basico", "Basico");

            string largo = "En un lugar de la mancha cuyo nombre no quiero acordarme bla bla";
            bool existePatata = largo.Contains("patata");

            bool empiezaConPatata = largo.StartsWith("En una patata de la mancha");
            bool acabaConPatata = largo.EndsWith("de cuyo nombre no quiero saber");

            //nombre.Split(" "); //NO LA VAMOS A VER EN ENTRONOS PERO SI EN JAVA
            //separa todo en una array de objetos, lo corta por el espacio
            //es util contar el numero de palabras
        }
    }
}
