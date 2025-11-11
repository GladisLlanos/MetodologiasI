using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class Aula
    {
        Teacher teacher;

        public void Comenzar()
        {
            teacher = new Teacher();
            Console.WriteLine("Clase comenzada...");
        }
        public void NuevoAlumno(Alumno alumno)
        {
            Student adaptado = new AlumnoToStudent(alumno);            
            teacher.goToClass(adaptado);

        }
        public void ClaseLista()
        {
            teacher.teachingAClass();

        }
    }
}
