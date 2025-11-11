using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public interface IComparable
    {
        public bool SosIgual(IComparable obj);//Devuelve verdadero si el objeto que recibe el mensaje es el mismo que el “comparable” recibido por parámetro, devuelve falso en caso contrario

        public bool SosMenor(IComparable obj); //Devuelve verdadero si el objeto que recibe el mensaje es más chico que el “comparable” recibido por parámetro, devuelve falso en caso contrario

        public bool SosMayor(IComparable obj); //Devuelve verdadero si el objeto que recibe el mensaje es más grande que el “comparable” recibido por parámetro, devuelve falso en caso contrario



    }
}
