using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrackAll
{
    internal class Program
    {
        const int MAX = 10;
        const int N_CELLE_F = 3;
        const int N_CELLE_M = 4;
        const int N_CELLE_D = 5;

        const int N_TENT_F = 6;
        const int N_TENT_M = 8;
        const int N_TENT_D = 10;
        static int[] codice;       //Array per il codice segreto
        static int[] tentativi;    //Array per il tentativi dell'utente
        static int contatent;
        static bool haivinto;

        static void DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("* SCEGLI LIVELLO *");
            Console.WriteLine("A) LIVELLO FACILE");
            Console.WriteLine("B) LIVELLO MEDIO");
            Console.WriteLine("C) LIVELLO DIFFICILE");
            Console.WriteLine("Q) ESCI");
        }
        static void Main(string[] args)
        {
            char scelta; //variabile locale, solo utilizzabile qua dentro
            bool sceltaValida;
            do
            {
                DisegnaMenu();
                do
                {
                    sceltaValida = true;
                    Console.Write("\nInserisci la scelta: ");
                    scelta = Console.ReadKey(true).KeyChar;
                    switch (scelta)
                    {
                        case 'a':
                            Console.Clear();
                            Console.WriteLine("* LIVELLO FACILE *");
                            Gioca(N_CELLE_F, N_TENT_F);
                            Console.ReadKey();
                            break;
                        case 'b':
                            Console.Clear();
                            Console.WriteLine("* LIVELLO MEDIO *");
                            GeneraCodice(N_CELLE_M);
                            Gioca(N_CELLE_M, N_TENT_M);
                            Console.ReadKey();
                            break;
                        case 'c':
                            Console.Clear();
                            Console.WriteLine("* LIVELLO DIFFICILE *");
                            GeneraCodice(N_CELLE_D);
                            Gioca(N_CELLE_D, N_TENT_D);
                            Console.ReadKey();
                            break;
                        case 'q':
                        case 'Q':
                            break;
                        default:
                            // entra qui se non entra in nessuno dei case precedenti
                            sceltaValida = false;
                            break;
                    }
                } while (!sceltaValida);
            } while (scelta.ToString().ToLower() != "q");
        }
        private static void Gioca(int nCelle, int nTentativi)
        {
            GeneraCodice(nCelle);
            contatent = 0;
            haivinto = false;
            Console.SetCursorPosition(0, 4);
            Console.ForegroundColor = ConsoleColor.Red;
            for (int i = 0; i < nCelle; i++)
                Console.Write(" X ");
            Console.ResetColor();
            do
            {
                Console.SetCursorPosition(0, 2);
                Console.WriteLine($"\nHai ancora {nTentativi - contatent} tentativi");
                contatent++;
                haivinto = Turno(nCelle);
            }
            while (contatent != nTentativi && !haivinto);
            if (haivinto)
                Console.WriteLine("\nHai vinto!");
            else
            {
                Console.WriteLine($"\nHai perso");
                Console.Write("La combinazione era: ");
                for (int i = 0; i < nCelle; i++)
                    Console.Write($" {codice[i]} ");
            }
        }

        private static bool Turno(int n_CELLE)
        {

            int cont = 0;
            tentativi = new int[n_CELLE];
            for (int i = 0; i < tentativi.Length; i++)
            {
                Console.SetCursorPosition(i * 3, 6);
                Console.Write(" ");
                tentativi[i] = InserisciIntero(1, MAX - 1);
            }
            for (int i = 0; i < tentativi.Length; i++)
            {
                if (tentativi[i] == codice[i])
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    cont++;
                }
                else
                    Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(i * 3, 4);
                Console.Write(" X ");
            }
            Console.ResetColor();
            return cont == n_CELLE;
        }

        private static void GeneraCodice(int n_CELLE)
        {
            Random rnd = new Random();
            codice = new int[n_CELLE];
            for(int i = 0; i < codice.Length; i++)
                codice[i] = rnd.Next(1, MAX);
        }
        static int InserisciIntero(int min = 1, int max = 100) //parametro formale, cambia il messaggio in base alla scelta del creator
        {
            int n;
            do
            {} while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }

    }
}
