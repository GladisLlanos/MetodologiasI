using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class DecoradorAprobado : DecoradorAlumno
    {
        public DecoradorAprobado(IAlumno alumno) : base(alumno)
        {
        }

        public override string MostrarCalificacion()
        {
            return $" {alumno.GetNombre()} {alumno.GetCalificacion()}  {VerificarNota(GetCalificacion())}";
        }
        private string VerificarNota (int num)
        {
            if (num >= 7) 
            {

                return "(APROBADO)";
            }
            if (num < 7)
            {
                return "(DESAPROBADO)";
            }
            else
                return "Invalid!";
        }
    }
}
