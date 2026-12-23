using System.Collections.Generic;
using UnityEngine;

namespace GeoLab
{
    /// <summary>Une question d'exercice : une figure en 3D, un énoncé et 4 réponses.</summary>
    public class Question
    {
        /// <summary>1 = facile, 2 = moyen, 3 = difficile.</summary>
        public int Difficulty;
        /// <summary>Figure affichée sur le socle (nom utilisé par ShapeFactory).</summary>
        public string FigureId;
        /// <summary>Notion à revoir en cas d'erreur, par exemple « Le cercle ».</summary>
        public string Notion;
        public string Text;
        /// <summary>La première réponse est la bonne ; l'ordre est mélangé à l'affichage.</summary>
        public string[] Answers;
        /// <summary>Explication montrée après la réponse.</summary>
        public string Explanation;

        public Question(int difficulty, string figureId, string notion, string text, string[] answers, string explanation)
        {
            Difficulty = difficulty;
            FigureId = figureId;
            Notion = notion;
            Text = text;
            Answers = answers;
            Explanation = explanation;
        }
    }

    /// <summary>Le mini-jeu d'un niveau : sa façon de faire bouger les bulles-réponses.</summary>
    public enum GameKind { Forain, Pluie, Carrousel, Meteores }

    public class MiniGame
    {
        public GameKind Kind;
        public string Name, Rule;
        public Color Glow;
    }

