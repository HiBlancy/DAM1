using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoNotas
{
    public class AlumnoModel: IComparable
    {
        private int identificador;
        private String apellidos;
        private String nombre;
        private float nota1;
        private float nota2;
        private float nota3;
        private float notaMedia;

        public int Identificador { get => identificador; set => identificador = value; }
        public string Apellidos { get => apellidos; set => apellidos = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public float Nota1 { get => nota1; set => nota1 = value; }
        public float Nota2 { get => nota2; set => nota2 = value; }
        public float Nota3 { get => nota3; set => nota3 = value; }
        public float NotaMedia { get => notaMedia; set => notaMedia = value; }

        public AlumnoModel(int identificador, string apellidos, 
            string nombre, float nota1, float nota2, 
            float nota3)
        {
            this.identificador = identificador;
            this.apellidos = apellidos;
            this.nombre = nombre;
            this.nota1 = nota1;
            this.nota2 = nota2;
            this.nota3 = nota3;
            this.notaMedia = calcularNotaMedia();
        }

        public AlumnoModel()
        {

        }


        public float calcularNotaMedia()
        {
            return (nota1 + nota2 + nota3) / 3;
        }

        public int CompareTo(object obj)
        {
            AlumnoModel miAlumno = (AlumnoModel)obj;
            return apellidos.CompareTo(miAlumno.apellidos);
        }
    }


}
