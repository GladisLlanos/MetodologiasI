using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class RecorrerElementos : IIterator
    {
        public int posicionActual;

        public IComparable contenido;
        public List<IComparable> elementos;

        public RecorrerElementos(List<IComparable> lista)
        {
            this.elementos = lista;
            First();
        }
        public object Current()
        {
            if (posicionActual < elementos.Count)
            {
                return elementos[posicionActual];
            }
            else {
                return 0;
                
            }
        }

        public void First()
        {
            posicionActual = 0;

        }

        public bool HashNext()
        {

            return posicionActual < elementos.Count;

        }

        public void Next()
        {
            if (HashNext())
            {
                posicionActual++;
            }
        }
    }
}
