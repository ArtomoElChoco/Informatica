using ForzaQuattro;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampoMinato
{
    internal class Program
    {
        const int N_BOMBE = 10;
        const int DIM_CAMPO = 10;
        static int[,] campo = new int[DIM_CAMPO + 2, DIM_CAMPO + 2];
        static char[,] campografico = new char[DIM_CAMPO + 2, DIM_CAMPO + 2];
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            InizializzaCampo();
            MettiBombe();
            Gioca();
            Console.ReadKey();
        }

        private static void Gioca()
        {
            int count = 0;
            bool perso = false;
            do
            {
                int x, y;
                do
                {
                    Console.Clear();
                    VisualizzaCampo(false);
                    x = ClsUtils.IntroduciNumero("Riga: ", 1, DIM_CAMPO);
                    y = ClsUtils.IntroduciNumero("Colonna: ", 1, DIM_CAMPO);
                } while (campo[x, y] == 0);
                count++;
                if (campo[x, y] == 100)
                {
                    Console.WriteLine("\n\nHAI PERSO!\n\n");
                    VisualizzaCampo(true);
                    perso = true;
                }
                else if (campo[x, y] == 0)
                {
                    campo[x, y] = -1;
                    campografico[x, y] = 'O';
                }
                else
                {
                    campografico[x, y] = (char)(campo[x, y] + 48);
                }
            }
            while (!perso && count < DIM_CAMPO * DIM_CAMPO - N_BOMBE);
            if (!perso)
                Console.WriteLine("\n\nBRAVO HAI VINTO!\n\n");
        }

        private static void InizializzaCampo()
        {
            for (int i = 1; i <= DIM_CAMPO; i++)
            {
                for (int j = 1; j <= DIM_CAMPO; j++)
                {
                    campo[i, j] = -1;
                    campografico[i, j] = '-';
                }
            }
        }

        private static void MettiBombe()
        {
            for (int i = 0; i < N_BOMBE; i++)
            {
                int x, y;
                do
                {
                    x = rnd.Next(1, DIM_CAMPO + 1);
                    y = rnd.Next(1, DIM_CAMPO + 1);
                } while (campo[x, y] == 100);
                campo[x, y] = 100;
                MettiNumeriIntorno(x, y);
            }
            //VisualizzaCampo();
        }

        private static void MettiNumeriIntorno(int x, int y)
        {
            if (campo[x - 1, y - 1] != 100)
                campo[x - 1, y - 1]++;

            if (campo[x - 1, y] != 100)
                campo[x - 1, y]++;

            if (campo[x - 1, y + 1] != 100)
                campo[x - 1, y + 1]++;

            if (campo[x, y - 1] != 100)
                campo[x, y - 1]++;

            if (campo[x, y + 1] != 100)
                campo[x, y + 1]++;

            if (campo[x + 1, y - 1] != 100)
                campo[x + 1, y - 1]++;

            if (campo[x + 1, y] != 100)
                campo[x + 1, y]++;

            if (campo[x + 1, y + 1] != 100)
                campo[x + 1, y + 1]++;
        }

        private static void VisualizzaCampo(bool isDebug)
        {
            for (int i = 1; i <= DIM_CAMPO; i++)
            {
                for (int j = 1; j <= DIM_CAMPO; j++)
                {
                    Console.BackgroundColor = campografico[i, j] == 'O' ? ConsoleColor.Cyan : ConsoleColor.Black;
                    Console.Write("  " + campografico[i, j] + "  ");
                }
                Console.WriteLine();
            }
        }
    }
}
