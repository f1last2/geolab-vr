using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace GeoLab
{
    /// <summary>
    /// Construit chaque figure en 3D, sans modèle externe : faces transparentes,
    /// arêtes lumineuses, sommets et lettres. Une unité vaut 10 cm dans le casque.
    /// </summary>
    public static class ShapeFactory
    {
        const float Unit = 0.12f;
        static readonly Color FaceColor = new Color(0.55f, 0.27f, 0.85f, 0.45f);
        static readonly Color ImageColor = new Color(0.25f, 0.65f, 0.95f, 0.45f);
        static readonly Color EdgeColor = GeoUI.Hex("#FF3FA8");
        static readonly Color HelperColor = GeoUI.Hex("#3FA9F5");
        static readonly Color PointColor = Color.white;

        static Material s_Face, s_Glow;

        static Material FaceMaterial => s_Face != null ? s_Face : s_Face = Resources.Load<Material>("GeoLab/Materiaux/Face");
        static Material GlowMaterial => s_Glow != null ? s_Glow : s_Glow = Resources.Load<Material>("GeoLab/Materiaux/Lumiere");

        /// <summary>Crée la figure demandée. Son centre est à l'origine de l'objet retourné.</summary>
        /// <summary>Solides (vrais objets en volume) : les autres figures sont planes.</summary>
        public static bool IsSolid(string id) => id == "cube" || id == "pave" || id == "sphere" || id == "pyramide" || id == "prisme"
            || id == "cylindre" || id == "cone" || id == "volume_cube" || id == "volume_pave" || id == "volume_cylindre";

        /// <param name="quiz">Pendant un défi : pas d'étiquette de mesure ni de résultat (elles donneraient la réponse).</param>
        public static GameObject Build(string id, bool intermediate, bool quiz = false)
        {
            var root = new GameObject("Figure " + id).transform;
            var parts = new GameObject("Échelle").transform;
            parts.SetParent(root, false);
            parts.localScale = Vector3.one * Unit;
            var b = new Builder(parts, intermediate) { Quiz = quiz };

            switch (id)
            {
                // ----- Lignes -----
                case "segment":
                    b.Edge(V(-2, 0), V(2, 0), EdgeColor, 0.075f); b.Point(V(-2, 0), "A"); b.Point(V(2, 0), "B");
                    if (intermediate) b.Label("AB = 4 cm", V(0, -0.6f), 0.35f, HelperColor);
                    break;
                case "droite":
                    b.Line(V(-3.2f, 0), V(3.2f, 0), true, true); b.Point(V(-1.2f, 0), "A"); b.Point(V(1.2f, 0), "B");
                    break;
                case "demidroite":
                    b.Line(V(-2.5f, 0), V(3.2f, 0), false, true); b.Point(V(-2.5f, 0), "A"); b.Point(V(0.5f, 0), "B");
                    if (intermediate) b.Label("origine", V(-2.5f, -0.6f), 0.3f, HelperColor);
                    break;
                case "paralleles":
                    b.Line(V(-3, 0.8f), V(3, 0.8f), true, true); b.Line(V(-3, -0.8f), V(3, -0.8f), true, true, HelperColor);
                    b.Label("(d1)", V(4.25f, 0.8f), 0.45f, EdgeColor); b.Label("(d2)", V(4.25f, -0.8f), 0.45f, HelperColor);
                    if (intermediate) { b.Dashed(V(-1, 0.8f), V(-1, -0.8f)); b.Dashed(V(1.5f, 0.8f), V(1.5f, -0.8f)); }
                    break;
                case "perpendiculaires":
                    b.Line(V(-3, 0), V(3, 0), true, true); b.Line(V(0, -2.2f), V(0, 2.2f), true, true, HelperColor);
                    b.RightAngle(Vector3.zero, Vector3.right, Vector3.up, 0.45f);
                    b.Label("(d1)", V(4.25f, 0f), 0.45f, EdgeColor); b.Label("(d2)", V(0f, 3.15f), 0.45f, HelperColor);
                    break;
                case "secantes":
                    b.Line(V(-3, -1.2f), V(3, 1.2f), true, true); b.Line(V(-2.5f, 1.8f), V(2.5f, -1.8f), true, true, HelperColor);
                    b.Point(Vector3.zero, "I", Vector3.up);
                    break;

                // ----- Polygones et figures planes -----
                case "triangle": b.Polygon(Poly(V(-2, -1.4f), V(2.2f, -1.4f), V(0.4f, 1.8f)), "ABC", intermediate); break;
                case "carre": b.Polygon(Regular(4, 2f, 45f), "ABCD", intermediate); if (intermediate) { b.Dashed(V(-1.41f, -1.41f), V(1.41f, 1.41f)); b.Dashed(V(1.41f, -1.41f), V(-1.41f, 1.41f)); } break;
                case "rectangle": b.Polygon(Rect(5, 2.6f), "ABCD", intermediate); break;
                case "pentagone": b.Polygon(Regular(5, 2f, 180f), "ABCDE", intermediate); break;
                case "hexagone": b.Polygon(Regular(6, 2f, 90f), "ABCDEF", intermediate); break;
                case "equilateral": b.Polygon(Regular(3, 2.2f, 180f), "ABC", intermediate); if (intermediate) b.Label("60°", V(0, 0.9f), 0.3f, HelperColor); break;
                case "trianglerectangle":
                    b.Polygon(Poly(V(-2, -1.4f), V(2, -1.4f), V(-2, 1.6f)), "ABC", intermediate);
                    b.RightAngle(V(-2, -1.4f), Vector3.right, Vector3.up, 0.4f);
                    if (intermediate) b.Label("hypoténuse", V(0.6f, 0.4f), 0.3f, HelperColor);
                    break;
                case "losange": b.Polygon(Poly(V(0, -2), V(1.4f, 0), V(0, 2), V(-1.4f, 0)), "ABCD", intermediate); if (intermediate) { b.Dashed(V(0, -2), V(0, 2)); b.Dashed(V(-1.4f, 0), V(1.4f, 0)); b.RightAngle(Vector3.zero, Vector3.right, Vector3.up, 0.3f); } break;
                case "parallelogramme": b.Polygon(Poly(V(-2.6f, -1.2f), V(1.4f, -1.2f), V(2.6f, 1.2f), V(-1.4f, 1.2f)), "ABCD", intermediate); break;
                case "trapeze": b.Polygon(Poly(V(-2.6f, -1.2f), V(2.6f, -1.2f), V(1.2f, 1.2f), V(-1.2f, 1.2f)), "ABCD", intermediate); if (intermediate) b.Dashed(V(-1.2f, 1.2f), V(-1.2f, -1.2f)); break;
                case "cercle":
                    b.Disc(2f); b.Point(Vector3.zero, "O", new Vector3(-1f, 1f, 0f)); b.Edge(Vector3.zero, V(2, 0), HelperColor);
                    b.Label("rayon", V(1, 0.35f), 0.3f, HelperColor);
                    break;

                // ----- Mesures -----
                case "perimetre":
                    b.Polygon(Rect(4, 2), "ABCD", false);
                    b.Label("4 cm", V(0, -1.45f), 0.35f, HelperColor); b.Label("2 cm", V(2.55f, 0), 0.35f, HelperColor);
                    b.Label("4 cm", V(0, 1.45f), 0.35f, HelperColor); b.Label("2 cm", V(-2.55f, 0), 0.35f, HelperColor);
                    break;
                case "cercle_mesures":
                    b.Disc(2f); b.Point(Vector3.zero, "O", Vector3.down); b.Edge(V(-2, 0), V(2, 0), HelperColor);
                    b.Label("diamètre = 2 × rayon", V(0, 0.4f), 0.28f, HelperColor);
                    break;
                case "aire_rectangle":
                    b.Polygon(Rect(4, 3), "ABCD", false); b.Grid(4, 3);
                    b.Label("4 × 3 = 12 carreaux", V(0, -2f), 0.32f, HelperColor);
                    break;
                case "aire_triangle":
                    b.Polygon(Poly(V(-2, -1.5f), V(2, -1.5f), V(0.6f, 1.5f)), "ABC", false);
                    b.Outline(Rect(4, 3), HelperColor, true); b.Dashed(V(0.6f, 1.5f), V(0.6f, -1.5f));
                    b.Label("hauteur", V(1.25f, 0), 0.28f, HelperColor);
                    break;
                case "angle":
                    b.Line(Vector3.zero, V(3, 0), false, true); b.Line(Vector3.zero, Polar(60f, 3f), false, true, HelperColor);
                    b.Arc(Vector3.zero, 0.9f, 0f, 60f); b.Point(Vector3.zero, "O", new Vector3(-1f, -1f, 0f)); b.Label("60°", Polar(30f, 1.35f), 0.35f, Color.white);
                    break;
                case "angle_obtus":
                    b.Line(Vector3.zero, V(3, 0), false, true); b.Line(Vector3.zero, Polar(120f, 3f), false, true, HelperColor);
                    b.Arc(Vector3.zero, 0.9f, 0f, 120f); b.Point(Vector3.zero, "O", Vector3.down); b.Label("120°", Polar(60f, 1.35f), 0.35f, Color.white);
                    break;
                case "angle_plat":
                    b.Line(Vector3.zero, V(3, 0), false, true); b.Line(Vector3.zero, V(-3, 0), false, true, HelperColor);
                    b.Arc(Vector3.zero, 0.9f, 0f, 180f); b.Point(Vector3.zero, "O", Vector3.down); b.Label("180°", V(0, 1.3f), 0.35f, Color.white);
                    break;
                case "volume_cube": b.UnitCubes(3, 3, 3); break;
                case "volume_pave": b.UnitCubes(4, 2, 2); break;
                case "volume_cylindre":
                    b.Cylinder(1.4f, 3f); b.Edge(V(0, 1.5f), new Vector3(1.4f, 1.5f, 0f), HelperColor);
                    b.Label("r", new Vector3(0.7f, 1.8f, 0f), 0.35f, HelperColor); b.Label("h", new Vector3(1.8f, 0f, 0f), 0.35f, HelperColor);
                    break;

                // ----- Solides -----
                case "cube": b.Box(3, 3, 3); break;
                case "pave": b.Box(4.4f, 2.2f, 2.6f); break;
                case "sphere": b.Sphere(1.9f); break;
                case "pyramide": b.Pyramid(3f, 3f); break;
                case "prisme": b.Prism(Regular(3, 1.6f, 180f), 3.4f); break;
                case "cylindre": b.Cylinder(1.4f, 3f); break;
                case "cone": b.Cone(1.6f, 3.2f); break;

                // ----- Symétries -----
                case "sym_axiale":
                {
                    var shape = Poly(V(-3, -1), V(-0.8f, -1.3f), V(-1.4f, 1.5f));
                    b.Polygon(shape, "ABC", false);
                    var image = new List<Vector2>();
                    foreach (var p in shape) image.Add(new Vector2(-p.x, p.y));
                    b.Polygon(image, "", false, ImageColor);
                    b.ImageLetters(image, "A'B'C'");
                    b.Mirror(4.2f);
                    foreach (var p in shape) b.Dashed(new Vector3(p.x, p.y), new Vector3(-p.x, p.y));
                    break;
                }
                case "sym_centrale":
                {
                    var shape = Poly(V(-2.8f, -0.4f), V(-0.8f, -1.2f), V(-1.2f, 1.2f));
                    b.Polygon(shape, "ABC", false);
                    var image = new List<Vector2>();
                    foreach (var p in shape) image.Add(-p);
                    b.Polygon(image, "", false, ImageColor);
                    b.ImageLetters(image, "A'B'C'");
                    b.Point(Vector3.zero, "O", new Vector3(0.3f, 1f, 0f));
                    foreach (var p in shape) b.Dashed(new Vector3(p.x, p.y), new Vector3(-p.x, -p.y));
                    break;
                }
                case "axes_carre":
                    b.Polygon(Regular(4, 2f, 45f), "", false);
                    b.Dashed(V(-2, 0), V(2, 0)); b.Dashed(V(0, -2), V(0, 2)); b.Dashed(V(-1.8f, -1.8f), V(1.8f, 1.8f)); b.Dashed(V(1.8f, -1.8f), V(-1.8f, 1.8f));
                    break;
            }
            return root.gameObject;
        }

        static Vector3 V(float x, float y) => new Vector3(x, y, 0f);
        static Vector3 Polar(float degrees, float length) => new Vector3(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), 0f) * length;
        static List<Vector2> Poly(params Vector3[] points) { var list = new List<Vector2>(); foreach (var p in points) list.Add(p); return list; }
        static List<Vector2> Rect(float w, float h) => Poly(V(-w / 2, -h / 2), V(w / 2, -h / 2), V(w / 2, h / 2), V(-w / 2, h / 2));

        /// <summary>Polygone régulier : tous ses côtés ont la même longueur.</summary>
        static List<Vector2> Regular(int sides, float radius, float startDegrees)
        {
            var list = new List<Vector2>();
            for (int i = 0; i < sides; i++)
            {
                float a = (startDegrees - 90f + 360f * i / sides) * Mathf.Deg2Rad;
                list.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
            // Le sommet de départ en bas à gauche, comme dans un cahier.
            list.Sort((p, q) => Mathf.Atan2(p.y, p.x).CompareTo(Mathf.Atan2(q.y, q.x)));
            int first = 0;
            for (int i = 1; i < list.Count; i++) if (list[i].y < list[first].y - 0.01f || Mathf.Abs(list[i].y - list[first].y) < 0.01f && list[i].x < list[first].x) first = i;
            var ordered = new List<Vector2>();
            for (int i = 0; i < list.Count; i++) ordered.Add(list[(first + i) % list.Count]);
            return ordered;
        }

        /// <summary>Petit outil qui garde le parent et le niveau pour toutes les pièces d'une figure.</summary>
        class Builder
        {
            readonly Transform m_Parent;
            readonly bool m_Intermediate;
            /// <summary>Mode défi : les étiquettes de mesure ou de résultat ne sont pas affichées.</summary>
            public bool Quiz;

            public Builder(Transform parent, bool intermediate)
            {
                m_Parent = parent;
                m_Intermediate = intermediate;
            }

            GameObject Piece(string name, PrimitiveType type, Material material, Color color)
            {
                var go = GameObject.CreatePrimitive(type);
                go.name = name;
                Object.Destroy(go.GetComponent<Collider>());
                go.transform.SetParent(m_Parent, false);
                Paint(go.GetComponent<Renderer>(), material, color);
                return go;
            }

            static void Paint(Renderer renderer, Material material, Color color)
            {
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var block = new MaterialPropertyBlock();
                block.SetColor("_BaseColor", color);
                block.SetColor("_Color", color);
                renderer.SetPropertyBlock(block);
            }

            /// <param name="outward">Direction où écrire la lettre (vers l'extérieur de la figure). Par défaut : au-dessus.</param>
            public void Point(Vector3 at, string name, Vector3? outward = null)
            {
                var go = Piece("Point " + name, PrimitiveType.Sphere, GlowMaterial, PointColor);
                go.transform.localPosition = at;
                go.transform.localScale = Vector3.one * 0.24f;
                if (string.IsNullOrEmpty(name)) return;
                var direction = outward.HasValue && outward.Value.sqrMagnitude > 0.0001f ? outward.Value.normalized : Vector3.up;
                // La lettre est écartée du sommet : elle ne recouvre ni le point ni les côtés.
                Label(name, at + direction * 0.62f, 0.5f, Color.white);
            }

            public void Edge(Vector3 a, Vector3 b) => Edge(a, b, EdgeColor);

            public void Edge(Vector3 a, Vector3 b, Color color, float radius = 0.055f)
            {
                var go = Piece("Arête", PrimitiveType.Cylinder, GlowMaterial, color);
                go.transform.localPosition = (a + b) / 2f;
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
                go.transform.localScale = new Vector3(radius * 2f, (b - a).magnitude / 2f, radius * 2f);
            }

            /// <summary>Droite ou demi-droite : une flèche montre qu'elle continue sans fin.</summary>
            public void Line(Vector3 a, Vector3 b, bool arrowA, bool arrowB, Color? color = null)
            {
                var c = color ?? EdgeColor;
                Edge(a, b, c, 0.075f);
                if (arrowA) Arrow(a, a - b, c);
                if (arrowB) Arrow(b, b - a, c);
            }

            void Arrow(Vector3 at, Vector3 direction, Color color)
            {
                var go = new GameObject("Flèche", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                go.transform.localPosition = at;
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
                go.transform.localScale = Vector3.one * 0.36f;
                go.GetComponent<MeshFilter>().sharedMesh = Meshes.Cone(1f, 1.6f, 16);
                Paint(go.GetComponent<MeshRenderer>(), GlowMaterial, color);
            }

            public void Dashed(Vector3 a, Vector3 b)
            {
                int dashes = Mathf.Max(2, Mathf.RoundToInt((b - a).magnitude / 0.3f));
                for (int i = 0; i < dashes; i += 2)
                    Edge(Vector3.Lerp(a, b, i / (float)dashes), Vector3.Lerp(a, b, (i + 1) / (float)dashes), HelperColor, 0.03f);
            }

            public void RightAngle(Vector3 corner, Vector3 u, Vector3 v, float size)
            {
                Edge(corner + u * size, corner + (u + v) * size, Color.white, 0.03f);
                Edge(corner + v * size, corner + (u + v) * size, Color.white, 0.03f);
            }

            public void Arc(Vector3 center, float radius, float from, float to)
            {
                const int steps = 16;
                for (int i = 0; i < steps; i++)
                    Edge(center + Polar(Mathf.Lerp(from, to, i / (float)steps), radius), center + Polar(Mathf.Lerp(from, to, (i + 1) / (float)steps), radius), Color.white, 0.03f);
            }

            public void Label(string text, Vector3 at, float size, Color color)
            {
                if (Quiz && RevealsAnswer(text)) return;
                var label = new GameObject("Étiquette " + text).AddComponent<TextMeshPro>();
                label.transform.SetParent(m_Parent, false);
                label.transform.localPosition = at;
                label.font = GeoUI.BodyFont;
                label.text = text;
                label.fontSize = size * 10f;
                label.fontStyle = FontStyles.Bold;
                label.color = color;
                label.alignment = TextAlignmentOptions.Center;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.rectTransform.sizeDelta = new Vector2(8f, 1f);
                label.gameObject.AddComponent<Billboard>();
            }

            /// <summary>Figure plane : une plaque fine, ses côtés lumineux et ses sommets nommés.</summary>
            public void Polygon(List<Vector2> points, string letters, bool showAngles, Color? face = null)
            {
                var go = new GameObject("Surface", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                go.GetComponent<MeshFilter>().sharedMesh = Meshes.Extrude(points, 0.06f, false);
                Paint(go.GetComponent<MeshRenderer>(), FaceMaterial, face ?? FaceColor);
                Outline(points, face.HasValue ? HelperColor : EdgeColor, false);
                var center = Vector2.zero;
                foreach (var p in points) center += p;
                center /= points.Count;
                for (int i = 0; i < points.Count; i++)
                {
                    string name = i < letters.Length ? letters[i].ToString() : "";
                    if (letters.Length == 0) continue;
                    // Vers l'extérieur : bissectrice de l'angle du sommet (marche aussi pour les figures allongées).
                    Vector2 prev = points[(i + points.Count - 1) % points.Count], next = points[(i + 1) % points.Count];
                    Vector2 bisector = ((points[i] - prev).normalized + (points[i] - next).normalized);
                    if (bisector.sqrMagnitude < 0.0001f) bisector = points[i] - center;
                    if (Vector2.Dot(bisector, points[i] - center) < 0f) bisector = -bisector;
                    Point(points[i], name, bisector);
                }
            }

            /// <summary>Lettres de l'image (A', B', C') : vers l'extérieur, en bleu comme l'image.</summary>
            public void ImageLetters(List<Vector2> points, string letters)
            {
                var center = Vector2.zero;
                foreach (var p in points) center += p;
                center /= points.Count;
                for (int i = 0; i < points.Count && i * 2 + 1 < letters.Length; i++)
                {
                    Vector3 direction = (points[i] - center).normalized;
                    Label(letters.Substring(i * 2, 2), (Vector3)points[i] + direction * 0.68f, 0.46f, HelperColor);
                }
            }

            public void Outline(List<Vector2> points, Color color, bool dashed)
            {
                for (int i = 0; i < points.Count; i++)
                {
                    Vector3 a = points[i], b = points[(i + 1) % points.Count];
                    if (dashed) Dashed(a, b); else Edge(a, b, color);
                }
            }

            public void Disc(float radius)
            {
                var go = new GameObject("Disque", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                var circle = Regular(64, radius, 0f);
                go.GetComponent<MeshFilter>().sharedMesh = Meshes.Extrude(circle, 0.06f, true);
                Paint(go.GetComponent<MeshRenderer>(), FaceMaterial, FaceColor);
                Outline(circle, EdgeColor, false);
            }

            public void Grid(int columns, int rows)
            {
                for (int x = 1; x < columns; x++) Edge(V(x - columns / 2f, -rows / 2f), V(x - columns / 2f, rows / 2f), HelperColor, 0.025f);
                for (int y = 1; y < rows; y++) Edge(V(-columns / 2f, y - rows / 2f), V(columns / 2f, y - rows / 2f), HelperColor, 0.025f);
            }

            /// <summary>Plan de symétrie, comme un miroir vertical.</summary>
            public void Mirror(float height)
            {
                var go = Piece("Axe de symétrie", PrimitiveType.Cube, FaceMaterial, new Color(1f, 1f, 1f, 0.12f));
                go.transform.localScale = new Vector3(0.02f, height, 2.2f);
                Edge(V(0, -height / 2f), V(0, height / 2f), Color.white, 0.04f);
            }

            // ----- Solides -----

            /// <summary>Solide plein + ses arêtes. Les arêtes sont données par paires de sommets.</summary>
            void Solid(Mesh mesh, Vector3[] corners, int[] edges)
            {
                var go = new GameObject("Solide", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                Paint(go.GetComponent<MeshRenderer>(), FaceMaterial, FaceColor);
                for (int i = 0; i < edges.Length; i += 2) Edge(corners[edges[i]], corners[edges[i + 1]]);
                if (m_Intermediate)
                    foreach (var corner in corners)
                    {
                        var point = Piece("Sommet", PrimitiveType.Sphere, GlowMaterial, PointColor);
                        point.transform.localPosition = corner;
                        point.transform.localScale = Vector3.one * 0.2f;
                    }
            }

            public void Box(float w, float h, float d)
            {
                var c = new Vector3[8];
                for (int i = 0; i < 8; i++) c[i] = new Vector3((i & 1) == 0 ? -w / 2 : w / 2, (i & 2) == 0 ? -h / 2 : h / 2, (i & 4) == 0 ? -d / 2 : d / 2);
                Solid(Meshes.Extrude(Rect(w, h), d, false), c, new[] { 0, 1, 1, 3, 3, 2, 2, 0, 4, 5, 5, 7, 7, 6, 6, 4, 0, 4, 1, 5, 2, 6, 3, 7 });
            }

            public void Prism(List<Vector2> baseShape, float depth)
            {
                int n = baseShape.Count;
                var c = new Vector3[n * 2];
                var e = new List<int>();
                for (int i = 0; i < n; i++)
                {
                    c[i] = new Vector3(baseShape[i].x, baseShape[i].y, -depth / 2f);
                    c[i + n] = new Vector3(baseShape[i].x, baseShape[i].y, depth / 2f);
                    e.AddRange(new[] { i, (i + 1) % n, i + n, (i + 1) % n + n, i, i + n });
                }
                Solid(Meshes.Extrude(baseShape, depth, false), c, e.ToArray());
            }

            public void Pyramid(float side, float height)
            {
                float s = side / 2f;
                var c = new[] { new Vector3(-s, -height / 3f, -s), new Vector3(s, -height / 3f, -s), new Vector3(s, -height / 3f, s), new Vector3(-s, -height / 3f, s), new Vector3(0f, height * 2f / 3f, 0f) };
                Solid(Meshes.Pyramid(c), c, new[] { 0, 1, 1, 2, 2, 3, 3, 0, 0, 4, 1, 4, 2, 4, 3, 4 });
            }

            public void Cylinder(float radius, float height)
            {
                var go = new GameObject("Cylindre", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                var circle = Regular(48, radius, 0f);
                go.GetComponent<MeshFilter>().sharedMesh = Meshes.Extrude(circle, height, true);
                Paint(go.GetComponent<MeshRenderer>(), FaceMaterial, FaceColor);
                for (int i = 0; i < circle.Count; i++)
                {
                    Vector2 a = circle[i], b = circle[(i + 1) % circle.Count];
                    Edge(new Vector3(a.x, height / 2f, a.y), new Vector3(b.x, height / 2f, b.y));
                    Edge(new Vector3(a.x, -height / 2f, a.y), new Vector3(b.x, -height / 2f, b.y));
                }
            }

            public void Cone(float radius, float height)
            {
                var go = new GameObject("Cône", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(m_Parent, false);
                go.transform.localPosition = Vector3.down * height / 3f;
                go.GetComponent<MeshFilter>().sharedMesh = Meshes.Cone(radius, height, 48);
                Paint(go.GetComponent<MeshRenderer>(), FaceMaterial, FaceColor);
                var circle = Regular(48, radius, 0f);
                for (int i = 0; i < circle.Count; i++)
                {
                    Vector2 a = circle[i], b = circle[(i + 1) % circle.Count];
                    Edge(new Vector3(a.x, -height / 3f, a.y), new Vector3(b.x, -height / 3f, b.y));
                }
                Edge(new Vector3(0f, height * 2f / 3f, 0f), new Vector3(radius, -height / 3f, 0f), HelperColor, 0.03f);
            }

            public void Sphere(float radius)
            {
                var go = Piece("Sphère", PrimitiveType.Sphere, FaceMaterial, FaceColor);
                go.transform.localScale = Vector3.one * radius * 2f;
                for (int ring = 0; ring < 3; ring++)
                {
                    var circle = Regular(48, radius * 1.005f, 0f);
                    var rotation = Quaternion.Euler(ring == 1 ? 90f : 0f, ring == 2 ? 90f : 0f, 0f);
                    for (int i = 0; i < circle.Count; i++)
                        Edge(rotation * (Vector3)circle[i], rotation * (Vector3)circle[(i + 1) % circle.Count], ring == 0 ? EdgeColor : HelperColor, 0.035f);
                }
                Point(Vector3.zero, m_Intermediate ? "O" : "");
            }

            /// <summary>Petits cubes de 1 cm³ empilés : on compte le volume.</summary>
            /// <summary>Étiquette qui contient une mesure, un calcul ou une formule.</summary>
            static bool RevealsAnswer(string text) =>
                text.Contains("=") || text.Contains("cm") || text.Contains("°") || text.Contains("×") || text.Contains("carreaux") || text.Contains("cubes");

            public void UnitCubes(int x, int y, int z)
            {
                var offset = new Vector3(x - 1, y - 1, z - 1) * 0.5f;
                for (int i = 0; i < x; i++)
                for (int j = 0; j < y; j++)
                for (int k = 0; k < z; k++)
                {
                    var cube = Piece("Cube unité", PrimitiveType.Cube, FaceMaterial, Color.Lerp(FaceColor, ImageColor, (i + j + k) / (float)(x + y + z)));
                    cube.transform.localPosition = new Vector3(i, j, k) - offset;
                    cube.transform.localScale = Vector3.one * 0.92f;
                }
                Box(x, y, z);
                Label($"{x} × {y} × {z} = {x * y * z} cubes", new Vector3(0f, -y / 2f - 0.7f, 0f), 0.32f, HelperColor);
            }
        }
    }

    /// <summary>Maillages simples créés par le code.</summary>
    public static class Meshes
    {
        /// <summary>
        /// Plaque d'épaisseur <paramref name="depth"/> à partir d'un polygone convexe (plan XY).
        /// <paramref name="smooth"/> arrondit les côtés (cercle, cylindre).
        /// </summary>
        public static Mesh Extrude(List<Vector2> shape, float depth, bool smooth)
        {
            int n = shape.Count;
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            float z = depth / 2f;
            foreach (float side in new[] { -1f, 1f })
            {
                int start = vertices.Count;
                foreach (var p in shape) { vertices.Add(new Vector3(p.x, p.y, side * z)); normals.Add(Vector3.forward * side); }
                for (int i = 1; i < n - 1; i++)
                    if (side < 0) triangles.AddRange(new[] { start, start + i + 1, start + i });
                    else triangles.AddRange(new[] { start, start + i, start + i + 1 });
            }
            for (int i = 0; i < n; i++)
            {
                Vector2 a = shape[i], b = shape[(i + 1) % n];
                int start = vertices.Count;
                var flat = new Vector3(b.y - a.y, a.x - b.x, 0f).normalized;
                vertices.Add(new Vector3(a.x, a.y, -z)); vertices.Add(new Vector3(b.x, b.y, -z)); vertices.Add(new Vector3(b.x, b.y, z)); vertices.Add(new Vector3(a.x, a.y, z));
                Vector3 na = smooth ? ((Vector3)a).normalized : flat, nb = smooth ? ((Vector3)b).normalized : flat;
                normals.Add(na); normals.Add(nb); normals.Add(nb); normals.Add(na);
                triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }
            // Le polygone peut tourner dans les deux sens : on recale les faces vers l'extérieur.
            var mesh = new Mesh { name = "Plaque" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            FixWinding(mesh);
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh Cone(float radius, float height, int segments)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < segments; i++)
            {
                float a = 2f * Mathf.PI * i / segments, b = 2f * Mathf.PI * (i + 1) / segments;
                var pa = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                var pb = new Vector3(Mathf.Cos(b) * radius, 0f, Mathf.Sin(b) * radius);
                int s = vertices.Count;
                vertices.AddRange(new[] { pa, pb, Vector3.up * height, Vector3.zero });
                triangles.AddRange(new[] { s, s + 2, s + 1, s, s + 1, s + 3 });
            }
            var mesh = new Mesh { name = "Cône" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            FixWinding(mesh);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Pyramide : 4 sommets de base puis la pointe.</summary>
        public static Mesh Pyramid(Vector3[] c)
        {
            var faces = new[] { 0, 2, 1, 0, 3, 2, 0, 1, 4, 1, 2, 4, 2, 3, 4, 3, 0, 4 };
            var vertices = new Vector3[faces.Length];
            var triangles = new int[faces.Length];
            for (int i = 0; i < faces.Length; i++) { vertices[i] = c[faces[i]]; triangles[i] = i; }
            var mesh = new Mesh { name = "Pyramide", vertices = vertices, triangles = triangles };
            FixWinding(mesh);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Oriente chaque triangle vers l'extérieur (le centre de l'objet est à l'origine).</summary>
        static void FixWinding(Mesh mesh)
        {
            var v = mesh.vertices;
            var t = mesh.triangles;
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
                var normal = Vector3.Cross(b - a, c - a);
                var center = (a + b + c) / 3f;
                if (Vector3.Dot(normal, center) < 0f) (t[i + 1], t[i + 2]) = (t[i + 2], t[i + 1]);
            }
            mesh.triangles = t;
        }
    }
}
