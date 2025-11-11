using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    internal class OrdenInicio : OrdenEnElAula1
    {
        Aula Nuevaaula;
        public OrdenInicio(Aula aula)
        {
            Nuevaaula = aula;
        }
        public void Ejecutar()
        {
            Nuevaaula.Comenzar();
        }
    }
}
