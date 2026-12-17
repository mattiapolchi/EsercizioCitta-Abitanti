// Dichiarazione degli array
string[] citta = new string[10];
int[] abitanti = new int[10];

// Caricamento degli array da parte dell'utente
for (int i = 0; i < citta.Length; i++)
{
    Console.Write("Inserisci il nome della città " + (i + 1) + ": ");
    citta[i] = Console.ReadLine();

    Console.Write("Inserisci il numero di abitanti di " + citta[i] + ": ");
    abitanti[i] = Convert.ToInt32(Console.ReadLine());
}

// 1. Dichiarazione e inizializzazione delle variabili (una riga per tipo)
int maxAbitanti = abitanti[0], minAbitanti = abitanti[0], somma = 0;
string cittaMax = citta[0], cittaMin = citta[0];
double media = 0;

// 2. Ciclo per trovare massimo, minimo e somma
for (int i = 0; i < abitanti.Length; i++)
{
    somma += abitanti[i];

    if (abitanti[i] > maxAbitanti)
    {
        maxAbitanti = abitanti[i];
        cittaMax = citta[i];
    }

    if (abitanti[i] < minAbitanti)
    {
        minAbitanti = abitanti[i];
        cittaMin = citta[i];
    }
}

// 3. Calcolo della media (usando (double) per avere i decimali)
media = (double)somma / abitanti.Length;

// Stampa dei primi risultati
Console.WriteLine("\nCittà con il maggior numero di abitanti: " + cittaMax + " (" + maxAbitanti + ")");
Console.WriteLine("Città con il minor numero di abitanti: " + cittaMin + " (" + minAbitanti + ")");
Console.WriteLine("Numero medio di abitanti: " + media);

// 4. Elenco delle città con più abitanti della media
Console.WriteLine("\nCittà con più abitanti della media:");
for (int i = 0; i < abitanti.Length; i++)
{
    if (abitanti[i] > media)
    {
        Console.WriteLine("- " + citta[i] + " (" + abitanti[i] + ")");
    }
}

// 5. Elenco delle città con meno abitanti della media
Console.WriteLine("\nCittà con meno abitanti della media:");
for (int i = 0; i < abitanti.Length; i++)
{
    if (abitanti[i] < media)
    {
        Console.WriteLine("- " + citta[i] + " (" + abitanti[i] + ")");
    }
}