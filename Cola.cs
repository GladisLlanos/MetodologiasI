using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Cola : Icoleccionable, IIterable, Ordenable
    {
        private List<IComparable> elementos = new List<IComparable>();
        private OrdenEnElAula1 ordenInicio;
        private OrdenAula2 ordenLlegaAlumno;
        private OrdenEnElAula1 ordenAulaLlena;
        public int Cuantos()
        {
            return elementos.Count;
        }

        public IComparable Maximo()
        {
            IComparable max = elementos[0];
            foreach (var item in elementos)
            {
                if (item.SosMayor(max))
                    max = item;
            }


            return max;
        }

        public IComparable Minimo()
        {
            IComparable minimo = elementos[0];
            foreach (var item in elementos)
            {
                if (item.SosMenor(minimo))
                    minimo = item;
            }


            return minimo;
        }

        public void Agregar(IComparable nuevo)
        {

            if (elementos.Count == 0)
                ordenInicio?.Ejecutar();

            ordenLlegaAlumno?.Ejecutar(nuevo);
            elementos.Add(nuevo);

            if (elementos.Count == 40)
                ordenAulaLlena?.Ejecutar();
        }

        public bool Contiene(IComparable obj)
        {
            foreach (var item in elementos) {
                if (item.SosIgual(obj) )
                    return true;
            }
            return false;   
        }

        public IIterator CrearIterador()
        {
            return new IteradorColeccion(elementos);

        }
        public void SetOrdenInicio(OrdenEnElAula1 orden)
        {
            ordenInicio = orden;
        }
        public void SetOrdenLlegaAlumno(OrdenAula2 orden)
        {
            ordenLlegaAlumno = orden;
        }
        public void SetOrdenAulaLlena(OrdenEnElAula1 orden)
        {
            ordenAulaLlena = orden;
        }


    }


}
