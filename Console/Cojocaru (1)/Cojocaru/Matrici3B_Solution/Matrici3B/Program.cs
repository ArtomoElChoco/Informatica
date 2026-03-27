using System;

using Utils;
using Matrici;
using System.Net.NetworkInformation;

namespace Matrici3B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a, b;
            int r, c, dim;
            char scelta;
            do
            {
                scelta = DisegnaMenu();
                Console.WriteLine("\n");
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        a = new int[4, 4] { { 0, 5, 1, 7 }, { 3, 4, 7, 0 }, { 1, 9, 1, 2 }, {2, 0, 0, 1 } };
                        //a = ClsMatrici.GeneraMatriceQuadrata();
                        ClsMatrici.StampaMatrice(a);
                        if (ClsMatrici.SecondariamenteDominante(a))
                            Console.WriteLine("Matrice Secondariamente Dominante");
                        else
                            Console.WriteLine("Matrice NON Secondariamente Dominante");
                            break;
                    case 'b':
                    case 'B':
                        a = new int[4, 5] { { 0, 1, 0, 1, 0 }, { 1, 0, 1, 0, 1 }, { 0, 1, 0, 1, 0 }, { 1, 0, 1, 0, 1 } };
                        ClsMatrici.StampaMatrice(a);
                        if (ClsMatrici.Scacchiera(a))
                            Console.WriteLine("Scacchiera");
                        else
                            Console.WriteLine("Non Scacchiera");
                            break;
                    case 'c':
                    case 'C':
                        a = new int[4, 5] { { 0, 1, 0, 1, 0 }, { 1, 0, 1, 0, 1 }, { 0, 1, 0, 0, 0 }, { 1, 0, 1, 0, 1 } };
                        ClsMatrici.StampaScacchieraGiusta(a);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default:
                        Console.WriteLine("\nScelta non ammessa: RIPROVA!");
                        break;
                }
                if (scelta != 'q' && scelta != 'Q')
                    ClsUtils.AttesaTasto();
            } while (scelta.ToString().ToLower() != "q");
        }

        private static char DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** VERIFICA MATRICI COJOCARU 3BINF ***");
            Console.WriteLine("A) Matrice quadrata secondariamente dominante");
            Console.WriteLine("B) Matrice schacchiera");
            Console.WriteLine("C) Matrice schacchiera colorata");
            Console.WriteLine("\nQ) ESCI");
            Console.Write("\nInserisci la SCELTA");
            return Console.ReadKey(true).KeyChar;
        }

    }
}
