# Journal des versions

## Version 1.6, 24 décembre 2026

Corrections issues d'un deuxième test de jeu complet (32 points), avec une mise en page revue écran par écran.

**Jeu**
- Les bulles réagissent **dès qu'on appuie** dessus, même si elles bougent (avant, le clic était perdu si la bulle avait glissé sous le doigt)
- Après la première erreur, un bouton **« Recommencer le défi »** apparaît sous le message (plus besoin de chercher la pause) ; « Défi perdu » n'est plus écrit deux fois
- Au plus **une question jumelle** par partie (« Combien de côtés a ce polygone ? » une seule fois)
- **Pluie de météores** : laisser passer le bon météore fait baisser le bonus vitesse (−6 s), l'écran clignote en rouge
- Sur ordinateur, les **touches 1 à 4** sont dans de grandes pastilles dorées ; les réponses longues restent lisibles
- Indice : « deux mauvaises bulles sont éteintes » ; toucher une bulle éteinte fait un petit son, sans rien compter
- L'intro du mini-jeu ne dévoile plus la figure de la première question
- Le **résultat** rappelle les questions ratées avec leur bonne réponse

**Figures**
- Les lettres A, B, C… sont écartées **vers l'extérieur** de la figure (elles ne cachent plus les sommets) ; (d1) et (d2) sont après les flèches
- Le **socle monte jusque sous la figure** : elle est posée dessus ; colonne opaque, sans points blancs
- Droites plus épaisses ; triangle équilatéral, pentagone et prisme **pointe en haut** ; symétries avec **A', B', C'**
- En défi, les figures sont un peu plus petites et ne touchent plus les bulles ; faces moins brillantes

**Leçons**
- Titres longs sur une seule ligne ; mise en page resserrée, boutons de même taille sur une grille
- Sur la dernière figure : **« Thème suivant »**, puis **« Faire le défi »** après le dernier thème
- Leçon ouverte après un défi raté : **« Relancer le défi »** à côté du retour
- Bouton grisé vraiment gris ; l'encadré explique comment replier le patron ; « Grand texte » agrandit aussi l'encadré

**Menus**
- Les consignes s'adaptent à l'appareil : « Touche » (téléphone), « Clique » (ordinateur), « Appuie » (casque)
- Connexion de démonstration expliquée (« pas besoin de compte ») ; toucher un champ le rappelle
- Niveaux verrouillés en bouton sombre et opaque avec cadenas ; fonds sombres sous les textes et les pages
- Trophées : bon pluriel et **progression** (par exemple 1 / 5 entraînements) ; plus de « Record : 0 points »
- Tutoriel : « Passer / Précédent » et « Suivant » de même taille ; réglages sans grand vide ; messages en bas de l'écran
- Pages « Choisis un niveau » et « Choisis un thème » (débutant et intermédiaire, niveaux 1 à 4) : les deux colonnes occupent **la même bande** de l'écran (même haut, même bas, même milieu). À gauche, le bloc (titre, profil, boutons) est centré dans sa zone et ses parties sont séparées par des espaces égaux ; à droite, les niveaux et les thèmes (3 ou 2) sont répartis régulièrement. Un test « Vérifier la mise en page » le contrôle sur les 10 pages, avec une capture de chacune

**Tests** : téléphone 408 vérifications, casque simulé 407, ordinateur 72, aucun échec. Nouveaux contrôles : bulle touchée sans relâcher, bulle éteinte, recommencer, relancer depuis la leçon, thème suivant, figure posée sur le socle, variété des questions, météore manqué.

## Version 1.5, 24 décembre 2026

Corrections issues d'une partie complète jouée comme un testeur, écran par écran.

**Problèmes graves**
- Les figures du défi **ne donnent plus la réponse** : plus de mesures, de petits cubes ou de carreaux affichés pendant un défi, et chaque figure correspond aux nombres de l'énoncé (rectangle, cube, pavé, angles obtus et plat ajoutés)
- Les questions disent « ce polygone » au lieu de nommer la figure à reconnaître
- **Les lettres I, l et le tiret ne disparaissent plus** : la police Montserrat était une police « variable » dont la version par défaut est la plus fine ; elle est remplacée par une version normale
- « Quitter le défi » demande **confirmation** (deuxième toucher dans les 3 secondes) et n'est plus collé au bouton Indice

**Étude des figures**
- La figure revient droite à chaque changement ; « Replacer » remet aussi la rotation
- Les figures planes se balancent doucement au lieu de tourner (on les lit toujours de face) ; les grandes figures sont réduites pour ne plus passer derrière le panneau
- Pastilles de progression, « Précédente » grisé sur la première figure et « Suivante » sur la dernière
- Encadré « Comment faire » (débutant) ou « À retenir » (intermédiaire), et une phrase qui explique le patron quand il est déplié ; patrons plus grands

**Défi et résultat**
- Après la première erreur, le jeu dit que les 100 % ne sont plus possibles
- Bulles bien rondes sur téléphone, météores plus gros et lisibles, chiffres plus nets, bonus de vitesse sur 30 secondes
- Le coût de l'indice est rappelé ; le bouton reste en place, grisé « Indice utilisé »
- Réglages du son et de la musique dans la pause
- Défi raté : « Relancer le défi », « Revoir la leçon » (ouvre directement la figure ratée, montrée sur le socle) et « Retour au niveau » ; plus de « nouveau record » sur un défi raté

