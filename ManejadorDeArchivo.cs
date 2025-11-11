using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ObtencionDeDatos;

namespace PracticasMet
{
       public class ManejadorArchivo 
    {
        private LectorDeArchivos lector;

        public ManejadorArchivo()
        {
            lector = new LectorDeArchivos();
        }

        //public override void ObtenerDatos(string tipo_Dato, string tipo_operacion)
        //{
        //    if (tipo_operacion == "archivo")
        //    {
        //        if (tipo_Dato == "Alumno")
        //        {
        //            int legajo = lector.numeroDesdeArchivo(1);
        //            string nombre = lector.stringDesdeArchivo(20);
        //            int dni = lector.numeroDesdeArchivo(1);
        //            int promedio = lector.numeroDesdeArchivo(1);

        //            Alumno alumno = new Alumno(nombre, dni, legajo, promedio);
        //            Console.WriteLine("Alumno creado desde archivo: " + alumno.ToString());
        //            // Aquí podrías agregarlo a una colección si querés
        //        }
        //        // Podés agregar más tipos si lo necesitás
        //    }
        //    else if (SiguienteManejador != null)
        //    {
        //        SiguienteManejador.ObtenerDatos(tipo_Dato, tipo_operacion);
        //    }
        //}
    }
}
