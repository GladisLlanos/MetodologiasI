using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class IteradorColeccion : IIterator
    {
        private List<IComparable> elementos;
        private int posicionActual;

        public IteradorColeccion(List<IComparable> elementos)
        {
            this.elementos = elementos;
            First();
        }

        public void First()
        {
            posicionActual = 0;
        }

        public void Next()
        {
            if (HashNext()) posicionActual++;
        }

        public bool HashNext()
        {
            return posicionActual < elementos.Count;
        }

        public object Current()
        {
            return elementos[posicionActual];   //Debe ser devuelto object, lo que significa que puede ser cualquier objeto
        }
    }
}
