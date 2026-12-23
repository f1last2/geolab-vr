# Architecture

## Vue d'ensemble

```mermaid
flowchart TD
    S[Scène GeoLab.unity] --> R[XR Origin<br/>joueur VR]
    S --> E[EventSystem<br/>XRUIInputModule]
    S --> G[Objet GeoLab]
    G --> D[DesktopRig<br/>casque ou souris ?]
    G --> SC[Scenery<br/>salle 3D]
    G --> A[GeoApp<br/>9 écrans]
    A --> U[GeoUI<br/>boutons, textes]
    A --> P[StudyPanel<br/>panneau d'étude]
    P --> V[FigureViewer<br/>socle et saisie]
    V --> F[ShapeFactory<br/>figures 3D]
    P --> C[(GeoContent<br/>programme)]
    A --> Q[QuizPanel<br/>défi du niveau]
    Q --> B[AnswerBubble<br/>bulles-réponses]
    Q --> V
    Q --> QZ[(GeoQuiz<br/>questions et progression)]
```

La scène ne contient que le joueur VR, le système d'événements et un objet `GeoLab`. Tout le reste (écrans, panneau, figures, décor) est **construit par le code au lancement**. Ainsi, une modification se fait à un seul endroit, dans le code, et pas dans la scène.

## Dossiers

```
Assets/
├── GeoLab/
│   ├── Scripts/
│   │   ├── Runtime/        Code de l'application
│   │   └── Editor/         Menu « GeoLab » de Unity
│   ├── Resources/GeoLab/   Fonds d'écran, matériaux et polices chargés par le code
│   ├── Polices/            Fichiers des polices (licence OFL)
│   └── Scenes/GeoLab.unity Scène unique
├── Samples/                Joueur VR prêt à l'emploi (XR Interaction Toolkit)
└── XR/, XRI/               Réglages OpenXR et XR Interaction Toolkit
```

## Scripts

| Fichier | Rôle |
|---|---|
| `GeoApp.cs` | Construit les 9 écrans de la maquette, plus le tutoriel, les réglages et les trophées, et gère la navigation |
| `GeoUI.cs` | Couleurs, polices, placement en coordonnées Figma, boutons, champs, traits |
| `Effects.cs` | Dégradé de texte, survol des boutons, étiquettes tournées vers le joueur, sons générés, étincelles, confettis, points qui s'envolent (`Fx`) |
| `GeoContent.cs` | Le programme : niveaux, thèmes, figures et leurs textes |
| `StudyPanel.cs` | Panneau d'étude : nom, leçon, « À retenir », écouter, déplier le patron, boutons |
| `QuizPanel.cs` | Défi et entraînement : intro, 3-2-1, les 4 mini-jeux (mouvement des bulles, décor), tir, indice, pause, score, trophées, résultat |
| `AnswerBubble.cs` | Bulle-réponse : bouge selon le mini-jeu, éclate ou tremble selon la réponse |
| `AutoTest.cs` | Test automatique (éditeur seulement) : joue tout le jeu, vérifie, prend des captures |
| `GeoQuiz.cs` | Lecture de la banque `questions.json`, tirage des 6 questions (`Draw`, `Practice`), vérification (`Validate`), mini-jeu de chaque niveau (`Game`) et progression (`GeoProgress` : réussite, record, étoiles, tutoriel vu) |
| `GeoOptions.cs` | Réglages (`GeoSettings`), trophées (`GeoTrophies`), musique générée (`GeoMusic`), vibrations (`GeoHaptics`), voix Android (`GeoVoice`), recentrage et mode assis dans le casque (`GeoComfort`) |
| `NetFigure.cs` | Patron d'un solide : chaque face tourne autour de sa charnière, de replié (solide) à plat |
| `FigureViewer.cs` | Socle, apparition, rotation, saisie à la manette ou à la souris |
| `ShapeFactory.cs` | Construction des 35 figures en 3D |
| `Scenery.cs` | Salle : fond, brouillard, sol quadrillé, formes flottantes |
| `DesktopRig.cs` | Détecte le casque ; sinon, caméra à hauteur d'yeux, commandes à la souris ou au doigt |
| `Editor/GeoLabSetup.cs` | Menu GeoLab : réglages Quest, construction de la scène, export de l'APK |
| `Editor/CompileLog.cs` | Écrit le résultat de chaque compilation dans `Logs/compilation.txt` |

