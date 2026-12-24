# GeoLab

Application de **réalité virtuelle** pour apprendre les bases de la géométrie en 3D, sur **Meta Quest**. Réalisée avec **Unity 6** à partir de ma maquette **Figma**.

On choisit son profil (débutant ou intermédiaire), un niveau de 1 à 4, puis un thème. Les figures apparaissent en 3D sur un socle lumineux : on les attrape avec la manette pour les faire tourner, et un panneau explique chaque figure.

Chaque niveau se termine par un **mini-jeu** : on joue, et chaque tir répond à une question de géométrie. Stand de tir, pluie de bulles, carrousel ou pluie de météores : les réponses bougent, on tire sur la bonne. Il faut **100 %** pour débloquer le niveau suivant.

### Les 4 mini-jeux

| Niveau 1 : Tir forain | Niveau 2 : Pluie de bulles |
|:---:|:---:|
| ![Tir forain : les cibles glissent sur leurs rails](docs/images/jeu-forain-tir.jpg) | ![Pluie de bulles : les réponses tombent du ciel](docs/images/jeu-pluie.jpg) |
| **Niveau 3 : Carrousel** | **Niveau 4 : Pluie de météores** |
| ![Carrousel : les réponses tournent en manège](docs/images/jeu-carrousel.jpg) | ![Pluie de météores : les réponses foncent vers le joueur](docs/images/jeu-meteores.jpg) |

### Une partie

| Intro et règle du jeu | Bonne réponse : la bulle explose, +146 points |
|:---:|:---:|
| ![Intro du mini-jeu](docs/images/defi-intro.jpg) | ![Impact sur la bonne bulle](docs/images/jeu-forain-impact.jpg) |
| **Mission réussie : niveau suivant débloqué** | **Moins de 100 % : on relance le défi** |
| ![Résultat réussi avec étoiles](docs/images/defi-reussi.jpg) | ![Mission à refaire](docs/images/defi-rate.jpg) |

### Sur chaque écran

| Téléphone | Casque (vue simulée) |
|:---:|:---:|
| ![Niveaux verrouillés sur téléphone](docs/images/niveaux-verrouilles.jpg) | ![Vue dans le casque](docs/images/vue-casque.jpg) |

### Nouveautés de la version 1.6

| Après une erreur : recommencer tout de suite | Résultat : la question ratée et sa réponse |
|:---:|:---:|
| ![Erreur et bouton Recommencer](docs/images/defi-erreur.jpg) | ![Résultat avec la question à revoir](docs/images/defi-rate.jpg) |
| **Revoir la leçon, puis relancer le défi** | **Dernière figure : thème suivant** |
| ![Leçon avec Relancer le défi](docs/images/revoir-la-lecon.jpg) | ![Thème suivant](docs/images/etude-derniere-figure.jpg) |
| **Météore manqué : le bonus baisse** | **Ordinateur : touches 1 à 4 bien visibles** |
| ![Météore passé](docs/images/meteore-passe.jpg) | ![Pastilles de touches](docs/images/vue-ordinateur.jpg) |

### Fonctions de la version 1.4

