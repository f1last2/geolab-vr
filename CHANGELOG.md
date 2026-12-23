# Journal des versions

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
