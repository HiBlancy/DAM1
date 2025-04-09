using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulacroEntornos3ev
{
    public class Personaje
    {
        //hay que hacer las clases publicas
        //definir las variables y su constructor y getters y setters
        //para ello se seleccionan los elementos y se va a acciones rapidas
        private String nombre;
        private int vidas;
        private int nivel;

        public Personaje(string nombre, int vidas, int nivel)
        {
            this.nombre = nombre;
            this.vidas = vidas;
            this.nivel = nivel;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public int Vidas { get => vidas; set => vidas = value; }
        public int Nivel { get => nivel; set => nivel = value; }
    }
}
