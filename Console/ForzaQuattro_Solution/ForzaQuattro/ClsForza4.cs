using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForzaQuattro
{
    public class ClsForza4
    {
        public static void InizializzaCampo(char[,] campo)
        {
            for (int i = 0; i < campo.GetLength(0); i++)
                for (int j = 0; j < campo.GetLength(1); j++)
                    campo[i, j] = '*';
        }

        public static void VisualizzaCampo(char[,] campo)
        {
            Console.Clear();
            DisegnaRiga(campo.GetLength(1));
            for (int i = 0;i < campo.GetLength(0); i++)
            {
                Console.Write(" | ");
                for (int j = 0; j < campo.GetLength(1); j++)
                {
                    Console.ForegroundColor = campo[i,j] == 'X' ? ConsoleColor.Red : campo[i,j] == '0' ? ConsoleColor.Yellow : ConsoleColor.White;
                    Console.Write(campo[i, j]);
                    Console.ResetColor();
                    Console.Write(" | ");
                }
                Console.WriteLine();
                DisegnaRiga(campo.GetLength(1));
            }
        }

        internal static bool ControllaVittoria(char[,] campo, char giocatoreCorrente, int i, int j)
        {
            bool vittoria = false;
            int cnt = 0;
            int pos_i = i, pos_j = j;

            // CONTROLLO VERTICALE
            while (i < campo.GetLength(0) && campo[i, j] == giocatoreCorrente)
            {
                cnt++;
                i++;
            }
            if (cnt == 4)
                vittoria = true;
            else
            { // CONTROLLO ORIZZONTALE
                cnt = 0;
                i = pos_i;
                // conta verso dx
                while (j < campo.GetLength(1) && campo[i, j] == giocatoreCorrente)
                {
                    cnt++;
                    j++;
                }
                // conta verso sx
                j = pos_j - 1;
                while (j >= 0 && campo[i, j] == giocatoreCorrente)
                {
                    cnt++;
                    j--;
                }
                if (cnt >= 4)
                    vittoria = true;
                else
                { // CONTROLLO DIAGONALI
                    // Diagonale Principale
                    cnt = 0;
                    i = pos_i;
                    j = pos_j;
                    // conta in basso a dx
                    while (i < campo.GetLength(0) && j < campo.GetLength(1)
                         && campo[i, j] == giocatoreCorrente)
                    {
                        cnt++;
                        i++;
                        j++;
                    }
                    // conta in alto a sx
                    i = pos_i - 1;
                    j = pos_j - 1;
                    while (i >= 0 && j >= 0
                         && campo[i, j] == giocatoreCorrente)
                    {
                        cnt++;
                        i--;
                        j--;
                    }
                    if (cnt >= 4)
                        vittoria = true;
                    else
                    {// Diagonale Secondaria
                        cnt = 0;
                        i = pos_i;
                        j = pos_j;
                        // conta in basso a sx
                        while (i < campo.GetLength(0) && j >= 0
                             && campo[i, j] == giocatoreCorrente)
                        {
                            cnt++;
                            i++;
                            j--;
                        }
                        // conta in alto a dx
                        i = pos_i - 1;
                        j = pos_j + 1;
                        while (i >= 0 && j < campo.GetLength(1)
                             && campo[i, j] == giocatoreCorrente)
                        {
                            cnt++;
                            i--;
                            j++;
                        }
                        if (cnt >= 4)
                            vittoria = true;
                    }
                }
            }
            return vittoria;
        }

        internal static int PosizionaGettone(char[,] campo, int colonna, char giocatoreCorrente)
        {
            int i = campo.GetLength(0) - 1;
            bool inserito = false;
            while (!inserito && i >= 0)
            {
                if (campo[i, colonna] == '*')
                {
                    campo[i, colonna] = giocatoreCorrente;
                    inserito = true;
                }
                else
                    i--;
            }
            return i;
        }

        internal static bool VerificaCampoPieno(char[,] campo)
        {
            int j = 0;
            while (j < campo.GetLength(1) && campo[0,j] != '*')
            {
                j++;
            }
            return j == campo.GetLength(1);
        }

        private static void DisegnaRiga(int nCol)
        {
            Console.WriteLine("  ".PadRight(4*nCol+1, '-'));
        }
    }
}
