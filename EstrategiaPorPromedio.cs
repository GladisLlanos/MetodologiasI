using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class EstrategiaPorPromedio : StrategyComparacion
    {
        public bool SosIgual(IAlumno a1, IAlumno a2)
        {
            return a1.GetPromedio().CompareTo(a2.GetPromedio()) == 0;

        }

        public bool SosMayor(IAlumno a1, IAlumno a2)
        {
            return a1.GetPromedio().CompareTo(a2.GetPromedio()) == -1;

        }

        public bool SosMenor(IAlumno a1, IAlumno a2)
        {
            return a1.GetPromedio().CompareTo(a2.GetPromedio()) ==1;

        }
    }
}
