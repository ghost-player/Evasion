using System.Runtime.InteropServices;

static class Affichage
{
    public static void Ligne()
    {
        Console.WriteLine(new string('=', 50));
    }

    public static void barre_de_vie(string nomgardien, int pv, int pvMax)
    {
        int largeur = 20;
        int full = pv * largeur / pvMax;
        Console.WriteLine(nomgardien + " " + new string('█', full) + new string('░', largeur - full));
    }

}