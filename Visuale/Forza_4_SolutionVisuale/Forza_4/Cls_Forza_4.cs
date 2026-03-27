using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forza_4
{
    internal class Cls_Forza_4
    {
        public static void Inizializza_Campo(char[,] campo)
        {
            for (int i = 0; i < campo.GetLength(0); i++)
            {
                for(int j = 0; j < campo.GetLength(1); j++)
                {
                    campo[i, j] = '*';
                }
            }
        }

        public static void Stampa_Campo(char[,] campo)
        {
            Console.Clear();
            Disegna_Riga(campo.GetLength(1));
            for (int i = 0; i < campo.GetLength(0); i++)
            {
                Console.Write(" | ");
                for(int j = 0; j < campo.GetLength(1); j++)
                {
                    switch(campo[i, j])
                    {
                        case 'X':
                            Console.ForegroundColor = ConsoleColor.Red; 
                            break;

                        case '0':
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;

                        default:
                            break;
                    }
                    Console.Write(campo[i,j]);
                    Console.ResetColor();
                    Console.Write(" | ");
                }
                Console.WriteLine();
                Disegna_Riga(campo.GetLength(1));
            }
        }

        public static int Posiziona_Gettone(char[,] campo, int colonna, char giocatore_corrente)
        {
            int i = campo.GetLength(0) - 1;
            while (campo[i,colonna] != '*')
            {
                i--;
            }
            campo[i,colonna] = giocatore_corrente;
            return i;
        }

        private static void Disegna_Riga(int colonne)
        {
            Console.WriteLine("  ".PadRight(colonne*4+1, '-'));
        }

        public static bool Controlla_Vittoria(char[,] campo, int i, int j, char giocatore_corrente)
        {
            bool vittoria = false;
            int cnt = 0;
            int pos_i = i, pos_j = j;

            // CONTROLLO VERTICALE
            while (i < campo.GetLength(0) && campo[i, j] == giocatore_corrente)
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
                while (j < campo.GetLength(1) && campo[i, j] == giocatore_corrente)
                {
                    cnt++;
                    j++;
                }
                // conta verso sx
                j = pos_j - 1;
                while (j >= 0 && campo[i, j] == giocatore_corrente)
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
                         && campo[i, j] == giocatore_corrente)
                    {
                        cnt++;
                        i++;
                        j++;
                    }
                    // conta in alto a sx
                    i = pos_i - 1;
                    j = pos_j - 1;
                    while (i >= 0 && j >= 0
                         && campo[i, j] == giocatore_corrente)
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
                             && campo[i, j] == giocatore_corrente)
                        {
                            cnt++;
                            i++;
                            j--;
                        }
                        // conta in alto a dx
                        i = pos_i - 1;
                        j = pos_j + 1;
                        while (i >= 0 && j < campo.GetLength(1)
                             && campo[i, j] == giocatore_corrente)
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

        public static bool Controlla_Pareggio(char[,] campo)
        {
            int j = 0;
            while (j < campo.GetLength(1) && campo[0, j] != '*')
            {
                j++;
            }

            return campo[0, j] != '*';
        }
    }
}