## Déroulement

1. `DesktopRig` attend une demi-seconde qu'OpenXR démarre, puis regarde si un casque est actif. Sans casque, il place la caméra à 1,60 m et cache les manettes. Sur téléphone, il resserre le champ de vision pour que le panneau remplisse l'écran et règle le module d'entrée pour qu'il lise le toucher de l'écran.
2. `Scenery` construit la salle.
3. `GeoApp` crée le grand panneau et ses 9 pages, puis affiche le démarrage.
4. Chaque bouton appelle `Go(page)` : une seule page est visible à la fois.
5. Au choix d'un thème, `GeoApp` cache le grand panneau et `StudyPanel` s'ouvre à gauche du joueur.
6. `StudyPanel` demande la figure à `FigureViewer`, qui la fait construire par `ShapeFactory` et la pose sur le socle.

## Le défi

```mermaid
sequenceDiagram
    participant J as Joueur
    participant Q as QuizPanel
    participant B as Bulles
    participant P as GeoProgress
    Q->>B: 4 réponses mélangées
    J->>B: tire sur une bulle
    B->>Q: Choose(bulle)
    Q->>Q: points + bonus vitesse + combo
    Q->>B: verte (éclate) ou rouge (tremble)
    Note over Q: 6 questions
    Q->>P: Record(niveau, score, points)
    P-->>Q: nouveau record ?
    Q->>J: étoiles, confettis, niveau suivant ou « reprends le niveau »
```

Chaque bulle est un petit panneau d'interface (Canvas en 3D) : le laser du casque, la souris et le doigt la touchent sans code supplémentaire.

Les 4 mini-jeux ne diffèrent que par `QuizPanel.MoveBubbles` (position des bulles selon le temps) et `BuildDecor` (rails, sol, anneau, couloirs). Le temps du jeu avance plus vite pour les questions difficiles et au profil intermédiaire, et s'arrête dès qu'on a tiré.

