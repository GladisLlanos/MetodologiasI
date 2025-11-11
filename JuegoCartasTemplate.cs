using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasMet
{
    public abstract class JuegoDeCartas
    {
        public Persona Jugar(Persona p1, Persona p2, int puntosObjetivo)// Agrego el parametro puntosObjetivo
        {
            MezclarMazo();
            //Moficacion Punto 6 --> cambiar el for por el while que termina el juego por el parametro de puntos pasados
            int puntosP1 = 0;
            int puntosP2 = 0;
            int ronda = 1; //Solo para mostrar la ronda actual

            //for (int ronda = 1; ronda <= 5; ronda++)
            //{
            //    Console.WriteLine($"\n Ronda {ronda}");

            //    int carta1 = RepartirCartas(p1);
            //    int carta2 = RepartirCartas(p2);

            //    Console.WriteLine($" {p1.getNombre} recibe la carta: {carta1}");
            //    Console.WriteLine($" {p2.getNombre} recibe la carta: {carta2}");

            //    if (carta1 > carta2)
            //    {
            //        Console.WriteLine($" {p1.getNombre} gana la ronda");
            //        puntosP1++;
            //    }
            //    else if (carta2 > carta1)
            //    {
            //        Console.WriteLine($" {p2.getNombre} gana la ronda");
            //        puntosP2++;
            //    }
            //    else
            //    {
            //        Console.WriteLine(" Empate en la ronda");
            //    }
            //}

            //return DeterminarGanador(p1, p2, puntosP1, puntosP2);

            while (puntosP1 < puntosObjetivo && puntosP2 < puntosObjetivo)
            {
                Console.WriteLine($"\n Ronda {ronda}");

                int carta1 = RepartirCartas(p1);
                int carta2 = RepartirCartas(p2);

                Console.WriteLine($" {p1.getNombre} recibe la carta: {carta1}");
                Console.WriteLine($" {p2.getNombre} recibe la carta: {carta2}");

                if (carta1 > carta2)
                {
                    Console.WriteLine($" {p1.getNombre} gana la ronda");
                    puntosP1++;
                }
                else if (carta2 > carta1)
                {
                    Console.WriteLine($" {p2.getNombre} gana la ronda");
                    puntosP2++;
                }
                else
                {
                    Console.WriteLine(" Empate en la ronda");
                }

                ronda++;
            }
            return DeterminarGanador(p1, p2, puntosP1, puntosP2);
        }

        protected abstract void MezclarMazo();
        protected abstract int RepartirCartas(Persona p);
        protected abstract Persona DeterminarGanador(Persona p1, Persona p2, int puntos1, int puntos2);
    }
}
