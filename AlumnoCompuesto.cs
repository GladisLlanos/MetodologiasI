using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class AlumnoCompuesto : IAlumno
    {
        List<IAlumno> GrupoAlumnos= new List<IAlumno>();

        public void AgregarAlumno(IAlumno alumno)
        {
            GrupoAlumnos.Add(alumno);
        }
        public int GetCalificacion()
        {
           foreach (var h in GrupoAlumnos)
                return h.GetCalificacion();
           return 0;
        }

        public int GetDni()
        {
            foreach (var h in GrupoAlumnos)
                return h.GetDni();
            return 0;
        }

        public int GetLegajo()
        {
            foreach  ( var h in GrupoAlumnos)   
                return h.GetLegajo();
            return 0;
        }

        public string GetNombre()
        {
            string nombres_hijos ="";
            foreach (var h in GrupoAlumnos)
                nombres_hijos += h.GetNombre()+ " ";
                
            return nombres_hijos;
        }

        public double GetPromedio()
        {
            foreach( var h in GrupoAlumnos)
                return h.GetPromedio();
            return 0;
        }

        public string MostrarCalificacion()
        {
            foreach (var h in GrupoAlumnos)
                return h.MostrarCalificacion();
           return "S/C";
        }

        public int ResponderPregunta(int pregunta)
        {
            Dictionary<int, int> votos = new Dictionary<int, int> {
                { 1, 0 },
                { 2, 0 },
                { 3, 0 }
            };

            // Contar votos
            foreach (var alumno in GrupoAlumnos)
            {
                int respuesta = alumno.ResponderPregunta(pregunta); // ahora se pasa el número de pregunta
                if (votos.ContainsKey(respuesta))
                {
                    votos[respuesta]++;
                }
            }

            // Encontrar el máximo de votos
            int maxVotos = votos.Values.Max();

            // Filtrar las respuestas con el máximo de votos
            List<int> respuestasMasVotadas = votos          //kv = clave -valor
                .Where(kv => kv.Value == maxVotos)          // filtrar por valor
                .Select(kv => kv.Key)                       //seleccionar la clave
                .ToList();                                  // convertir a lista

            // Si hay empate, elegir una al azar
            Random rnd = new Random();
            int respuestaFinal = respuestasMasVotadas[rnd.Next(respuestasMasVotadas.Count)];

            return respuestaFinal;
        }

        public void SetCalificacion(int cal)
        {
            foreach (var h in GrupoAlumnos)
                h.SetCalificacion(cal);

        }

        public bool SosIgual(IComparable obj)
        {
            foreach (var h in GrupoAlumnos)
            {
                return h.SosIgual(obj);
            }
            return false;
        }

        public bool SosMayor(IComparable obj)
        {
            foreach (var h in GrupoAlumnos)
            {
                return h.SosMayor(obj);
            }
            return false;
        }

        public bool SosMenor(IComparable obj)
        {
            foreach (var h in GrupoAlumnos)
            {
                return h.SosMenor(obj);
            }
            return false;
        }
        public void MostrarGrupo()
        {
           foreach ( var alumno in GrupoAlumnos)
            {

                Console.WriteLine(alumno.MostrarCalificacion());

            }
        }
    }
}
