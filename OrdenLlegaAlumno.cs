using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class OrdenLlegaAlumno : OrdenAula2
    {
        Aula Nuevaaula;

    public OrdenLlegaAlumno(Aula aula)
        {
            Nuevaaula = aula;
        }
        public void Ejecutar(IComparable obj)
        {
            Nuevaaula.NuevoAlumno((Alumno)obj);
        }
    }
}
