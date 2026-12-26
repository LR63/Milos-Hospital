# Architecture du Projet

---

# Architecture du projet

## 1. Comment le jeu fonctionne 

1. **Démarrage & Vagues :** `Game` génère les `Room`. `Wave` fait apparaître les `Patient` par vagues et les envoie s'asseoir dans la `WaitingRoom` (qui gère les `Seat`). Si aucune place n'est libre on attendra qu'une se libère avant d'envoyer à nouveau un patient.
2. **Prise en charge :** `InteractionDetector` repère le patient en attente le plus proche du joueur. Quand le joueur appuie sur `E`, `Player` impose au `Patient` de le suivre.
3. **Dépôt de patient :** Quand le joueur entre dans une `Room` libre et appuie sur `E`, `Player` installe le `Patient` sur le lit et demande à `Game` de créer une `MiniGameSession`.
4. **Mini-jeu :** `MiniGameSession` active la zone `EnterMiniGame` de la salle (si il n'y a pas déjà un mini-jeu en cours). Dès que le joueur entre dedans, la session ouvre le `MiniGameManager` qui lance un mini-jeu (`IMiniGame`, comme `MiniGame_DragAndDrop`, ou d'autres mini-jeux à venir) avec un chrono.
   * **Si le mini-jeu est gagné :** `MiniGameSession` appelle `Patient.Heal()` (le patient sort de l'hôpital) et libère la `Room`.
   * **Si le mini-jeu est perdu :** TODO
   * **Si le patient attend trop longtemps avant d'être pris en charge :** il meurt et fait instancie `PabloScript`, qui poursuit le joueur et déclenche `Game.EndGame()` s'il le touche.

---

## 2. Patterns utilisés

* **Pattern Mediator (`MiniGameSession.cs`) :** Évite que `Room`, `Patient`, `EnterMiniGame` ne se connaissent directement. C'est `MiniGameSession` qui coordonne le tout.
* **Interface (`IMiniGame.cs`) :** `MiniGameManager` ne dépend pas des règles spécifique d'un mini-jeu. Il interroge uniquement l'interface `IMiniGame` (`InitMiniGame`, `IsMiniGameWon`, `IsMiniGameLost`) pour gérer n'importe quelle mini-jeu.
* **Singleton (`MiniGameManager.Instance`) :** Permet d'avoir un accès unique et global, permettant aux `MiniGameSession` de vérifier si un mini-jeu est déjà en cours et d'ouvrir ou masquer l'UI des mini-jeux.

---

## 3. Quel fichier fait quoi

### Début & Salle d'attente
* **`Game.cs`** : Génère les salles, instancie les `MiniGameSession` et déclenche l'écran de fin de partie (`EndGame`).
* **`Wave.cs`** : Gère l'incrémentation des vagues, l'apparition des patients et la suppression des patients ayant quitté l'hôpital (`Exited`). 
TODO : WAVE AUGMENTE LA DIFFICULTE (PABLO + RAPIDE, MINI-JEUX + DURS, ...)
* **`WaitingRoom.cs` & `Seat.cs`** : Gèrent l'attribution et la libération des sièges de la salle d'attente (`Seat` est un `record`).

### Joueur et Patiens
* **`Player.cs`** : Gère l'état du joueur (a-t'il un patient ?) et gère la prise en charge/le dépôt d'un patient sur un lit libre.
* **`PlayerMovement.cs`** : Lit l'action `"Move"` de l'Input System et délègue le déplacement physique à `Movement`.
* **`InteractionDetector.cs`** : Détecte la salle sous le joueur (via trigger 2D) et calcule le patient en attente le plus proche dans son rayon (1.5f).
* **`Patient.cs` & `PatientStates.cs`** : Gèrent le comportement complet d'un patient (arrivée, attente avec timer, suivi du joueur, ...).
* **`PatientMovement.cs` : Gère les différents mouvements du patient (suivi du joueur, sorti de l'hôpital, aller vers une place, ...) en faisant appel à `Movement`.
* **`PabloScript.cs`** : Apparait à la mort d'un patient, poursuit le joueur pendant un temps limité et déclenche le *Game Over* s'il touche le joueur.
* **`Movement.cs`** : Classe fournissant les méthodes de déplacement physique (`Move`) et de suivi du joueur(`CoordinatesToFollowPlayer`).

### Mini-Jeux
* **`Room.cs`** : Contient la position du lit (`BedPosition`) et l'état d'occupation (`IsOccupied`) d'une salle.
* **`EnterMiniGame.cs`** : Zone trigger 2D placée devant le lit qui transfère les entrées/sorties du joueur à la `MiniGameSession` associée.
* **`MiniGameSession.cs`** : Gère les interactions entre `Room`, `EnterMiniGame` et le `Patient` assigné, depuis le dépôt du patient jusqu'à la libération de la salle.
* **`MiniGameManager.cs`** : Gère l'affichage du panneau UI, le chronomètre de l'épreuve et appelle `Complete()` ou `Close()` (selon l'état du mini-jeu) sur la `MiniGameSession` courante.
* **`IMiniGame.cs`** : Interface définissant les méthodes obligatoires de tout mini-jeu.
* **`MiniGame_DragAndDrop.cs`, `Draggable.cs`, `DropSlot.cs`** : Implémentation d'un mini-jeu.

### Menus
* **`MenuScript.cs` & `EndMenuScript.cs`** : Gèrent le chargement des scènes `"Menu"` et `"Hospital"` ainsi que le compte à rebours automatique de l'écran de défaite.