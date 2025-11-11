
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class FabricaAlumnosCompuestos: FabricaDeComparables
    {

        public override IComparable CrearAleatorio()
        {
            AlumnoCompuesto grupo = new AlumnoCompuesto();
            int secuencia = 1;

            for (int i = 1; i <= 5; i++)
            {
                IAlumno proxy = (IAlumno)FabricaDeComparables.CrearAleatorio(Opcion.alumnosProxy);
                //Console.WriteLine($"Alumno generado: {proxy.GetNombre()} {proxy.GetLegajo()} {proxy.GetCalificacion()}");
                proxy = new DecoradorMultiple(proxy, secuencia++); //Alumnos ya decorados
                grupo.AgregarAlumno(proxy);

                proxy = (IAlumno)FabricaDeComparables.CrearAleatorio(Opcion.alumnosMuyEstudiososProxy);
               // Console.WriteLine($"Alumno generado: {proxy.GetNombre()} {proxy.GetLegajo()} {proxy.GetCalificacion()}");

                proxy = new DecoradorMultiple(proxy, secuencia++); //Alumnos ya decorados
                grupo.AgregarAlumno(proxy);
            }

            return grupo;
        }

        public override IComparable CrearPorTeclado()
        {
           
            AlumnoCompuesto grupo = new AlumnoCompuesto();

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Creando alumno proxy {i + 1}:");
                IAlumno proxy = (IAlumno)FabricaDeComparables.CrearPorTeclado(Opcion.alumnosProxy);
                proxy = new DecoradorMultiple(proxy, i); //Alumnos ya decorados
                grupo.AgregarAlumno(proxy);
            }

            return grupo;
        }
        
    }
}
