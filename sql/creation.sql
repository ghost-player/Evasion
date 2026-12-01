PRAGMA foreign_keys = ON;

CREATE TABLE Joueur(
                       Id INTEGER PRIMARY KEY AUTOINCREMENT,
                       nom VARCHAR(50) NOT NULL,
                       UNIQUE(nom)
);

CREATE TABLE Salle(
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      nom VARCHAR(50) NOT NULL,
                      theme VARCHAR(50) NOT NULL,
                      ordre INT,
                      UNIQUE(nom),
                      UNIQUE(theme)
);

CREATE TABLE Question(
                         Id INTEGER PRIMARY KEY AUTOINCREMENT,
                         question TEXT NOT NULL,
                         ans_a TEXT,
                         ans_b TEXT,
                         ans_c TEXT,
                         answer VARCHAR(50),
                         difficulty INT,
                         Id_Salle INTEGER NOT NULL,
                         FOREIGN KEY(Id_Salle) REFERENCES Salle(Id)
);

CREATE TABLE Gardien(
                        Id INTEGER PRIMARY KEY AUTOINCREMENT ,
                        nom VARCHAR(50),
                        pvGardien INT ,
                        Id_Salle INTEGER NOT NULL,
                        UNIQUE(Id_Salle),
                        FOREIGN KEY(Id_Salle) REFERENCES Salle(Id)
);

CREATE TABLE Partie(
                       Id INTEGER PRIMARY KEY AUTOINCREMENT,
                       date_ DATE,
                       erreur INT NOT NULL DEFAULT 0,
                       state TEXT NOT NULL DEFAULT 'en_cours',
                       points INTEGER NOT NULL DEFAULT 0,
                       aides INTEGER NOT NULL DEFAULT 2,
                       Id_Salle INTEGER NOT NULL,
                       Id_Joueur INTEGER NOT NULL,
                       FOREIGN KEY(Id_Salle) REFERENCES Salle(Id),
                       FOREIGN KEY(Id_Joueur) REFERENCES Joueur(Id)
);

CREATE TABLE Score(
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      points INT,
                      date_score DATE,
                      Id_Partie INTEGER NOT NULL,
                      UNIQUE(Id_Partie),
                      FOREIGN KEY(Id_Partie) REFERENCES Partie(Id)
);

INSERT INTO Salle (nom, theme, ordre)
VALUES ('Salle 1', 'Algorythmie', '1' ),
       ('Salle 2', 'Métiers de l''informatique', '2'),
       ('Salle 3', 'Logique', '3'),
       ('Salle 4', 'Culture G', '4'),
       ('Salle 5', 'Anglais', '5');

INSERT INTO Gardien(nom, pvGardien, Id_Salle) 
VALUES ('Algotron', '2', '1'),
       ('Recrutor', '2', '2'),
       ('Paradoxe', '2', '3'),
       ('G-Slam', '2', '4'),
       ('Shakespear', '2', '5');

-- =====Salle 1 : Algorythmie =====  
INSERT INTO Question (question, ans_a, ans_b, ans_c, answer, difficulty, Id_Salle) 
VALUES ('Quelle boucle s''exécute toujours au moins une fois ?', 'while', 'do...while', 'for', 'B', 1, 1),
       ('Quel mot-clé sort immédiatement d''une boucle ?', 'break', 'stop', 'exit', 'A', 1, 1),
       ('Quelle structure stocke plusieurs valeurs du même type ?', 'Un booléen', 'Un commentaire', 'Un tableau', 'C', 1, 1),
       ('Que vaut 7 % 3 ?', '1', '2', '4', 'A', 1, 1),
       ('Quelle instruction permet de choisir entre deux chemins ?', 'for', 'return', 'if', 'C', 1, 1),
       ('Combien de fois tourne : for (int i = 0; i < 4; i++) ?', '3', '4', '5', 'B', 1, 1),
       ('Qu''est-ce qu''une variable ?', 'Un type de boucle', 'Un nom associé à une valeur en mémoire', 'Une erreur du compilateur', 'B', 1, 1),
       ('Quelle est la complexité d''une recherche dichotomique ?', 'O(n)', 'O(n²)', 'O(log n)', 'C', 2, 1),
       ('Qu''est-ce que la récursivité ?', 'Une boucle infinie obligatoire', 'Une fonction sans paramètre', 'Une fonction qui s''appelle elle-même', 'C', 2, 1),
       ('Quel tri compare des éléments voisins et les échange ?', 'Le tri à bulles', 'Le tri rapide', 'Le tri fusion', 'A', 2, 1);

-- ===== Salle 2 : Métiers de l'informatique =====
INSERT INTO Question (question, ans_a, ans_b, ans_c, answer, difficulty, Id_Salle) 
VALUES ('Quel métier conçoit et programme des applications ?', 'Comptable', 'Électricien', 'Développeur', 'C', 1, 2),
       ('Quel métier administre les bases de données ?', 'Administrateur de base de données', 'Graphiste', 'Community manager', 'A', 1, 2),
       ('Qui protège les systèmes contre les attaques ?', 'Un photographe', 'Un expert en cybersécurité', 'Un chef de projet marketing', 'B', 1, 2),
       ('Que fait un administrateur réseau ?', 'Il gère le réseau de l''entreprise', 'Il dessine des logos', 'Il écrit des romans', 'A', 1, 2),
       ('Quel métier analyse des données pour en tirer des informations ?', 'Plombier', 'Data analyst', 'Serrurier', 'B', 1, 2),
       ('Quel métier s''occupe du parcours et du confort des utilisateurs ?', 'Technicien réseau', 'Administrateur système', 'Designer UX', 'C', 1, 2),
       ('Qui dépanne les utilisateurs au quotidien ?', 'Un architecte logiciel', 'Un data scientist', 'Un technicien support', 'C', 1, 2),
       ('Que fait un DevOps ?', 'Il rédige des contrats', 'Il relie développement et exploitation pour automatiser les déploiements', 'Il conçoit des affiches', 'B', 2, 2),
       ('Quel métier conçoit l''architecture globale d''un système logiciel ?', 'Un technicien de maintenance', 'Un architecte logiciel', 'Un community manager', 'B', 2, 2),
       ('Que fait un pentester ?', 'Il répare les imprimantes', 'Il rédige la documentation', 'Il teste la sécurité d''un système avec autorisation', 'C', 2, 2);

