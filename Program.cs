//CARACTS DU GARDIEN
int pvGardien = 2;
var nomgardien = "GROD";

//STATS DE JEU
var points = 0;
var erreur = 0;
var game = true;

//Affichage.Intro();
Console.WriteLine(" ");
int volonté = 0;
while (volonté != 1 && volonté != 3)
{
    Console.WriteLine("\nVoulez vous commencez la traversée ?");
    Console.WriteLine("1. OUI       2. NON        3. DORMIR DANS LE DATA CENTER");
    int.TryParse(Console.ReadLine(), out volonté);
    if (volonté == 2) Console.WriteLine("Tu reves ??");
}

switch (volonté)
{
    case 1:
        Console.WriteLine("Commençons sans plus tarder l'escape");
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ===== SALLE 1 : il faut 3 bonnes réponses sur 5 =====
        var bonnes = 0;
        while (bonnes < 3)
        {
            bonnes = 0;
            Console.WriteLine("\n=== SALLE DES ALGORITHMES ===");

            Console.WriteLine("\nQuelle boucle s'exécute toujours au moins une fois ?\nA) while  B) do...while  C) for");
            if ((Console.ReadLine() ?? "").ToUpper() == "B")
            {
                bonnes++;
                Console.WriteLine("Correct !");
            }
            else
            {
                Console.WriteLine("Faux !");
            }

            Console.WriteLine("\nQuel mot-clé sort immédiatement d'une boucle ?\nA) break  B) stop  C) exit");
            if ((Console.ReadLine() ?? "").ToUpper() == "B")
            {
                bonnes++;
                Console.WriteLine("Correct !");
            }
            else
            {
                Console.WriteLine("Faux !");
            }

            Console.WriteLine("\nQuelle structure stocke plusieurs valeurs du même type ?\nA) Un booléen  B) Un commentaire  C) Un tableau");
            if ((Console.ReadLine() ?? "").ToUpper() == "B")
            {
                bonnes++;
                Console.WriteLine("Correct !");
            }
            else
            {
                Console.WriteLine("Faux !");
            }

            Console.WriteLine("\nQue vaut 7 % 3 ?\nA) 1  B) 2  C) 4");
            if ((Console.ReadLine() ?? "").ToUpper() == "B")
            {
                bonnes++;
                Console.WriteLine("Correct !");
            }
            else
            {
                Console.WriteLine("Faux !");
            }

            Console.WriteLine("\nQuelle instruction permet de choisir entre deux chemins ?\nA) for  B) return  C) if");
            if ((Console.ReadLine() ?? "").ToUpper() == "B")
            {
                bonnes++;
                Console.WriteLine("Correct !");
            }
            else
            {
                Console.WriteLine("Faux !");
            }

            Console.WriteLine("\nBonnes réponses : " + bonnes + "/5");
            if (bonnes < 3)
            {
                Console.WriteLine("La porte reste fermée, on recommence !");
            }
        }

        // ===== LE GARDIEN : bonne réponse = il perd 1 pv, mauvaise = 1 erreur =====
        Console.WriteLine("\n*** " + nomgardien + " t'attend ! ***");
        Affichage.barre_de_vie(nomgardien, pvGardien, 2);

        Console.WriteLine("\nQuelle est la complexité d'une recherche dichotomique ?\nA) O(n)  B) O(n²)  C) O(log n)");
        if ((Console.ReadLine() ?? "").ToUpper() == "C")
        {
            pvGardien--;
        }
        else
        {
            erreur++;
        }
        Affichage.barre_de_vie(nomgardien, pvGardien, 2);

        Console.WriteLine("\nQu'est-ce que la récursivité ?\nA) Une boucle infinie  B) Une fonction sans paramètre  C) Une fonction qui s'appelle elle-même");
        if ((Console.ReadLine() ?? "").ToUpper() == "C")
        {
            pvGardien--;
        } else
        {
            erreur++;
        }
        Affichage.barre_de_vie(nomgardien, pvGardien, 2);

        Console.WriteLine("\nQuel tri compare des éléments voisins et les échange ?\nA) Le tri à bulles  B) Le tri rapide  C) Le tri fusion");
        if ((Console.ReadLine() ?? "").ToUpper() == "A")
        {
            pvGardien--;
        } 
        else
        {
            erreur++;
        }
        Affichage.barre_de_vie(nomgardien, pvGardien, 2);

        // ===== RÉSULTAT =====
        if (pvGardien <= 0)
        {
            Console.WriteLine("\nÉVASION RÉUSSIE !");
        }
        else
        {
            Console.WriteLine("\nLe gardien t'a vaincu... GAME OVER");
        }
        break;
    
    case 3:
        Console.WriteLine("Audacieux");
        Console.WriteLine("A force de voir ta tronche H24 l'IA t'a laissé partir apres trois jours enfermé");
        break;
}