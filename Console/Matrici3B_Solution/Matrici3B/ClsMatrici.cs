using Matrici3B;
using System;
using System.Runtime.InteropServices;
using Utils;

namespace Matrice
{
    public class ClsMatrici
    {
        static Random rnd = new Random();
        public static void CaricaMatCasuale(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for (int i = 0; i < r; i++) 
            {
                for(int j = 0;  j < c; j++) 
                {
                    a[i, j] = rnd.Next(1, 100);
                }
            }
        }

        public static int SommaMat(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne
            int somma = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0;j < c; j++)
                {
                    somma += a[i, j];
                }
            }

            return somma;
        }

        public static void StampaMat(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for(int i = 0; i < r; i++)
            {
                for (int j = 0;j < c; j++)
                {
                    Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static int MaxMat(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne
            int max = int.MinValue;
            for (int i = 0; i < r; i++)
                for (int j = 0; j < c; j++)
                    if( a[i, j] > max)
                        max = a[i, j];
            return max;
        }

        public static double MedMat(int[,] a)
        {
            double media = 0;
            int dim = Math.Min(a.GetLength(0), a.GetLength(1));
            for (int i = 0; i < dim; i++)
                media += a[i, i];

            return media / dim;
        }

        public static double MedMatSec(int[,] a)
        {
            double media = 0;
            int dim = Math.Min(a.GetLength(0), a.GetLength(1));
            for (int i = 0; i < dim; i++)
                media += a[i, dim - i - 1];

            return media / dim;
        }

        public static int SommaCorn(int[,] a)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            int somma = 0;
            for(int i = 0; i < r; i++)
            {
                somma += a[i, 0] + a[i, c - 1];
            }

            for(int i = 1; i < c-1; i++)
            {
                somma += a[0, i] + a[r - 1, i];
            }

            return somma;
        }

        public static void StampaMatColorata(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if(i == j)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void StampaMatColorataSec(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (i + j == c-1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void StampaMatDiagonale(int[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (i + j == c - 1 && i == j)
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        if (i + j == c - 1)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write(a[i, j].ToString().PadRight(4));
                            Console.ResetColor();
                        }
                    else
                        if(i == j)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(a[i, j].ToString().PadRight(4));
                            Console.ResetColor();
                        }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void ColoraCorniceMat(int[,] a)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if(i == 0 || i == r-1 || j == 0 || j == c - 1)
                    {
                        Console.ForegroundColor= ConsoleColor.Cyan;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static int ContaXinMat(int[,] a, int x)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            int cont = 0;
            for (int i = 0; i<r; i++)
            {
                for(int j = 0; j < c; j++)
                {
                    if (a[i, j] == x)
                    {
                        cont++;
                    }
                }
            }
            return cont;
        }

        public static void StampaXColorata(int[,] a, int x)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (a[i, j] == x)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static bool VerificaSommaRigaUgualeSommaColonna(int[,] a, int i, int j)
        {
            return SommaRiga(a, i) == SommaColonna(a, j);
        }

        private static int SommaColonna(int[,] a, int j)
        {
            int somma = 0;
            for (int i = 0; i < a.GetLength(1); i++)
            {
                somma += a[i, j];
            }
            return somma;
        }

        private static int SommaRiga(int[,] a, int i)
        {
            int somma = 0;
            for(int j = 0; j < a.GetLength(1); j++)
            {
                somma += a[i, j];
            }
            return somma;
        }

        public static void StampaRigaIeColonnaJ(int[,] a, int riga, int colonna)
        {
            int dim = a.GetLength(0);
            for (int i = 0; i < dim; i++)
            {
                for (int j = 0; j < dim; j++)
                {
                    if (i == riga || j == colonna)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static double MediaDp(int[,] a)
        {
            int dim = a.GetLength(0);
            double media = 0;

            for (int i = 0; i < dim; i++)
            {
                for (int j = 0; j < dim; j++)
                {
                    if (i == j)
                    {
                        media += a[i, j];
                    }
                }
            }
            return media / dim;
        }

        public static double MediaDs(int[,] a)
        {
            int dim = a.GetLength(0);
            double media = 0;

            for (int i = 0; i < dim; i++)
            {
                for (int j = 0; j < dim; j++)
                {
                    if (i + j == dim-1)
                    {
                        media += a[i, j];
                    }
                }
            }
            return media / dim;
        }

        public static bool ElementiTuttiUguali(int[,] a)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            bool uguali = true;
            int i = 0, j = 1;
            while (uguali && j < c-1)
            {
                if (a[i, j] == a[0, 0])
                {
                    if (j == c - 1)
                    {
                        i++;
                        j = 0;
                    }
                    else
                        j++;
                }
                else
                    uguali = false;
            }
            return uguali;
        }

        public static bool MatriceOrdinata(int[,] a)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            bool ordinato = true;
            int i = 0, j = 1;
            int prec = a[0,0];
            while (ordinato && j < c-1)
            {
                if (a[i, j] >= prec)
                {
                    prec = a[i, j];
                    if (j == c - 1)
                    {
                        i++;
                        j = 0;
                    }
                    else
                        j++;
                }
                else
                    ordinato = false;
            }
            return ordinato;
        }

        public static bool MatriceUnitaria(int[,] a)
        {
            int dim = a.GetLength(0);
            bool unitaria = true;
            int i = 0, j = 0;
            while (unitaria && j < dim - 1)
            {
                if (i == j)
                {
                    if (a[i, j] == 1)
                    {
                        if (j == dim - 1)
                        {
                            i++;
                            j = 0;
                        }
                        else
                            j++;
                    }
                    else
                        unitaria = false;
                }
                else
                {
                    if (a[i, j] == 0)
                    {
                        if (j == dim - 1)
                        {
                            i++;
                            j = 0;
                        }
                        else
                            j++;
                    }
                    else
                        unitaria = false;
                }
            }
            return unitaria;
        }

        public static int[,] GeneraMatRettangolare()
        {
            int[,] m;
            int r = ClsUtils.IntroduciNumero("Inserisci il numero di righe: ");
            int c = ClsUtils.IntroduciNumero("Inserisci il numero di colonne: ");
            m = new int[r, c];
            ClsMatrici.CaricaMatCasuale(m);
            ClsMatrici.StampaMat(m);
            return m;
        }

        public static int[,] GeneraMatQuadrata() {
            int[,] m;
            int dim = ClsUtils.IntroduciNumero("Inserisci la dimensione della matrice quadrata: ");
            m = new int[dim, dim];
            ClsMatrici.CaricaMatCasuale(m);
            ClsMatrici.StampaMat(m);
            return m;
        }

        public static bool MatriceCroce(int[,] a)
        {
            int dim = a.GetLength(0);
            bool concroce = true;
            int i = 0, j = 0;
            while (concroce && j < dim - 1)
            {
                if (i == dim / 2 || j == dim / 2)
                {
                    if (a[i, j] == 1)
                    {
                        if (j == dim - 1)
                        {
                            i++;
                            j = 0;
                        }
                        else
                            j++;
                    }
                    else
                        concroce = false;
                }
                else
                {
                    if (a[i, j] == 0)
                    {
                        if (j == dim - 1)
                        {
                            i++;
                            j = 0;
                        }
                        else
                            j++;
                    }
                    else
                        concroce = false;
                }
            }
            return concroce;
        }

        public static bool MatriceNulla(int[,] a)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            bool nullo = true;
            int i = 0, j = 1;
            while (nullo && j < c - 1)
            {
                if (a[i,j] == 0)
                {
                    if (j == c - 1)
                    {
                        i++;
                        j = 0;
                    }
                    else
                        j++;
                }
                else
                    nullo = false;
            }
            return nullo;
        }

        public static bool MatriciUguali(int[,] a, int[,] b)
        {
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            bool uguali = true;
            int i = 0, j = 1;
            if (a.GetLength(0) + a.GetLength(1) != b.GetLength(0) + b.GetLength(1))
                return false;
            else
            {
                while (uguali && j < c - 1)
                {
                    if (a[i, j] == b[i,j])
                    {
                        if (j == c - 1)
                        {
                            i++;
                            j = 0;
                        }
                        else
                            j++;
                    }
                    else
                        uguali = false;
                }
                return uguali;
            }

        }

        public static void SommainVettoreRighe(int[,] a)
        {
            int[] v = new int[a.GetLength(0)];
            for(int i = 0; i < a.GetLength(0); i++)
            {
                for(int j = 0; j < a.GetLength(1); j++)
                {
                    v[i] += a[i, j];
                }
            }
            ClsVettori.StampaVettore(v);
        }

        public static void SommainVettoreColonne(int[,] a)
        {
            int[] v = new int[a.GetLength(0)];
            for (int j = 0; j < a.GetLength(1); j++)
            {
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    v[j] += a[i, j];
                }
            }
            ClsVettori.StampaVettore(v);
        }

        public static void StampaTriangoloSopraDP(int[,] a)
        {
            Console.WriteLine();
            for(int i = 0; i <= a.GetLength(0)-2; i++)
            {
                for(int j = i+1; j <= a.GetLength(1)-1;j++)
                    Console.Write(a[i,j].ToString().PadRight(4));
                Console.WriteLine();
            }
        }

        public static void StampaTriangoloSottoDP(int[,] a)
        {
            Console.WriteLine();
            for (int i = 1; i <= a.GetLength(0) - 1; i++)
            {
                for (int j = 0; j <= i-1; j++)
                    Console.Write(a[i, j].ToString().PadRight(4));
                Console.WriteLine();
            }
        }

        public static void StampaTriangoloSopraDPColorato(int[,] a)
        {
            Console.WriteLine();
            int r = a.GetLength(0);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < r; j++)
                {
                    if (j > i)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void StampaTriangoloSottoDPColorato(int[,] a)
        {
            Console.WriteLine();
            int r = a.GetLength(0);
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < r; j++)
                {
                    if (j < i)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void ContaXTriangoloSopraDP(int[,] a, int x)
        {
            Console.WriteLine();
            int r = a.GetLength(0);
            int cont = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = i+1; j <= r-1; j++)
                {
                    if (a[i, j] == x)
                        cont++;
                }
            }
            Console.WriteLine($"{x} trovata {cont} volte");
        }

        public static void TrovaXTriangoloSopraDP(int[,] a, int x)
        {
            int r = a.GetLength(0);
            int i = 0;
            int j = i + 1;
            bool trovato = false;
            while(!trovato && i <= r - 2)
            {
                if (a[i, j] != x)
                {
                    if (j == r - 1)
                    {
                        i++;
                        j = i + 1;
                    }
                    else
                        j++;
                }
                else
                    trovato = true;
            }
            if (trovato)
                Console.WriteLine($"{x} trovato in riga {i} e colonna {j}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void TrovaXMatrice(int[,] a, int x)
        {
            bool trovato = false;
            int i = 0;
            int j = 0;
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            while(!trovato && i <= r - 1)
            {
                if (a[i, j] != x)
                {
                    if (j == c - 1)
                    {
                        i++;
                        j = 0;
                    }
                    else
                        j++;
                }
                else
                {
                    trovato = true;
                }
            }
            if (trovato)
                Console.WriteLine($"{x} trovato in riga {i} e colonna {j}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void TrovaXTriangoloSottoDP(int[,] a, int x)
        {
            bool trovato = false;
            int i = 1;
            int j = 0;
            int r = a.GetLength(0);
            int c = a.GetLength(1);
            while (!trovato && i <= r - 1)
            {
                if (a[i, j] != x)
                {
                    if (j == i)
                    {
                        i++;
                        j = 0;
                    }
                    else
                        j++;
                }
                else
                {
                    trovato = true;
                }
            }
            if (trovato)
                Console.WriteLine($"{x} trovato in riga {i} e colonna {j}");
            else
                Console.WriteLine("Non trovato");
        }

        public static void ContaXTriangoloSottoDP(int[,] a, int x)
        {
            Console.WriteLine();
            int r = a.GetLength(0);
            int cont = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (a[i, j] == x)
                        cont++;
                }
            }
            Console.WriteLine($"{x} trovata {cont} volte");
        }

        public static bool QuadratoMagico(int[,] a)
        {
            bool magico = true;
            int x = sommaDP(a);
            if (x == sommaDS(a))
            {
                if (ControllaRighe(a, x))
                {
                    if(!ControllaColonne(a,x))
                        magico = false;
                }

                else
                    magico = false;

            }
            else
                magico = false;
            return magico;
        }

        private static bool ControllaColonne(int[,] a, int x)
        {
            bool magico = true;
            int j = 0;
            do
            {
                if (SommaColonna(a, j) != x)
                    magico = false;
                else
                    j++;
            } while (magico && j <= a.GetLength(0) - 1);

            return magico;
        }

        private static bool ControllaRighe(int[,] a, int x)
        {
            bool magico = true;
            int i = 0;
            do
            {
                if (SommaRiga(a, i) != x)
                    magico = false;
                else
                    i++;
            } while (magico && i <= a.GetLength(0)-1);

            return magico;
        }

        private static int sommaDS(int[,] a)
        {
            int somma = 0;
            int j = a.GetLength(0) - 1;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                somma += a[i, j--];
            }
            return somma;
        }

        private static int sommaDP(int[,] a)
        {
            int somma = 0;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                somma += a[i, i];
            }
            return somma;
        }

        //Gioco effettivo, e controllo di vittoria
        public static void Tris(char[,] a)
        {
            bool vinto = false;
            int turno = 1;
            int cont = 0;
            do
            {
                Console.Clear();
                StampaTris(a);
                cont++;
                if (ControlloTris1(a, turno))
                {
                    Console.BackgroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ha vinto Giocatore 1");
                    Console.ResetColor();
                    vinto = true;
                }
                else if (ControlloTris2(a, turno))
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Ha vinto Giocatore 2");
                    Console.ResetColor();
                    vinto = true;
                }
                else if (cont == 10)
                {
                    Console.WriteLine("Pareggio");
                    vinto = true;
                }
                else
                {
                    Console.WriteLine($"Tocca a Giocatore {turno}");
                    InserisciTris(a, ref turno);
                }
            } while (!vinto);
        }

        //Controllo vittoria giocatore 2
        private static bool ControlloTris2(char[,] a, int turno)
        {
            bool vinto = false;
            int i = 0;
            int j = 0;
            int cont = 0;
            //Righe
            while (!vinto && i <= a.GetLength(0) - 1)
            {
                if (a[i, j] == 'O')
                {
                    cont++;
                    if (j == a.GetLength(1) - 1)
                        j = 0;
                    else
                        j++;
                }
                else
                {
                    cont = 0;
                    j = 0;
                    i++;
                }
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = 0;
            //Colonne
            while (!vinto && j <= a.GetLength(1) - 1)
            {
                if (a[i, j] == 'O')
                {
                    cont++;
                    if (i == a.GetLength(0) - 1)
                        i = 0;
                    else
                        i++;
                }
                else
                {
                    cont = 0;
                    i = 0;
                    j++;
                }
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = 0;
            //Diagonale Principale
            while (!vinto && i < a.GetLength(0))
            {
                if (a[i, j] == 'O')
                    cont++;
                else
                    cont = 0;
                i++;
                j++;
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = a.GetLength(1) - 1;
            //Diagonale Secondaria
            while (!vinto && i < a.GetLength(0))
            {
                if (a[i, j] == 'O')
                    cont++;
                else
                    cont = 0;
                i++;
                j--;
                if (cont == 3)
                    vinto = true;
            }
            return vinto;
        }

        //Controllo vittoria giocatore 1
        private static bool ControlloTris1(char[,] a, int turno)
        {
            bool vinto = false;
            int i = 0;
            int j = 0;
            int cont = 0;
            while (!vinto && i <= a.GetLength(0)-1)
            {
                    if (a[i, j] == 'X')
                    {
                        cont++;
                        if (j == a.GetLength(1) - 1)
                            j = 0;
                        else
                            j++;
                    }
                    else
                    {
                        cont = 0;
                        j = 0;
                        i++;
                    }
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = 0;
            while (!vinto && j <= a.GetLength(1) - 1)
            {
                if (a[i, j] == 'X')
                {
                    cont++;
                    if (i == a.GetLength(0) - 1)
                        i = 0;
                    else
                        i++;
                }
                else
                {
                    cont = 0;
                    i = 0;
                    j++;
                }
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = 0;
            while (!vinto && i < a.GetLength(0))
            {
                if (a[i, j] == 'X')
                    cont++;
                else
                    cont = 0;
                i++;
                j++;
                if (cont == 3)
                    vinto = true;
            }
            i = 0;
            j = a.GetLength(1)-1;
            while (!vinto && i < a.GetLength(0))
            {
                if (a[i, j] == 'X')
                    cont++;
                else
                    cont = 0;
                i++;
                j--;
                if (cont == 3)
                    vinto = true;
            }
            return vinto;
        }

        //Inserisci numero con controllo che non sia una cella occupata
        private static void InserisciTris(char[,] a, ref int turno)
        {
            bool occupato = true;
            int i;
            int j;
            do
            {
                occupato = true;
                i = ClsUtils.IntroduciNumero("Inserisci numero riga: ", 0, 2);
                j = ClsUtils.IntroduciNumero("Inserisci numero colonna: ", 0, 2);
                if (a[i, j] == '-')
                {
                    occupato = false;
                    if (turno == 1)
                    {
                        a[i, j] = 'X';
                        turno++;
                    }
                    else
                    {
                        a[i, j] = 'O';
                        turno--;
                    }
                }
                else
                    Console.WriteLine("Cella Occupata!");
            }
            while (occupato);
        }

        //Stampa la matrice del tris
        public static void StampaTris(char[,] a)
        {
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne

            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if (a[i, j] == 'X')
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else if (a[i,j] == 'O')
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(a[i, j].ToString().PadRight(4));
                        Console.ResetColor();
                    }
                    else
                        Console.Write(a[i, j].ToString().PadRight(4));
                }
                Console.WriteLine();
            }
        }

        public static void CaricamentoPosCasuale(int[,] a)
        {
            int i;
            int j;
            int cont = 1;
            do
            {
                i = rnd.Next(0, a.GetLength(0));
                j = rnd.Next(0, a.GetLength(1));
                if (a[i, j] == 0)
                    a[i, j] = cont++;
            } while (cont <= a.GetLength(0) * a.GetLength(1));
            StampaMat(a);
        }

        public static void TrovaRigaoColonnaSommaMaggiore(int[,] a)
        {
            int maxr = int.MinValue;
            int maxc = int.MinValue;
            int i = 0;
            int j = 0;
            int maxi = 0;
            int maxj = 0;
            do
            {
                if (SommaRiga(a, i) > maxr)
                {
                    maxr = SommaRiga(a, i);
                    maxi = i++;
                }
                else
                    i++;
            } while (i < a.GetLength(0));
            do
            {
                if (SommaColonna(a, j) > maxc)
                {
                    maxc = SommaColonna(a, j);
                    maxj = j++;
                }
                else
                    j++;
            } while (j < a.GetLength(1));
                Console.WriteLine($"La riga con la somma maggiore è la riga: {maxi} somma: {maxr}");
                Console.WriteLine($"La colonna con la somma maggiore è la colonna: {maxj} somma: {maxc}");
        }

        public static bool MatriceQuadrataSimmetrica(int[,] a)
        {
            int i = 0;
            int j = 1;
            bool simmetrica = true;
            while (simmetrica && i < a.GetLength(0)-2)
            {
                if (a[i, j] != a[j, i])
                    simmetrica = false;
                else
                {
                    if (j == a.GetLength(1) - 1)
                    {
                        i++;
                        j = i+1;
                    }
                    else
                        j++;
                }
            }
            return simmetrica;
        }

        internal static void TrovaNinMatrice(int[,] a, int x)
        {
            int i = 0;
            int j = 0;
            bool trovato = false;
            while (!trovato && i < a.GetLength(0))
            {
                if (a[i, j] == x)
                    trovato = true;
                else if (j == a.GetLength(1) - 1)
                {
                    i++;
                    j = 0;
                }
                else
                    j++;
            }
            if (trovato)
                Console.WriteLine($"Riga: {i} Colonna: {j}");
            else
                Console.WriteLine("Non trovato");
        }

        internal static void VerificareMatPalindroma(int[,] a)
        {
            bool palindroma = true;
            int r = a.GetLength(0) - 1;
            for (int i = 0; i < a.GetLength(0); i++)
            {
                if (SommaRiga(a, i) != SommaRiga(a, r - i))
                    palindroma = false;
            }
            if (palindroma)
                Console.WriteLine("Palindroma");
            else
                Console.WriteLine("Non Palindroma");
        }
    }
}