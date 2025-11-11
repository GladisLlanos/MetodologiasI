using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class GeneradorDatosAleatorios: ManejadorDatos
    {
        static  GeneradorDatosAleatorios  instance = null;           //Creo Atributo de la misma clase para el singleton
        private GeneradorDatosAleatorios(ManejadorDatos man) : base(man) { }              //Constructor privado para evitar instanciacion externa

        public static GeneradorDatosAleatorios  GetInstance(ManejadorDatos man)       //Metodo publico para obtener la instancia unica
        {
            if (instance == null)   
            {
                instance = new GeneradorDatosAleatorios(man);
            }
            return instance;
        }
        public override int NumeroAleatorio(int max)
        {
            int numeroRandom= new Random().Next(max);
            return numeroRandom;
        }

        public override string NombreAleatorio()
        {
            string[] nombres = { "Juan", "María", "Pedro", "Ana", "Luis", "Carmen", "Jorge", "Lucía", "Carlos", "Sofía" };
            Random rand = new Random();
            int index = rand.Next(nombres.Length);
            return nombres[index];
        }

        public override string StringAleatorio(int cant)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"; //Se crea un string con todos los caracteres
            StringBuilder sb = new StringBuilder();                                                     //Clase default que crea cadenas de caracteres

            for (int i = 0; i < cant; i++)  
            {
                int index = new Random().Next(caracteres.Length);
                sb.Append(caracteres[index]);
            }

            return sb.ToString();
        }
    }
}
