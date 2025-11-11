using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class AlumnoProxy: IAlumno, IComparable
    {                                   //Se agregan los atributos necesarios al igual que en alumno
        protected Alumno alumnoReal;


        int dni;
        string nombre;
        int legajo;
        double promedio;
        int calificacion;
        protected StrategyComparacion Strategy; //atributo para comparar con strategy
        public AlumnoProxy(string nom, int d, int leg, double prom)
        {
            this.dni = d;
            this.nombre = nom;
            this.legajo = leg;
            this.promedio = prom;
            this.calificacion = (int)Math.Round(prom);
            Strategy = new EstrategiaPorCalificacion();//Ordena calificacion 
        }

        public int GetCalificacion()
        {
            if (alumnoReal == null)
            {
               return this.calificacion;
            }
            else
               return alumnoReal.GetCalificacion();
        }

        public int GetDni()
        {
            if (alumnoReal == null)
            {
                return this.dni;
            }
            else
                return alumnoReal.GetDni();
        }

        public int GetLegajo()
        {
            if (alumnoReal == null)
            {
                return this.legajo;
            }
            else
                return alumnoReal.GetLegajo();
        }

        public string GetNombre()
        {
            if (alumnoReal == null)
            {
                return this.nombre;
            }
            else
                return alumnoReal.GetNombre();
        }

        public double GetPromedio()
        {
            if (alumnoReal == null)
            {
               return this.promedio;
            }
            else
                return alumnoReal.GetPromedio();
        }

        public string MostrarCalificacion()
        {
            if (alumnoReal == null)
            {
               return $"Calificación: {this.calificacion}";
            }
            else
                return alumnoReal.MostrarCalificacion();
        }

        public virtual int ResponderPregunta(int pregunta)
        {
            if (alumnoReal == null)
            {
                alumnoReal = new Alumno(nombre, dni, legajo, promedio);
                alumnoReal.SetCalificacion(calificacion);
                alumnoReal.SetEstrategia(this.Strategy); //Le asigno la estrategia de comparacion
            }
            return alumnoReal.ResponderPregunta(pregunta);
        }

        public void SetCalificacion(int cal)
        {
            if (alumnoReal == null)
                this.calificacion = cal;
            else
                alumnoReal.SetCalificacion(cal);
        }

        

        public bool SosIgual(IComparable obj)
        {
            if (alumnoReal == null)
            {
               return this.Strategy.SosIgual(this, (IAlumno)obj);
            }
            else
                return alumnoReal.SosIgual(obj);
        }

        public bool SosMayor(IComparable obj)
        {
            if (alumnoReal == null)
            {
                return this.Strategy.SosMayor(this, (IAlumno)obj);
            }
            else
                return alumnoReal.SosMayor(obj);
        }

        public bool SosMenor(IComparable obj)
        {
            if (alumnoReal == null)
            {
                return this.Strategy.SosMenor(this, (IAlumno)obj);
            }
            else
                return alumnoReal.SosMenor(obj);
        }
    }
}
