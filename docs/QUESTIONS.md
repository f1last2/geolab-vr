# La banque de questions

Les questions des défis sont dans un seul fichier texte : **`Assets/GeoLab/Resources/GeoLab/questions.json`**. Un professeur peut les modifier avec n'importe quel éditeur de texte (Bloc-notes, VS Code…), sans toucher au code.

## Comment le jeu s'en sert

- À chaque défi, le jeu tire **6 questions** du niveau : **2 faciles, 2 moyennes, 2 difficiles**, dans cet ordre.
- Il évite les questions de la partie précédente, et deux questions sur la même figure.
- Les 4 réponses sont mélangées dans les bulles à chaque question.
- Le profil **intermédiaire** a ses propres questions, plus dures. S'il n'en a aucune pour un niveau, il reprend celles du débutant.
- L'**entraînement** tire 6 questions au hasard du niveau, de la plus facile à la plus difficile.

Il faut au moins **2 questions de chaque difficulté** par niveau et par profil. Avec 4 par difficulté (débutant), deux parties de suite n'ont aucune question en commun.

## Une question

```json
{
 "level": 2,
 "profile": "debutant",
 "difficulty": 3,
 "figure": "losange",
 "notion": "Le losange",
 "text": "Chaque côté de ce losange mesure 5 cm. Quel est son périmètre ?",
 "answers": ["20 cm", "10 cm", "25 cm", "15 cm"],
 "explanation": "4 côtés de 5 cm : 4 × 5 = 20 cm."
}
```

| Champ | Ce qu'il faut écrire |
|---|---|
| `level` | Niveau : 1 à 4 |
| `profile` | `debutant` ou `intermediaire` |
| `difficulty` | 1 facile, 2 moyen, 3 difficile |
| `figure` | La figure 3D montrée sur le socle (liste ci-dessous) |
| `notion` | Ce qu'il faut revoir en cas d'erreur ; affiché à la fin du défi |
| `text` | L'énoncé |
| `answers` | 4 réponses, **la bonne en premier**, 26 caractères au plus (elles doivent tenir dans une bulle) |
| `explanation` | Montrée après la réponse, juste ou fausse |

Figures possibles : `segment`, `droite`, `demidroite`, `paralleles`, `perpendiculaires`, `secantes`, `triangle`, `carre`, `rectangle`, `pentagone`, `hexagone`, `cercle`, `equilateral`, `trianglerectangle`, `losange`, `parallelogramme`, `trapeze`, `perimetre`, `cercle_mesures`, `cube`, `pave`, `sphere`, `pyramide`, `prisme`, `cylindre`, `cone`, `aire_rectangle`, `aire_triangle`, `angle`, `angle_obtus`, `angle_plat`, `volume_cube`, `volume_pave`, `volume_cylindre`, `sym_axiale`, `sym_centrale`, `axes_carre`.

Pendant un défi, la figure du socle n'affiche jamais de mesure (cm, degrés, carreaux, petits cubes) : c'est l'énoncé qui donne les nombres. Les noms des sommets (A, B, C…) restent visibles.

Après une modification, lancer **GeoLab > Tests > Test automatique complet** : sa première vérification contrôle tout le fichier (4 réponses différentes, longueur, difficultés, figures qui existent) et liste les erreurs dans `Logs/AutoTest/rapport.txt`. Si le fichier est illisible, le jeu utilise des questions de secours.

## Les 84 questions

### Niveau 1 (TIR FORAIN), débutant : 12 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le triangle | Combien de côtés a ce polygone ? | **3** | 4 · 5 · 6 |
| Facile | La droite | Cette ligne passe par deux points et continue sans fin des deux côtés. Comment s'appelle-t-elle ? | **Une droite** | Un segment · Une demi-droite · Un cercle |
| Facile | Le carré | Combien d'angles droits a un carré ? | **4** | 2 · 0 · 3 |
| Facile | Le segment | Une ligne qui relie deux points et s'arrête à chaque bout s'appelle… | **Un segment** | Une droite · Une demi-droite · Un cercle |
| Moyen | Les droites parallèles | Ces deux droites gardent toujours le même écart et ne se croisent jamais. Elles sont… | **parallèles** | sécantes · perpendiculaires · confondues |
| Moyen | L'hexagone | Combien de sommets a ce polygone ? | **6** | 5 · 7 · 8 |
| Moyen | Le pentagone | Combien de côtés a ce polygone ? | **5** | 6 · 4 · 8 |
| Moyen | Les droites sécantes | Deux droites qui se croisent en un seul point sont… | **sécantes** | parallèles · confondues · égales |
| Difficile | Les droites perpendiculaires | Deux droites perpendiculaires se croisent en formant un angle de combien de degrés ? | **90°** | 45° · 60° · 180° |
| Difficile | Le cercle | Le rayon de ce cercle mesure 3 cm. Combien mesure son diamètre ? | **6 cm** | 3 cm · 9 cm · 1,5 cm |
| Difficile | Le triangle équilatéral | Les 3 côtés de ce triangle équilatéral mesurent 4 cm. Quelle est la longueur de son tour ? | **12 cm** | 8 cm · 16 cm · 7 cm |
| Difficile | L'hexagone | Ce polygone a 6 côtés de 2 cm chacun. Quelle est la longueur de son tour ? | **12 cm** | 6 cm · 8 cm · 10 cm |

