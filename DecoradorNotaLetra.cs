using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class DecoradorNotaLetra : DecoradorAlumno
    {
        public DecoradorNotaLetra(IAlumno alumno) : base(alumno)
        {
        }

        public override string MostrarCalificacion()
        {
            return $" {alumno.GetNombre()} {alumno.GetCalificacion()}  {CalificacionTostring(GetCalificacion())}";
        }
        private string CalificacionTostring (int num)
        {
            switch (num)
            {
                case 0:
                    return "(CERO)";
                    break;
                case 1: 
                    return "(UNO)";
                    break;
                case 2:
                    return "(DOS)";
                    break;
                case 3:
                    return "(TRES)";
                    break;
                case 4:
                    return "(CUATRO)";
                    break;
                case 5:
                    return "(CINCO)";
                    break;
                case 6:
                    return "(SEIS)";
                    break;
                case 7:
                    return "(SIETE)";
                    break;
                case 8:
                    return "(OCHO)";
                    break;
                case 9:
                    return "(NUEVE)";
                    break;
                case 10:
                    return "(DIEZ)";
                    break;
                default:
                    return "Invalido";
                return alumno.GetNombre() + $"( {alumno.GetCalificacion()})";
            }
        }
    }
}
