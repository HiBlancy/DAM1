using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenPrototipo
{
    public class TallerModel
    {
        private String nombreTaller;
        private int numHoras;
        private bool temarioCurricular;

        public TallerModel()
        {

        }

        public TallerModel(string nombreTaller, int numHoras, bool temarioCurricular)
        {
            this.nombreTaller = nombreTaller;
            this.numHoras = numHoras;
            this.temarioCurricular = temarioCurricular;
        }

        public string NombreTaller { get => nombreTaller; set => nombreTaller = value; }
        public int NumHoras { get => numHoras; set => numHoras = value; }
        public bool TemarioCurricular { get => temarioCurricular; set => temarioCurricular = value; }
    }
}
