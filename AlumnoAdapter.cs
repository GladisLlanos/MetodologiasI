using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class AlumnoToStudent : Student
      {
            private IAlumno alumno;

            public AlumnoToStudent(IAlumno alumno)
            {
                this.alumno = alumno;
            }

            public string getName()
            {
                return alumno.GetNombre();
            }


        int Student.yourAnswerIs(int question)
        {
            return alumno.ResponderPregunta(question);
        }

        void Student.setScore(int score)
        {
            alumno.SetCalificacion(score);
        
        }

        string Student.showResult()
        {
            return alumno.MostrarCalificacion();
        }

        bool Student.equals(Student student)
        {
            return alumno.SosIgual(((AlumnoToStudent)student).alumno);
        }

        bool Student.lessThan(Student student)
        {
            return alumno.SosMenor(((AlumnoToStudent)student).alumno);

        }

        bool Student.greaterThan(Student student)
        {
            return alumno.SosMayor(((AlumnoToStudent)student).alumno);

        }
    }
    
}
