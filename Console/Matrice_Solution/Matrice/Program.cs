using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Matrice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] a; //Dichiarazione matrice bidimensionale
            int r, c;
            do
            {
                Console.Write("Inserisci il numero di righe: ");
                r = Convert.ToInt32(Console.ReadLine());
            } while (r <= 0);

            do
            {
                Console.Write("Inserisci il numero di colonne: ");
                c = Convert.ToInt32(Console.ReadLine());
            } while (c <= 0);
            a = new int[r, c]; //Istanzio la matrice
            ClsMatrici.CaricaMatCasuale(a);
            ClsMatrici.StampaMat(a);

            Console.WriteLine($"La somma degli elementi della matrice è: {ClsMatrici.SommaMat(a).ToString()}");

            Console.WriteLine($"Il massimo della matrice è: {ClsMatrici.MaxMat(a).ToString()}");

            Console.WriteLine($"La media della diagonale principale di una matrice quadrata: {ClsMatrici.MedMat(a).ToString()}");

            Console.ReadKey();
        }
    }
}
