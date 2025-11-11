using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public interface IObservado
    {
        public void AgregarObservador(IComparable NuevoObservador);
        public void CambiandoAccion(int opcion);


    }
}
