using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace VettoriConSottoprogrammi_3
{
    internal class Program
    {
        static void ScriviMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("*** ESERCIZI SUI VETTORI ***");
            Console.ResetColor();
            Console.WriteLine("1. MEDIA VETTORE");
            Console.WriteLine("2. MASSIMO VETTORE");
            Console.WriteLine("3. COPIA VETTORE A IN B");
            Console.WriteLine("4. COPIA VETTORE INVERTITO A IN B");
            Console.WriteLine("5. INVERTI VETTORE SU SE STESSO");
            Console.WriteLine("A. VERIFRICA ELEMENTI TUTTI UGUALI DI UN VETTORE");
            Console.WriteLine("B. VERIFICA UGUAGLIANZA MEDIE 2 VETTORI");
            Console.WriteLine("C. VERIFICA ELEMENTI VETTORI SPECULARI");
            Console.WriteLine("D. COPIA PARI E DISPARI IN DUE VETTORI PARI E DISPARI");
            Console.WriteLine("E. COPIA PARI IN TESTA E DISPARI IN CODA A VETTORE B");
            Console.WriteLine("F. CERCARE TRE ELEMENTI PIU' GRANDI IN ORDINE DECRESCENTI");
            Console.WriteLine("H. CARICA VETTORE MANUALMENTE ORDINATO CRESCENTE");
            Console.WriteLine("J. RICERCA X SEQUENZIALE IN VETTORE");
            Console.WriteLine("K. CARICA VETTORE CASUALMENTE SENZA RIPETIZIONE");
            Console.WriteLine("L. VERIFICA ELEMENTI VETTORE TUTTI DIVERSI");
            Console.WriteLine("N. CARICARE N VALORI DI FIBONACCI");
            Console.WriteLine("Q. USCITA");
        }
        static Random rnd = new Random();
        static void Main(string[] args)
        {
            char scelta; //variabile locale, solo utilizzabile qua dentro
            bool sceltaValida;
            int n;
            int[] a;
            int[] b;
            do
            {
                ScriviMenu();
                do
                {
                    sceltaValida = true;
                    Console.Write("\nInserisci la scelta: ");
                    scelta = Console.ReadKey().KeyChar;
                    switch (scelta)
                    {
                        case '1':
                            titoloesercizio("MEDIA VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza del vettorE: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine($"La media è {calcolamedia(a, "...Sto calcolando la media...").ToString("F2")}");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '2':
                            titoloesercizio("MASSIMO VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza del vettorE: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            int max = int.MinValue;
                            massimovettore(a, ref max);
                            Console.WriteLine($"Il valore massimo è {max}");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '3':
                            titoloesercizio("COPIA VETTORE A IN B");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            b = new int[n];
                            copiaAinB(a, b);
                            stampavettore(b, "...stampa vettore b...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '4':
                            titoloesercizio("COPIA VETTORE INVERTITO A IN B");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            b = new int[n];
                            copiaAInvertitoinB(a, b);
                            stampavettore(b, "...stampa vettore b...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '5':
                            titoloesercizio("INVERTIRE UN VETTORE SU SE STESSO");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            invertirevettore(a);
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '6':
                            titoloesercizio("VERIFICARE SE VETTORE ORDINATO CRESCENTE");
                            a = new int[] {23, 26, 34, 56, 89};
                            stampavettore(a, "...stampa vettore a...");
                            if (vettorecrescente(a))
                                Console.WriteLine("Vettore ordinato crescente");
                            else
                                Console.WriteLine("Vettore non ordinato crescente");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '7':
                            titoloesercizio("CONTARE NUMERO OCCORRENZE NEL VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            int x = InserisciIntero("Inserisci il numero che vuoi trovare: ", 1, 20);
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            occorrenzediX(a, x);
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '8':
                            titoloesercizio("SOMMA DEI PARI E DISPARI");
                            int sd = 0, sp = 0;
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            sommadisparipari(a, ref sd, ref sp);
                            Console.WriteLine($"La somma dei valori pari è {sp} e di quelli dispari è {sd}");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case '9':
                            titoloesercizio("ELEMENTI NEGATIVI E POSITIVI");
                            sd = 0; sp = 0;
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, -100, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            contapositivinegativi(a, ref sd, ref sp);
                            Console.WriteLine($"I valori positivi sono {sp} e quelli negativi sono {sd}");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'a':
                        case 'A':
                            titoloesercizio("CONTARE ELEMENTI UGUALI DI UN VETTORE");
                            a = new int[] {6, 6, 6, 6, 6, 6 };
                            stampavettore(a, "...stampa vettore a...");
                            if (uguali(a))
                                Console.WriteLine("Elementi Uguali");
                            else
                                Console.WriteLine("Elementi Diversi");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'b':
                        case 'B':
                            titoloesercizio("VERIFICA SE MEDIE DUE VETTORI COINCIDONO");
                            a = new int[] {6, 6, 6, 6, 6};
                            stampavettore(a, "...stampa vettore a...");
                            b = new int[] {6, 6, 6, 6, 6};
                            stampavettore(b, "...stampa vettore b...");
                            if (calcolamedia(a, "Sto calcolando la media") == calcolamedia(b, "Sto calcolando la media"))
                                Console.WriteLine("Medie Uguali");
                            else
                                Console.WriteLine("Medie Diverse");
                                Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'c':
                        case 'C':
                            titoloesercizio("VERIFICARE SE ELEMENTI VETTORI SONO SPECULARI");
                            a = new int[] { 6, 8, 2, 2, 8, 6 };
                            stampavettore(a, "...stampa vettore a...");
                            if (speculari(a))
                                Console.WriteLine("Elementi Speculari");
                            else
                                Console.WriteLine("Elementi non Speculari");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'd':
                        case 'D':
                            titoloesercizio("COPIA PARI E DISPARI IN DUE VETTORI PARI E DISPARI");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            copaiparidispari(a);
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'e':
                        case 'E':
                            titoloesercizio("PARI IN TESTA E DISPARI IN CODA IN VETTORE B");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            b = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            paritestadisparicoda(a, b);
                            stampavettore(b, "...stampa vettore b...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'f':
                        case 'F':
                            titoloesercizio("CERCA PRIMI TRE MAX");
                            n = InserisciIntero("Inserisci la lunghezza dei vettori: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 1000, "Sto caricando il vettore casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            cercamax(a);
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'g':
                        case 'G':
                            titoloesercizio("CERCA PRIMI TRE MAX");
                            string[] nomi = new string[] { "Cannella", "Allione", "Taricco", "Mayam", "Drago", "Manova", "Soster" };
                            int[] punti = new int[nomi.Length];
                            caricavettorecasuale(punti, 1, 1000, "Sto caricando il vettore punti casualmente", false);
                            stampavettori(nomi, punti, "...stampa vettori...");
                            cercamaxparalleli(nomi, punti);
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'h':
                        case 'H':
                            titoloesercizio("CARICA VETTORE MANUALMENTE");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricavettoremanualmente(a, 1, 100, "Carica vettore manualmente");
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'i':
                        case 'I':
                            titoloesercizio("CARICA VETTORE MANUALMENTE");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Carica vettore manualmente", true);
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'j':
                        case 'J':
                            titoloesercizio("RICERCA X SEQUENZIALE IN VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 100, "Sto caricando il vettore a casualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            x = Genera_casuale(1, 100);
                            int posizione = ricercasequenziale(a, x);
                            if (posizione == -1)
                                Console.WriteLine($"Elemento {x} NON trovato");
                            else
                                Console.WriteLine($"Elemento {x} trovato in posizione {posizione}");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'k':
                        case 'K':
                            titoloesercizio("CARICA VETTORE CASUALE SENZA RIPETIZIONI");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricavettorecasualedisgiunto(a, 1, 1000, "Carica vettore manualmente");
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'l':
                        case 'L':
                            titoloesercizio("VERIFICA ELEMENTI VETTORE TUTTI DIVERSI");
                            a = new int[] {34, 45, 12, 56, 78};
                            stampavettore(a, "...stampa vettore a...");
                            if (elementidiversi(a))
                                Console.WriteLine("Elementi tutti diversi");
                            else
                                Console.WriteLine("Elementi non tutti diversi");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'm':
                        case 'M':
                            titoloesercizio("SHIFTARE DI 1 POSIZIONE CONTENUTO VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricavettorecasuale(a, 1, 1000, "Carica vettore manualmente", false);
                            stampavettore(a, "...stampa vettore a...");
                            shiftaunaposizione(a);
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'n':
                        case 'N':
                            titoloesercizio("CARICARE FIBONACCI IN VETTORE");
                            n = InserisciIntero("Inserisci la lunghezza del vettore: ", 1, 20);
                            a = new int[n];
                            caricafibonacci(a);
                            stampavettore(a, "...stampa vettore a...");
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'o':
                        case 'O':
                            titoloesercizio("CREARE TURNI INTERROGAZIONI");
                            int nPersone = InserisciIntero("Inserisci il numero di persone per turno: ", 3, 5);
                            nomi = new string[] { "Allione", "Atanasov", "Azzolina", "Bergese", "Calvo", "Cannella", "Capatti", "Chiarena", 
                                "Cojocaru", "Drago", "Gaidano", "Gallo", "Ingargiola", "Kitanovski", "Manova", "Mayam", "Picco", "Racca", 
                                "Revello", "Sona", "Soster", "Taricco", "Tripi", "Voivonski" };
                            creaturni(nomi, nPersone);
                            Console.WriteLine("(premi un tasto per continuare)");
                            Console.ReadKey();
                            break;
                        case 'q':
                        case 'Q':
                            break;
                    }
                } while (!sceltaValida); 
            } while (scelta.ToString().ToLower() != "q");

            Console.ReadKey();

        }

        private static void creaturni(string[] nomi, int nPersone)
        {
            int turni = nomi.Length / nPersone;
            int x;
                for (int i = 1; i <= turni; i++)
                {
                    Console.WriteLine($"TURNO NUMERO {i}:");
                    for (int j = 1; j <= nPersone; j++)
                    {
                        do
                        {
                            x = Genera_casuale(0, nomi.Length - 1);
                        } while (nomi[x] == "");
                        Console.WriteLine($"{j}° {nomi[x]}");
                        nomi[x] = "";
                    }
                    Console.WriteLine("");
                }
                    if(nomi.Length%nPersone != 0)
                    {
                    Console.WriteLine($"TURNO NUMERO {turni + 1}:");
                    for (int i = 0; i<nomi.Length; i++)
                {
                    if (nomi[i] != "")
                        Console.WriteLine(nomi[i]);
                }
                    }
            /*else
            {
                for (int i = 1; i <= turni+1; i++)
                {
                    Console.WriteLine($"TURNO NUMERO {i}:");
                    for (int j = 1; j <= nPersone; j++)
                    {
                        do
                        {
                            x = Genera_casuale(0, nomi.Length - 1);
                        } while (nomi[x] == "");
                        Console.WriteLine($"{j}° {nomi[x]}");
                        nomi[x] = "";
                    }
                    Console.WriteLine("");
                }
            }*/
        }

        private static void caricafibonacci(int[] a)
        {
            int aus = 0;
            int baus = 1;
            int caus;
            for(int i = 0; i < a.Length; i++)
            {
                a[i] = aus;
                caus = aus + baus;
                aus = baus;
                baus = caus;
            }
        }

        private static void shiftaunaposizione(int[] a)
        {
            int aus = a[a.Length-1];
            for(int i = a.Length-1; i > 0; i--) {
                a[i] = a[i-1];
            }
            a[0] = aus;
            Array.Reverse(a);

        }

        private static bool elementidiversi(int[] a)
        {
            int i = 0, j;
            bool diversi = false;
            do
            {
                j = i + 1;
                while (a[i] != a[j] && j != a.Length - 1)
                {
                    j++;
                }
                if (a[i] == a[j])
                    diversi = true;
                else
                    i++;
            }
            while (!diversi && i != a.Length - 1);

            return !diversi;
        }

        private static void caricavettorecasualedisgiunto(int[] a, int min, int max, string messaggio)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            int x;
            int j;
            a[0] = Genera_casuale(1, 100);
            for(int i = 1; i < a.Length; i++)
            {
                do
                {
                    x = Genera_casuale(1, 1000);
                    j = 0;
                    while (a[j] != x && j != i)
                        j++;
                }
                while (a[j] == x);
                a[i] = x;
            }
        }

        private static int ricercasequenziale(int[] a, int x)
        {
            Console.WriteLine("N.B. Suppongo di non aver duplicati!!!");

            int i = 0;
            while (a[i] != x && i != a.Length-1)
                i++;
            if (a[i] == x)
                return i;
            else
                return -1;
        }

        private static void caricavettoremanualmente(int[] a, int min, int max, string messaggio)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            int i = 0;
            int ord = 1;
            a[0] = InserisciIntero($"Inserisci il {ord}° valore: ", 1, 100);
            i++;
            ord++;
            for (i = 1; i < a.Length; i++) {
                do
                {
                    a[i] = InserisciIntero($"Inserisci il {ord}° valore: ", 1, 100);
                    ord++;
                } while (a[i] <= a[i - 1]);
            
            }
            /*do
            {
                a[i] = InserisciIntero($"Inserisci il {ord}° valore: ", 1, 100);
                if (a[i] > a[i - 1] || a[i] != a[i - 1])
                {
                    i++;
                    ord++;
                }
            }
            while (i < a.Length);*/
        }

        private static void cercamaxparalleli(string[] nomi, int[] punti)
        {
            int primo = 0, secondo = 0, terzo = 0;
            int indicep = -1;
            int indices = -1;
            int indicet = -1;
            for (int i = 0; i < punti.Length; i++)
            {
                if (punti[i] > primo)
                {
                    terzo = secondo;
                    indicet = indices;
                    secondo = primo;
                    indices = indicep;
                    primo = punti[i];
                    indicep = i;
                }
                else
                    if (punti[i] > secondo)
                {
                    terzo = secondo;
                    indicet = indices;
                    secondo = punti[i];
                    indices = i;
                }

                else
                    if (punti[i] > terzo)
                    terzo = punti[i];
            }
            Console.WriteLine($"PRIMO: {nomi[indicep]} --> punti: {primo}\n\nSECONDO: {nomi[indices]} --> punti: {secondo}\n\nTERZO: {nomi[indicet]} --> punti: {terzo}\n");
        }

        private static void stampavettori(string[] nomi, int[] punti, string messaggio)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            for (int i = 0; i < nomi.Length; i++)
            {
                Console.WriteLine($"NOME: {nomi[i]} \nPUNTI: {punti[i]}\n");
            }
        }

        private static void cercamax(int[] a)
        {
            int primo = 0, secondo = 0, terzo = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] > primo)
                {
                    terzo = secondo;
                    secondo = primo;
                    primo = a[i];
                }
                else
                    if (a[i] > secondo)
                {
                    terzo = secondo;
                    secondo = a[i];
                }

                else
                    if (a[i] > terzo)
                    terzo = a[i];
            }
            Console.WriteLine($"{primo}, {secondo}, {terzo}");
        }

        private static void paritestadisparicoda(int[] a, int[] b)
        {
            int j = 0, k = b.Length-1;
            for(int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                    b[j++] = a[i];
                else
                    b[k--] = a[i];
            }
        }

        private static void copaiparidispari(int[] a)
        {
            int j = 0, k = 0; //Indice
            //int pc = 0, dc = 0; //contatori
            /*for(int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                    pc++;
                else
                    dc++;
            }*/
            int[] p = new int[a.Length];
            int[] d = new int[a.Length];
            for (int i = 0; i < a.Length; i++) {
                if (a[i] % 2 == 0)
                {
                    p[j] = a[i]; j++;
                }
                else
                {
                    d[k] = a[i]; k++;
                }
            }
            Array.Resize(ref p, j);
            Array.Resize(ref d, k);
            //Array.Resize serve per cambiare la lunghezza del vettore
            //N.B. In questo caso devo passare gli array per referenza
            stampavettore(p, "...stampa vettore pari...");
            stampavettore(d, "...stampa vettore dispari...");
        }

        private static bool speculari(int[] a)
        {
            int j = a.Length - 1;
            int i = 0;
            while (a[i] == a[j] && i < a.Length/2) {
                j--;
                i++;
            }
            return a[i++] == a[j--];
        }

        private static bool uguali(int[] a)
        {
            int i = 1;
            while (a[i] == a[i - 1] && i != a.Length-1)
                i++;
            return a[i] == a[i - 1];
        }

        private static void contapositivinegativi(int[] a, ref int sd, ref int sp)
        {
            for(int i = 0; i < a.Length; i++)
            {
                if (a[i] >= 0)
                    sp++;
                else
                    sd++;
            }
        }

        private static void sommadisparipari(int[] a, ref int sd, ref int sp)
        {
            for(int i  = 0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                    sp += a[i];
                else
                    sd += a[i];
            }
        }

        private static void occorrenzediX(int[] a, int x)
        {
            int cont = 0;
            for(int i = 0; i < a.Length; i++)
            {
                if (a[i] == x)
                {
                    cont++;
                }
            }
            Console.WriteLine($"Il numero {x} c'è {cont} volte nel vettore");
        }

        private static bool vettorecrescente(int[] a)
        {
            int i = 1;
            while (a[i] >= a[i-1] && i != a.Length-1)
                i++;
            return a[i] >= a[i - 1];
        }

        private static void invertirevettore(int[] a)
        {
            int j = a.Length - 1;
            int aux;
            for (int i = 0; i < a.Length/2; i++)
            {
                aux = a[i];
                a[i] = a[j];
                a[j] = aux;
                j--;
            }
        }

        private static void copiaAInvertitoinB(int[] a, int[] b)
        {
            int j = 0;
            for(int i = a.Length - 1; i >= 0; i--)
                b[i] = a[j++];
        }

        private static void massimovettore(int[] a, ref int max)
        {
            for (int i = 0; i < a.Length; i++)
                if (a[i] > max)
                    max = a[i];
        }

        private static void copiaAinB(int[] a, int[] b)
        {
            for(int i = 0; i < a.Length; i++)
            {
                b[i] = a[i];
            }
        }

        private static void titoloesercizio(string titolo)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.WriteLine(titolo);
            Console.ResetColor();
        }

        private static void massimominimovettore(int[] v,ref int max, ref int min)
        {
            for (int i = 0; i < v.Length; i++)
            {
                if (v[i] > max)
                    max = v[i];
                if (v[i] < min)
                    min = v[i];
            }
        }

        private static double calcolamedia(int[] v, string messaggio)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            double media = 0;
            for(int i = 0; i < v.Length; i++)
                media += v[i];
            return media/v.Length;
        }

        private static void stampavettore(int[] v, string messaggio) //Parametri formali
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"Posizione: {i} --> {v[i]}");
        }

        private static void caricavettorecasuale(int[] v, int min, int max, string messaggio, bool ordinato) //Parametri formali
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(messaggio);
            Console.ResetColor();
            int i = 0;
            int seme = 100;
            if (!ordinato) {
                for (i = 0; i < v.Length; i++)
                    v[i] = Genera_casuale(min, max);
            }
            else
            {
                v[0] = Genera_casuale(1, seme);
                for (i = 1; i < v.Length; i++)
                {
                    do
                    {
                        v[i] = Genera_casuale(v[i - 1], v[i - 1] + seme);
                    } while (v[i] <= v[i - 1]);

                }
            }
                
        }
        private static int Genera_casuale(int min, int max)
        {
            return rnd.Next(min, max + 1);
        }

        static int InserisciIntero(string messaggio = "Introduci un numero intero: ", int min = 1, int max = 100) //parametro formale, cambia il messaggio in base alla scelta del creator
        {
            int n;
            do
            {
                Console.Write("\n" + messaggio);
            } while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }
    }
}
