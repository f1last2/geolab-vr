# GeoLab

Application de **réalité virtuelle** pour apprendre les bases de la géométrie en 3D, sur **Meta Quest**. Réalisée avec **Unity 6** à partir de ma maquette **Figma**.

On choisit son profil (débutant ou intermédiaire), un niveau de 1 à 4, puis un thème. Les figures apparaissent en 3D sur un socle lumineux : on les attrape avec la manette pour les faire tourner, et un panneau explique chaque figure.

Chaque niveau se termine par un **défi** sous forme de jeu : les réponses flottent en bulles autour de la figure et on tire sur la bonne. Points, bonus de vitesse, combos, étoiles et records : il faut **100 %** pour débloquer le niveau suivant.

| Choix du niveau | Étude d'une figure |
|:---:|:---:|
| ![Écran de choix du niveau](docs/images/niveaux.jpg) | ![Symétrie axiale en 3D](docs/images/symetrie.jpg) |
| **Connexion** | **Solide en 3D** |
| ![Écran de connexion](docs/images/connexion.jpg) | ![Pyramide en 3D](docs/images/pyramide.jpg) |

### Le défi de fin de niveau

| Une question : on tire sur la bonne bulle | Mission réussie : le niveau suivant s'ouvre |
|:---:|:---:|
| ![Question du défi avec les bulles-réponses](docs/images/defi-question.jpg) | ![Résultat réussi avec étoiles et record](docs/images/defi-reussi.jpg) |
| **Erreur : la bonne bulle s'allume en vert** | **Moins de 100 % : on reprend le niveau** |
| ![Mauvaise réponse](docs/images/defi-erreur.jpg) | ![Mission à refaire](docs/images/defi-rate.jpg) |

*Captures faites dans l'éditeur Unity, sans casque (mode ordinateur ou mode téléphone).*

## Fonctionnalités

- Les **9 écrans** de la maquette Figma, aux mêmes positions et avec les mêmes dégradés
- **35 figures** en 3D réparties en 4 niveaux et 10 thèmes : lignes, polygones, figures, mesures, solides, symétries
- Deux profils : **débutant** (explication simple) et **intermédiaire** (propriété ou formule en plus)
- **Un défi par niveau** : 6 questions de la plus facile à la plus difficile, réponses en bulles 3D, points, combos, étoiles et records
- **Niveaux verrouillés** : 100 % au défi débloque le niveau suivant ; la progression est enregistrée sur l'appareil
- Figures **attrapables** à la manette, qui reviennent sur leur socle quand on les lâche
- **Mode ordinateur** automatique quand aucun casque n'est branché : on joue à la souris
- **Version téléphone Android** : on touche les boutons et on fait tourner les figures avec le doigt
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

Le détail des 35 figures est dans [docs/CONTENU.md](docs/CONTENU.md), et celui des 24 questions des défis dans [docs/DEFIS.md](docs/DEFIS.md).

## Commandes

| Action | Meta Quest | Ordinateur (sans casque) | Téléphone |
|---|---|---|---|
| Appuyer sur un bouton | Viser avec le laser, puis gâchette avant | Clic gauche | Toucher le bouton |
| Tourner une figure | Viser la figure, puis gâchette arrière (grip) | Clic gauche maintenu sur la figure | Glisser le doigt sur la figure |
| Regarder autour | Tourner la tête | Clic droit maintenu | Glisser le doigt hors du panneau |
| Répondre au défi | Viser la bonne bulle, puis gâchette avant | Clic sur la bulle, ou touches 1 à 4 | Toucher la bulle |

## Installer

### Sur Meta Quest

1. Activer le **mode développeur** du casque dans l'application Meta Horizon.
2. Brancher le casque au PC et installer l'APK avec **Meta Quest Developer Hub** ou **SideQuest**.
3. Dans le casque : **Bibliothèque > Sources inconnues > GeoLab**.

L'APK se crée depuis Unity avec **GeoLab > Exporter l'APK Meta Quest**.

### Sur un téléphone Android

1. Copier `GeoLab-Android.apk` sur le téléphone.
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
| [Les défis](docs/DEFIS.md) | Règles du jeu (points, combos, étoiles) et les 24 questions |
| [Du Figma à Unity](docs/DESIGN.md) | Comment la maquette a été reproduite, et ce qui a changé |
| [Architecture](docs/ARCHITECTURE.md) | Scripts, déroulement, construction des figures |
| [Guide du développeur](docs/GUIDE-DEVELOPPEUR.md) | Tester, ajouter une figure, exporter, problèmes connus |
| [Journal des versions](CHANGELOG.md) | Contenu de la version 1 |
| [Crédits](CREDITS.md) | Polices et paquets utilisés |

## Limites de la version 1

- Testée dans l'éditeur Unity, **pas encore dans un vrai casque ni sur un vrai téléphone** (le toucher a été simulé à la souris).
- Les champs de connexion et d'inscription sont **décoratifs** : aucun compte n'est enregistré.
- La taille des textes doit encore être vérifiée dans le casque.

## Auteur

Siruise Boilat, étudiant en L3 Informatique, parcours Produits et Services Multimédia, Université Marie et Louis Pasteur. Design UX/UI (Figma) et développement Unity
