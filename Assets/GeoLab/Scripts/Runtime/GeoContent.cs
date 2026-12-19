using System.Collections.Generic;

namespace GeoLab
{
    /// <summary>Une figure à afficher en 3D, avec son explication.</summary>
    public class Figure
    {
        public string Id, Name, Simple, More;

        /// <param name="id">Nom utilisé par ShapeFactory pour construire la figure.</param>
        /// <param name="simple">Explication pour les débutants.</param>
        /// <param name="more">Propriété ou formule ajoutée au niveau intermédiaire.</param>
        public Figure(string id, string name, string simple, string more)
        {
            Id = id;
            Name = name;
            Simple = simple;
            More = more;
        }
    }

    /// <summary>Un thème d'un niveau, par exemple « Lignes » au niveau 1.</summary>
    public class Topic
    {
        public string Name;
        public Figure[] Figures;
    }

    /// <summary>
    /// Le programme de GeoLab. Les thèmes de chaque niveau suivent la maquette ;
    /// quand un thème revient à un autre niveau, ses figures vont plus loin.
    /// </summary>
    public static class GeoContent
    {
        public static readonly Dictionary<int, Topic[]> Levels = new Dictionary<int, Topic[]>
        {
            [1] = new[]
            {
                new Topic
                {
                    Name = "LIGNES",
                    Figures = new[]
                    {
                        new Figure("segment", "Le segment", "Un segment relie deux points A et B. Il a un début, une fin et une longueur.", "On le note [AB]. Sa longueur se note AB."),
                        new Figure("droite", "La droite", "Une droite passe par deux points et continue sans fin des deux côtés.", "On la note (AB). Par deux points passe une seule droite."),
                        new Figure("demidroite", "La demi-droite", "Une demi-droite part d'un point, son origine, et continue sans fin d'un seul côté.", "On la note [AB) : elle commence en A et passe par B."),
                        new Figure("paralleles", "Les droites parallèles", "Deux droites parallèles gardent toujours le même écart : elles ne se croisent jamais.", "On écrit (d1) // (d2)."),
                        new Figure("perpendiculaires", "Les droites perpendiculaires", "Deux droites perpendiculaires se croisent en formant un angle droit.", "L'angle droit mesure 90°. On le marque par un petit carré."),
                        new Figure("secantes", "Les droites sécantes", "Deux droites sécantes se croisent en un seul point.", "Ce point commun s'appelle le point d'intersection, ici I."),
                    },
                },
                new Topic
                {
                    Name = "POLYGONES",
                    Figures = new[]
                    {
                        new Figure("triangle", "Le triangle", "Un triangle a 3 côtés et 3 sommets.", "La somme de ses angles vaut toujours 180°."),
                        new Figure("carre", "Le carré", "Un carré a 4 côtés de même longueur et 4 angles droits.", "Ses diagonales ont la même longueur et se coupent en leur milieu."),
                        new Figure("rectangle", "Le rectangle", "Un rectangle a 4 angles droits. Ses côtés opposés ont la même longueur.", "Ses diagonales ont la même longueur."),
                        new Figure("pentagone", "Le pentagone", "Un pentagone a 5 côtés. Ici, ils ont tous la même longueur : il est régulier.", "La somme de ses angles vaut 540°."),
                        new Figure("hexagone", "L'hexagone", "Un hexagone a 6 côtés. On le retrouve dans les alvéoles des abeilles.", "La somme de ses angles vaut 720°."),
                    },
                },
                new Topic
                {
                    Name = "FIGURES",
                    Figures = new[]
                    {
                        new Figure("cercle", "Le cercle", "Tous les points d'un cercle sont à la même distance de son centre O.", "Cette distance s'appelle le rayon. Le diamètre vaut 2 fois le rayon."),
                        new Figure("equilateral", "Le triangle équilatéral", "Ses 3 côtés ont la même longueur.", "Ses 3 angles mesurent chacun 60°."),
                        new Figure("trianglerectangle", "Le triangle rectangle", "Il possède un angle droit.", "Le plus grand côté, en face de l'angle droit, s'appelle l'hypoténuse."),
                    },
                },
            },
            [2] = new[]
            {
                new Topic
                {
                    Name = "FIGURES",
                    Figures = new[]
                    {
                        new Figure("losange", "Le losange", "Un losange a 4 côtés de même longueur.", "Ses diagonales se coupent à angle droit."),
                        new Figure("parallelogramme", "Le parallélogramme", "Ses côtés opposés sont parallèles et de même longueur.", "Ses diagonales se coupent en leur milieu."),
                        new Figure("trapeze", "Le trapèze", "Un trapèze a deux côtés parallèles, appelés les bases.", "Aire = (grande base + petite base) × hauteur ÷ 2."),
                    },
                },
                new Topic
                {
                    Name = "MESURES",
                    Figures = new[]
                    {
                        new Figure("perimetre", "Le périmètre", "Le périmètre est la longueur du tour d'une figure.", "Rectangle : P = 2 × (L + l) = 2 × (4 + 2) = 12 cm."),
                        new Figure("cercle_mesures", "Rayon et diamètre", "Le diamètre traverse le cercle en passant par le centre.", "Périmètre du cercle = 2 × π × r ≈ 6,28 × r."),
                    },
                },
                new Topic
                {
                    Name = "SOLIDES",
                    Figures = new[]
                    {
                        new Figure("cube", "Le cube", "Un cube a 6 faces carrées, toutes identiques, comme un dé.", "6 faces, 12 arêtes, 8 sommets."),
                        new Figure("pave", "Le pavé droit", "Un pavé droit a 6 faces rectangulaires, comme une boîte à chaussures.", "6 faces, 12 arêtes, 8 sommets."),
                        new Figure("sphere", "La sphère", "Une sphère est une boule parfaitement ronde, comme un ballon.", "Tous ses points sont à la même distance du centre."),
                    },
                },
            },
            [3] = new[]
            {
                new Topic
                {
                    Name = "SOLIDES",
                    Figures = new[]
                    {
                        new Figure("pyramide", "La pyramide", "Une pyramide a une base et des faces triangulaires qui se rejoignent en un sommet.", "Base carrée : 5 faces, 8 arêtes, 5 sommets."),
                        new Figure("prisme", "Le prisme", "Un prisme a deux bases identiques et parallèles, reliées par des rectangles.", "Base triangulaire : 5 faces, 9 arêtes, 6 sommets."),
                        new Figure("cylindre", "Le cylindre", "Un cylindre a deux disques identiques pour bases, comme une canette.", "Volume = π × r² × h."),
                        new Figure("cone", "Le cône", "Un cône a une base en forme de disque et une pointe, comme un cornet de glace.", "Volume = π × r² × h ÷ 3."),
                    },
                },
                new Topic
                {
                    Name = "MESURES",
                    Figures = new[]
                    {
                        new Figure("aire_rectangle", "L'aire du rectangle", "L'aire mesure la surface : on compte les carrés qui la recouvrent.", "A = L × l = 4 × 3 = 12 cm²."),
                        new Figure("aire_triangle", "L'aire du triangle", "Un triangle couvre la moitié du rectangle qui l'entoure.", "A = base × hauteur ÷ 2 = 4 × 3 ÷ 2 = 6 cm²."),
                        new Figure("angle", "L'angle", "Un angle mesure l'ouverture entre deux demi-droites.", "On le mesure en degrés (°) avec un rapporteur. Ici : 60°."),
                    },
                },
            },
            [4] = new[]
            {
                new Topic
                {
                    Name = "MESURES",
                    Figures = new[]
                    {
                        new Figure("volume_cube", "Le volume du cube", "Le volume mesure la place occupée : on compte les petits cubes.", "V = c × c × c = 3 × 3 × 3 = 27 cm³."),
                        new Figure("volume_pave", "Le volume du pavé", "On multiplie la longueur, la largeur et la hauteur.", "V = L × l × h = 4 × 2 × 2 = 16 cm³."),
                        new Figure("volume_cylindre", "Le volume du cylindre", "On multiplie l'aire de la base par la hauteur.", "V = π × r² × h."),
                    },
                },
                new Topic
                {
                    Name = "SYMETRIES",
                    Figures = new[]
                    {
                        new Figure("sym_axiale", "La symétrie axiale", "La figure se reflète de l'autre côté de l'axe, comme dans un miroir.", "Chaque point et son image sont à la même distance de l'axe."),
                        new Figure("sym_centrale", "La symétrie centrale", "La figure fait un demi-tour autour du point O.", "O est le milieu de chaque point et de son image."),
                        new Figure("axes_carre", "Les axes du carré", "Un carré peut être plié en deux de 4 façons différentes.", "Il a 4 axes de symétrie : 2 médianes et 2 diagonales."),
                    },
                },
            },
        };
    }
}
