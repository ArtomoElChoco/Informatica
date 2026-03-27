using System;
using System.Security.Cryptography.X509Certificates;
using Vettori_con_Classi;

namespace ProvaUsoClasseEsistente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            char scelta;
            int n;
            string[] s;
            do
            {
                scelta = DisegnaMenu();
                switch (scelta)
                {
                    case 'a':
                    case 'A':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 20: ", 1, 20);
                        s = new string[n];
                        ClsVettori.CaricaVettoreStringheCasuale(s);
                        ClsVettori.StampaVettoreStringhe(s);
                        break;
                    case 'b':
                    case 'B':
                        n = ClsVettori.IntroduciNumeroIntero("Introduci la lunghezza del vettore compreso tra 1 e 100: ", 1, 100);
                        s = new string[n];
                        ClsVettori.CaricaVettoreStringheCasuale(s);
                        ClsVettori.StampaVettoreStringhe(s);
                        Console.Write("\nIntroduci la stringa da cercare: ");
                        string x = Console.ReadLine();
                        ClsVettori.CercaXinVettoreStringheConDuplicati(s, x);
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
                Console.WriteLine("A) Caricamento e Stampa Vettore di Stringhe");
                Console.WriteLine("B) Ricerca X in Vettore di Stringhe");
                Console.WriteLine("\nQ. ESCI");
                Console.WriteLine("\nInserisci la SCELTA");
                return Console.ReadKey(true).KeyChar;
        }
    }
}
