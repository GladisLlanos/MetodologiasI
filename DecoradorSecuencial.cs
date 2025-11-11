using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class DecoradorSecuencial : DecoradorAlumno
    {
        int secuencia;
        public DecoradorSecuencial(IAlumno alumno, int sec) : base(alumno)
        {
            this.secuencia = sec;
        }

       
        public override string MostrarCalificacion()
        {
            return $" {secuencia}) {alumno.GetNombre()} {alumno.GetCalificacion()}  ";
        }
        
    }
}
