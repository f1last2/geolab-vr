# Les défis de fin de niveau

Chaque niveau se termine par un **mini-jeu** : on joue, et chaque tir répond à une question de géométrie.
Il faut **6 / 6 (100 %)** pour débloquer le niveau suivant. Les questions sont tirées au hasard dans une banque de 84 questions : 2 faciles, 2 moyennes et 2 difficiles.

![Le mini-jeu Carrousel, au niveau 3](images/jeu-carrousel.jpg)

## Déroulement d'une partie

1. **Intro** : le nom du mini-jeu, sa règle et la façon de jouer (doigt, souris ou laser). Bouton **JOUER**. Le socle reste vide : la première figure n'arrive qu'avec la première question.
2. **3, 2, 1, GO !**
3. **6 questions** tirées au hasard, de la plus facile à la plus difficile. La figure de la question tourne sur le socle ; les 4 réponses sont des bulles qui bougent selon le mini-jeu.
4. On **tire** sur une bulle (elle répond dès qu'on appuie, même si elle bouge) : un projectile doré part du joueur. Bonne réponse : la bulle explose en étincelles, les points s'envolent, la figure fait deux tours. Mauvaise : la bulle devient rouge et tremble, la bonne s'allume en vert. Une explication s'affiche dans les deux cas. Après la première erreur d'un défi, le jeu prévient que les 100 % ne sont plus possibles et propose **« Recommencer le défi »**.
5. **Résultat** : étoiles, points, record. À 100 % : « Mission réussie », confettis, niveau suivant débloqué. Sinon : « Mission à refaire », les questions ratées avec leur bonne réponse, et trois boutons : « Relancer le défi », « Revoir la leçon » (ouvre la figure ratée, avec un bouton « Relancer le défi ») et « Retour au niveau ».

## Les 4 mini-jeux

| Niveau | Mini-jeu | Comment bougent les bulles |
|---|---|---|
| 1 | **TIR FORAIN** | Les cibles glissent sur deux rails, dans des sens opposés. |
| 2 | **PLUIE DE BULLES** | Les bulles tombent dans 4 couloirs et repartent d'en haut si on les rate. |
| 3 | **CARROUSEL** | Les bulles tournent en manège autour d'un anneau lumineux. |
| 4 | **PLUIE DE MÉTÉORES** | Les météores arrivent du fond par rangées de deux, passent près du joueur puis repartent. Si le bon météore passe sans être détruit, le bonus vitesse perd 6 secondes et le cadre clignote en rouge. |

Les bulles vont plus vite pour les questions **difficiles** (×1,35) que pour les faciles (×0,75), et encore un peu plus vite au profil **intermédiaire** (×1,25). Le réglage « Vitesse des cibles » multiplie encore par 0,7 (lente) ou 1,3 (rapide). Elles s'arrêtent dès qu'on a tiré, pour qu'on voie bien la réponse.

## Points et récompenses

| Élément | Règle |
|---|---|
| Bonne réponse | **100 points** |
| Bonus vitesse | Jusqu'à **+50 points** : la barre dorée se vide en 30 secondes. Après, on peut toujours répondre, sans bonus |
| Combo | Dès 2 bonnes réponses de suite : **+25 points** par réponse de la série, jusqu'à +100 |
| Étoiles | 3 : tout juste et rapide (bonus vitesse moyen d'au moins 25) · 2 : tout juste · 1 : au moins la moitié |
| Record | Meilleur total de points, gardé pour chaque niveau et chaque profil |
| Progression | Enregistrée sur l'appareil, séparément pour débutant et intermédiaire. « Effacer ma progression » (2 touchers) remet tout à zéro |

Sur ordinateur, les touches **1 à 4** tirent sur une bulle (son numéro est dans une pastille dorée, en haut à gauche de la bulle) et **Entrée** passe à la suite.

## Aide, pause et entraînement

| Fonction | Règle |
|---|---|
| **Indice** | Une fois par question : deux mauvaises bulles s'éteignent (on ne peut plus les choisir). La bonne réponse rapporte alors 50 points de moins. Touche **H** sur ordinateur |
| **Pause** | Bouton PAUSE en haut à gauche, touche **Échap** ou bouton retour du téléphone. Les bulles et la question sont cachées et le chrono est arrêté. Menu : Reprendre, Recommencer (nouveau tirage), Quitter. Le défi se met aussi en pause si le téléphone passe en arrière-plan ou si on enlève le casque |
| **Écouter** | Bouton en haut à droite : la question et les réponses sont lues à voix haute (téléphone Android) |
| **Entraînement** | Sur la page du niveau : le même mini-jeu, 6 questions au hasard. Rien n'est enregistré (ni progression, ni record, ni étoiles) |

## Trophées

| Trophée | Comment le gagner |
|---|---|
| Premier défi | Réussir un défi à 100 % |
| 3 étoiles | Gagner 3 étoiles à un défi |
| Sans indice | Réussir un défi sans utiliser d'indice |
| 1000 points | Marquer 1000 points en un seul défi |
| Explorateur | Étudier un thème dans chacun des 4 niveaux |
| Sportif | Faire 5 entraînements |
| Plieur | Déplier le patron d'un solide |
| Champion | Réussir les 4 défis d'un profil |

La page **Mes trophées** montre aussi les étoiles de chaque niveau pour les deux profils. Les trophées restent même si on efface la progression.

## Les questions

Une partie ne contient jamais deux questions « jumelles » (qui commencent par les mêmes 5 mots).

Les 84 questions (48 débutant, 36 intermédiaire) sont dans `Assets/GeoLab/Resources/GeoLab/questions.json`. Chaque défi en tire 6 au hasard : voir **[la banque de questions](QUESTIONS.md)** pour la liste complète et la façon de les modifier.
