using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticasMet
{
    public class DecoradorMultiple : DecoradorAlumno
    {
        int secuencia;
        public DecoradorMultiple(IAlumno alumno, int sec) : base(alumno)
        {
            this.secuencia = sec;
        }

        public override string MostrarCalificacion()
        {
            //Guardo datos en variables
            string nom = alumno.GetNombre();
            int legajo= alumno.GetLegajo();
            int nota= alumno.GetCalificacion();

            // Construir línea de contenido centrado
            string contenido = $"*      {secuencia})  {nom} {legajo} {nota} {CalificacionTostring(nota)} {VerificarNota(nota)}       *";

            // Construir borde superior e inferior
            string borde = new string('*', contenido.Length);

            // Unir todo
            return $"{borde}\n{contenido}\n{borde}";

        }
        private string CalificacionTostring (int num)
        {
            switch (num)
            {
                case 0:
                    return "(CERO)";
                    break;
                case 1: 
                    return "(UNO)";
                    break;
                case 2:
                    return "(DOS)";
                    break;
                case 3:
                    return "(TRES)";
                    break;
                case 4:
                    return "(CUATRO)";
                    break;
                case 5:
                    return "(CINCO)";
                    break;
                case 6:
                    return "(SEIS)";
                    break;
                case 7:
                    return "(SIETE)";
                    break;
                case 8:
                    return "(OCHO)";
                    break;
                case 9:
                    return "(NUEVE)";
                    break;
                case 10:
                    return "(DIEZ)";
                    break;
                default:
                    return "Invalido";
            
            }
        }
        private string VerificarNota(int num)
        {
            if (num >= 7)
            {

                return "(APROBADO)";
            }
            if (num < 7)
            {
                return "(DESAPROBADO)";
            }
            else
                return "Invalid!";
        }
    }
}
