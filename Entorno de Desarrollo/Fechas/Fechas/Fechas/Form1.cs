using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fechas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            DateTime fecha1 = new DateTime();

            //fecha de hoy, se guarda la fecha en la que se termino de escribir esa linea de codigo
            DateTime hoy = DateTime.Now; 
            
            //formato ingles, aaaa, mm, dd
            DateTime fechaConcreta = new DateTime(2025, 2, 9);

            //9 febero de 2025, 10h 36m, 0s
            DateTime conHoras = new DateTime(2025, 2, 9, 10, 36, 0);

            //recupera la fecha sin las horas
            DateTime quitarHoras = conHoras.Date;

            //enseña 10/02/2025
            MessageBox.Show(DateTime.Now.ToShortDateString());

            //eseña lunes, 10 de febero de 2025
            MessageBox.Show(DateTime.Now.ToLongDateString());

            //formato de fecha de cualquier pais
            var culturaEEUU = new System.Globalization.CultureInfo("en-US");
            var culturaLetonia = new System.Globalization.CultureInfo("lv-LV");
            MessageBox.Show(DateTime.Now.ToString(culturaLetonia.DateTimeFormat));

            DateTime cumple = new DateTime(2001, 08, 17, 17, 15, 0);
            //pasare d minuscula entient que lo quieres en foramt corto
            //D mayuscula -> formato largo
            //F -> fecha y hora completas
            //y -> año / mes
            MessageBox.Show(cumple.ToString("d"));

            //establecer formatos personalizados
            //d -> dias. M -> meses. y -> anios. H -> horas. m -> minutos. s -> segundos
            MessageBox.Show(cumple.ToString("MM-dd-yyyy"));

            //CONSTRUIR FECHAS
            string fechaEscrita = "10-02-2025";
            //recibe un string y lo convierte en la fecha del formato de cierto pais
            DateTime fechaTransformada = DateTime.Parse(fechaEscrita, culturaEEUU.DateTimeFormat);

            //variable en la que voy a intenar converitr la fecha
            DateTime intentoDeConvertir;

            //no lo va a pedir
            if (DateTime.TryParse(
                //lo que quiero convertir
                fechaEscrita,
                //formato al que lo quiero convertir
                culturaEEUU.DateTimeFormat,
                //formato que voy a recibir en caso de no conseguirlo con el anterior
                System.Globalization.DateTimeStyles.None,
                //la variable de salida en la que me voy a guardar la fecha convertida
                out intentoDeConvertir))
            {
                //lo muestro por pantalla si lo consigo
                MessageBox.Show(intentoDeConvertir.ToString());
            }
            else
            {
                //mensaje de error
                MessageBox.Show("Fecha mal dada");
            }
        }
    }
}