    /// <summary>
    /// Les défis de fin de niveau : 6 questions par niveau, de la plus facile à la plus difficile.
    /// Il faut 100 % de bonnes réponses pour débloquer le niveau suivant.
    /// </summary>
    public static class GeoQuiz
    {
        public static readonly Dictionary<int, Question[]> Levels = new Dictionary<int, Question[]>
        {
            [1] = new[]
            {
                new Question(1, "triangle", "Le triangle",
                    "Combien de côtés a ce polygone ?",
                    new[] { "3", "4", "5", "6" },
                    "C'est un triangle : 3 côtés et 3 sommets."),
                new Question(1, "droite", "La droite",
                    "Cette ligne passe par deux points et continue sans fin des deux côtés. Comment s'appelle-t-elle ?",
                    new[] { "Une droite", "Un segment", "Une demi-droite", "Un cercle" },
                    "Une droite n'a ni début ni fin. Le segment, lui, s'arrête à ses deux extrémités."),
                new Question(2, "paralleles", "Les droites parallèles",
                    "Ces deux droites gardent toujours le même écart et ne se croisent jamais. Elles sont…",
                    new[] { "parallèles", "sécantes", "perpendiculaires", "confondues" },
                    "Deux droites qui ne se croisent jamais sont parallèles."),
                new Question(2, "hexagone", "L'hexagone",
                    "Combien de sommets a cet hexagone ?",
                    new[] { "6", "5", "7", "8" },
                    "Un hexagone a 6 côtés, donc aussi 6 sommets."),
                new Question(3, "perpendiculaires", "Les droites perpendiculaires",
                    "Deux droites perpendiculaires se croisent en formant un angle de combien de degrés ?",
                    new[] { "90°", "45°", "60°", "180°" },
                    "Elles forment un angle droit, qui mesure 90°."),
                new Question(3, "cercle", "Le cercle",
                    "Le rayon de ce cercle mesure 3 cm. Combien mesure son diamètre ?",
                    new[] { "6 cm", "3 cm", "9 cm", "1,5 cm" },
                    "Le diamètre vaut 2 rayons : 2 × 3 = 6 cm."),
            },
            [2] = new[]
            {
                new Question(1, "cube", "Le cube",
                    "Combien de faces a ce cube ?",
                    new[] { "6", "4", "8", "12" },
                    "Comme un dé, le cube a 6 faces carrées."),
                new Question(1, "sphere", "La sphère",
                    "Quel solide a la forme d'un ballon ?",
                    new[] { "La sphère", "Le cube", "Le pavé droit", "Le cône" },
                    "La sphère est une boule parfaitement ronde."),
                new Question(2, "losange", "Le losange",
                    "Quelle phrase est vraie pour un losange ?",
                    new[] { "4 côtés de même longueur", "3 côtés seulement", "Aucun côté parallèle", "4 côtés tous différents" },
                    "Un losange a 4 côtés de même longueur."),
                new Question(2, "trapeze", "Le trapèze",
                    "Qu'a toujours un trapèze ?",
                    new[] { "Deux côtés parallèles", "4 angles droits", "4 côtés de même longueur", "5 côtés" },
                    "Les deux côtés parallèles du trapèze s'appellent les bases."),
                new Question(3, "perimetre", "Le périmètre",
                    "Ce rectangle mesure 4 cm sur 2 cm. Quel est son périmètre ?",
                    new[] { "12 cm", "8 cm", "6 cm", "16 cm" },
                    "On fait le tour : 4 + 2 + 4 + 2 = 12 cm. (8 serait l'aire, en cm².)"),
                new Question(3, "pave", "Le pavé droit",
                    "Combien d'arêtes a ce pavé droit ?",
                    new[] { "12", "6", "8", "10" },
                    "Un pavé droit a 6 faces, 12 arêtes et 8 sommets, comme le cube."),
            },
            [3] = new[]
            {
                new Question(1, "cone", "Le cône",
                    "Quel solide ressemble à un cornet de glace ?",
                    new[] { "Le cône", "Le cylindre", "La pyramide", "Le prisme" },
                    "Le cône a une base en forme de disque et une pointe."),
                new Question(1, "cylindre", "Le cylindre",
                    "Combien de bases a ce cylindre ?",
                    new[] { "2", "1", "0", "3" },
                    "Un cylindre a deux disques identiques pour bases, comme une canette."),
                new Question(2, "angle", "L'angle",
                    "Cet angle mesure 60°. Comment est-il ?",
                    new[] { "Aigu (moins de 90°)", "Droit (90°)", "Obtus (plus de 90°)", "Plat (180°)" },
                    "60° est plus petit que 90° : c'est un angle aigu."),
                new Question(2, "aire_rectangle", "L'aire du rectangle",
                    "Ce rectangle est couvert de 4 × 3 carreaux de 1 cm de côté. Quelle est son aire ?",
                    new[] { "12 cm²", "12 cm", "14 cm²", "7 cm²" },
                    "Aire = 4 × 3 = 12 cm². Une aire s'écrit en cm², pas en cm."),
                new Question(3, "pyramide", "La pyramide",
                    "Combien de faces a cette pyramide à base carrée ?",
                    new[] { "5", "4", "6", "8" },
                    "1 base carrée + 4 faces triangulaires = 5 faces."),
                new Question(3, "aire_triangle", "L'aire du triangle",
                    "Un triangle a une base de 6 cm et une hauteur de 4 cm. Quelle est son aire ?",
                    new[] { "12 cm²", "24 cm²", "10 cm²", "20 cm²" },
                    "Aire = base × hauteur ÷ 2 = 6 × 4 ÷ 2 = 12 cm²."),
            },
            [4] = new[]
            {
                new Question(1, "sym_axiale", "La symétrie axiale",
                    "Dans une symétrie axiale, la figure se reflète comme…",
                    new[] { "dans un miroir", "en tournant", "en grandissant", "en rétrécissant" },
                    "L'axe joue le rôle d'un miroir : l'image a la même forme et la même taille."),
                new Question(1, "axes_carre", "Les axes du carré",
                    "Combien d'axes de symétrie a un carré ?",
                    new[] { "4", "2", "1", "8" },
                    "2 médianes et 2 diagonales : 4 axes."),
                new Question(2, "volume_cube", "Le volume du cube",
                    "Ce cube est fait de 3 × 3 × 3 petits cubes de 1 cm³. Quel est son volume ?",
                    new[] { "27 cm³", "9 cm³", "18 cm³", "27 cm²" },
                    "V = 3 × 3 × 3 = 27 cm³. Un volume s'écrit en cm³."),
                new Question(2, "volume_pave", "Le volume du pavé",
                    "Ce pavé mesure 4 cm de long, 2 cm de large et 2 cm de haut. Quel est son volume ?",
                    new[] { "16 cm³", "8 cm³", "32 cm³", "10 cm³" },
                    "V = L × l × h = 4 × 2 × 2 = 16 cm³."),
                new Question(3, "sym_centrale", "La symétrie centrale",
                    "Le point A est à 3 cm du centre O. Son image A' par la symétrie de centre O est à quelle distance de A ?",
                    new[] { "6 cm", "3 cm", "1,5 cm", "9 cm" },
                    "O est le milieu de [AA'] : OA' = OA = 3 cm, donc AA' = 3 + 3 = 6 cm."),
                new Question(3, "volume_cylindre", "Le volume du cylindre",
                    "Un cylindre a un rayon de 2 cm et une hauteur de 5 cm. Quel est son volume ? (prends π = 3,14)",
                    new[] { "62,8 cm³", "31,4 cm³", "20 cm³", "125,6 cm³" },
                    "V = π × r² × h = 3,14 × 2 × 2 × 5 = 62,8 cm³. Attention : le rayon est au carré."),
            },
        };

