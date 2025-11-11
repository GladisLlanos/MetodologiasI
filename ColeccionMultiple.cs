using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class ColeccionMultiple: Icoleccionable
    {
        public Pila pila { get; set; }
        public Cola cola { get; set; }

        //Constructor
        public ColeccionMultiple(Pila p, Cola c) 
        { 
            this.pila = p; 
            this.cola = c;

        }

        public int Cuantos()   //Se utilizo una tupla para retornar ambos valores
        {
            return 0;
        }

        public IComparable Minimo()
        {
            if (((Numero)pila.Minimo()).GetValor < ((Numero)cola.Minimo()).GetValor) 
            {
                return pila.Minimo();
            }
            else
                return cola.Minimo();
        }

        public IComparable Maximo()
        {
            if (((Numero)pila.Maximo()).GetValor > ((Numero)cola.Maximo()).GetValor)
            {
                return pila.Maximo();
            }
            else
                return cola.Maximo();
        }

        public void Agregar(IComparable nuevo)
        {
            //No aplica implementacion para este ejercicio
        }

        public bool Contiene(IComparable obj)
        {

            if (pila.Contiene(obj) ==true || cola.Contiene(obj)==true)
                return true;
            return false;
           
        }
    }
}
