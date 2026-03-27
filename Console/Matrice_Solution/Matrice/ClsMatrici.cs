using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            int r = a.GetLength(0);//Numero di righe
            int c = a.GetLength(1);//Numero di colonne
            double media = 0;
            for (int i = 0; i < r; i++)
            {
                for (int j = 0; j < c; j++)
                {
                    if(i == j)
                    {
                        media += a[i, j];
                    }
                }
            }

            return media / c;
        }
    }
}