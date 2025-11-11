using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class FabricaProxyAlumnos : FabricaDeComparables
    {
        private static Random random = new Random();

        private static string[] nombres = {
            "Alan", "Verónica", "Hugo", "Tamara", "Ricardo", "Noelia", "Eduardo", "Lorena",
            "Pablo", "Vanesa", "Fernando", "Rocío", "Jorge", "Patricia", "Raúl", "Gabriela",
            "Adrián", "Silvana", "Mauricio", "Claudia", "Cristian", "Graciela", "Walter", "Norma",
            "Alberto", "Sandra", "Oscar", "Mariela", "Damián", "Viviana", "Rubén", "Marina",
            "Gustavo", "Liliana", "Marcelo", "Beatriz", "Ramón", "Susana", "Alejandro", "Mónica",
            "Darío", "Gladys", "Fabián", "Eliana", "Horacio", "Pamela", "Enrique", "Aldana",
            "César", "Nadia"
        };

        public override IComparable CrearAleatorio()
        {
            string nombre = nombres[random.Next(nombres.Length)];
            return new AlumnoProxy(nombre, new Random().Next(10000000), new Random().Next(10000), new Random().Next(1,10));
        }

        public override IComparable CrearPorTeclado()
        {
            Console.WriteLine("Ingrese Nombre: ");
            string nom= Console.ReadLine();

            Console.WriteLine("Ingrese Dni: ");
            int dni = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese Legajo: ");
            int legajo = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese Promedio: ");
            int promedio = int.Parse(Console.ReadLine());

            return new AlumnoProxy(nom,dni, legajo, promedio);
        }
    }
}
