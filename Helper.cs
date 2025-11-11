using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Helper
    {
        public Icoleccionable Lista;

        public static void Informar(Icoleccionable lista, int op)
        {
            switch(op)
            {
                case 1: 

                        Console.WriteLine("La lista contiene: " + lista.Cuantos());
                        Console.WriteLine("Minimo: " + ((Numero)lista.Minimo()).GetValor);
                        Console.WriteLine("Maximo: " + ((Numero)lista.Maximo()).GetValor);
                    //Lo demas no se realizo por recomendacion.
                    break;
                case 2:
                    Console.WriteLine("La lista contiene: " + lista.Cuantos());

                    Console.WriteLine("Minimo: " + ((Alumno)lista.Minimo()));

                    Console.WriteLine("Maximo: " + ((Alumno)lista.Maximo()));

                    //Lo demas no se realizo por recomendacion.
                    break;
                default:
                    Console.WriteLine("opcion incorrecta!!!!");
                    break;
            }
        }
       
        public static void LlenarAlumnosStrategy(Icoleccionable lista, StrategyComparacion Strategia)
        {
            
            for (int i = 0; i < 20; i++)
            {
                Alumno alumnoNuevo = new Alumno(
                    GetNombre(),
                    new Random().Next(10000000),
                    new Random().Next(10000),
                    new Random().Next(10));
                alumnoNuevo.SetEstrategia( Strategia );
                lista.Agregar(alumnoNuevo);
            }
        }
        public static string GetNombre()
        {
            List<string> nombres = new List<string>
                {
                "Valentina", "Mateo", "Camila", "Santiago", "Lucía",
                "Benjamín", "Isabella", "Thiago", "Sofía", "Julián",
                "Martina", "Emilio", "Renata", "Dante", "Antonella",
                "Gael", "Mía", "Lautaro", "Emma", "Simón",
                "Catalina", "Bruno", "Zoe", "Elías", "Malena"
                };
            return nombres[new Random().Next(25)];
        }

        public static void CambiarEstrategia(Icoleccionable lista, StrategyComparacion strategia) //Tiene un error
        {
            IIterator iter = ((IIterable)lista).CrearIterador();    //Crea un iterador y se castea lista.
            while (iter.HashNext())                                 //Mientras no sea el ultimo se recorre
            {
                Alumno al = (Alumno)iter.Current();                 //Se toma lo que hay en iterable
                al.SetEstrategia(strategia);                        //Se ituliza el metodo set y se cambia la estrategia
                iter.Next();                                        //sigue el siguiente            
            }
        }
        public static void Llenar(Icoleccionable lista_aRecibir, int opcion)    //Static se utiliza para no tener que instanciar La clase y poder usarla en el program con su metodo
        {
            switch ( opcion ) {
                case 1:
                    for (int i = 0; i < 20; i++)
                    {
                        IComparable dato = new Numero(new Random().Next(100));
                        lista_aRecibir.Agregar(dato);
                    }
                    break;
                case 2:
                    for (int i = 0; i < 20; i++)
                    {
                        lista_aRecibir.Agregar(new Alumno(
                            GetNombre(),
                            new Random().Next(10000000),
                            new Random().Next(10000),
                            new Random().Next(10)));
                    }
                    break;
                default:
                    Console.WriteLine("opcion incorrecta!!!!");
                    break;






            }
        }
    }
}
