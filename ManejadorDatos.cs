using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public abstract class ManejadorDatos
    {
        protected ManejadorDatos? SiguienteManejador;       //Atributo que apunta al siguiente manejador

        public ManejadorDatos(ManejadorDatos manejador) //Metodo que asigna el siguiente manejador
        {
            this.SiguienteManejador = manejador;
        }
        public virtual int numeroPorTeclado()
        {
            if (SiguienteManejador != null)
                return SiguienteManejador.numeroPorTeclado();
            else 
                return 0;
        }
        public virtual string stringPorTeclado()
        {
            if (SiguienteManejador != null)
                return SiguienteManejador.stringPorTeclado();
            else
                return null;
        }

        public virtual int NumeroAleatorio(int max)
        {
            if (SiguienteManejador != null)
                return SiguienteManejador.NumeroAleatorio(max);
            else
                return 0;
        }


        public virtual string StringAleatorio(int cant) 
        {
            if (SiguienteManejador != null)
                return SiguienteManejador.StringAleatorio(cant);
            else
                return null;
        }
        public virtual string NombreAleatorio() 
        {
            if (SiguienteManejador != null)
                return SiguienteManejador.NombreAleatorio();
            else
                return null;
        }


    }
}
