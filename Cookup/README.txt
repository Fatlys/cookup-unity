COOKUP — Unity 2022.3.62f3
Ouvrir le dossier Cookup dans Unity Hub (Add project from disk).
Ouvrir Assets/Scenes/Cookup.unity et cliquer Play.
L'interface est dessinée en mode Play par OscProcess.cs (OnGUI).
Test clavier : 1, 2, 3 dans l'ordre ; R pour réinitialiser.
OSC : réception UDP 8002, envoi vers 127.0.0.1:7000 (ports du projet Unlock).
/tourner entier >= 800 valide l'étape 1 ; /lumiere 1 est envoyé à Arduino.
La validation reste acquise jusqu'à R ou redémarrage.
/minuteur 1 et /cuisson 1 sont des messages provisoires à implémenter côté Arduino/Pd.
Les DEL physiques des étapes 2 et 3 ne sont pas encore commandées.
Désactiver Test Clavier dans l'inspecteur OSC pour le jeu réel.
Images dans Assets/Resources. Code dans Assets/Scripts/OscProcess.cs.
Projet préparé sans exécution dans l'éditeur Unity : vérifier compilation et ports sur votre PC.
