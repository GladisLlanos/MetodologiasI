using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class FabricaProfesores : FabricaDeComparables
    {
        private static Random random = new Random();

        private static string[] nombres = { "Ana", "Luis", "Pedro", "Carla", "Marta", "Eze", "Maria", "Juan" };
        public override IComparable CrearAleatorio()
        {
            string nombre = nombres[random.Next(nombres.Length)];
            int dni= random.Next(10000000,99999999);
            int antiguedad = random.Next(40);

            return new Profesor(nombre, dni, antiguedad);
        }

        public override IComparable CrearPorTeclado()
        {
            Console.WriteLine("Ingrese Nombre: ");
            string nom = Console.ReadLine();

            Console.WriteLine("Ingrese Dni: ");
            int dni = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese Antiguedad: ");
            int antiguedad= int.Parse(Console.ReadLine());

            return new Profesor(nom, dni, antiguedad);
        }
    }
}
