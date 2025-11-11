using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Conjunto: Icoleccionable, IIterable
    {
        private List<IComparable> elementos = new List<IComparable>();

        public Conjunto()
        {
            elementos = new List<IComparable>();

        }

        // Método para agregar un elemento si no existe
        public void Agregar(IComparable elemento)
        {
            if (!Pertenece(elemento))
            {
                elementos.Add(elemento);
            }
        }

        // Método para verificar si un elemento pertenece al conjunto
        public bool Pertenece(IComparable elemento)
        {
            foreach (var item in elementos)
            {
                if (item.SosIgual(elemento))
                    return true;
            }
            return false;
        }

        // Método opcional para mostrar los elementos del conjunto
        public void Mostrar()
        {
            Console.WriteLine("Elementos del conjunto:");
            foreach (var item in elementos)
            {
                Console.WriteLine(item);
            }
        }

        public int Cuantos()
        {
            return elementos.Count;
        }

        public IComparable Minimo()
        {
            IComparable mim = elementos[0];
            foreach (var item in elementos)
            {
                if (item.SosMenor(mim))
                    mim = item;
            }


            return mim;
        }

        public IComparable Maximo()
        {
            IComparable maximo = elementos[0];
            foreach (var item in elementos)
            {
                if (item.SosMayor(maximo))
                    maximo = item;
            }


            return maximo;
        }


        public bool Contiene(IComparable obj)
        {
            foreach (var item in elementos)
            {
                if (item.SosIgual(obj)) return true;
            }
            return false;
        }
        public IIterator CrearIterador()
        {
            return new IteradorColeccion(elementos);

        }
      

    }
}
