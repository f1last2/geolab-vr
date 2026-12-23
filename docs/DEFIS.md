# Les défis de fin de niveau

Chaque niveau se termine par un **mini-jeu** : on joue, et chaque tir répond à une question de géométrie.
Il faut **6 / 6 (100 %)** pour débloquer le niveau suivant.

![Le mini-jeu Carrousel, au niveau 3](images/jeu-carrousel.jpg)

## Déroulement d'une partie

1. **Intro** : le nom du mini-jeu, sa règle et la façon de jouer (doigt, souris ou laser). Bouton **JOUER**.
2. **3, 2, 1, GO !**
3. **6 questions**, de la plus facile à la plus difficile. La figure de la question tourne sur le socle ; les 4 réponses sont des bulles qui bougent selon le mini-jeu.
4. On **tire** sur une bulle : un projectile doré part du joueur. Bonne réponse : la bulle explose en étincelles, les points s'envolent, la figure fait deux tours. Mauvaise : la bulle devient rouge et tremble, la bonne s'allume en vert. Une explication s'affiche dans les deux cas.
5. **Résultat** : étoiles, points, record. À 100 % : « Mission réussie », confettis, niveau suivant débloqué. Sinon : « Mission à refaire », notions à revoir, bouton « Reprendre le niveau ».

## Les 4 mini-jeux

| Niveau | Mini-jeu | Comment bougent les bulles |
|---|---|---|
| 1 | **TIR FORAIN** | Les cibles glissent sur deux rails, dans des sens opposés. |
| 2 | **PLUIE DE BULLES** | Les bulles tombent dans 4 couloirs et repartent d'en haut si on les rate. |
| 3 | **CARROUSEL** | Les bulles tournent en manège autour d'un anneau lumineux. |
| 4 | **PLUIE DE MÉTÉORES** | Les météores arrivent du fond par rangées de deux, passent près du joueur puis repartent. |

Les bulles vont plus vite pour les questions **difficiles** (×1,35) que pour les faciles (×0,75), et encore un peu plus vite au profil **intermédiaire** (×1,25). Elles s'arrêtent dès qu'on a tiré, pour qu'on voie bien la réponse.

## Points et récompenses

| Élément | Règle |
|---|---|
| Bonne réponse | **100 points** |
| Bonus vitesse | Jusqu'à **+50 points** : la barre dorée se vide en 20 secondes. Après, on peut toujours répondre, sans bonus |
| Combo | Dès 2 bonnes réponses de suite : **+25 points** par réponse de la série, jusqu'à +100 |
| Étoiles | 3 : tout juste et rapide (bonus vitesse moyen d'au moins 25) · 2 : tout juste · 1 : au moins la moitié |
| Record | Meilleur total de points, gardé pour chaque niveau et chaque profil |
| Progression | Enregistrée sur l'appareil, séparément pour débutant et intermédiaire. « Effacer ma progression » (2 touchers) remet tout à zéro |

Sur ordinateur, les touches **1 à 4** tirent sur une bulle (son numéro est écrit dessus) et **Entrée** passe à la suite.

## Les questions

La bonne réponse est écrite en premier dans `GeoQuiz.cs` ; le jeu mélange les bulles à chaque partie.

### Niveau 1 : TIR FORAIN

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le triangle | Combien de côtés a ce polygone ? | **3** | 4 · 5 · 6 |
| 2 | Facile | La droite | Cette ligne passe par deux points et continue sans fin des deux côtés. Comment s'appelle-t-elle ? | **Une droite** | Un segment · Une demi-droite · Un cercle |
| 3 | Moyen | Les droites parallèles | Ces deux droites gardent toujours le même écart et ne se croisent jamais. Elles sont… | **parallèles** | sécantes · perpendiculaires · confondues |
| 4 | Moyen | L'hexagone | Combien de sommets a cet hexagone ? | **6** | 5 · 7 · 8 |
| 5 | Difficile | Les droites perpendiculaires | Deux droites perpendiculaires se croisent en formant un angle de combien de degrés ? | **90°** | 45° · 60° · 180° |
| 6 | Difficile | Le cercle | Le rayon de ce cercle mesure 3 cm. Combien mesure son diamètre ? | **6 cm** | 3 cm · 9 cm · 1,5 cm |

### Niveau 2 : PLUIE DE BULLES

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le cube | Combien de faces a ce cube ? | **6** | 4 · 8 · 12 |
| 2 | Facile | La sphère | Quel solide a la forme d'un ballon ? | **La sphère** | Le cube · Le pavé droit · Le cône |
| 3 | Moyen | Le losange | Quelle phrase est vraie pour un losange ? | **4 côtés de même longueur** | 3 côtés seulement · Aucun côté parallèle · 4 côtés tous différents |
| 4 | Moyen | Le trapèze | Qu'a toujours un trapèze ? | **Deux côtés parallèles** | 4 angles droits · 4 côtés de même longueur · 5 côtés |
| 5 | Difficile | Le périmètre | Ce rectangle mesure 4 cm sur 2 cm. Quel est son périmètre ? | **12 cm** | 8 cm · 6 cm · 16 cm |
| 6 | Difficile | Le pavé droit | Combien d'arêtes a ce pavé droit ? | **12** | 6 · 8 · 10 |

### Niveau 3 : CARROUSEL

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le cône | Quel solide ressemble à un cornet de glace ? | **Le cône** | Le cylindre · La pyramide · Le prisme |
| 2 | Facile | Le cylindre | Combien de bases a ce cylindre ? | **2** | 1 · 0 · 3 |
| 3 | Moyen | L'angle | Cet angle mesure 60°. Comment est-il ? | **Aigu (moins de 90°)** | Droit (90°) · Obtus (plus de 90°) · Plat (180°) |
| 4 | Moyen | L'aire du rectangle | Ce rectangle est couvert de 4 × 3 carreaux de 1 cm de côté. Quelle est son aire ? | **12 cm²** | 12 cm · 14 cm² · 7 cm² |
| 5 | Difficile | La pyramide | Combien de faces a cette pyramide à base carrée ? | **5** | 4 · 6 · 8 |
| 6 | Difficile | L'aire du triangle | Un triangle a une base de 6 cm et une hauteur de 4 cm. Quelle est son aire ? | **12 cm²** | 24 cm² · 10 cm² · 20 cm² |

### Niveau 4 : PLUIE DE MÉTÉORES

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | La symétrie axiale | Dans une symétrie axiale, la figure se reflète comme… | **dans un miroir** | en tournant · en grandissant · en rétrécissant |
| 2 | Facile | Les axes du carré | Combien d'axes de symétrie a un carré ? | **4** | 2 · 1 · 8 |
| 3 | Moyen | Le volume du cube | Ce cube est fait de 3 × 3 × 3 petits cubes de 1 cm³. Quel est son volume ? | **27 cm³** | 9 cm³ · 18 cm³ · 27 cm² |
| 4 | Moyen | Le volume du pavé | Ce pavé mesure 4 cm de long, 2 cm de large et 2 cm de haut. Quel est son volume ? | **16 cm³** | 8 cm³ · 32 cm³ · 10 cm³ |
| 5 | Difficile | La symétrie centrale | Le point A est à 3 cm du centre O. Son image A' par la symétrie de centre O est à quelle distance de A ? | **6 cm** | 3 cm · 1,5 cm · 9 cm |
| 6 | Difficile | Le volume du cylindre | Un cylindre a un rayon de 2 cm et une hauteur de 5 cm. Quel est son volume ? (prends π = 3,14) | **62,8 cm³** | 31,4 cm³ · 20 cm³ · 125,6 cm³ |
