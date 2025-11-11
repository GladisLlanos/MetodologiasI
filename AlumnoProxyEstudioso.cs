using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PracticasMet
{
    public class AlumnoProxyEstudioso : AlumnoProxy
    {
        public AlumnoProxyEstudioso(string nom, int d, int leg, double prom) : base(nom, d, leg, prom)
        {
        }
        public override int ResponderPregunta(int pregunta)
        {
            if (alumnoReal == null)
            {
                alumnoReal = new AlumnoMuyEstudioso(this.GetNombre(),this.GetDni(), this.GetLegajo(), this.GetPromedio());
               
                alumnoReal.SetCalificacion(this.GetCalificacion());
                alumnoReal.SetEstrategia(this.Strategy); //Le asigno la estrategia de comparacion
            }
            return alumnoReal.ResponderPregunta(pregunta);
        }
    }
}
