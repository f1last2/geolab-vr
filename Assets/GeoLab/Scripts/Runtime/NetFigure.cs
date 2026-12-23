using System.Collections.Generic;
using UnityEngine;

namespace GeoLab
{
    /// <summary>
    /// Patron d'un solide : chaque face est une pièce reliée à sa voisine par une charnière.
    /// Fold = 1 : les faces sont repliées, on voit le solide. Fold = 0 : le patron est à plat.
    /// L'animation passe de l'un à l'autre en faisant tourner chaque face autour de sa charnière.
    /// </summary>
    public class NetFigure : MonoBehaviour
    {
        const float Unit = 0.12f;
        /// <summary>Taille maximale du patron à plat (mètres) : il doit tenir sur le socle et à l'écran.</summary>
        const float FlatSize = 0.6f;
        const float Duration = 1.8f;

        class Face
        {
            public Transform Pivot;
            public Vector3 Axis;
            public float Angle;
        }

        readonly List<Face> m_Faces = new List<Face>();
        Transform m_Container, m_Root;
        Vector3 m_FlatCenter, m_FoldedCenter;
        float m_FlatScale, m_FoldedScale = Unit, m_Target = 1f;
        Quaternion m_FoldedRotation = Quaternion.identity;

        /// <summary>1 = solide replié, 0 = patron à plat.</summary>
        public float Fold { get; private set; } = 1f;
        public bool Flat => m_Target < 0.5f;
        public int FaceCount => m_Faces.Count + 1;

        public static bool Supports(string id) => id == "cube" || id == "pave" || id == "pyramide" || id == "prisme";

        static readonly Color FaceA = new Color(0.55f, 0.27f, 0.85f, 0.55f);
        static readonly Color FaceB = new Color(0.25f, 0.65f, 0.95f, 0.55f);
        static readonly Color EdgeColor = GeoUI.Hex("#FF3FA8");

        /// <summary>Crée le patron d'un solide (cube, pavé, pyramide, prisme). Son centre est à l'origine.</summary>
        public static NetFigure Build(string id)
        {
            var go = new GameObject("Patron " + id);
            var net = go.AddComponent<NetFigure>();
            net.Create(id);
            return net;
        }

        void Create(string id)
        {
            m_Container = new GameObject("Échelle du patron").transform;
            m_Container.SetParent(transform, false);
            switch (id)
            {
                case "cube": Box(3f, 3f, 3f); m_FoldedRotation = Quaternion.Euler(-90f, 0f, 0f); break;
                case "pave": Box(4.4f, 2.2f, 2.6f); m_FoldedRotation = Quaternion.Euler(-90f, 0f, 0f); break;
                case "pyramide": Pyramid(3f, 3f); m_FoldedRotation = Quaternion.Euler(-90f, 0f, 0f); break;
                default: Prism(1.6f * Mathf.Sqrt(3f), 3.4f); break;
            }
            // Centres et tailles des deux états, pour que le patron reste au milieu du socle.
            m_FlatCenter = Measure(0f, out var flatBounds);
            m_FoldedCenter = Measure(1f, out _);
            float extent = Mathf.Max(flatBounds.size.x, flatBounds.size.y);
            m_FlatScale = Mathf.Min(Unit, FlatSize / Mathf.Max(extent, 0.01f));
            Apply(1f);
        }

        /// <summary>Lance le dépliage (true) ou le repliage (false).</summary>
        public void SetFlat(bool flat) => m_Target = flat ? 0f : 1f;

        /// <summary>Saute directement à un état (test automatique).</summary>
        public void Snap(bool flat)
        {
            m_Target = flat ? 0f : 1f;
            Apply(m_Target);
        }

        void Update()
        {
            if (Mathf.Approximately(Fold, m_Target)) return;
            Apply(Mathf.MoveTowards(Fold, m_Target, Time.deltaTime / Duration));
        }

