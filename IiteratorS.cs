using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public interface IIterator
    {
        void First();
        void Next();
        bool HashNext();
        object Current();   //Devuelve un objeto
    }



}
