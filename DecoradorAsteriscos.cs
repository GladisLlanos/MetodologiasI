using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class DecoradorAsteriscos : DecoradorAlumno
    {
        
        public DecoradorAsteriscos(IAlumno alumno) : base(alumno)
        {
        }

        public override string MostrarCalificacion()
        {
            string nombre = alumno.GetNombre();
            string nota = alumno.GetCalificacion().ToString();

            // Construir línea de contenido centrado
            string contenido = $"*     {nombre}     {nota}     *";

            // Construir borde superior e inferior
            string borde = new string('*', contenido.Length);

            // Unir todo
            return $"{borde}\n{contenido}\n{borde}";

        }

    }
}
