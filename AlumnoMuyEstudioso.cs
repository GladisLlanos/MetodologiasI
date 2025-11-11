using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class AlumnoMuyEstudioso : Alumno
    {
        public AlumnoMuyEstudioso(string nom, int d, int leg, double prom) : base(nom, d, leg, prom)//constructor
        {
        }
       public override int ResponderPregunta(int pregunta)
        {
            return pregunta % 3;

        }
        
    }
}