| Indice : deux mauvaises réponses s'effacent | Pause pendant le défi |
|:---:|:---:|
| ![Indice](docs/images/defi-indice.jpg) | ![Pause](docs/images/defi-pause.jpg) |
| **Patron du cube, déplié à plat** | **Patron de la pyramide** |
| ![Patron du cube](docs/images/patron-cube.jpg) | ![Patron de la pyramide](docs/images/patron-pyramide.jpg) |
| **Mes trophées** | **Réglages** |
| ![Trophées](docs/images/trophees.jpg) | ![Réglages](docs/images/reglages.jpg) |
| **Tutoriel au premier lancement** | **Entraînement sans enjeu** |
| ![Tutoriel](docs/images/tutoriel.jpg) | ![Résultat d'un entraînement](docs/images/entrainement.jpg) |

*Captures prises par le test automatique dans l'éditeur Unity (voir [le guide du développeur](docs/GUIDE-DEVELOPPEUR.md#test-automatique)).*

## Fonctionnalités

- Les **9 écrans** de la maquette Figma, aux mêmes positions et avec les mêmes dégradés
- **35 figures** en 3D réparties en 4 niveaux et 10 thèmes : lignes, polygones, figures, mesures, solides, symétries
- Deux profils : **débutant** (explication simple) et **intermédiaire** (propriété ou formule en plus)
- **Un mini-jeu par niveau** (tir forain, pluie de bulles, carrousel, météores) : 6 questions de la plus facile à la plus difficile, réponses en bulles qui bougent, tir avec projectile, points, combos, étoiles et records
- **Banque de 84 questions** tirées au hasard à chaque partie (2 faciles, 2 moyennes, 2 difficiles), avec des **questions plus dures pour le profil intermédiaire** ; un professeur peut les modifier dans un simple fichier texte ([questions.json](docs/QUESTIONS.md))
- **Indice** (deux mauvaises réponses disparaissent, contre 50 points), **pause** avec réglage du son, et **mode entraînement** sans enjeu
- Pendant un défi, la figure ne montre **aucune mesure** : c'est l'énoncé qui donne les nombres
- Défi raté : « Relancer le défi » ou « Revoir la leçon », qui ouvre directement la figure ratée
- **Patrons des solides** : cube, pavé, pyramide et prisme se déplient à plat et se replient en animation
- **Mes trophées** : étoiles par niveau et 8 trophées à gagner
- **Tutoriel** illustré en 4 étapes au premier lancement et page **Réglages** : volume des sons et de la musique, vitesse des cibles, grand texte, vibrations, lecture à voix haute, effacer sa progression ; dans le casque, mode assis et « recentrer la vue »
- **Musique de fond**, **vibrations** (manettes, téléphone) et **lecture à voix haute** des leçons et des questions (voix Android)
- **Niveaux verrouillés** : 100 % au défi débloque le niveau suivant ; la progression est enregistrée sur l'appareil
- Figures **attrapables** à la manette, qui reviennent sur leur socle quand on les lâche
- **Mode ordinateur** automatique quand aucun casque n'est branché : on joue à la souris (et aux touches 1 à 4 pendant les défis)
- **Version téléphone Android** : on joue au doigt ; les panneaux s'affichent en grand sur le côté de l'écran pour rester lisibles
- **Test automatique** dans Unity : il joue tout le jeu (téléphone, ordinateur, casque simulé), vérifie plus de 350 points et prend les captures
- Toutes les figures sont **construites par le code** : aucun modèle 3D externe

## Le parcours

```mermaid
flowchart LR
    A[Démarrage] --> B[Connexion]
    B -->|C'est ma première fois| C[Inscription]
    C --> D
    B -->|Se connecter| D[Débutant ou intermédiaire]
    D --> E[Niveaux 1 à 4]
    E --> F[Thèmes du niveau]
    F --> G[Figures en 3D]
    G -->|Retour aux thèmes| F
    F --> H[Défi du niveau]
    H -->|100 %| I[Niveau suivant débloqué]
    H -->|moins de 100 %| F
    I --> E
```

| Niveau | Thèmes |
|---|---|
| 1 | Lignes, polygones, figures |
| 2 | Figures (quadrilatères), mesures (périmètres), solides |
| 3 | Solides, mesures (aires et angles) |
| 4 | Mesures (volumes), symétries |

Le détail des 35 figures est dans [docs/CONTENU.md](docs/CONTENU.md), et celui des mini-jeux et des 24 questions dans [docs/DEFIS.md](docs/DEFIS.md).

## Commandes

| Action | Meta Quest | Ordinateur (sans casque) | Téléphone |
|---|---|---|---|
| Appuyer sur un bouton | Viser avec le laser, puis gâchette avant | Clic gauche | Toucher le bouton |
| Tourner une figure | Viser la figure, puis gâchette arrière (grip) | Clic gauche maintenu sur la figure | Glisser le doigt sur la figure |
| Regarder autour | Tourner la tête | Clic droit maintenu | Glisser le doigt hors du panneau |
| Tirer sur une bulle (défi) | Viser la bulle, puis gâchette avant | Clic sur la bulle, ou touches 1 à 4 | Toucher la bulle |

## Télécharger

| Fichier | Pour |
|---|---|
| [GeoLab-Android-v1.6.apk](telechargements/GeoLab-Android-v1.6.apk) | Téléphone Android 12 ou plus (64 bits) : application « GeoLab Mobile » |
| [GeoLab-Quest-v1.6.apk](telechargements/GeoLab-Quest-v1.6.apk) | Casque Meta Quest |

Sur la page du fichier, cliquer sur **Download raw file** (icône de téléchargement).

## Installer

### Sur Meta Quest

1. Activer le **mode développeur** du casque dans l'application Meta Horizon.
2. Brancher le casque au PC et installer l'APK avec **Meta Quest Developer Hub** ou **SideQuest**.
3. Dans le casque : **Bibliothèque > Sources inconnues > GeoLab**.

L'APK se crée depuis Unity avec **GeoLab > Exporter l'APK Meta Quest**.

### Sur un téléphone Android

1. Copier `GeoLab-Android-v1.6.apk` (dossier [telechargements](telechargements)) sur le téléphone.
2. L'ouvrir et autoriser l'**installation d'applications inconnues** pour l'application qui l'ouvre (Fichiers, navigateur…).
3. Lancer **GeoLab Mobile** et tenir le téléphone **à l'horizontale**.

Cette version est une application à part (`com.siruiseboilat.geolab.mobile`) : elle peut être installée à côté de la version Quest. Elle demande Android 12 ou plus et un téléphone 64 bits. Elle se crée avec **GeoLab > Exporter l'APK téléphone Android**. Il n'est pas enregistré dans Git : pour le partager, l'ajouter à une **Release** GitHub.

### Dans Unity

1. Installer **Unity 6000.0.32f1** avec le module **Android Build Support**.
2. Cloner le dépôt et l'ajouter dans Unity Hub (**Add > Add project from disk**).
3. Ouvrir `Assets/GeoLab/Scenes/GeoLab.unity` et appuyer sur **Play**.

Sans casque, l'application démarre en mode ordinateur. Pour voir le jeu comme sur un téléphone, cocher **GeoLab > Tester en mode téléphone** avant **Play**.

## Technologies

| Outil | Version | Utilisation |
|---|---|---|
| Unity | 6000.0.32f1 | Moteur |
| Universal Render Pipeline | 17.0.3 | Rendu |
| XR Interaction Toolkit | 3.0.7 | Laser, saisie des objets, interface en VR |
| OpenXR (Meta Quest) | 1.13.2 | Lien avec le casque |
| TextMesh Pro | | Textes |
| Figma | | Maquette des écrans |

## Documentation

| Document | Contenu |
|---|---|
| [Contenu pédagogique](docs/CONTENU.md) | Les 35 figures, niveau par niveau, avec leurs textes |
| [Les défis](docs/DEFIS.md) | Les 4 mini-jeux, les points, l'indice, la pause, l'entraînement et les trophées |
| [La banque de questions](docs/QUESTIONS.md) | Les 84 questions et comment les modifier |
| [Du Figma à Unity](docs/DESIGN.md) | Comment la maquette a été reproduite, et ce qui a changé |
| [Architecture](docs/ARCHITECTURE.md) | Scripts, déroulement, construction des figures |
| [Guide du développeur](docs/GUIDE-DEVELOPPEUR.md) | Tester, ajouter une figure, exporter, problèmes connus |
| [Journal des versions](CHANGELOG.md) | Contenu de chaque version |
| [Crédits](CREDITS.md) | Polices et paquets utilisés |

## Ce qui a été testé, et ce qui reste à tester

Le test automatique joue tout le jeu dans l'éditeur Unity et vérifie chaque écran, chaque bouton et chaque bulle :

| Mode | Vérifications |
|---|---|
| Téléphone 18:9 | 361 réussies, 0 échec |
| Téléphone 16:9 | 361 réussies, 0 échec |
| Casque simulé (laser depuis la main droite) | 360 réussies, 0 échec |
| Ordinateur (version courte) | 60 réussies, 0 échec |

Il vérifie aussi la banque de questions, le tirage, l'indice, la pause, l'entraînement, les réglages (dont le recentrage et le mode assis dans le casque simulé), la lecture à voix haute, les vibrations demandées, les 4 patrons et les trophées.

Les rapports complets sont dans [docs/tests](docs/tests).

Reste à faire sur du vrai matériel : jouer sur un **vrai téléphone** et dans un **vrai casque** (confort des gestes, sons et musique, vibrations, voix française du téléphone, lisibilité dans le casque). Sur Meta Quest, la lecture à voix haute dépend de la présence d'une voix sur l'appareil : sinon le bouton affiche « VOIX ABSENTE ». Les champs de connexion et d'inscription restent **décoratifs** : aucun compte n'est enregistré.

## Auteur

Siruise Boilat, étudiant en L3 Informatique, parcours Produits et Services Multimédia, Université Marie et Louis Pasteur. Design UX/UI (Figma) et développement Unity
