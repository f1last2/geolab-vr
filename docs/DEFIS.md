# Les défis de fin de niveau

Chaque niveau se termine par un **défi** de 6 questions, de la plus facile à la plus difficile.
Les 4 réponses flottent en bulles à côté de la figure en 3D : on tire sur la bonne avec le laser, on clique ou on la touche du doigt.
Il faut **6 / 6 (100 %)** pour débloquer le niveau suivant. Les réponses changent de bulle à chaque partie.

![Le défi : question, score et bulles-réponses](images/defi-question.jpg)

## Règles du jeu

| Élément | Règle |
|---|---|
| Bonne réponse | **100 points**, la bulle éclate en étincelles, la figure fait deux tours |
| Bonus vitesse | Jusqu'à **+50 points** : la barre dorée se vide en 20 secondes. Après, on peut toujours répondre, sans bonus |
| Combo | Dès 2 bonnes réponses de suite : **+25 points** par réponse de la série, jusqu'à +100 |
| Mauvaise réponse | La bulle devient rouge et tremble, la bonne s'allume en vert, le combo repart à zéro |
| Étoiles | 3 : tout juste et rapide (bonus vitesse moyen d'au moins 25) · 2 : tout juste · 1 : au moins la moitié |
| Record | Meilleur total de points, gardé pour chaque niveau |
| Déblocage | 6 / 6 ouvre le niveau suivant ; sinon « Reprends le niveau » et la liste des notions à revoir |
| Progression | Enregistrée sur l'appareil, séparément pour le profil débutant et le profil intermédiaire |

| Combo en cours | Niveaux verrouillés |
|:---:|:---:|
| ![Score et combo](images/defi-combo.jpg) | ![Niveaux verrouillés](images/niveaux-verrouilles.jpg) |

Sur ordinateur, les touches **1 à 4** choisissent une bulle et **Entrée** passe à la suite.

## Les questions

La bonne réponse est toujours écrite en premier dans le code (`GeoQuiz.cs`) ; le jeu les mélange à l'affichage.

### Niveau 1

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le triangle | Combien de côtés a ce polygone ? | **3** | 4 · 5 · 6 |
| 2 | Facile | La droite | Cette ligne passe par deux points et continue sans fin des deux côtés. Comment s'appelle-t-elle ? | **Une droite** | Un segment · Une demi-droite · Un cercle |
| 3 | Moyen | Les droites parallèles | Ces deux droites gardent toujours le même écart et ne se croisent jamais. Elles sont… | **parallèles** | sécantes · perpendiculaires · confondues |
| 4 | Moyen | L'hexagone | Combien de sommets a cet hexagone ? | **6** | 5 · 7 · 8 |
| 5 | Difficile | Les droites perpendiculaires | Deux droites perpendiculaires se croisent en formant un angle de combien de degrés ? | **90°** | 45° · 60° · 180° |
| 6 | Difficile | Le cercle | Le rayon de ce cercle mesure 3 cm. Combien mesure son diamètre ? | **6 cm** | 3 cm · 9 cm · 1,5 cm |

### Niveau 2

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le cube | Combien de faces a ce cube ? | **6** | 4 · 8 · 12 |
| 2 | Facile | La sphère | Quel solide a la forme d'un ballon ? | **La sphère** | Le cube · Le pavé droit · Le cône |
| 3 | Moyen | Le losange | Quelle phrase est vraie pour un losange ? | **Ses 4 côtés ont la même longueur** | Il a 3 côtés · Il n'a aucun côté parallèle · Ses côtés ont tous des longueurs différentes |
| 4 | Moyen | Le trapèze | Qu'a toujours un trapèze ? | **Deux côtés parallèles** | 4 angles droits · 4 côtés de même longueur · 5 côtés |
| 5 | Difficile | Le périmètre | Ce rectangle mesure 4 cm sur 2 cm. Quel est son périmètre ? | **12 cm** | 8 cm · 6 cm · 16 cm |
| 6 | Difficile | Le pavé droit | Combien d'arêtes a ce pavé droit ? | **12** | 6 · 8 · 10 |

### Niveau 3

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | Le cône | Quel solide ressemble à un cornet de glace ? | **Le cône** | Le cylindre · La pyramide · Le prisme |
| 2 | Facile | Le cylindre | Combien de bases a ce cylindre ? | **2** | 1 · 0 · 3 |
| 3 | Moyen | L'angle | Cet angle mesure 60°. Comment est-il ? | **Aigu : plus petit qu'un angle droit** | Droit : il mesure 90° · Obtus : plus grand qu'un angle droit · Plat : il mesure 180° |
| 4 | Moyen | L'aire du rectangle | Ce rectangle est couvert de 4 × 3 carreaux de 1 cm de côté. Quelle est son aire ? | **12 cm²** | 12 cm · 14 cm² · 7 cm² |
| 5 | Difficile | La pyramide | Combien de faces a cette pyramide à base carrée ? | **5** | 4 · 6 · 8 |
| 6 | Difficile | L'aire du triangle | Un triangle a une base de 6 cm et une hauteur de 4 cm. Quelle est son aire ? | **12 cm²** | 24 cm² · 10 cm² · 20 cm² |

### Niveau 4

| # | Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|---|
| 1 | Facile | La symétrie axiale | Dans une symétrie axiale, la figure se reflète comme… | **dans un miroir** | en tournant d'un quart de tour · en devenant plus grande · en devenant plus petite |
| 2 | Facile | Les axes du carré | Combien d'axes de symétrie a un carré ? | **4** | 2 · 1 · 8 |
| 3 | Moyen | Le volume du cube | Ce cube est fait de 3 × 3 × 3 petits cubes de 1 cm³. Quel est son volume ? | **27 cm³** | 9 cm³ · 18 cm³ · 27 cm² |
| 4 | Moyen | Le volume du pavé | Ce pavé mesure 4 cm de long, 2 cm de large et 2 cm de haut. Quel est son volume ? | **16 cm³** | 8 cm³ · 32 cm³ · 10 cm³ |
| 5 | Difficile | La symétrie centrale | Le point A est à 3 cm du centre O. Son image A' par la symétrie de centre O est à quelle distance de A ? | **6 cm** | 3 cm · 1,5 cm · 9 cm |
| 6 | Difficile | Le volume du cylindre | Un cylindre a un rayon de 2 cm et une hauteur de 5 cm. Quel est son volume ? (prends π = 3,14) | **62,8 cm³** | 31,4 cm³ · 20 cm³ · 125,6 cm³ |
