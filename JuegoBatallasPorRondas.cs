using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
   // En cada mano se repartirá una carta, y se acumularán puntos.Al final, el que tenga más puntos gana.
    public class JuegoBatallaPorRondas : JuegoDeCartas
    {
        private Random rnd = new Random();

        protected override void MezclarMazo()
        {
            Console.WriteLine("..........................................");
            Console.WriteLine("...B A T A L L A    P O R   R O N D A S...");
            Console.WriteLine("Mezclando el mazo...");
        }

        protected override int RepartirCartas(Persona p)
        {
            return rnd.Next(1, 11); // Carta entre 1 y 10
        }

        protected override Persona DeterminarGanador(Persona p1, Persona p2, int puntos1, int puntos2)
        {
            Console.WriteLine($" Resultado final:");
            Console.WriteLine($"{p1.getNombre}: {puntos1} puntos");
            Console.WriteLine($"{p2.getNombre}: {puntos2} puntos");

            if (puntos1 > puntos2) return p1;
            if (puntos2 > puntos1) return p2;

            Console.WriteLine("¡Empate total!");
            return null;
        }
    }
}
