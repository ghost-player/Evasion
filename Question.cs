//INFOS DU JEU
public class Questions // INITIALISATION DES PROPRIETES
{
    public string Texte="";
    public string ans_a= "";
    public string ans_b= "";
    public string ans_c="";
    public string answer="";
    public int difficulty;
    
}

class Salles
{
    public string Nom = ""; // POUR POUVOIR CATEGORISER LES SALLES
    public int PvGardien = 2;
    public List<Questions> Question = new List<Questions>();

    public void Ajouter(string Texte, string ans_a, string ans_b, string ans_c, string answer, int difficulty)
    {
        Questions q =  new Questions();
        q.Texte = Texte;
        q.ans_a = ans_a;
        q.ans_b = ans_b;
        q.ans_c = ans_c;
        q.answer = answer;
        q.difficulty = difficulty;
        Question.Add(q);
    }
}

class Données
{
    public static List<Salles> Creer()
    {

        Salles s1 = new Salles { Nom = "Algo " };
        s1.Ajouter("Quelle boucle s'exécute toujours au moins une fois ?", "while", "do...while", "for", "B", 1);
        s1.Ajouter("Quel mot-clé sort immédiatement d'une boucle ?", "break", "stop", "exit", "A", 1);
        s1.Ajouter("Quelle structure stocke plusieurs valeurs du même type ?", "Un booléen", "Un commentaire",
            "Un tableau", "C", 1);
        s1.Ajouter("Que vaut 7 % 3 ?", "1", "2", "4", "A", 1);
        s1.Ajouter("Quelle instruction permet de choisir entre deux chemins ?", "for", "return", "if", "C", 1);
        s1.Ajouter("Combien de fois tourne : for (int i = 0; i < 4; i++) ?", "3", "4", "5", "B", 1);
        s1.Ajouter("Qu'est-ce qu'une variable ?", "Un type de boucle", "Un nom associé à une valeur en mémoire",
            "Une erreur du compilateur", "B", 1);

        // 3 questions de difficulté 2 (réservées au gardien)
        s1.Ajouter("Quelle est la complexité d'une recherche dichotomique ?", "O(n)", "O(n²)", "O(log n)", "C", 2);
        s1.Ajouter("Qu'est-ce que la récursivité ?", "Une boucle infinie", "Une fonction sans paramètre",
            "Une fonction qui s'appelle elle-même", "C", 2);
        s1.Ajouter("Quel tri compare des éléments voisins et les échange ?", "Le tri à bulles", "Le tri rapide",
            "Le tri fusion", "A", 2);
        List<Salles> listes = new List<Salles>();
        listes.Add(s1);
        return listes;
    }

}

