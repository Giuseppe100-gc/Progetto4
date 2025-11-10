class Program
{
    static void Main()     // Punto di ingresso del programma (dove tutto inizia)
    {
        // Imposta il colore del testo su Ciano (azzurro chiaro)
        Console.ForegroundColor = ConsoleColor.Cyan;

        // Stampa il titolo decorativo del programma
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║        SISTEMA DI LOGIN v3.0         ║");
        Console.WriteLine("╚══════════════════════════════════════╝");

        // Ripristina il colore normale della console
        Console.ResetColor();

        // ------------------------------
        // Dati di accesso corretti salvati nel sistema
        // ------------------------------
        string usernameCorretto = "admin";   // Nome utente valido
        string passwordCorretta = "12345";   // Password valida

        // ------------------------------
        // Variabili per gestire i tentativi
        // ------------------------------
        int tentativi = 0;           // Numero di tentativi già fatti
        int tentativiMax = 3;        // Numero massimo di tentativi consentiti
        bool accessoConsentito = false;  // Indica se l'accesso è riuscito o meno

        // ------------------------------
        // Ciclo principale del login
        // Continua finché non si raggiunge il numero massimo di tentativi
        // o finché non viene effettuato l'accesso con successo
        // ------------------------------
        while (tentativi < tentativiMax && accessoConsentito == false)
        {
            // Colore giallo per l'input utente
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n👤 Inserisci username: "); // Chiede l'username
            Console.ResetColor();
            string username = Console.ReadLine()!; // Legge l'input da tastiera

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("🔑 Inserisci password: "); // Chiede la password
            Console.ResetColor();
            string password = Console.ReadLine()!; // Legge la password

            // ------------------------------
            // Controllo credenziali con IF
            // ------------------------------
            if (username == usernameCorretto && password == passwordCorretta)
            {
                accessoConsentito = true;  // Imposta accesso come riuscito

                // Animazione di verifica credenziali
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write("\nVerifica delle credenziali ");
                for (int i = 0; i < 5; i++)   // Ciclo per stampare 5 puntini
                {
                    Console.Write(".");       // Aggiunge un punto
                    Thread.Sleep(400);        // Pausa di 0.4 secondi
                }
                Console.ResetColor();

                // Messaggio di accesso riuscito in verde
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Accesso riuscito!");
                Console.ResetColor();

                // Mostra data e ora attuale dell'accesso
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("🕒 Ora di accesso: " + DateTime.Now);
                Console.ResetColor();

                // Messaggio di benvenuto personalizzato
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("Benvenuto nel sistema, " + username + "!");
                Console.ResetColor();
            }
            else
            {
                // ------------------------------
                // Credenziali sbagliate
                // ------------------------------
                tentativi++;   // Aumenta il contatore dei tentativi di 1
                int rimasti = tentativiMax - tentativi; // Calcola quanti tentativi restano

                // Messaggio di errore rosso
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Credenziali errate. Tentativi rimasti: {rimasti}");
                Console.ResetColor();

                // Attende 1 secondo prima di permettere un nuovo tentativo
                Thread.Sleep(1000);
            }
        }

        // ------------------------------
        // Dopo il ciclo, se non è riuscito ad accedere:
        // ------------------------------
        if (accessoConsentito == false)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n🚫 Accesso bloccato! Troppi tentativi falliti.");
            Console.ResetColor();

            // Mostra un messaggio di attesa
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("Attendere 5 secondi per la sicurezza");
            Console.ResetColor();

            // Barra di caricamento per 5 secondi
            for (int i = 0; i < 5; i++)
            {
                Console.Write(".");         // Aggiunge un punto ogni secondo
                Thread.Sleep(1000);         // Aspetta 1 secondo
            }

            // Messaggio finale di blocco
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n🔒 Sistema temporaneamente bloccato. Riprova più tardi.");
            Console.ResetColor();
        }

        // ------------------------------
        // Messaggio di chiusura del programma
        // ------------------------------
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("\nGrazie per aver usato il sistema di login v3.0.");
        Console.ResetColor();
    }
}

/*
 
 | Sezione                        | Funzione                                                           |
 | ------------------------------ | ------------------------------------------------------------------ |
 | **Colori console**             | Cambia il colore del testo per rendere i messaggi più chiari       |
 | **Variabili**                  | Salvano nome, password e contatori dei tentativi                   |
 | **Ciclo `while`**              | Ripete la richiesta finché non si accede o si superano i tentativi |
 | **Condizioni `if`**            | Controllano se username e password sono corretti                   |
 | **`Thread.Sleep()`**           | Crea pause per simulare caricamenti o blocchi                      |
 | **Barra di caricamento**       | Mostra puntini mentre il sistema “verifica” le credenziali         |
 | **Timestamp (`DateTime.Now`)** | Mostra data e ora dell’accesso                                     |
 | **Messaggi colorati**          | Usati per distinguere successo, errore e blocchi                   |
*/                                 