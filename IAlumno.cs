using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;

namespace PracticasMet
{
    public interface IAlumno : IComparable
    {
        public string MostrarCalificacion();
        public void SetCalificacion(int cal);
        public int GetCalificacion();
        public int GetLegajo();
        public double GetPromedio();
        public int GetDni();
        public string GetNombre();
        public int ResponderPregunta(int pregunta);
        string ToString();
    }
}
