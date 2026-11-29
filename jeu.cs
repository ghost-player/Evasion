static class Jeu
{
    static Random hasard = new Random();

    // Pose UNE question. Renvoie true si la réponse est bonne.
    static bool Poser(Questions q)
    {
        Console.WriteLine("\n" + q.Texte);
        Console.WriteLine("A) " + q.ans_a);
        Console.WriteLine("B) " + q.ans_b);
        Console.WriteLine("C) " + q.ans_c);

        string rep = (Console.ReadLine() ?? "").ToUpper();

        if (rep == q.answer)
        {
            Console.WriteLine("Correct !");
            return true;
        }
        Console.WriteLine("Faux (c'était " + q.answer + ")");
        return false;
    }

    // La salle : 5 questions de difficulté 1 au hasard, il faut 3 bonnes réponses.
    public static bool JouerSalle(Salles salle)
    {
        Console.WriteLine("\n=== " + salle.Nom + " ===");

        // je mets de côté les questions de difficulté 1
        List<Questions> tas = new List<Questions>();
        foreach (Questions q in salle.Question)
        {
            if (q.difficulty == 1) tas.Add(q);
        }

        int bonnes = 0;
        for (int i = 0; i < 5; i++)
        {
            int n = hasard.Next(tas.Count);    // un numéro au hasard
            if (Poser(tas[n])) bonnes++;
            tas.RemoveAt(n);                   // je la retire pour ne pas la reposer
        }
        return bonnes >= 3;
    }

    // Le gardien : questions de difficulté 2.
    // Bonne réponse = il perd 1 pv. Deux erreurs = tu as perdu.
    public static bool JouerGardien(Salles salle, string nom)
    {
        Console.WriteLine("\n*** " + nom + " t'attend ! ***");
        int pv = salle.PvGardien;
        int erreurs = 0;

        foreach (Questions q in salle.Question)
        {
            if (q.difficulty == 2)
            {
                Affichage.barre_de_vie(nom, pv, salle.PvGardien);

                if (Poser(q)) pv--;
                else erreurs++;

                if (pv == 0) return true;
                if (erreurs == 2) return false;
            }
        }
        return false;
    }
}