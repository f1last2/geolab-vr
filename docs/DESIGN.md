# Du Figma à Unity

## La maquette

La maquette Figma contient 9 écrans de 1512 × 982 pixels : démarrage, connexion, inscription, choix du profil, choix du niveau, puis un écran par niveau (1 à 4). Elle existe en deux séries, « débutant » et « intermédiaire », avec les mêmes écrans.

| Figma | Unity |
|:---:|:---:|
| ![Écran Niveau dans Figma](images/figma-niveau.jpg) | ![Écran Niveau dans Unity](images/unity-niveau.jpg) |

## Comment l'écran est reproduit

Les écrans ne sont pas des images : chaque élément est recréé par le code, aux **coordonnées exactes de Figma**. La fonction `GeoUI.Rect(x, y, largeur, hauteur)` reçoit le centre de l'élément mesuré depuis le coin en haut à gauche du cadre, comme dans Figma.

```csharp
// Bouton « NIVEAU 1 » : centre à (1154, 263), taille 454 × 98, comme dans Figma
GeoUI.GradientButton(page, "NIVEAU 1", 1154f, 263f, 454f, 98f, 34f, () => OpenLevel(1));
```

Le cadre de 1512 × 982 devient un panneau flottant de **2 m de large**, placé à **1,9 m** devant le joueur, à hauteur des yeux.

| Élément | Dans Figma | Dans Unity |
|---|---|---|
| Fond et lignes néon | Formes vectorielles | Image générée aux mêmes positions (`fond_menu.png`, `fond_splash.png`) |
| Logo « GEOLAB » | Texte en dégradé | Texte TextMesh Pro avec un dégradé sur tout le mot (`GradientText.cs`) |
| Boutons | Rectangles arrondis en dégradé | Image arrondie générée par le code, en dégradé |
| Traits vers les boutons | Lignes fines | Traits recréés avec leurs coudes (`GeoUI.Connector`) |
| Champs du formulaire | Contour, icône, texte | Contour arrondi, icône dessinée, texte |

## Couleurs relevées

| Usage | Couleur |
|---|---|
| Dégradé du logo | `#3FA9F5` → `#8E44C9` → `#FF0A8C` |
| Dégradé des boutons | `#EC169C` → `#8E3EBF` → `#0A5562` |
| Fond des écrans | `#000000` |
| Fond de la salle | `#03050D` |

## Polices

Les polices exactes de la maquette n'ont pas pu être lues sans compte Figma. Des polices libres proches ont été choisies :

| Usage | Police |
|---|---|
| Logo, titres « NIVEAU 1 » | Audiowide |
| Boutons, consignes, textes du démarrage | Orbitron |
| Formulaires, leçons | Montserrat |

## Ce qui a changé par rapport à la maquette

### Textes

| Maquette | Application |
|---|---|
| veillez choisir un niveau !!! | Veuillez choisir un niveau ! |
| INTERMEDIAURE | INTERMÉDIAIRE |
| USERNAME / PASSWORD | NOM D'UTILISATEUR / MOT DE PASSE |
| LOGIN / SIGN-UP | SE CONNECTER / S'INSCRIRE |
| CONFIRME PASSWORD | CONFIRMER LE MOT DE PASSE |
| Forgot password? | Mot de passe oublié ? |
| DITES NOUS VOTRE NIVEAU D'EVOLUTION | DITES-NOUS VOTRE NIVEAU |

Le texte de présentation du démarrage a été réécrit et corrigé.

### Ajouts

- **Démarrage** : un message « Appuie sur la gâchette pour commencer » ; l'écran passe aussi tout seul après 6 secondes.
- **Inscription** : un lien « J'ai déjà un compte » pour revenir en arrière.
- **Écran d'un niveau** : le profil choisi (débutant ou intermédiaire) est rappelé sous le titre.
- **Panneau d'étude et figures en 3D** : la maquette s'arrêtait au choix du thème.
- **Retours visuels et sonores** : les boutons grossissent sous le laser, et chaque action fait un petit son.

### Adaptations pour la réalité virtuelle

- **Textes agrandis** : certains textes de la maquette seraient trop petits à 2 m dans un casque.
- **Cadre en dégradé** autour du panneau, pour le détacher du fond sombre de la salle.
- **Salle 3D** autour du panneau : sol quadrillé et grandes formes géométriques qui flottent au loin.
