using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    //  Cada jugador recibe dos cartas por ronda.
    //  Si ambas cartas son iguales(por ejemplo, dos 7), gana automáticamente la ronda.
    //  Si ningún jugador tiene par, gana quien tenga la suma más alta.Se juegan 5 rondas.
    public class JuegoDueloDePares : JuegoDeCartas
    {
        private Random rnd = new Random();

        protected override void MezclarMazo()
        {
            Console.WriteLine(" Mezclando el mazo...");
        }

        protected override int RepartirCartas(Persona p)
        {
            int carta1 = rnd.Next(1, 11);
            int carta2 = rnd.Next(1, 11);
            Console.WriteLine($" {p.getNombre} recibe {carta1} y {carta2}");

            // Si tiene par, devuelve un valor especial (por ejemplo 100 + carta) para identificarlo
            return (carta1 == carta2) ? 100 + carta1 : carta1 + carta2;
        }

        protected override Persona DeterminarGanador(Persona p1, Persona p2, int puntos1, int puntos2)
        {
            Console.WriteLine($"\n Resultado final:");
            Console.WriteLine($"{p1.getNombre}: {puntos1} puntos");
            Console.WriteLine($"{p2.getNombre}: {puntos2} puntos");

            if (puntos1 > puntos2) return p1;
            if (puntos2 > puntos1) return p2;

            Console.WriteLine(" ¡Empate total!");
            return null;
        }
    }
}