        /// <summary>Un mini-jeu différent à chaque niveau.</summary>
        public static MiniGame Game(int level) => level switch
        {
            1 => new MiniGame { Kind = GameKind.Forain, Name = "TIR FORAIN", Glow = GeoUI.Pink,
                Rule = "Les cibles glissent sur leurs rails. Tire sur celle qui porte la bonne réponse !" },
            2 => new MiniGame { Kind = GameKind.Pluie, Name = "PLUIE DE BULLES", Glow = GeoUI.Blue,
                Rule = "Les bulles tombent du ciel. Attrape la bonne avant qu'elle touche le sol : sinon, elle repart d'en haut !" },
            3 => new MiniGame { Kind = GameKind.Carrousel, Name = "CARROUSEL", Glow = GeoUI.Purple,
                Rule = "Les bulles tournent comme un manège. Vise bien la bonne réponse pendant qu'elle passe !" },
            _ => new MiniGame { Kind = GameKind.Meteores, Name = "PLUIE DE MÉTÉORES", Glow = GeoUI.Hex("#FF8A1F"),
                Rule = "Des météores foncent vers toi. Détruis celui qui porte la bonne réponse avant qu'il passe !" },
        };

        public static string DifficultyName(int difficulty) => difficulty <= 1 ? "Facile" : difficulty == 2 ? "Moyen" : "Difficile";
    }

    /// <summary>
    /// Progression du joueur, enregistrée sur l'appareil (PlayerPrefs).
    /// Débutant et intermédiaire ont chacun leur progression.
    /// </summary>
    public static class GeoProgress
    {
        public const int LevelCount = 4;

        static string Key(bool intermediate, string name) => $"GeoLab.{(intermediate ? "Intermediaire" : "Debutant")}.{name}";

        /// <summary>Le niveau 1 est toujours ouvert ; le niveau n s'ouvre quand l'exercice n - 1 est réussi.</summary>
        public static bool IsUnlocked(int level, bool intermediate) => level <= 1 || IsPassed(level - 1, intermediate);

        public static bool IsPassed(int level, bool intermediate) => PlayerPrefs.GetInt(Key(intermediate, "Reussi" + level), 0) == 1;

        /// <summary>Meilleur nombre de bonnes réponses, ou -1 si l'exercice n'a jamais été fait.</summary>
        public static int BestScore(int level, bool intermediate) => PlayerPrefs.GetInt(Key(intermediate, "Meilleur" + level), -1);

        /// <summary>Meilleur nombre de points au défi, 0 s'il n'a jamais été joué.</summary>
        public static int BestPoints(int level, bool intermediate) => PlayerPrefs.GetInt(Key(intermediate, "Record" + level), 0);

        /// <summary>Enregistre une partie. Renvoie vrai si c'est un nouveau record de points.</summary>
        public static bool Record(int level, bool intermediate, int score, int total, int points)
        {
            if (score > BestScore(level, intermediate)) PlayerPrefs.SetInt(Key(intermediate, "Meilleur" + level), score);
            if (score == total) PlayerPrefs.SetInt(Key(intermediate, "Reussi" + level), 1);
            bool record = points > BestPoints(level, intermediate);
            if (record) PlayerPrefs.SetInt(Key(intermediate, "Record" + level), points);
            PlayerPrefs.Save();
            return record;
        }

        public static void Reset(bool intermediate)
        {
            for (int level = 1; level <= LevelCount; level++)
            {
                PlayerPrefs.DeleteKey(Key(intermediate, "Reussi" + level));
                PlayerPrefs.DeleteKey(Key(intermediate, "Meilleur" + level));
                PlayerPrefs.DeleteKey(Key(intermediate, "Record" + level));
            }
            PlayerPrefs.Save();
        }
    }
}
