using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Pila : Icoleccionable, IIterable, Ordenable  //Implementa los metodos de coleccionable
    {
        private List<IComparable> elementos= new List<IComparable>();   //Es un atributo del tipo list con icompabales que van a tener los metodos private IOrdenEnAula1 ordenInicio;
        private OrdenEnElAula1 ordenInicio;
        private OrdenAula2 ordenLlegaAlumno;
        private OrdenEnElAula1 ordenAulaLlena;
       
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
            foreach (var item in elementos)
            {
                if (item.SosIgual(obj)) return true;
            }
                 return false;

        }

        public int Cuantos()
        {
           return elementos.Count;
        }

        public IComparable Maximo()
        {
            IComparable maximo = elementos[0];
            foreach (var item in elementos) {
                if (item.SosMayor(maximo))
                    maximo= item;
            }


            return maximo;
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
        public IIterator CrearIterador()
        {
            return new IteradorColeccion(elementos);

        }
        public void SetOrdenInicio(OrdenEnElAula1 orden)
        {
            ordenInicio=orden;
        }
        public void SetOrdenLlegaAlumno(OrdenAula2 orden)
        {
            ordenLlegaAlumno=orden; 
        }
        public void SetOrdenAulaLlena(OrdenEnElAula1 orden)
        {
            ordenAulaLlena=orden;
        }

    }
}
