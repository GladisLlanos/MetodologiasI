using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class DecoradorLegajo : DecoradorAlumno
    {
        public DecoradorLegajo(IAlumno alumno) : base(alumno)
        {
        }

        public override string MostrarCalificacion()
        {
            return   alumno.GetNombre() + $"({alumno.GetLegajo()} {alumno.GetCalificacion()})";
        }
    }
}
