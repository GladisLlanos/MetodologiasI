using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public class OrdenAulaLlena: OrdenEnElAula1
    {
        Aula Nuevaaula;
        public OrdenAulaLlena(Aula aula)
        {
            Nuevaaula = aula;
        }
        public void Ejecutar()
        {
            Nuevaaula.ClaseLista();
        }
    }
}
