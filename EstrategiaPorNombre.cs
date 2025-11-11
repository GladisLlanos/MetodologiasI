using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class EstrategiaPorNombre : StrategyComparacion
    {
        public bool SosIgual(IAlumno a1, IAlumno a2)
        {
            return a1.GetNombre().CompareTo(a2.GetNombre()) == 0;
        }

        public bool SosMayor(IAlumno a1, IAlumno a2)
        {
            return a1.GetNombre().CompareTo(a2.GetNombre()) == 1;
        }

        public bool SosMenor(IAlumno a1, IAlumno a2)
        {
            return a1.GetNombre().CompareTo(a2.GetNombre()) == -1;

        }
    }
}
