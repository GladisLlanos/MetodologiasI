using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public interface StrategyComparacion
    {
        public bool SosIgual(IAlumno a1, IAlumno a2);


        public bool SosMayor(IAlumno a1, IAlumno a2);


        public bool SosMenor(IAlumno a1, IAlumno a2);
       
    }
}
