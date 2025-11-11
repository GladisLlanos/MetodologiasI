using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public abstract class FabricaDeComparables
    {
        protected ManejadorDatos manejador;
        public FabricaDeComparables()
        {
            manejador = LeerDatos.GetInstance(null);
            manejador = GeneradorDatosAleatorios.GetInstance(manejador);
        }
        public enum Opcion 
        {
            numeros,
            alumno,
            profesor,
            alumnomuyestudioso,
            alumnosProxy,
            alumnosMuyEstudiososProxy,
            alumnosCompuestos,
           // alumnoDesdeArchivo
        }

        public abstract IComparable CrearAleatorio();
        public abstract IComparable CrearPorTeclado();
        public static IComparable CrearAleatorio(Opcion opcion)
        {
            FabricaDeComparables f = CrearFabrica(opcion);
            return f.CrearAleatorio();
        }
        public static IComparable CrearPorTeclado(Opcion opcion)
        {
            FabricaDeComparables f = CrearFabrica(opcion);
            return f.CrearPorTeclado();
        }

        private static FabricaDeComparables CrearFabrica(Opcion opcion)
        {
            FabricaDeComparables f = null;
            switch (opcion)
            {
                case Opcion.numeros: f = new FabricaNumeros(); break;
                case Opcion.alumno: f = new FabricaAlumnos(); break;
                case Opcion.profesor: f = new FabricaProfesores(); break;
                case Opcion.alumnomuyestudioso: f = new FabricaAlumnosEstudiosos(); break;
                case Opcion.alumnosProxy: f = new FabricaProxyAlumnos(); break;
                case Opcion.alumnosMuyEstudiososProxy: f = new FabricaProxyAlumnosEstudiosos(); break;
                case Opcion.alumnosCompuestos: f = new FabricaAlumnosCompuestos(); break;
                ///case Opcion.alumnoDesdeArchivo: f = new FabricaAlumnosDesdeArchivo(); break;

                default:
                    throw new Exception("opcion invalida");
            }
            return f;
        }
    }
}