### Niveau 1 (TIR FORAIN), intermédiaire : 9 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le triangle | Combien vaut la somme des angles d'un triangle ? | **180°** | 360° · 90° · 270° |
| Facile | Le segment | Comment note-t-on le segment d'extrémités A et B ? | **[AB]** | (AB) · [AB) · AB |
| Facile | La droite | Par deux points différents, combien de droites peut-on tracer ? | **Une seule** | Deux · Une infinité · Aucune |
| Moyen | Le triangle | Un triangle a deux angles de 50° et 60°. Combien mesure le troisième ? | **70°** | 80° · 90° · 110° |
| Moyen | Le pentagone | Combien vaut la somme des angles d'un pentagone ? | **540°** | 360° · 720° · 450° |
| Moyen | Le triangle équilatéral | Combien mesure chaque angle d'un triangle équilatéral ? | **60°** | 90° · 45° · 120° |
| Difficile | Le triangle rectangle | Un triangle rectangle a un angle de 35°. Combien mesure son troisième angle ? | **55°** | 65° · 145° · 45° |
| Difficile | L'hexagone | Combien mesure chaque angle d'un hexagone régulier ? | **120°** | 60° · 108° · 135° |
| Difficile | Le cercle | Un cercle a un rayon de 4 cm. Combien mesure son périmètre ? (π ≈ 3,14) | **25,12 cm** | 12,56 cm · 50,24 cm · 8 cm |

### Niveau 2 (PLUIE DE BULLES), débutant : 12 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le cube | Combien de faces a ce cube ? | **6** | 4 · 8 · 12 |
| Facile | La sphère | Quel solide a la forme d'un ballon ? | **La sphère** | Le cube · Le pavé droit · Le cône |
| Facile | Le pavé droit | Quel solide ressemble à une boîte à chaussures ? | **Le pavé droit** | La sphère · Le cône · Le cylindre |
| Facile | Rayon et diamètre | Le trait qui traverse le cercle en passant par son centre s'appelle… | **Le diamètre** | Le rayon · Le centre · Le côté |
| Moyen | Le losange | Quelle phrase est vraie pour un losange ? | **4 côtés de même longueur** | 3 côtés seulement · Aucun côté parallèle · 4 côtés tous différents |
| Moyen | Le trapèze | Qu'a toujours un trapèze ? | **Deux côtés parallèles** | 4 angles droits · 4 côtés de même longueur · 5 côtés |
| Moyen | Le parallélogramme | Dans un parallélogramme, les côtés opposés sont… | **parallèles** | perpendiculaires · sécants · tous différents |
| Moyen | Le cube | Combien de sommets a ce cube ? | **8** | 6 · 12 · 4 |
| Difficile | Le périmètre | Ce rectangle mesure 4 cm sur 2 cm. Quel est son périmètre ? | **12 cm** | 8 cm · 6 cm · 16 cm |
| Difficile | Le pavé droit | Combien d'arêtes a ce pavé droit ? | **12** | 6 · 8 · 10 |
| Difficile | Rayon et diamètre | Le diamètre de ce cercle mesure 10 cm. Combien mesure son rayon ? | **5 cm** | 10 cm · 20 cm · 3 cm |
| Difficile | Le losange | Chaque côté de ce losange mesure 5 cm. Quel est son périmètre ? | **20 cm** | 10 cm · 25 cm · 15 cm |