-- ===== Salle 3 : Logique =====
INSERT INTO Question (question, ans_a, ans_b, ans_c, answer, difficulty, Id_Salle) 
VALUES ('Complète la suite : 2, 4, 6, 8, ...', '9', '10', '12', 'B', 1, 3),
       ('Complète la suite : 1, 1, 2, 3, 5, ...', '7', '9', '8', 'C', 1, 3),
       ('Tous les chats sont des animaux et Félix est un chat. Félix est donc...', 'Un chien', 'Un oiseau', 'Un animal', 'C', 1, 3),
       ('Quel est le contraire de « tout le monde est présent » ?', 'Quelqu''un est absent', 'Personne n''est présent', 'Tout le monde est absent', 'A', 1, 3),
       ('3 stylos coûtent 6 euros. Combien coûtent 5 stylos ?', '8 euros', '12 euros', '10 euros', 'C', 1, 3),
       ('Quel nombre est le plus grand ?', '0,45', '0,5', '0,05', 'B', 1, 3),
       ('Que vaut VRAI ET FAUX ?', 'FAUX', 'VRAI', 'On ne peut pas savoir', 'A', 1, 3),
       ('Complète la suite : 2, 6, 18, 54, ...', '108', '162', '216', 'B', 2, 3),
       ('Combien vaut 1011 en binaire (en décimal) ?', '9', '10', '11', 'C', 2, 3),
       ('Un train roule à 60 km/h. Quelle distance parcourt-il en 45 minutes ?', '40 km', '50 km', '45 km', 'C', 2, 3);

-- ===== Salle 4 : Culture générale (français, cinéma, musique, jeux) =====
INSERT INTO Question (question, ans_a, ans_b, ans_c, answer, difficulty, Id_Salle) 
VALUES ('Quel est le pluriel de « cheval » ?', 'chevals', 'chevaux', 'chevaus', 'B', 1, 4),
       ('Quel est le féminin de « acteur » ?', 'actrice', 'acteure', 'actrisse', 'A', 1, 4),
       ('Qui a réalisé le film Titanic ?', 'Steven Spielberg', 'Ridley Scott', 'James Cameron', 'C', 1, 4),
       ('Dans quel jeu construit-on avec des blocs dans un monde cubique ?', 'Minecraft', 'Fortnite', 'Tetris', 'A', 1, 4),
       ('Quel instrument possède 88 touches ?', 'La guitare', 'Le violon', 'Le piano', 'C', 1, 4),
       ('Quelle mascotte moustachue de Nintendo est un plombier ?', 'Sonic', 'Mario', 'Link', 'B', 1, 4),
       ('Quel groupe a chanté « Bohemian Rhapsody » ?', 'The Beatles', 'Queen', 'Abba', 'B', 1, 4),
       ('Quel film a reçu l''Oscar du meilleur film en 2020 ?', 'Joker', '1917', 'Parasite', 'C', 2, 4),
       ('Quelle figure de style rapproche deux éléments avec « comme » ?', 'Une métaphore', 'Une comparaison', 'Une hyperbole', 'B', 2, 4),
       ('Quel artiste a sorti l''album « Thriller » ?', 'Prince', 'Michael Jackson', 'Stevie Wonder', 'B', 2, 4);

-- ===== Salle 5 : Anglais =====
INSERT INTO Question (question, ans_a, ans_b, ans_c, answer, difficulty, Id_Salle) 
VALUES ('Comment dit-on « chat » en anglais ?', 'dog', 'cat', 'bird', 'B', 1, 5),
       ('Que signifie « house » ?', 'maison', 'voiture', 'école', 'A', 1, 5),
       ('Complète : She ___ a student.', 'am', 'are', 'is', 'C', 1, 5),
       ('Quel est le pluriel de « child » ?', 'childs', 'children', 'childrens', 'B', 1, 5),
       ('Que signifie « Thank you » ?', 'Bonjour', 'Au revoir', 'Merci', 'C', 1, 5),
       ('Comment dit-on « rouge » en anglais ?', 'red', 'blue', 'green', 'A', 1, 5),
       ('Que signifie « yesterday » ?', 'demain', 'hier', 'aujourd''hui', 'B', 1, 5),
       ('Quel est le prétérit du verbe « go » ?', 'goed', 'gone', 'went', 'C', 2, 5),
       ('Que signifie « although » ?', 'parce que', 'bien que', 'pendant que', 'B', 2, 5),
       ('Complète : If I ___ rich, I would travel.', 'am', 'were', 'will be', 'B', 2, 5);


DELETE FROM Question WHERE rowid BETWEEN 101 AND 150;