using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vettori_con_Classi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta;
            int n;
            int[] a;
            string[] s;
            do
            {
                scelta = DisegnaMenu();
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 20: ", 1, 20);
                        a = new int[n];
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100);
                        ClsVettori.StampaVettoreInteri(a, "Stampa Vettore Intero a:");
                        break;
                    case 'b':
                    case 'B':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 10: ");
                        a = new int[n];
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100);
                        ClsVettori.StampaVettoreInteri(a, "Stampa Vettore Intero a:");
                        double media = ClsVettori.CalcolaMediaVettoreInteri(a);
                        Console.WriteLine($"\nLa media dei valori del vettore è: {media}");
                        break;
                    case 'c':
                    case 'C':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 10: ");
                        a = new int[n];
                        ClsVettori.CaricaVettoreInteriCasuale(a, 1, 100);
                        ClsVettori.StampaVettoreInteri(a, "Stampa Vettore Intero a:");
                        int x = ClsVettori.IntroduciNumeroIntero("\nIntroduci il valore da cercare (1..100): ", 1, 100);
                        int pos = ClsVettori.CercaXinVettore(a, x);
                        if (pos == -1)
                            Console.WriteLine("Elemento non trovato!");
                        else
                            Console.WriteLine($"Elemento trovato in posizione {pos}");
                        break;
                    case 'd':
                    case 'D':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 20: ", 1, 20);
                        s = new string[n];
                        ClsVettori.CaricaVettoreStringheCasuale(s);
                        ClsVettori.StampaVettoreStringhe(s);
                        break;
                    case 'q':
                    case 'Q':
                        break;
                    default: 
                        Console.WriteLine("\nScelta non ammessa: RIPROVA!");
                        Console.ReadKey(true);
                        break;
                }
                if (scelta != 'q' && scelta != 'Q')
                    Console.ReadKey(true);
            } while (scelta.ToString().ToLower() != "q");
        }

        private static char DisegnaMenu()
        {
            Console.Clear();
            Console.WriteLine("*** MENU VETTORI ***");
            Console.WriteLine("A) Caricamento Casuale e Stampa Vettori di Interi");
            Console.WriteLine("B) Calcola Media Vettore di Interi");
            Console.WriteLine("C) Ricerca X in Vettore di Interi");
            Console.WriteLine("D) Caricamento e Stampa Vettore di Stringhe");
            Console.WriteLine("\nQ. ESCI");
            Console.WriteLine("\nInserisci la SCELTA");
            return Console.ReadKey(true).KeyChar;
        }
    }
}
