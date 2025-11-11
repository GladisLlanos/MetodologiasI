using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticasMet
{
    public class Numero : IComparable
    {
        private int valor;          //Variable valor

        public int GetValor         //Propiedad  de acceso publica
        {
            get { return valor; }
        
        }
        public Numero(int valor)    //Constructor
        {
            this.valor = valor;
        }

        public bool SosIgual(IComparable obj)
        {
            //Creamos el otro numero y luego casteamos
            Numero otroNumero = (Numero)obj; 
            //retornamos el valor bool de la comparacion
            return valor == otroNumero.GetValor;
        }

        public bool SosMenor(IComparable obj)
        {
            //Creamos nuevo valor y igualamos/casteamos con obj
            Numero otroNumero= (Numero)obj;
            return valor < otroNumero.GetValor;

        }

        public bool SosMayor(IComparable obj)
        {
            //Igualamos
            Numero otroNumero= ( Numero)obj;
            //Comparamos y retornamos
            return valor > otroNumero.GetValor;
        }
        public override string ToString() 
        {
            return valor.ToString();
        }
    }
}




