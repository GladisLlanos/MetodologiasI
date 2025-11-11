using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PracticasMet
{
    public interface Icoleccionable
    {

        public int Cuantos(); // Devuelve la cantidad de elementos comparables que tiene el coleccionable

        public IComparable Minimo();  //Devuelve el elemento de menor valor de la colección

        public IComparable Maximo();  //Devuelve el elemento de mayor valor de la colección

        public void Agregar(IComparable nuevo); //Agrega el comparable recibido por parámetro a la colección que recibe el mensaje

        public bool Contiene(IComparable obj);
    }
}
