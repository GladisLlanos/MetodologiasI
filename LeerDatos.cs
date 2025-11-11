using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticasMet
{
    public class LeerDatos: ManejadorDatos
    {
        public static LeerDatos datos;

        private LeerDatos(ManejadorDatos m) : base(m)
        {
           
        }

        public static LeerDatos GetInstance(ManejadorDatos m)
        {
            if (datos == null) {
                datos = new LeerDatos(m);
                
            }
            return datos;
        }
        public override int numeroPorTeclado()
        {
            Console.WriteLine("Ingrese un numero: ");
            return int.Parse(Console.ReadLine());
        }

        public override string stringPorTeclado()
        {
            Console.WriteLine("Ingrese un string: ");
            return Console.ReadLine();
        }
    }
}
