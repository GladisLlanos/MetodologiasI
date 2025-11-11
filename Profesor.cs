using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Profesor : Persona, IObservado
    {
        private int antiguedad;
        List<Alumno> lista= new List<Alumno>();

        public Profesor(string nom, int d, int antiguedad) : base(nom, d)
        {
            this.antiguedad = antiguedad;
        }
        public int GetAntiguedad
        {
            get { return antiguedad; }
        }
        public void HablarEnClase()
        {
            Console.WriteLine("Hablando algun tema...");
        }
        public void EscribirEnPizarron()
        {
            Console.WriteLine("Escribiendo en el pizarrón");
        }
        public override string ToString()
        {
            return base.ToString() + $" | Antigüedad: {antiguedad}";
        }
        public virtual bool SosIgual(IComparable obj)
        {
            if (antiguedad == ((Profesor)obj).GetAntiguedad )
                return true;
            else
                return false;
        }

        public virtual bool SosMayor(IComparable obj)
        {
            return antiguedad.CompareTo(((Profesor)obj).GetAntiguedad) == 1;
        }

        public virtual bool SosMenor(IComparable obj)
        {
            return antiguedad.CompareTo(((Profesor)obj).GetAntiguedad) == -1;
        }

        public void AgregarObservador(IComparable o)
        {
            Alumno alumno = ((Alumno)o);
            lista.Add(alumno);
        }

        public void CambiandoAccion(int accion)
        {
            switch (accion)
            {
                case 1:
                    HablarEnClase();
                    foreach (Alumno alum in lista)
                        alum.PrestarAtencion();

                    break;
                case 2:
                    EscribirEnPizarron();
                    foreach (Alumno alum in lista)
                        alum.Distraerse();

                    break;
                default:
                    Console.WriteLine("Accion Incorrecta");
                    break;
            

            }
        }
       

    }
}
