using Matrici3B;
using System;
using System.Diagnostics.Eventing.Reader;
using Utils;

namespace Matrici
{
    public class ClsMatrici
    {
        public static void CaricaMatriceCasuale(int[,] m)
        {
            //caricamento matrice per righe
            Random rnd = new Random();
            int r = m.GetLength(0); //n°righe
            int c = m.GetLength(1); //n°colonne
            for (int i = 0; i < r; i++)
                for (int j = 0; j < c; j++)
                    m[i, j] = rnd.Next(1, 100);
        }

        public static void StampaMatrice(int[,] m,
            bool coloraDP = false, bool coloraDS = false,
            ConsoleColor colore = ConsoleColor.Green)
        {
            int r = m.GetLength(0); //n°righe
            int c = m.GetLength(1); //n°colonne
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (coloraDP && i == j) Console.ForegroundColor = colore;
                    if (coloraDS && i == c - j - 1) Console.ForegroundColor = colore;
                    Console.Write(m[i, j].ToString().PadRight(4));
                    if (coloraDP || coloraDS) Console.ResetColor();
                }
                Console.WriteLine();
            }
        }


        public static int[,] GeneraMatriceRettangolare()
        {
            int[,] m;
            int r = ClsUtils.IntroduciNumero("Introduci Numero Righe: ");
            int c = ClsUtils.IntroduciNumero("Introduci Numero Colonne: ");
            m = new int[r, c];
            CaricaMatriceCasuale(m);
            StampaMatrice(m);
            return m;
        }
        public static int[,] GeneraMatriceQuadrata()
        {
            int[,] m;
            int dim = ClsUtils.IntroduciNumero("Introduci Numero Righe/Colonne: ");
            m = new int[dim, dim];
            CaricaMatriceCasuale(m);
            StampaMatrice(m);
            return m;
        }

        internal static bool SecondariamenteDominante(int[,] a)
        {
            bool dominante = true;
            int i = 0;
            int j = 0;
            int somma = 0;
            int aus = 0;
            while (dominante && i < a.GetLength(0))
            {
                if (i + j == a.GetLength(0) - 1)
                    aus = a[i, j];
                else
                    somma += a[i, j];
                if (j == a.GetLength(0) - 1)
                {
                    if (aus < somma)
                        dominante = false;
                    else
                    {
                        somma = 0;
                        i++;
                        j = 0;
                    }
                }
                else
                    j++;
            }
            return dominante;
        }

        internal static bool Scacchiera(int[,] a)
        {
            int i = 0;
            int j = 0;
            bool scacchiera = true;
            int aus = a[i, j++];
            while (scacchiera && i < a.GetLength(0))
            {
                if (a[i, j] == aus || (a[i, j] != 0 && a[i, j] != 1))
                    scacchiera = false;
                if (j == a.GetLength(1) - 1)
                {
                    aus = a[i, j];
                    j = 0;
                    i++;
                }
                else
                {
                    aus = a[i, j];
                    j++;
                }
            }
            return scacchiera;
        }

        internal static void StampaScacchieraGiusta(int[,] a)
        {
            int i = 0;
            int j = 0;
            int aus = a[i,j++];
            bool giusta = true;
            Console.ForegroundColor = aus == 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
            Console.Write(aus.ToString().PadRight(4));
            Console.ResetColor();
            while (giusta && i < a.GetLength(0))
            {
                if (a[i, j] == aus || (a[i, j] != 0 && a[i, j] != 1))
                    giusta = false;
                else
                {
                    Console.ForegroundColor = a[i,j] == 0 ? ConsoleColor.Cyan : ConsoleColor.Yellow;
                    Console.Write(a[i,j].ToString().PadRight(4));
                    Console.ResetColor();
                    if (j == a.GetLength(1) - 1)
                    {
                        aus = a[i, j];
                        j = 0;
                        i++;
                        Console.WriteLine();
                    }
                    else
                    {
                        aus = a[i, j];
                        j++;
                    }
                }
            }
        }
    }
}
