using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public abstract class DecoradorAlumno : IAlumno
    {
        protected IAlumno alumno;

        public DecoradorAlumno(IAlumno alumno)
        { 
            this.alumno = alumno;
        }
        public abstract string MostrarCalificacion();
        

        public int GetCalificacion()
        {
           return alumno.GetCalificacion();
        }

        public int GetDni()
        {
           return alumno.GetDni();
        }

        public int GetLegajo()
        {
           return alumno.GetLegajo();
        }

        public string GetNombre()
        {
            return alumno.GetNombre(); 
        }

        public double GetPromedio()
        {
            return alumno.GetPromedio();
        }


        public int ResponderPregunta(int pregunta)
        {
            return alumno.ResponderPregunta(pregunta);
        }

        public void SetCalificacion(int cal)
        {
           alumno.SetCalificacion(cal);
        }

        public bool SosIgual(IComparable obj)
        {
           return alumno.SosIgual(obj);
        }

        public bool SosMayor(IComparable obj)
        {
           return alumno.SosMayor(obj); 
        }

        public bool SosMenor(IComparable obj)
        {
           return alumno.SosMenor(obj);
        }
    }
}
