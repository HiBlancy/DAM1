using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenBases
{
    public class Practicas
    {
        private String alumno;
        private String empresa;

        public Practicas(string alumno, string empresa)
        {
            this.alumno = alumno;
            this.empresa = empresa;
        }

        public string Alumno { get => alumno; set => alumno = value; }
        public string Empresa { get => empresa; set => empresa = value; }
    }
}