Les clés enregistrées sont `GeoLab.Debutant.Reussi1`, `GeoLab.Debutant.Meilleur1`, `GeoLab.Debutant.Record1`, `GeoLab.Debutant.Etoiles1`, etc. (et `Intermediaire` pour l'autre profil), plus `GeoLab.Trophee.*`, `GeoLab.Reglage.*`, `GeoLab.TutorielVu` et `GeoLab.Entrainements`.

## Les boutons

Tous les boutons sont créés par `GeoUI.MakeButton` : même forme (coins de 14 px), police Orbitron grasse en blanc, taille de texte donnée par la hauteur (`ButtonFontSize` : 32 / 26 / 22 / 19, réduite automatiquement si le texte est long). Deux niveaux :

| Niveau | Fonction | Aspect | Exemples |
|---|---|---|---|
| Principal | `GradientButton` | Dégradé rose, violet, bleu canard | Se connecter, Niveau 1, Lancer le défi, Jouer, Question suivante |
| Secondaire | `SecondaryButton` | Fond sombre, contour en dégradé | Retour, Entraînement, Indice, Pause, Quitter le défi, Réglages |

`GeoUI.SetButtonStyle` passe un bouton de l'un à l'autre (OUI / NON dans les réglages). Les seuls liens texte restants sont ceux des formulaires (« Mot de passe oublié ? », « C'est ma première fois ! ») et « Effacer ma progression ».

## Le patron d'un solide

`NetFigure` pose les faces à plat dans le plan de l'écran, puis accroche chaque face à sa voisine par une charnière (un objet placé sur l'arête commune). Pour replier, chaque charnière tourne d'un angle fixe : 90° pour le cube et le pavé, 120° entre les rectangles du prisme, 180° moins l'angle base-face (63,4°) pour la pyramide. Les faces sont imbriquées : quand le dessus du cube se replie, la face arrière qui y est accrochée suit. Pendant l'animation, la taille et le centre passent de ceux du solide à ceux du patron, pour que tout reste sur le socle.

## Construction d'une figure

Chaque figure est décrite en quelques lignes dans `ShapeFactory.Build`. Une unité vaut 12 cm dans le casque.

```csharp
case "triangle":
    b.Polygon(Poly(V(-2, -1.4f), V(2.2f, -1.4f), V(0.4f, 1.8f)), "ABC", intermediate);
    break;
```

| Pièce | Fonction | Rendu |
|---|---|---|
| Point nommé | `Point` | Petite sphère blanche et sa lettre |
| Côté, arête | `Edge` | Cylindre fin rose lumineux |
| Droite, demi-droite | `Line` | Arête et flèches aux bouts infinis |
| Trait de construction | `Dashed` | Pointillés bleus |
| Figure plane | `Polygon` | Plaque transparente, côtés et sommets |
| Solide | `Box`, `Prism`, `Pyramid`, `Cylinder`, `Cone`, `Sphere` | Volume transparent et arêtes lumineuses |
| Volume en petits cubes | `UnitCubes` | Cubes d'1 cm³ empilés |

Les maillages (plaques, cônes, pyramides) sont calculés par `Meshes`, qui oriente chaque face vers l'extérieur.

## Interaction

| Élément | Composant |
|---|---|
| Laser et boutons | `XRUIInputModule` + `TrackedDeviceGraphicRaycaster` sur chaque panneau |
| Saisie des figures | `XRGrabInteractable` sur le support de la figure |
| Retour sur le socle | Animation dans `FigureViewer.MoveHome` |
| Souris | `GraphicRaycaster` pour les boutons, rayon sur la boîte de collision pour la rotation |
| Toucher et souris (sans casque) | `InputSystemUIInputModule` de l'Input System ; `Pointer.current` pour tourner la figure ; glisser hors des panneaux pour regarder autour (téléphone) |

### Les trois modes

```mermaid
flowchart TD
    A[Démarrage] --> B{Casque actif ?}
    B -->|Oui| C[Mode VR<br/>lasers des manettes]
    B -->|Non| D{Téléphone ?}
    D -->|Non| E[Mode ordinateur<br/>souris]
    D -->|Oui| F[Mode téléphone<br/>toucher, champ de vision resserré]
```

### Écran plat : panneaux collés à l'écran

Sans casque (téléphone et ordinateur), `GeoApp.MoveToScreen` transforme les panneaux flottants en **interface d'écran** (Canvas « Screen Space Overlay », à l'échelle de la hauteur de l'écran) :

- l'écran principal (1512 × 982) est centré et occupe toute la hauteur ;
- les panneaux d'étude et de défi (760 × 1000) sont collés à gauche, sur toute la hauteur ;
- leur contenu garde exactement les mêmes positions qu'en VR (il est simplement déplacé dans un conteneur « Contenu »).

Pendant l'étude et les défis, `DesktopRig.PhoneStudyPosition` calcule la place de la caméra selon la forme de l'écran (16:9, 18:9, 20:9…) pour que la figure et toute la zone de jeu tiennent dans la partie droite.

### Système d'entrée

Le projet n'utilise que l'**Input System** (Player Settings > Active Input Handling = Input System Package). Dans le casque, `XRUIInputModule` lit les lasers des manettes ; sans casque, il est remplacé au démarrage par `InputSystemUIInputModule`, qui gère la souris et le toucher.

### Polices

Les trois polices (Audiowide, Orbitron, Montserrat) sont des atlas **statiques** de 2048 × 2048 qui contiennent d'avance toutes les lettres françaises et les symboles du jeu (menu GeoLab > Régénérer les polices). Un atlas dynamique sur plusieurs pages faisait disparaître certaines lettres fines comme le « l ».

Dans le casque, les `GraphicRaycaster` sont coupés : seuls les lasers des manettes cliquent.

## Rendu

- **Faces** : matériau URP Lit transparent, visible des deux côtés (`Resources/GeoLab/Materiaux/Face.mat`).
- **Arêtes et points** : matériau URP Unlit (`Lumiere.mat`), coloré par objet avec un `MaterialPropertyBlock`.
- Les matériaux sont dans `Resources` pour que leurs shaders soient inclus dans l'APK.
