# Guide du développeur

## Menu « GeoLab » dans Unity

| Commande | Rôle |
|---|---|
| **1. Préparer la VR (Meta Quest)** | Importe le joueur VR, active OpenXR et le profil Meta Quest, règle Android, crée les matériaux et les polices |
| **2. Construire la scène** | Recrée `GeoLab.unity` : joueur VR, système d'événements, objet GeoLab |
| **Régénérer les polices** | Recrée les 3 polices en atlas statique (toutes les lettres françaises) |
| **Capture de la vue de jeu** | Enregistre une image dans `Logs/Captures` (pendant le jeu ; touche **F12** aussi) |
| **Tester en mode téléphone** | Case à cocher : **Play** lance le jeu comme sur un téléphone |
| **Exporter l'APK Meta Quest** | Crée `Builds/GeoLab.apk` |
| **Exporter l'APK téléphone Android** | Crée `Builds/GeoLab-Android.apk`, sans réalité virtuelle |
| **Tests > Test automatique complet (téléphone)** | Joue tout le jeu au format téléphone, rapport et captures dans `Logs/AutoTest` |
| **Tests > Test automatique court (ordinateur)** | Connexion, niveau 1 et son défi, en mode ordinateur |
| **Tests > Test automatique complet (casque simulé)** | Tout le jeu comme dans le casque : laser depuis la main droite, champ de vision du Quest |
| **Tests > Débloquer tous les niveaux** / **Effacer la progression** | Pour tester un niveau précis |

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
- [ ] Le test automatique : téléphone, ordinateur et casque simulé sans échec
- [ ] Dans un vrai casque : laser, saisie avec la gâchette arrière, lisibilité des textes, sons

## Test automatique

> **GeoLab > Tests > Vérifier la mise en page (téléphone)** : ouvre la page des niveaux et les 4 pages de thèmes, pour les deux profils, vérifie que les deux colonnes ont le même haut, le même bas et le même milieu, et fait une capture de chaque page (rapport : `docs/tests/rapport-mise-en-page.txt`, planche : `docs/images/mise-en-page-niveaux-themes.jpg`).


Le test automatique (`AutoTest.cs`, éditeur seulement) joue à la place d'un élève, sans toucher à la souris :

1. Choisir le format de la vue **Game** (par exemple **18:9 Landscape** pour un téléphone).
2. Lancer **GeoLab > Tests > Test automatique complet (téléphone)**. Unity passe en Play, le jeu se joue tout seul (environ 3 minutes), puis Unity revient en mode édition.
3. Lire le rapport `Logs/AutoTest/rapport.txt` et regarder les captures `Logs/AutoTest/*.png`.

Ce qu'il fait et vérifie :

- le parcours complet : démarrage, connexion, profil, effacement de la progression (avec confirmation), niveau verrouillé, étude d'une figure, « Quitter le défi », profil intermédiaire ;
- les **4 mini-jeux** en entier : niveau 1 tout juste, niveau 2 avec une erreur puis « Reprendre le niveau », niveaux 3 et 4, puis le message de fin ;
- **chaque clic est envoyé à l'endroit où le bouton est vraiment affiché**, après avoir vérifié que rien ne le cache ;
- pendant le jeu, les bulles **restent dans l'écran**, **ne passent pas sur le panneau** et **ne se cachent pas entre elles** ;
- en casque simulé : le **laser** depuis la main droite atteint chaque bouton et chaque bulle, et tout reste dans le **champ de vision**.

Résultats de la version 1.3 : téléphone 18:9 et 16:9 : 207 / 207 ; casque simulé : 201 / 201 ; ordinateur : 38 / 38.

## Tester la version téléphone

1. Cocher **GeoLab > Tester en mode téléphone**.
2. Dans la vue **Game**, choisir le format **18:9 Landscape** (un format d'écran, pas une résolution fixe : la souris reste précise).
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

Les questions sont dans `Assets/GeoLab/Resources/GeoLab/questions.json`, pas dans le code. Voir **[la banque de questions](QUESTIONS.md)** : format, règles, et liste complète.

- Garder au moins 2 questions de chaque difficulté par niveau et par profil (4 côté débutant pour que deux parties de suite soient différentes).
- Choisir des pièges qui correspondent à de vraies erreurs (oublier l'unité, confondre aire et périmètre…).
- Vérifier que la figure n'affiche pas déjà la réponse (certaines figures portent des étiquettes de mesures).
- Écrire des réponses courtes : 26 caractères au plus.
- Lancer le test automatique : il vérifie tout le fichier.

Si le fichier manque ou est illisible, `GeoQuiz.cs` utilise ses 24 questions de secours.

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
| Message « Active Input Handling is set to Both » à l'export | Corrigé en 1.3 : le projet n'utilise plus que l'Input System |
| L'export ne démarre pas | Mettre Unity au premier plan, puis relancer la commande |
| Une lettre fine (« l ») disparaît dans un texte | Corrigé en 1.3 : lancer **GeoLab > Régénérer les polices** si on change de police |
| L'APK demande le suivi des yeux | Vient du profil des manettes Touch Pro ; GeoLab ne s'en sert pas |
| Des clics envoyés par un outil d'automatisation ne sont pas reçus dans l'éditeur | Un appui plus court qu'une image du jeu est ignoré par l'Input System : utiliser le test automatique (il passe par l'EventSystem) |
| Avec une vue Game en résolution fixe (2160x1080), la souris clique à côté | Dans l'éditeur, choisir un format (18:9) plutôt qu'une résolution fixe |
| Sur écran plat, la zone 3D est mal cadrée | Régler `ContentX`, `ContentY` et `phoneFieldOfView` dans `DesktopRig.cs` |
| Un composant devient « Missing script » | Unity veut un fichier par composant de scène, au nom de la classe |
