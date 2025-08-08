using System;
using System.Data.SqlTypes;

namespace Juego
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nombre de usuario");
            string usuario = Console.ReadLine();
            Console.WriteLine("Elije tu personaje");
            Console.WriteLine("1:Rapilon      Habilidades (Doble Salto, Sprint) Desventaja (-20% Extra por segundo que te tardas)");
            Console.WriteLine("2:Tanka        Habilidades (Embestida, Empuje de objetos) Desventaja (-20% de velocidad)");
            Console.WriteLine("3:Nodoa        Habilidades (Vuelo limitado, Desaparicion de objetos) Desventaja (-20% de recarga de habilidades)");
            Console.WriteLine("4:Tesla        Habilidades (Construccion de plataformas hasta 2, Desmantelacion de plataforma) desventaja (-200 puntos por plataforma)");
            int p = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Controles W(avanzar) j(saltar) P(habilidad 1) O(habilidad 2)");
            Console.WriteLine("Presiona r para empezar");
            string r = Console.ReadLine();
            while (r != "r")
            {
                Console.WriteLine("aun no estas listo por no poner r");
                r = Console.ReadLine();
            }
            Console.WriteLine("3");
            Console.WriteLine("2");
            Console.WriteLine("1");
            Console.WriteLine("Vas");
            Obsatuculo(p);
            vacio (p);
            vacio (p);
            Obsatuculo(p);
            ObsatuculoGrande(p);
            Console.WriteLine("Felicidades " + usuario + " has superado el obstaculo con el personaje " + p);
        }

        static void Obsatuculo(int personaje)
        {
            Console.WriteLine("Hay un obstaculo");
            while (true)
            {
                string accion = Console.ReadLine();
                if (accion == "j")
                {
                    Console.WriteLine("obstaculo saltado");
                    break;
                }
                else if (accion == "p")
                {
                    if (Habilidad1(personaje))
                    {
                        Console.WriteLine("obstaculo superado con habilidad");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("La habilidad no fue suficiente");
                    }
                }
                else
                {
                    Console.WriteLine("no se supero el obstaculo");
                }
            }
        }
        static void ObsatuculoGrande(int personaje)
        {
            Console.WriteLine("Hay un obstaculo");
            while (true)
            {
                string accion = Console.ReadLine();
                
                if (accion == "p")
                {
                    if (Habilidad1(personaje))
                    {
                        Console.WriteLine("obstaculo superado con habilidad");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("La habilidad no fue suficiente");
                    }
                }
                else
                {
                    Console.WriteLine("no se supero el obstaculo");
                }
            }
        }
        static bool Habilidad1(int personaje)
        {
            switch (personaje)
            {
                case 1:
                    Console.WriteLine("Usaste Doble Salto");
                    return true;
                case 2:
                    Console.WriteLine("Usaste Embestida");
                    return true;
                case 3:
                    Console.WriteLine("Usaste Vuelo limitado");
                    return true;
                case 4:
                    Console.WriteLine("Construiste una plataforma");
                    return true;
                default:
                    Console.WriteLine("Personaje no válido");
                    return false;
            }
        }
        static void vacio(int personaje)
        {
            Console.WriteLine("Zona sin obstáculo.");
            while (true)
            {
                string accion = Console.ReadLine();
                if (accion == "w")
                {
                    Console.WriteLine("Avanzaste correctamente.");
                    break;
                }
                else
                {
                    Console.WriteLine("Sigues en tu mismo lugar");
                }
            }
        }
    }
}
