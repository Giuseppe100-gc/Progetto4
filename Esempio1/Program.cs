// Gestione di Numeri e Nomi con Array Liste

#region Dichiarazioni e Inizializzazioni
// Dichiarazione di un array di stringhe
//string[] nomi = { "Marco", "Cogoni", "Lorenzo", "Giuseppe", "Rocco", "Ruben", "Francesco", "Moussa" };
List<string> nomi = new()
{
    "Marco",
    "Cogoni",
    "Lorenzo",
    "Giuseppe",
    "Rocco",
    "Ruben",
    "Francesco",
    "Moussa"
};

nomi.Add("Laura");



// Dichiarazione di un array di numeri interi
//int[] voti = { 10, 20, 30, 40, 6, 32, 25, 66 };
List<int> voti = new() { 10, 20, 30, 40, 6, 32, 25, 66 };
voti.Add(88);
int somma = 0;

int max = voti[0];
int min = voti[0];

string studenteMax = nomi[0];
string studenteMin = nomi[0];
#endregion


// Stampa dei nomi
Console.WriteLine("Elenco dei nomi:");
for (int i = 0; i < nomi.Count; i++)
{
    Console.WriteLine($"{nomi[i]} ha {voti[i]} punti");

    // Somma voti
    somma += voti[i];

    // Trova il massimo e il minimo
    if (voti[i] > max)
    {
        max = voti[i];
        studenteMax = nomi[i];
    }
    if (voti[i] < min)
    {
        min = voti[i];
        studenteMin = nomi[i];
    }
}

// Mostra il numero totale di elementi nell'array dei nomi
//Console.WriteLine($"\nNumero totale di nomi: {nomi.Length}");

// Calcola la media 
double media = (double)somma / voti.Count;


Console.WriteLine("\n--------------------------------------------------");
Console.WriteLine($"Media voti: {media:F2}");
Console.WriteLine($"Maggiore studente: {studenteMax} con {max} punti");
Console.WriteLine($"Voto più basso: {studenteMin} con {min} punti");
Console.WriteLine("------------------------------------------------------");
