# Guide du développeur

## Menu « GeoLab » dans Unity

| Commande | Rôle |
|---|---|
| **1. Préparer la VR (Meta Quest)** | Importe le joueur VR, active OpenXR et le profil Meta Quest, règle Android, crée les matériaux et les polices |
| **2. Construire la scène** | Recrée `GeoLab.unity` : joueur VR, système d'événements, objet GeoLab |
| **Capture de la vue de jeu** | Enregistre une image dans `Logs/Captures` (pendant le jeu) |
| **Tester en mode téléphone** | Case à cocher : **Play** lance le jeu comme sur un téléphone |
| **Exporter l'APK Meta Quest** | Crée `Builds/GeoLab.apk` |
| **Exporter l'APK téléphone Android** | Crée `Builds/GeoLab-Android.apk`, sans réalité virtuelle |

Chaque commande écrit son résultat dans `Logs/geolab.txt`.

Après un clonage, les étapes 1 et 2 sont déjà faites : leurs résultats sont enregistrés dans le dépôt.

## Tester sans casque

1. Ouvrir `Assets/GeoLab/Scenes/GeoLab.unity`.
2. Appuyer sur **Play**. La console affiche « GeoLab : mode ordinateur, sans casque ».
3. Cliquer sur les boutons à la souris. Maintenir le clic droit pour regarder autour.

### À vérifier avant une nouvelle version

- [ ] Les 9 écrans s'enchaînent, et chaque « Retour » ramène au bon écran
- [ ] Les deux profils affichent le bon texte (« À retenir » seulement en intermédiaire)
- [ ] Chaque figure se construit sans erreur dans la console
- [ ] Le défi : bonne réponse (étincelles, points), mauvaise réponse (rouge), résultat 100 % (niveau suivant débloqué) et moins de 100 % (« reprends le niveau »)
- [ ] Les niveaux verrouillés restent fermés et la progression est gardée après redémarrage
- [ ] La figure tourne à la souris et revient avec « Replacer »
- [ ] Dans le casque : laser, saisie avec la gâchette arrière, lisibilité des textes

## Tester la version téléphone

1. Cocher **GeoLab > Tester en mode téléphone**.
2. Dans la vue **Game**, choisir le format **2160x1080 Landscape**.
3. Appuyer sur **Play**. La console affiche « GeoLab : mode téléphone, écran tactile ».

La souris remplace le doigt. Le glissement « hors du panneau » pour regarder autour ne se teste que sur un vrai téléphone.

Décocher la case après le test pour revenir au mode ordinateur.

## Ajouter une figure

1. Dans `GeoContent.cs`, ajouter une ligne au thème voulu :

```csharp
new Figure("octogone", "L'octogone", "Un octogone a 8 côtés.", "La somme de ses angles vaut 1080°."),
```

2. Dans `ShapeFactory.Build`, ajouter le dessin correspondant :

```csharp
case "octogone": b.Polygon(Regular(8, 2f, 90f), "ABCDEFGH", intermediate); break;
```

3. Appuyer sur **Play** et ouvrir le thème pour vérifier.

Les coordonnées sont en unités de 12 cm, centrées sur la figure. Les lettres des sommets suivent l'ordre des points.

## Ajouter ou modifier une question de défi

Dans `GeoQuiz.cs`, chaque question tient en une ligne : difficulté (1 facile, 2 moyen, 3 difficile), figure affichée, notion à revoir, énoncé, 4 réponses (**la bonne en premier**) et explication.

```csharp
new Question(2, "hexagone", "L'hexagone",
    "Combien de sommets a cet hexagone ?",
    new[] { "6", "5", "7", "8" },
    "Un hexagone a 6 côtés, donc aussi 6 sommets."),
```

- Garder les questions **de la plus facile à la plus difficile**.
- Choisir des pièges qui correspondent à de vraies erreurs (oublier l'unité, confondre aire et périmètre…).
- Vérifier que la figure n'affiche pas déjà la réponse (certaines figures portent des étiquettes de mesures).
- Écrire des réponses courtes : elles doivent tenir dans une bulle.

Pour tester un niveau verrouillé sans le débloquer, utiliser « Effacer ma progression » sur l'écran des niveaux, ou supprimer les clés `GeoLab.*` des PlayerPrefs (**Edit > Clear All PlayerPrefs**).

## Modifier un écran

Les écrans sont dans `GeoApp.cs`, une fonction par écran (`BuildLogin`, `BuildLevels`…). Les positions sont celles de Figma : relever le centre d'un élément dans Figma et le reporter tel quel.

## Réglages utiles

| Valeur | Fichier | Version 1 |
|---|---|---|
| Position et taille du grand panneau | `GeoApp.cs`, `panelPosition`, `panelScale` | (0 ; 1,45 ; 1,9) m, 0,0013 |
| Position du panneau d'étude | `StudyPanel.cs`, `Build` | (−0,62 ; 1,5 ; 1,55) m |
| Position de la figure | `FigureViewer.cs`, `home` | (0,32 ; 1,45 ; 1,45) m |
| Taille des figures | `ShapeFactory.cs`, `Unit` | 0,12 m par unité |
| Vitesse de rotation | `FigureViewer.cs`, `Update` | 25° par seconde |

## Exporter l'APK

1. Lancer **GeoLab > Exporter l'APK Meta Quest**. La première fois, Unity passe en mode Android.
2. Garder Unity au premier plan : en arrière-plan, l'export attend.
3. Attendre `Succeeded` dans `Logs/geolab.txt`. Le premier export dure environ 15 minutes.

Réglages Android : identifiant `com.siruiseboilat.geolab`, IL2CPP, ARM64, Vulkan, Android 12 minimum.

### Version téléphone

**GeoLab > Exporter l'APK téléphone Android** crée `Builds/GeoLab-Android.apk`. Pendant l'export seulement, la commande :

- retire OpenXR, pour que l'application ne cherche pas de casque ;
- change l'identifiant en `com.siruiseboilat.geolab.mobile` et le nom en « GeoLab Mobile » ;
- ajoute OpenGL ES 3 en plus de Vulkan, pour les téléphones plus anciens.

Tous les réglages Quest sont remis à la fin, même si l'export échoue. `Logs/geolab.txt` le confirme par la ligne « Réglages Quest remis ».

## Problèmes connus

| Problème | Solution |
|---|---|
| Message « Active Input Handling is set to Both » à l'export | Répondre **Yes** : sans effet sur GeoLab |
| L'export ne démarre pas | Mettre Unity au premier plan, puis relancer la commande |
| Le texte est trop fin à petite taille | Utiliser Orbitron en gras plutôt que Montserrat |
| L'APK demande le suivi des yeux | Vient du profil des manettes Touch Pro ; GeoLab ne s'en sert pas |
| En test automatique, un clic juste après une capture d'écran n'est pas reçu | Venait de l'outil de test, pas du jeu : cliquer une fois dans le vide avant, ou utiliser les touches 1 à 4 |
| Sur téléphone, le panneau est coupé | Régler `phoneFieldOfView` et `phonePitch` dans `DesktopRig.cs` |
| Un composant devient « Missing script » | Unity veut un fichier par composant de scène, au nom de la classe |