        void Apply(float fold)
        {
            Fold = fold;
            float e = fold * fold * (3f - 2f * fold);
            foreach (var face in m_Faces) face.Pivot.localRotation = Quaternion.AngleAxis(face.Angle * e, face.Axis);
            float scale = Mathf.Lerp(m_FlatScale, m_FoldedScale, e);
            var rotation = Quaternion.Slerp(Quaternion.identity, m_FoldedRotation, e);
            var center = Vector3.Lerp(m_FlatCenter, m_FoldedCenter, e);
            m_Container.localScale = Vector3.one * scale;
            m_Container.localRotation = rotation;
            m_Container.localPosition = -(rotation * (center * scale));
        }

        /// <summary>Centre des sommets pour un état (en unités du patron), et boîte qui les contient.</summary>
        Vector3 Measure(float fold, out Bounds bounds)
        {
            foreach (var face in m_Faces) face.Pivot.localRotation = Quaternion.AngleAxis(face.Angle * fold, face.Axis);
            bounds = new Bounds();
            bool first = true;
            Vector3 sum = Vector3.zero;
            int count = 0;
            foreach (var filter in m_Root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.name != "Face") continue;
                foreach (var v in filter.sharedMesh.vertices)
                {
                    var p = m_Root.InverseTransformPoint(filter.transform.TransformPoint(v));
                    sum += p;
                    count++;
                    if (first) { bounds = new Bounds(p, Vector3.zero); first = false; }
                    else bounds.Encapsulate(p);
                }
            }
            var center = count > 0 ? sum / count : Vector3.zero;
            // À plat, on centre la boîte ; replié, le centre des sommets suffit.
            return fold < 0.5f ? bounds.center : center;
        }

        // ---------- Construction ----------

        static Vector2 P(float x, float y) => new Vector2(x, y);

        /// <summary>Face posée à plat (coordonnées du patron). parent = -1 pour la face de départ.</summary>
        Transform AddFace(Vector2[] polygon, int parent, Vector2 hingeA, Vector2 hingeB, float angle, Color color)
        {
            Transform pivot;
            Vector3 origin;
            if (parent < 0)
            {
                m_Root = pivot = new GameObject("Face de départ").transform;
                pivot.SetParent(m_Container, false);
                origin = Vector3.zero;
            }
            else
            {
                origin = hingeA;
                var parentPivot = m_Pivots[parent];
                pivot = new GameObject("Charnière").transform;
                pivot.SetParent(parentPivot.transform, false);
                pivot.localPosition = origin - parentPivot.origin;
                // La face tourne vers l'arrière (+z) : toutes les faces se replient du même côté.
                var axis = ((Vector3)(hingeB - hingeA)).normalized;
                var center = Vector3.zero;
                foreach (var p in polygon) center += (Vector3)p;
                center = center / polygon.Length - origin;
                if ((Quaternion.AngleAxis(90f, axis) * center).z < 0f) axis = -axis;
                m_Faces.Add(new Face { Pivot = pivot, Axis = axis, Angle = angle });
            }
            m_Pivots.Add((pivot, origin));

            var points = new Vector3[polygon.Length];
            for (int i = 0; i < polygon.Length; i++) points[i] = (Vector3)polygon[i] - origin;
            var mesh = new GameObject("Face", typeof(MeshFilter), typeof(MeshRenderer));
            mesh.transform.SetParent(pivot, false);
            mesh.GetComponent<MeshFilter>().sharedMesh = Polygon(points);
            Paint(mesh.GetComponent<MeshRenderer>(), FaceMaterial, color);
            for (int i = 0; i < points.Length; i++) Edge(pivot, points[i], points[(i + 1) % points.Length]);
            return pivot;
        }

        readonly List<(Transform transform, Vector3 origin)> m_Pivots = new List<(Transform, Vector3)>();

        static Vector2[] Rect(float x0, float y0, float x1, float y1) => new[] { P(x0, y0), P(x1, y0), P(x1, y1), P(x0, y1) };

