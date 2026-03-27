using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestioneTabellaStudenti
{
    internal class Program
    {
        public struct studente
        {
            public int matr;
            public string cognome;
            public string nome;
            public string classe;
        }

        public struct valutazione
        {
            public int progr;
            public int voto;
            public string materia;
            public int matr;
        }
        static void Main(string[] args)
        {
            string[] datiStudenti = new string[] {"123 Cannella Francesco 1A", "234 Cojocaru Artiom 3B", "245 TRIPI VASCO 1A", "280 Picco Luca 2A",
                                                  "321 Soster Gabriele 4A", "380 Gallo Martina 2B", "390 Racca Davide 5C", "400 Barbero Alberto 2D",
                                                  "459 Azzolina Davide 1A", "499 Sona Fabrizio 2C", "500 Drago Alessia 3D", "501 Ingargiola Mario 3B",
                                                  "550 Atanasov Valentine 2B", "560 Bergese Paolo 1C"};
            string[] datiValutazioni = new string[] {"7 Fisica 550", "3 Chimica 280", "5 Matematica 234", 
                                                     "9 Fisica 500", "2 Chimica 501", "6 Matematica 400",
                                                     "4 Fisica 449", "1 Chimica 123", "2 Matematica 123",
                                                     "10 Fisica 400", "5 Chimica 123", "3 Matematica 280",
                                                     "7 Fisica 390", "10 Chimica 234", "8 Matematica 459",
                                                     "7 Fisica 550", "3 Chimica 280", "5 Matematica 234",
                                                     "9 Fisica 500", "2 Chimica 501", "6 Matematica 400",
                                                     "4 Fisica 449", "1 Chimica 123", "2 Matematica 123",
                                                     "10 Fisica 400", "5 Chimica 123", "3 Matematica 280",
                                                     "4 Fisica 390", "6 Chimica 234", "9 Matematica 459",
                                                     "3 Fisica 550", "9 Chimica 280", "6 Matematica 234",
                                                     "6 Fisica 500", "2 Chimica 501", "7 Matematica 400",
                                                     "4 Fisica 449", "1 Chimica 123", "2 Matematica 123",
                                                     "8 Fisica 400", "4 Chimica 123", "7 Matematica 280",
                                                     "7 Fisica 390", "10 Chimica 234", "8 Matematica 459"};
            studente[] studenti = new studente[datiStudenti.Length];
            valutazione[] valutazioni = new valutazione[datiValutazioni.Length];
            ClsTabella.CaricaStudenti(datiStudenti, studenti);
            ClsTabella.StampaStudenti(studenti);
            ClsTabella.CaricaValutazioni(valutazioni, datiValutazioni);
            ClsTabella.StampaValutazioni(valutazioni);
            Console.ReadKey(true);
            //ClsTabella.OrdinaStudentiCognome(studenti);
            //ClsTabella.StampaStudenti(studenti);
            //Console.ReadKey(true);
            //ClsTabella.OrdinaStudentiClasse(studenti);
            //ClsTabella.StampaStudenti(studenti);
            //Console.ReadKey(true);
            //ClsTabella.CercaStudentiClasse(studenti);
            //Console.ReadKey(true);
            //ClsTabella.ContaStudentiPerOgniClasse(studenti);
            //Console.ReadKey(true);
            //1. dato cognome e nome studente, visualizzare i suoi voti e la media
            ClsTabella.VotiEMediaStudente1(studenti, valutazioni);
            Console.ReadKey(true);
            //2. come il primo ma supponendo di ordinare le valutazioni in base al campo chiave esterna matricola
            ClsTabella.VotiEMediaStudente2(studenti, valutazioni);
            Console.ReadKey(true);
            //Contare i numero di valutazioni per ogni studente
            ClsTabella.ContaValutazioniPerOgniStudente(studenti, valutazioni);
            Console.ReadKey(true);
        }
    }
}
