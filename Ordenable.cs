using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public interface Ordenable
    {
        public interface IOrdenable
        {
            void SetOrdenInicio(OrdenEnElAula1 orden);
            void SetOrdenLlegaAlumno(OrdenAula2 orden);
            void SetOrdenAulaLlena(OrdenEnElAula1 orden);
        }
    }
}