**Menus**
- Écran d'accueil adapté (toucher, clic ou gâchette), icône d'enveloppe pour l'e-mail, messages plus lisibles et plus longs
- Tutoriel en 4 étapes illustrées, avec « Précédent »
- Choix du profil expliqué ; profil affiché sur la page des niveaux ; cadenas sur les niveaux verrouillés ; « Changer de profil »
- Réglages : volume des sons et de la musique sur 4 niveaux, option **grand texte**, et « Effacer ma progression » avec confirmation
- Un dessin différent pour chaque trophée ; titre « NIVEAU 1 » bien espacé ; tutoiement partout

**Tests** : téléphone 390 vérifications, casque simulé 389, ordinateur 68, aucun échec. (Pas d'APK publié pour la 1.5 : ses corrections sont dans la 1.6.)

## Version 1.4, 23 décembre 2026

- **Banque de 84 questions** dans `Assets/GeoLab/Resources/GeoLab/questions.json` : à chaque défi, 2 questions faciles, 2 moyennes et 2 difficiles sont tirées au hasard, en évitant celles de la partie précédente
- **Questions propres au profil intermédiaire** (36), plus dures : calculs d'angles, périmètre du cercle, aires, volumes, conversions
- Un professeur peut **modifier les questions sans Unity** (voir [docs/QUESTIONS.md](docs/QUESTIONS.md))
- **Indice** pendant le défi : deux mauvaises réponses disparaissent, contre 50 points
- **Pause** pendant le défi (bouton, touche Échap ou retour du téléphone, et automatique si le téléphone passe en arrière-plan)
- **Mode entraînement** : rejouer le mini-jeu d'un niveau avec des questions au hasard, sans rien enregistrer
- **Mes trophées** : étoiles de chaque niveau pour les deux profils, et 8 trophées à gagner
- **Tutoriel** en 3 étapes au premier lancement (et dans les réglages)
- **Réglages** : sons, musique, vitesse des cibles, vibrations, lecture à voix haute ; dans le casque, mode assis et « recentrer la vue »
- **Musique de fond** douce, fabriquée par le code
- **Vibrations** : manettes du casque et vibreur du téléphone
- **Lecture à voix haute** des leçons et des questions (voix du téléphone Android)
- **Patrons des solides** : le cube, le pavé, la pyramide et le prisme se déplient à plat puis se replient, en animation
- Test automatique étendu à toutes les nouveautés
- **Boutons uniformes** : une seule forme, une seule police et une taille de texte fixée par la hauteur. Deux niveaux seulement : *principal* (dégradé de la maquette) pour l'action principale de l'écran, *secondaire* (fond sombre, contour en dégradé) pour le reste. Les anciens boutons blancs, le bouton doré et les liens « RETOUR » / « QUITTER » ont disparu ; dans les réglages, OUI s'affiche en principal et NON en secondaire. Le test automatique vérifie que chaque bouton suit ce style

## Version 1.3, 23 décembre 2026

- **4 mini-jeux** pour les défis : tir forain, pluie de bulles, carrousel et pluie de météores
- Intro avec la règle du jeu, bouton JOUER et compte à rebours 3, 2, 1, GO
- Tir avec un **projectile** doré qui part du joueur ; bulles plus rapides pour les questions difficiles et au profil intermédiaire
- Écran plat (téléphone et ordinateur) : panneaux **collés à l'écran**, en grand, et cadrage 3D calculé selon la forme de l'écran
- Décor caché pendant l'étude et les défis (il se mêlait aux bulles)
- Polices refaites en atlas statique : plus de lettres qui disparaissent
- Projet passé au seul **Input System** (plus d'avertissement Android)
- « Effacer ma progression » : confirmation visible pendant 5 secondes
- Réponses plus courtes pour tenir dans les bulles
- **Test automatique** complet (téléphone, ordinateur, casque simulé) avec rapport et captures

## Version 1.2, 23 décembre 2026

- **Défi de fin de niveau**, sous forme de jeu : 6 questions par niveau (24 en tout), de la plus facile à la plus difficile
- Réponses en **bulles 3D** flottantes : on tire dessus au laser, on clique ou on les touche
- Points, **bonus de vitesse**, **combos**, étoiles, records, étincelles, confettis et sons
- **100 %** au défi débloque le niveau suivant ; sinon « Reprends le niveau » avec les notions à revoir
- Niveaux verrouillés et progression enregistrée sur l'appareil, pour chaque profil
- Touches 1 à 4 et Entrée pour jouer au clavier sur ordinateur
- Téléphone : module d'entrée plus fiable pour le toucher

## Version 1.1, 19 décembre 2026

- Version téléphone Android : « GeoLab Mobile », sans casque, au doigt
- Nouveau menu : **Tester en mode téléphone** et **Exporter l'APK téléphone Android**
- La figure tourne aussi au doigt ; la vitesse ne dépend plus de la taille de l'écran
- Sur téléphone, la vue tourne quand on glisse le doigt hors des panneaux

## Version 1.0, 19 décembre 2026

Première version, réalisée à partir de la maquette Figma.

- Les 9 écrans de la maquette, reproduits aux coordonnées de Figma
- Profils débutant et intermédiaire
- 4 niveaux, 10 thèmes, 35 figures en 3D construites par le code
- Panneau d'étude avec leçon et propriété « À retenir »
- Saisie des figures à la manette, rotation à la souris
- Salle 3D : sol quadrillé, formes flottantes, brouillard
- Mode ordinateur automatique sans casque
- Menu GeoLab dans Unity : réglages Quest, scène, export de l'APK
- Textes de la maquette traduits en français et corrigés