        /// <summary>Patron en croix du pavé (le cube est un pavé de côtés égaux).</summary>
        void Box(float w, float h, float d)
        {
            float x = w / 2f, y = h / 2f;
            AddFace(Rect(-x, -y, x, y), -1, default, default, 0f, FaceA);                       // 0 : face avant
            AddFace(Rect(-x, y, x, y + d), 0, P(-x, y), P(x, y), 90f, FaceB);                    // 1 : dessus
            AddFace(Rect(-x, y + d, x, y + d + h), 1, P(-x, y + d), P(x, y + d), 90f, FaceA);    // 2 : face arrière
            AddFace(Rect(-x, -y - d, x, -y), 0, P(-x, -y), P(x, -y), 90f, FaceB);                // 3 : dessous
            AddFace(Rect(-x - d, -y, -x, y), 0, P(-x, -y), P(-x, y), 90f, FaceB);                // 4 : côté gauche
            AddFace(Rect(x, -y, x + d, y), 0, P(x, -y), P(x, y), 90f, FaceB);                    // 5 : côté droit
        }

        /// <summary>Pyramide à base carrée : la base, et un triangle sur chaque côté.</summary>
        void Pyramid(float side, float height)
        {
            float s = side / 2f;
            float slant = Mathf.Sqrt(height * height + s * s);
            // Angle entre la base et une face : la face tourne de 180° moins cet angle.
            float angle = 180f - Mathf.Atan2(height, s) * Mathf.Rad2Deg;
            AddFace(Rect(-s, -s, s, s), -1, default, default, 0f, FaceA);
            AddFace(new[] { P(-s, s), P(s, s), P(0f, s + slant) }, 0, P(-s, s), P(s, s), angle, FaceB);
            AddFace(new[] { P(s, -s), P(-s, -s), P(0f, -s - slant) }, 0, P(-s, -s), P(s, -s), angle, FaceB);
            AddFace(new[] { P(-s, -s), P(-s, s), P(-s - slant, 0f) }, 0, P(-s, -s), P(-s, s), angle, FaceB);
            AddFace(new[] { P(s, s), P(s, -s), P(s + slant, 0f) }, 0, P(s, -s), P(s, s), angle, FaceB);
        }

        /// <summary>Prisme à base triangulaire (triangle équilatéral de côté a, longueur l).</summary>
        void Prism(float a, float length)
        {
            float x = a / 2f, y = length / 2f, apex = a * Mathf.Sqrt(3f) / 2f;
            AddFace(Rect(-x, -y, x, y), -1, default, default, 0f, FaceA);
            AddFace(Rect(-x - a, -y, -x, y), 0, P(-x, -y), P(-x, y), 120f, FaceA);
            AddFace(Rect(x, -y, x + a, y), 0, P(x, -y), P(x, y), 120f, FaceA);
            AddFace(new[] { P(-x, y), P(x, y), P(0f, y + apex) }, 0, P(-x, y), P(x, y), 90f, FaceB);
            AddFace(new[] { P(x, -y), P(-x, -y), P(0f, -y - apex) }, 0, P(-x, -y), P(x, -y), 90f, FaceB);
        }

        // ---------- Dessin ----------

        static Material s_Face, s_Glow;
        static Material FaceMaterial => s_Face != null ? s_Face : s_Face = Resources.Load<Material>("GeoLab/Materiaux/Face");
        static Material GlowMaterial => s_Glow != null ? s_Glow : s_Glow = Resources.Load<Material>("GeoLab/Materiaux/Lumiere");

        /// <summary>Polygone convexe visible des deux côtés.</summary>
        static Mesh Polygon(Vector3[] points)
        {
            int n = points.Length;
            var vertices = new Vector3[n * 2];
            var triangles = new List<int>();
            for (int i = 0; i < n; i++) { vertices[i] = points[i]; vertices[i + n] = points[i]; }
            for (int i = 1; i < n - 1; i++)
            {
                triangles.AddRange(new[] { 0, i, i + 1 });
                triangles.AddRange(new[] { n, n + i + 1, n + i });
            }
            var mesh = new Mesh { name = "Face du patron", vertices = vertices, triangles = triangles.ToArray() };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Edge(Transform parent, Vector3 a, Vector3 b)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Arête";
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = (a + b) / 2f;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
            go.transform.localScale = new Vector3(0.13f, (b - a).magnitude / 2f, 0.13f);
            Paint(go.GetComponent<Renderer>(), GlowMaterial, EdgeColor);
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
    }
}