### Niveau 2 (PLUIE DE BULLES), intermédiaire : 9 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le cube | Combien d'arêtes a un cube ? | **12** | 8 · 6 · 10 |
| Facile | Le losange | Comment se coupent les diagonales d'un losange ? | **À angle droit** | Jamais · À 60° · En 3 points |
| Facile | La sphère | Tous les points d'une sphère sont à la même distance… | **du centre** | du sol · d'un sommet · d'une arête |
| Moyen | Le périmètre | Un rectangle a un périmètre de 20 cm et une longueur de 6 cm. Quelle est sa largeur ? | **4 cm** | 14 cm · 8 cm · 2 cm |
| Moyen | Le trapèze | Un trapèze a des bases de 6 cm et 4 cm, et une hauteur de 3 cm. Quelle est son aire ? | **15 cm²** | 30 cm² · 13 cm² · 24 cm² |
| Moyen | Le parallélogramme | Comment se coupent les diagonales d'un parallélogramme ? | **En leur milieu** | À angle droit · Jamais · Aux sommets |
| Difficile | Rayon et diamètre | Un cercle a un diamètre de 10 cm. Quel est son périmètre ? (π ≈ 3,14) | **31,4 cm** | 62,8 cm · 15,7 cm · 78,5 cm |
| Difficile | Le pavé droit | Il faut couvrir de papier un pavé de 4 cm × 2 cm × 3 cm. Quelle surface de papier faut-il ? | **52 cm²** | 26 cm² · 24 cm² · 48 cm² |
| Difficile | Le cube | Un cube a une arête de 5 cm. Quelle est l'aire totale de ses 6 faces ? | **150 cm²** | 125 cm² · 25 cm² · 100 cm² |

### Niveau 3 (CARROUSEL), débutant : 12 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le cône | Quel solide ressemble à un cornet de glace ? | **Le cône** | Le cylindre · La pyramide · Le prisme |
| Facile | Le cylindre | Combien de bases a ce cylindre ? | **2** | 1 · 0 · 3 |
| Facile | L'angle | Avec quel outil mesure-t-on un angle ? | **Un rapporteur** | Une règle · Un compas · Une équerre |
| Facile | La pyramide | Les faces sur les côtés d'une pyramide ont la forme de… | **triangles** | carrés · cercles · rectangles |
| Moyen | L'angle | Cet angle mesure 60°. Comment est-il ? | **Aigu (moins de 90°)** | Droit (90°) · Obtus (plus de 90°) · Plat (180°) |
| Moyen | L'aire du rectangle | Ce rectangle est couvert de 4 × 3 carreaux de 1 cm de côté. Quelle est son aire ? | **12 cm²** | 12 cm · 14 cm² · 7 cm² |
| Moyen | Le prisme | Combien de faces a ce prisme à base triangulaire ? | **5** | 6 · 3 · 9 |
| Moyen | L'angle | Un angle de 120° est… | **Obtus (plus de 90°)** | Aigu (moins de 90°) · Droit (90°) · Plat (180°) |
| Difficile | La pyramide | Combien de faces a cette pyramide à base carrée ? | **5** | 4 · 6 · 8 |
| Difficile | L'aire du triangle | Un triangle a une base de 6 cm et une hauteur de 4 cm. Quelle est son aire ? | **12 cm²** | 24 cm² · 10 cm² · 20 cm² |
| Difficile | L'aire du rectangle | Un rectangle mesure 5 cm sur 2 cm. Quelle est son aire ? | **10 cm²** | 7 cm² · 14 cm² · 10 cm |
| Difficile | Le prisme | Combien d'arêtes a ce prisme à base triangulaire ? | **9** | 6 · 5 · 12 |

### Niveau 3 (CARROUSEL), intermédiaire : 9 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | Le cylindre | Quelle est la formule du volume d'un cylindre ? | **π × r² × h** | 2 × π × r · r × h · π × r × h |
| Facile | Le prisme | Combien de sommets a un prisme à base triangulaire ? | **6** | 5 · 9 · 3 |
| Facile | L'angle | Un angle de 180° est un angle… | **plat** | droit · aigu · obtus |
| Moyen | La pyramide | Combien d'arêtes a une pyramide à base carrée ? | **8** | 5 · 6 · 12 |
| Moyen | L'aire du triangle | Un triangle a une aire de 20 cm² et une base de 8 cm. Quelle est sa hauteur ? | **5 cm** | 2,5 cm · 12 cm · 160 cm |
| Moyen | Le cône | Comparé au cylindre de même base et de même hauteur, le volume d'un cône est… | **3 fois plus petit** | 2 fois plus petit · le même · 3 fois plus grand |
| Difficile | L'aire du rectangle | Un rectangle a une aire de 36 cm² et une largeur de 4 cm. Quelle est sa longueur ? | **9 cm** | 32 cm · 8 cm · 12 cm |
| Difficile | L'angle | Un triangle a deux angles de 45°. Comment est ce triangle ? | **Rectangle** | Équilatéral · Obtusangle · Impossible |
| Difficile | Le cône | Un cône a un rayon de 3 cm et une hauteur de 4 cm. Quel est son volume ? (π ≈ 3,14) | **37,68 cm³** | 113,04 cm³ · 12,56 cm³ · 36 cm³ |

