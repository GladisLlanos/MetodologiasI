/*
 * Created by Metodologías de Programación I
 * Activity 7. 
 * Chain of responsability and Singleton patterns 
 *
 * Antes de usar este código el alumno deberá agregar a la variable "ruta_archivo" de la clase 
 * "LectorDeArchivos" la ruta correspondiente a su equipo donde haya guardado el archvo con los datos
 * provistos por la cátedra (archivo datos.txt)
 *
 * IMPORTANTE *  
 * El código que está en este archivo SI puede modificarse para resolver la actividad solicitada
 * 
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObtencionDeDatos
{
	public class LectorDeArchivos
	{
		
		// El alumno deberá agregar la ruta correspondiente a su equipo donde haya guardado el archvo con los datos
		private const string ruta_archivo = @"C:\temp\datos.txt";
		// --------------------------------------------------------------------------------------------------------
		
		private StreamReader lector_de_archivos;
		
		public LectorDeArchivos():base(){
			lector_de_archivos = new StreamReader(ruta_archivo);
		}

        public int numeroDesdeArchivo(int max)
        {
            string? linea = lector_de_archivos.ReadLine();

            if (string.IsNullOrWhiteSpace(linea))
                throw new FormatException("La línea está vacía o malformateada.");

            string parteNumerica = linea.Substring(0, linea.IndexOf('\t')).Trim();

            if (!int.TryParse(parteNumerica, out int numero))
                throw new FormatException($"No se pudo convertir '{parteNumerica}' a entero.");

            return numero * max;
        }

        public string stringDesdeArchivo(int cant){
			string linea = lector_de_archivos.ReadLine();
			linea = linea.Substring(linea.IndexOf('\t')+1);
			cant = Math.Min(cant, linea.Length);
			return linea.Substring(0, cant);
		}
	}
}
