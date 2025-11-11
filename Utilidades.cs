using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Utilidades
    {
        public static void Llenar(Icoleccionable coleccion, FabricaDeComparables.Opcion opcion)
        {
            for (int i = 0; i < 20; i++)
            {
                IComparable comparable = FabricaDeComparables.CrearAleatorio(FabricaDeComparables.Opcion.alumno);
            coleccion.Agregar(comparable);
            }
        }
        public static void Informar(Icoleccionable coleccion, FabricaDeComparables.Opcion opcion)
        {
            Console.WriteLine($"Cantidad: {coleccion.Cuantos()}");
            Console.WriteLine($"Mínimo: {coleccion.Minimo()}");
            Console.WriteLine($"Máximo: {coleccion.Maximo()}");

            IComparable comparable = FabricaDeComparables.CrearPorTeclado(FabricaDeComparables.Opcion.alumno);

            if (coleccion.Contiene(comparable))
                Console.WriteLine("El elemento leído está en la colección");
            else
                Console.WriteLine("El elemento leído no está en la colección");
        }
        public static void DictadoClases(Profesor profesor)
        {
            for (int i = 0; i < 5; i++)
            {
                profesor.CambiandoAccion(1);
                profesor.CambiandoAccion(2);

            }
        }
    }
}
