using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Persona: IComparable
    {
        public string nombre;
        public int dni;

        public Persona(string nom, int d)
        {
            this.nombre = nom;
            this.dni = d; 

        }
        public string getNombre
        {
            get { return nombre; }
        }
        public int getDni
        {
            get { return dni; }
        }

        public virtual bool SosIgual(IComparable obj)
        {
            if (dni== ((Persona)obj).getDni)
                    return true;
            else
                return false;
        }

        public virtual bool SosMayor(IComparable obj)
        {
            return dni.CompareTo(((Persona)obj).getDni ) ==1;
        }

        public virtual bool SosMenor(IComparable obj)
        {
            return dni.CompareTo(((Persona)obj).getDni) == -1;
        }
        public override string ToString()
        {
            return ("Nombre: " + nombre + " Dni: " + dni);
        }

    }

}
