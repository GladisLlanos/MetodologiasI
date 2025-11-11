using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    internal class ClienteIterator
    {
        public void ImprimirColeccion(IIterable coleccion)
        {
            var iterador = coleccion.CrearIterador();
            while (iterador.HashNext())
            {
                iterador.Current();
                iterador.Next();
            }
        }

    }
}
