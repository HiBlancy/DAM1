using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayLists
{
    public class UsuarioModel
    {
        private String correo;
        private String contra;

        public UsuarioModel(String correo, String contra)
        {
            this.correo = correo;
            this.contra = contra;
        }

        public string Correo { get => correo; set => correo = value; }
        public string Contra { get => contra; set => contra = value; }
    }
}