### Niveau 4 (PLUIE DE MÉTÉORES), débutant : 12 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | La symétrie axiale | Dans une symétrie axiale, la figure se reflète comme… | **dans un miroir** | en tournant · en grandissant · en rétrécissant |
| Facile | Les axes du carré | Combien d'axes de symétrie a un carré ? | **4** | 2 · 1 · 8 |
| Facile | Le volume du cube | Le volume d'un solide mesure… | **la place qu'il occupe** | le tour d'une face · la longueur d'un côté · un angle |
| Facile | La symétrie centrale | Dans une symétrie centrale, la figure fait… | **un demi-tour** | un quart de tour · un tour complet · un saut |
| Moyen | Le volume du cube | Ce cube est fait de 3 × 3 × 3 petits cubes de 1 cm³. Quel est son volume ? | **27 cm³** | 9 cm³ · 18 cm³ · 27 cm² |
| Moyen | Le volume du pavé | Ce pavé mesure 4 cm de long, 2 cm de large et 2 cm de haut. Quel est son volume ? | **16 cm³** | 8 cm³ · 32 cm³ · 10 cm³ |
| Moyen | La symétrie axiale | Par une symétrie axiale, l'image d'une figure a… | **la même taille** | une taille double · une taille moitié · une autre forme |
| Moyen | Les axes de symétrie | Combien d'axes de symétrie a ce rectangle (qui n'est pas un carré) ? | **2** | 4 · 1 · 0 |
| Difficile | La symétrie centrale | Le point A est à 3 cm du centre O. Son image A' par la symétrie de centre O est à quelle distance de A ? | **6 cm** | 3 cm · 1,5 cm · 9 cm |
| Difficile | Le volume du cylindre | Un cylindre a un rayon de 2 cm et une hauteur de 5 cm. Quel est son volume ? (prends π = 3,14) | **62,8 cm³** | 31,4 cm³ · 20 cm³ · 125,6 cm³ |
| Difficile | Le volume du cube | Un cube a des arêtes de 2 cm. Quel est son volume ? | **8 cm³** | 6 cm³ · 4 cm³ · 12 cm³ |
| Difficile | Le volume du pavé | Un pavé mesure 5 cm × 3 cm × 2 cm. Quel est son volume ? | **30 cm³** | 10 cm³ · 15 cm³ · 31 cm³ |

### Niveau 4 (PLUIE DE MÉTÉORES), intermédiaire : 9 questions

| Difficulté | Figure | Question | Bonne réponse | Pièges |
|---|---|---|---|---|
| Facile | La symétrie axiale | Un point et son image par une symétrie axiale sont, par rapport à l'axe… | **à la même distance** | deux fois plus loin · deux fois moins loin · toujours collés |
| Facile | Le volume du cube | Dans quelle unité peut-on écrire un volume ? | **cm³** | cm² · cm · degrés |
| Facile | La symétrie centrale | Par la symétrie de centre O, quel point du segment [AA'] est O ? | **Le milieu** | L'extrémité A · Le tiers · Aucun |
| Moyen | Le volume du pavé | Un pavé a un volume de 24 cm³, une longueur de 4 cm et une largeur de 3 cm. Quelle est sa hauteur ? | **2 cm** | 8 cm · 17 cm · 6 cm |
| Moyen | Les axes de symétrie | Combien d'axes de symétrie a un triangle équilatéral ? | **3** | 1 · 6 · 0 |
| Moyen | Le volume du cube | Combien de cm³ y a-t-il dans 1 dm³ ? | **1 000** | 100 · 10 · 10 000 |
| Difficile | Le volume du cylindre | Un cylindre a un rayon de 3 cm et une hauteur de 10 cm. Quel est son volume ? (π ≈ 3,14) | **282,6 cm³** | 94,2 cm³ · 188,4 cm³ · 90 cm³ |
| Difficile | Le volume du cube | Le volume d'un cube est de 64 cm³. Combien mesure son arête ? | **4 cm** | 8 cm · 16 cm · 21,3 cm |
| Difficile | La symétrie centrale | A est à 2,5 cm de O. A' est l'image de A par la symétrie de centre O. Combien mesure AA' ? | **5 cm** | 2,5 cm · 1,25 cm · 7,5 cm |
