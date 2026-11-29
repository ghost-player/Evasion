using System.Runtime.InteropServices;

static class Affichage
{
    public static void Ligne()
    {
        Console.WriteLine(new string('=', 50));
    }

    public static void barre_de_vie(string nomgardien, int pv, int pvMax)
    {
        if (pv < 0) pv = 0;
        int largeur = 20;
        int full = pv * largeur / pvMax;
        Console.WriteLine(nomgardien + " " + new string('█', full) + new string('░', largeur - full));
    }
    
    public static void Ecrire(string texte)
    {
        foreach (char lettre in texte)
        {
            Console.Write(lettre);
            Thread.Sleep(30);
        }
        Console.WriteLine();
    }

    public static void Intro()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(" ");
        Ecrire("Une nuit, tu te réveilles enfermé dans le datacenter du campus...");
        Thread.Sleep(200);
        Ecrire("Les portes sont verrouillées par une IA devenue incontrôlable.");
        Thread.Sleep(200);
        Ecrire("Pour sortir, tu dois traverser cinq salles et battre leurs gardiens.");
        Thread.Sleep(200);
        Ecrire("Bonne chance...");
        Thread.Sleep(1000); 
    }

}