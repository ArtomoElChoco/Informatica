using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cani
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cani = new string[20]
{
    "Fido", "Luna", "Rex", "Milo", "Bella",
    "Rocky", "Argo", "Nala", "Zeus", "Kira",
    "Toby", "Maya", "Leo", "Daisy", "Thor",
    "Coco", "Jack", "Lily", "Oscar", "Mia"
};

            string[] speci = new string[20]
            {
    "Labrador", "Pastore Tedesco", "Labrador", "Bulldog", "Beagle",
    "Pastore Tedesco", "Beagle", "Labrador", "Boxer", "Bulldog",
    "Beagle", "Labrador", "Boxer", "Pastore Tedesco", "Bulldog",
    "Labrador", "Beagle", "Boxer", "Labrador", "Pastore Tedesco"
            };

            int[] voti = new int[cani.Length];
            ClsCani.CaricaVoti(voti);
            char scelta;
            do
            {
                DisegnaMenu();
                scelta = Console.ReadKey(true).KeyChar;
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        ClsCani.VisualizzaTabella(cani, speci, voti);
                        break;
                    case 'b':
                    case 'B':
                        ClsCani.CercaCaniSpecie(cani, speci);
                        break;
                    case 'c':
                    case 'C':
                        ClsCani.OrdinaInBaseAllaSpecie(cani, speci, voti);
                        ClsCani.CercaCaniSpecieOrdinato(cani, speci, voti);
                        break;
                    case 'd':
                    case 'D':
                        ClsCani.OrdinaInBaseAllaSpecie(cani, speci, voti);
                        ClsCani.ContaCaniPerSpecie(speci);
                        break;
                    case 'e':
                    case 'E':
                        ClsCani.OrdinaInBaseAllaSpecie(cani, speci, voti);
                        ClsCani.CalcolaMediaVotiCaniSpecie(speci, voti);
                        break;
                    case 'f':
                    case 'F':
                        ClsCani.OrdinaInBaseAllaSpecie(cani, speci, voti);
                        ClsCani.CalcolaMediaVotiCaniPerOgniSpecie(speci, voti);
                        break;
                    case 'g':
                    case 'G':
                        ClsCani.OrdinaInBaseAllaSpecie(cani, speci, voti);
                        ClsCani.MediaVotiCaniSpecieMinima(speci, voti);
                        break;
                    case 'h':
                    case 'H':
                        ClsCani.OrdinaCani(cani, speci, voti);
                        ClsCani.RicercaBinaria(cani, speci, voti);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default:
                        Console.WriteLine("Scelta non ammessa!");
                        break;
                }
                Console.ReadKey(true);
            }
            while (scelta != 'q' && scelta != 'Q');
        }

        private static void DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** MENU CANI ***");
            Console.WriteLine("A) STAMPA VETTORI CANI E SPECI");
            Console.WriteLine("B) RICERCA CANI DI UNA SPECIE");
            Console.WriteLine("C) ORDINA SPECI E RICERCA CANI DI UNA SPECIE");
            Console.WriteLine("D) CONTARE NUMERO CANI PER OGNI SPECIE");
            Console.WriteLine("E) CALCOLARE MEDIA VOTI CANI DI UNA SPECIE");
            Console.WriteLine("F) CALCOLARE MEDIA VOTI CANI PER OGNI SPECIE");
            Console.WriteLine("G) CERCARE SPECIE CON MEDIA VOTI CANI MINIMA");
            Console.WriteLine("H) RICERCA BINARIA DI UN CANE");
            Console.WriteLine("\nQ) ESCI");
            Console.WriteLine("\nInserisci la SCELTA");
        }
    }
}
