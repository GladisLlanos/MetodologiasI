using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class FabricaNumeros : FabricaDeComparables
    {
        private static Random random = new Random();

        public override IComparable CrearAleatorio()
        {
            return new Numero(random.Next(0, 100));
        }

        public override IComparable CrearPorTeclado()
        {
            Console.Write("Ingrese un número: ");
            int valor = int.Parse(Console.ReadLine());
            return new Numero(valor);
        }
    }
}
