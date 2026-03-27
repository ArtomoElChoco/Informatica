using System;
using System.Security.Policy;

namespace Correzione
{
    internal class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            //VL al Main
            int scelta = 0;
            string x=string.Empty;
            do
            {
                visualizzaMenu();
                Console.Write("Scelta ==> ");
                scelta = Convert.ToInt32(Console.ReadLine());
                switch (scelta)
                {
                    case 1:
                        Console.WriteLine("Ricerca sequenziale su insieme disordinato e disgiunto");
                        string[] nomi_1 = new string[] {"Mayam","Racca","Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Soster","Gaidano","Gallo",
                            "Ingargiola","Kitanovski", "Picco","Revello", "Sona","Taricco","Tripi","Voinovski","Manova"};
                        stampaElenco(nomi_1);
                        Console.Write("Inserisci il nome da cercare: ");
                        x= Console.ReadLine();
                        //ric_seq_disordinato_disgiunto(nomi_1, x);
                        ric_seq_disordinato_disgiunto1(nomi_1, x);
                        break;

                    case 2:
                        Console.WriteLine("Ricerca sequenziale su insieme disordinato e non disgiunto");
                        string[] nomi_2 = new string[] {"Picco", "Mayam","Racca","Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Soster","Sona","Gaidano","Gallo",
                            "Ingargiola","Sona","Kitanovski", "Picco","Revello", "Sona","Picco","Taricco","Tripi","Voinovski","Manova"};
                        stampaElenco(nomi_2);
                        Console.Write("Inserisci il nome da cercare: ");
                        x = Console.ReadLine();
                        //ric_seq_disordinato_nondisgiunto(nomi_2, x);
                        ric_seq_disordinato_nondisgiunto1(nomi_2, x);
                        break;
                    case 3:
                        Console.WriteLine("Ricerca sequenziale su insieme ordinato e disgiunto");
                        string[] nomi_3 = new string[] {"Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Gaidano","Gallo",
                            "Ingargiola","Kitanovski","Manova","Mayam", "Picco","Racca","Revello",
                            "Sona","Soster","Taricco","Tripi","Voinovski"};
                        stampaElenco(nomi_3);
                        Console.Write("Inserisci il nome da cercare: ");
                        x = Console.ReadLine();
                        //ric_seq_ordinato_disgiunto(nomi_3, x);
                        ric_seq_ordinato_disgiunto1(nomi_3, x);
                        break;
                    case 4:
                        Console.WriteLine("Ricerca sequenziale su insieme ordinato e non disgiunto");
                        string[] nomi_4 = new string[] {"Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Cojocaru","Cojocaru","Drago","Gaidano","Gallo",
                            "Ingargiola","Kitanovski","Manova","Mayam", "Picco","Racca","Revello",
                            "Sona","Soster","Taricco","Tripi","Voinovski"};
                        stampaElenco(nomi_4);
                        Console.Write("Inserisci il nome da cercare: ");
                        x = Console.ReadLine();
                        //ric_seq_ordinato_nondisgiunto(nomi_4, x);
                        ric_seq_ordinato_nondisgiunto1(nomi_4, x);
                        break;
                    case 5:
                        Console.WriteLine("Ricerca binaria su insieme ordinato e disgiunto");
                        string[] nomi_5 = new string[] {"Allione","Atanasov","Azzolina","Bergese","Calvo",
                            "Cannella","Capatti","Chiarena","Cojocaru","Drago","Gaidano","Gallo",
                            "Ingargiola","Kitanovski","Manova","Mayam", "Picco","Racca","Revello",
                            "Sona","Soster","Taricco","Tripi","Voinovski"};
                        stampaElenco(nomi_5);
                        Console.Write("Inserisci il nome da cercare: ");
                        x = Console.ReadLine();
                        //ric_binaria_ordinato_disgiunto(nomi_5, x);
                        ric_binaria_ordinato_disgiunto1(nomi_5, x);
                        break;

                    case 0:
                        Console.WriteLine("Uscita");
                        break;
                }
                if (scelta != 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Premi un tasto");
                    Console.ReadKey();
                }
            }
            while (scelta != 0);
        }

        private static void ric_binaria_ordinato_disgiunto1(string[] nomi_5, string x)
        {
            int sup = 0;
            int inf = nomi_5.Length - 1;
            int metà;
            do
            {
                metà = (sup + inf) / 2;
                Console.WriteLine(metà);
                if (nomi_5[metà].CompareTo(x) < 0)
                {
                    sup = metà + 1;
                }
                else
                {
                    inf = metà - 1;
                }
            } while (nomi_5[metà] != x && sup <= inf);
            if (nomi_5[metà] == x)
                Console.WriteLine($"Trovato in posizione {metà}");
            else
                Console.WriteLine("Non trovato");

        }

        private static void ric_seq_ordinato_nondisgiunto1(string[] nomi_4, string x)
        {
            bool trovato = false;
            bool superato = false;
            int i = 0;
            while (!superato && i != nomi_4.Length)
            {
                if (nomi_4[i] == x)
                {
                    Console.WriteLine($"Trovato in posizione {i}");
                    trovato = true;
                    i++;
                }
                else
                {
                    if (nomi_4[i].CompareTo(x) > 0)
                    {
                        superato = true;
                    }
                    else
                        i++;
                }
            }
            if (!trovato)
                Console.WriteLine("Non trovato");
        }

        private static void ric_seq_ordinato_disgiunto1(string[] nomi_3, string x)
        {
            int i = 0;
            while (nomi_3[i].CompareTo(x) < 0 && i != nomi_3.Length-1)
            {
                Console.WriteLine(nomi_3[i]);
                i++;
            }
            if (nomi_3[i] == x)
            {
                Console.WriteLine($"Trovato {i}");
            }
            else
                Console.WriteLine("Non trovato");
        }

        private static void ric_seq_disordinato_nondisgiunto1(string[] nomi_2, string x)
        {
            bool trovato = false;
            for (int i = 0; i < nomi_2.Length; i++) {
                if(nomi_2[i] == x) {
                    Console.WriteLine($"{x} Trovato in posizione {i}");
                    trovato = true;
                }
            }
            if (!trovato)
                Console.WriteLine("Non trovato");
        }

        private static void ric_seq_disordinato_disgiunto1(string[] nomi_1, string x)
        {
            int i = 0;
            while (nomi_1[i] != x && i != nomi_1.Length-1)
            {
                i++;
            }
            if (nomi_1[i] == x)
            {
                Console.WriteLine("Elemento trovato");
            }
            else
                Console.WriteLine("Elemento non trovato");
        }

        private static void ric_binaria_ordinato_disgiunto(string[] nomi_5, string x)
        {
            int sup = 0;
            int n = nomi_5.Length;
            int inf = n - 1;
            int metà;
            do
            {
                metà = (inf + sup) / 2;
                if (nomi_5[metà] != x)
                {
                    if (nomi_5[metà].CompareTo(x)>0)
                    {
                        inf = metà - 1;
                    }
                    else
                        sup = metà + 1;
                }
            } while (nomi_5[metà] != x && sup <= inf);
            if (nomi_5[metà] == x)
            {
                Console.WriteLine($"{x} trovato in posizione: {metà}");
            }
            else {
                Console.WriteLine("Non Trovato");
            }
        }

        private static void ric_seq_ordinato_nondisgiunto(string[] nomi_4, string x)
        {
            //VEDI pag 94
            int i = 0;
            bool trovato = false;
            bool superato = false;
            int n = nomi_4.Length;
            while (!superato && i<=n-1)
            {
                if (nomi_4[i] == x)
                {
                    trovato = true;
                    Console.WriteLine($"{x} trovato in posizione: {i}");
                }
                else
                {
                    if (nomi_4[i].CompareTo(x) > 0)
                    {
                        superato = true;
                    }
                    else
                    {
                        i++;
                    }
                }
            }
            if (!trovato)
            {
                Console.WriteLine("Non Trovato");
            }
        }

        private static void ric_seq_ordinato_disgiunto(string[] nomi, string x) //PF
        {
            //VEDI pag.93
            int i = 0;
            int n = nomi.Length;
            while (nomi[i].CompareTo(x) < 0 && i != n - 1)
                i++;
            if (nomi[i] == x)
                Console.WriteLine($"{x} trovato in posizione: {i}");
            else
                Console.WriteLine("Non trovato");
        }

        private static void ric_seq_disordinato_nondisgiunto(string[] nomi, string x)
        {
            //VEDI pag.92
            bool trovato = false;
            for (int i = 0;i<nomi.Length;i++)
                if (nomi[i]==x)
                {
                    Console.WriteLine($"{x} trovato in posizione: {i}");
                    trovato=true;
                }
            if (!trovato)
                Console.WriteLine("Non trovato");
        }

        private static void ric_seq_disordinato_disgiunto(string[] nomi, string x)
        {
            //VEDI pag.91
            int i = 0;
            int n=nomi.Length;
            while (nomi[i] != x && i != n - 1)
                i++;
            if (nomi[i] == x)
                Console.WriteLine($"{x} trovato in posizione: {i}");
            else
                Console.WriteLine("Non trovato");
        }

        private static void stampaElenco(string[] nomi)
        {
            for (int i = 0; i < nomi.Length; i++)
                Console.WriteLine($"{i}: {nomi[i]}");
        }

        //private static void caricaVettoreDisgiunto(int[] v)
        //{
        //    int x, j;
        //    v[0] = generaNCasuale(1, 100);
        //    for (int i = 1; i < v.Length; i++)
        //    {
        //        do
        //        {
        //            x = generaNCasuale(1, 100);
        //            j = 0;
        //            while (x != v[j] && j != i - 1)
        //                j++;
        //            if (x != v[j])
        //                v[i] = x;
        //        }
        //        while (x == v[j]);
        //    }
        //}

        //private static void caricaVettoreOrdinatoCrescenteCasuale(int[] v)
        //{
        //    v[0] = generaNCasuale(1, 100);
        //    for (int i = 1; i < v.Length; i++)
        //    {
        //        do
        //            v[i] = generaNCasuale(v[i - 1], v[i - 1] + 100);
        //        while (v[i] < v[i - 1]); //accetto valori uguali
        //    }
        //}

        //private static void caricaVettoreOrdinatoCrescenteManuale(int[] v)
        //{
        //    v[0] = inputNumero("Inserisci un valore tra 1 e 100: ", 1, 100);
        //    for (int i = 1; i < v.Length; i++)
        //    {
        //        do
        //            v[i] = inputNumero("Inserisci un valore tra 1 e 100: ", 1, 100);
        //        while (v[i] < v[i - 1]);
        //    }
        //}


        private static void visualizzaMenu()
        {
            Console.Clear();
            Console.WriteLine("COMPITO IN CLASSE"); //PA
            Console.WriteLine();
            Console.WriteLine("1 - Ricerca sequenziale su insieme disordinato e disgiunto");
            Console.WriteLine("2 - Ricerca sequenziale su insieme disordinato e non disgiunto");
            Console.WriteLine("3 - Ricerca sequenziale su insieme ordinato e disgiunto");
            Console.WriteLine("4 - Ricerca sequenziale su insieme ordinato e non disgiunto");
            Console.WriteLine("5 - Ricerca binaria su insieme ordinato e disgiunto");
            Console.WriteLine("     0 - ESCI");
        }



        private static int inputNumero(string msg, int min, int max) //PF
        {
            bool errore = false;  // Var. LOCALE
            int n = 0;            // Var. LOCALE

            // Input di n
            do
            {
                errore = false;
                Console.WriteLine();
                Console.Write($"{msg} ({min}..{max}) ==> ");
                try
                {
                    n = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception)
                {
                    Console.WriteLine("Valore non valido");
                    errore = true;
                }
            }
            while (errore || n < min || n > max);

            return n;
        }
        private static int generaNCasuale(int min, int max) //PF
        {
            return rnd.Next(min, max);
        }
        //private static void caricaVettoreCasuale(int[] v, int min, int max) //PF
        //{
        //    for (int i = 0; i < v.Length; i++)
        //        v[i] = generaNCasuale(min, max); //PA
        //}
        private static void stampaVettore(int[] v) //PF
        {
            for (int i = 0; i < v.Length; i++)
                Console.WriteLine($"--> {i}: {v[i]}");
        }
    }
}
