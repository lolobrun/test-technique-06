## Exécuter l'API

1. Ouvrir API/API.sln dans visual studio
2. Ouvrir le terminal
3. Si nécessaire télécharger les outils dotnet avec la commande "dotnet tool install --global dotnet-ef"
4. Générer la base de données avec la commande "dotnet ef database update"
5. Partir le serveur en HTTP

## Exécuter les tests

1. Faire un clic droit sur le fichier APITests dans visual studio
2. Cliquer sur « Exécuter les tests"

## Exécuter l'interface Web

1. Ouvrir terminal à la racine du répertoire.
2. Exécuter la commande "python -m http.server 5500 --directory Web"
3. Ouvrir http://localhost:5500

## Choix

L'API contient les méthodes pour obtenir la liste de rooms, la liste de bookings, ajouter et supprimer un booking. C'est une API Net Core qui utilise une base de données SQL. 

L'interface Web permet de choisir une room et une date, de voir les bookings en ordre chronologique pour une date et une room, de créer et d'annuler un booking. Aussi, l'interface Web affiche des messages d'erreur significatifs pour le formulaire de création de booking.

Les disponibilités n'ont pas été ajoutées.

## IA

J'ai utilisé l'agent Copilot lors de l'écriture du code.
Il a été utilisé pour :
1. La génération de tests, qui ont été ensuite vérifier et arranger pour mieux fonctionner avec le code de l'API.
2. La création de l'interface Web. La base de l'interface a été créer avec l'IA et ensuite elle a été vérifié pour que tout soit conforme.
3. Les messages d'erreur significatifs de la création du booking. 
4. L'amélioration des vérifications de la création du booking.
5. La sérialisation du temps pour le booking.