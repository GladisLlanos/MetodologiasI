
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Alumno : Persona , IAlumno
    {
        int legajo;
        double promedio;
        int calificacion;
        StrategyComparacion Strategy; //atributo para comparar con strategy
        public Alumno(string nom, int d, int leg, double prom) : base(nom, d)
        {
            this.dni = d;
            this.nombre = nom;
            this.legajo = leg;
            this.promedio = prom;
            Strategy = new EstrategiaPorCalificacion();//Ordena calificacion 
        }
        public string GetNombre()
        {
            return nombre; 
        }
        public int GetDni()
        {
            return dni;
        }
        public int GetLegajo()
        {
           return legajo;
        }
        public double GetPromedio()
        {
            return promedio;
        }
        public void SetCalificacion(int cal)
        {
            this.calificacion = cal;
           
        }

        public int GetCalificacion()
        {
            return this.calificacion;

        }
        public override bool SosIgual(IComparable obj)
        {
            return Strategy.SosIgual(this, (IAlumno)obj);
        }
        public override bool SosMayor(IComparable obj)
        {
            return Strategy.SosMayor(this, (IAlumno)obj);
        }
        public override bool SosMenor(IComparable obj)
        {
            return Strategy.SosMenor(this, (IAlumno)obj);
        }
        public override string ToString()
        {
            return ("Nombre: " + nombre + " Dni: " + dni + " Promedio: " + promedio + " Legajo: " + legajo);
        }
        public void SetEstrategia(StrategyComparacion nuevaEstrategia)
        {
          this.Strategy=nuevaEstrategia;
          
        }
        public void PrestarAtencion()
        {
            Console.WriteLine("Prestando Atencion...");
        }
        public void Distraerse()
        {
             Random random = new Random();

             string[] frases= { "Mirando el celular", "Dibujando el margen de la carpeta", "Tirando aviones de papel" };

             string frase = frases[random.Next(frases.Length)];
            Console.WriteLine(frase);
            
        }

        public virtual int ResponderPregunta(int pregunta)
        {
            return new Random().Next(1,3);

        }
        public string MostrarCalificacion()
        {
            return this.GetNombre() + " calificacion: " + GetCalificacion();

        }

    }

}
