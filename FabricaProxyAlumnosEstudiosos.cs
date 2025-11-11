using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class FabricaProxyAlumnosEstudiosos : FabricaDeComparables
    {
        private static Random random = new Random();

        private static string[] nombres = {
            "Ana", "Luis", "Pedro", "Carla", "Marta", "Eze", "Maria", "Juan",
            "Sofía", "Diego", "Valentina", "Lucas", "Camila", "Mateo", "Lucía", "Tomás",
            "Isabella", "Julián", "Martina", "Facundo", "Paula", "Agustín", "Florencia", "Nicolás",
            "Daniela", "Emiliano", "Antonella", "Sebastián", "Renata", "Gonzalo", "Bianca", "Iván",
            "Julieta", "Ramiro", "Abril", "Benjamín", "Milagros", "Franco", "Ariana", "Leandro",
            "Malena", "Andrés", "Candelaria", "Federico", "Brenda", "Rodrigo", "Celeste", "Maximiliano",
            "Carolina", "Esteban"
        };

        public override IComparable CrearAleatorio()
        {
            string nombre = nombres[random.Next(nombres.Length)];
            return new AlumnoProxyEstudioso (nombre, new Random().Next(10000000), new Random().Next(10000), new Random().Next(1,10));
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

            return new AlumnoProxyEstudioso(nom,dni, legajo, promedio);
        }
    }
}
