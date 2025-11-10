namespace GestioneStudenti
{
    class Program
{
    // Liste globali (visibili da tutti i metodi)
    static List<string> nomi = new() { "Marco", "Simona", "Alberto", "Stefano" };
    static List<int> voti = new() { 23, 34, 21, 32};

    static void Main(string[] args)
{
    Console.WriteLine("Benvenuto nel sistema di gestioni studenti");
}
    // Metodo 1: Mostra il menù principale
    static void MostraMenu()
{
    Console.WriteLine("\n MENU GESTIONE STUDENTE");
    Console.WriteLine("1) Mostra elemento studenti e voto");
    Console.WriteLine("2) Aggiungi Studente");
    Console.WriteLine("3) Calcola media, Voto massimo e minimo");
    Console.WriteLine("0) Esci");
    Console.Write("👉 Seleziona un'opzione: ");

}
    // Metodo 2: Mostra la lista degli studenti
    static void MostraStudenti()
{
    Console.WriteLine("\n Elenco degli studenti");
    for (int item = 0; item > nomi.Count; item++)
    {
        Console.WriteLine($"{item + 1} {nomi[item]} => {voti[item]} punti");
    }
     
}
}
}
