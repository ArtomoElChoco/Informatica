using System;

namespace Vettori_con_Classi
{
    public class ClsVettori
    {
        static string[] parole = new string[]
{
    "amore","tempo","persona","giorno","mondo","vita","lavoro","famiglia","storia","scuola",
    "pensiero","strada","città","musica","parola","natura","libertà","sogno","realtà","viaggio",
    "memoria","silenzio","colore","profumo","energia","immagine","scrittura","lettura","conoscenza","esperienza",
    "emozione","passione","attenzione","decisione","presenza","assenza","ricordo","desiderio","speranza","fiducia",
    "coraggio","paura","gioia","tristezza","sorriso","lacrima","abbraccio","dialogo","ascolto","risposta",
    "domanda","verità","bugia","segreto","scoperta","cambiamento","crescita","equilibrio","armonia","confusione",
    "ordine","caos","sistema","processo","risultato","obiettivo","progetto","successo","fallimento","tentativo",
    "scelta","opzione","possibilità","occasione","momento","attimo","secondo","minuto","periodo","stagione",
    "primavera","estate","autunno","inverno","mattina","pomeriggio","sera","notte","alba","tramonto",
    "sole","luna","stella","cielo","nuvola","pioggia","vento","tempesta","nebbia","clima",
    "fuoco","acqua","terra","aria","montagna","collina","pianura","foresta","deserto","oceano",
    "mare","fiume","lago","isola","spiaggia","scogliera","porto","barca","nave","viandante",
    "cammino","sentiero","strada","ponte","confine","regione","paese","villaggio","quartiere","palazzo",
    "casa","stanza","finestra","porta","tavolo","sedia","letto","armadio","cucina","bagno",
    "giardino","cortile","balcone","terrazza","chiave","luce","ombra","riflesso","specchio","vetro",
    "metallo","legno","pietra","marmo","cemento","plastica","tessuto","cotone","lana","seta",
    "vestito","camicia","giacca","pantalone","scarpa","cappello","orologio","anello","collana","bracciale",
    "telefono","computer","schermo","tastiera","mouse","stampante","programma","software","hardware","rete",
    "internet","database","server","codice","funzione","variabile","costante","classe","oggetto","metodo",
    "algoritmo","struttura","condizione","ciclo","eccezione","errore","debug","compilazione","esecuzione","memoria",
    "processore","sistema","applicazione","interfaccia","utente","profilo","account","password","sicurezza","permesso",
    "accesso","controllo","verifica","validazione","autenticazione","crittografia","protezione","backup","ripristino","archivio",
    "documento","file","cartella","percorso","estensione","formato","contenuto","testo","immagine","audio",
    "video","animazione","grafica","design","modello","schema","layout","stile","tema","collezione"
};

        static Random rnd = new Random();

        public static int IntroduciNumeroIntero(string msg = "Introduci un numero intero", int min = 1, int max = 10)
        {
            int n;
            do
            {
                Console.Write(msg);
            } while (!int.TryParse(Console.ReadLine(), out n) || n < min || n > max);
            return n;
        }

        public static void CaricaVettoreInteriCasuale(int[] v, int min, int max)
        {
            for (int i = 0; i < v.Length; i++)
            {
                v[i] = rnd.Next(min, max+1);
            }
        }

        public static void StampaVettoreInteri(int[] v, string msg = "Stampa Vettore: ")
        {
            Console.WriteLine(msg);
            for (int i = 0; i < v.Length; i++)
            {
                Console.Write(v[i] + "  ");
            }
        }

        public static double CalcolaMediaVettoreInteri(int[] v)
        {
            int somma = 0;
            for (int i = 0; i < v.Length; i++)
            {
                somma += v[i];
            }
            // cast a double per restituire numero con virgola
            return (double)somma / v.Length;
        }

        public static int CercaXinVettoreInteri(int[] v, int x)
        {
            int i = 0;
            while (v[i] != x && i < v.Length-1)
                i++;
            if (v[i] == x)
                return i;
            else
                return -1;
        }

        public static void CaricaVettoreStringheCasuale(string[] s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                s[i] = parole[rnd.Next(1, parole.Length)];
            }
        }

        internal static void StampaVettoreStringhe(string[] s, string msg = "Stampa Vettore: ")
        {
            Console.WriteLine(msg);
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i] + "  ");
            }
        }

        internal static int CercaXinVettoreStringhe(string[] s, string x)
        {
            int i = 0;
            while (s[i] != x && i < s.Length - 1)
                i++;
            if (s[i] == x)
                return i;
            else
                return -1;
        }

        internal static void CercaXinVettoreStringheConDuplicati(string[] s, string x)
        {
            for(int i = 0; i < s.Length; i++)
            {
                if (s[i] == x)
                {
                    Console.WriteLine($"{x} trovato in posizione {i}");
                }
            }
        }
    }
}