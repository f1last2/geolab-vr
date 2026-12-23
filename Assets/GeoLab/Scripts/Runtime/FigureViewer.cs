using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace GeoLab
{
    /// <summary>
    /// Socle lumineux et figure en 3D. La figure tourne doucement ; dans le casque on l'attrape
    /// avec la gâchette arrière, sur ordinateur on la fait tourner en glissant la souris.
    /// Quand on la lâche, elle revient sur son socle.
    /// </summary>
    public class FigureViewer : MonoBehaviour
    {
        public Vector3 home = new Vector3(0.32f, 1.45f, 1.45f);
        public bool AutoSpin { get; set; } = true;

        Transform m_Holder, m_Socle;
        GameObject m_Figure;
        XRGrabInteractable m_Grab;
        BoxCollider m_Collider;
        Quaternion m_HomeRotation = Quaternion.Euler(10f, -20f, 0f);
        bool m_Dragging, m_Returning;
        Vector3 m_LastMouse;
        Coroutine m_Return;

        static FigureViewer s_Active;

        void Awake()
        {
            s_Active = this;
            BuildSocle();

            m_Holder = new GameObject("Figure en main").transform;
            m_Holder.SetPositionAndRotation(home, m_HomeRotation);
            var body = m_Holder.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            m_Collider = m_Holder.gameObject.AddComponent<BoxCollider>();

            m_Grab = m_Holder.gameObject.AddComponent<XRGrabInteractable>();
            m_Grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            m_Grab.throwOnDetach = false;
            m_Grab.trackScale = false;
            m_Grab.useDynamicAttach = true;
            m_Grab.selectExited.AddListener(_ => ReturnHome());
            m_Grab.selectEntered.AddListener(_ => { if (m_Return != null) StopCoroutine(m_Return); m_Returning = false; });
            m_Holder.gameObject.SetActive(false);
        }

        void BuildSocle()
        {
            var glow = Resources.Load<Material>("GeoLab/Materiaux/Lumiere");
            var face = Resources.Load<Material>("GeoLab/Materiaux/Face");
            m_Socle = new GameObject("Socle").transform;
            m_Socle.position = new Vector3(home.x, 0f, home.z);

            var column = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            column.name = "Colonne";
            Destroy(column.GetComponent<Collider>());
            column.transform.SetParent(m_Socle, false);
            column.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            column.transform.localScale = new Vector3(0.36f, 0.5f, 0.36f);
            Paint(column.GetComponent<Renderer>(), face, new Color(0.08f, 0.1f, 0.2f, 0.95f));

            for (int i = 0; i < 2; i++)
            {
                var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = "Anneau lumineux";
                Destroy(ring.GetComponent<Collider>());
                ring.transform.SetParent(m_Socle, false);
                // Plateau sombre, entouré d'un fin liseré lumineux.
                ring.transform.localPosition = new Vector3(0f, i == 0 ? 1.003f : 1.01f, 0f);
                ring.transform.localScale = i == 0 ? new Vector3(0.38f, 0.004f, 0.38f) : new Vector3(0.355f, 0.004f, 0.355f);
                Paint(ring.GetComponent<Renderer>(), glow, i == 0 ? GeoUI.Pink : GeoUI.Hex("#0B0E22"));
            }
            m_Socle.gameObject.SetActive(false);
        }

        static void Paint(Renderer renderer, Material material, Color color)
        {
            renderer.sharedMaterial = material;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(block);
        }

        NetFigure m_Net;
        bool m_FacePlayer;

        /// <summary>Patron affiché à la place du solide (null sinon).</summary>
        public NetFigure Net => m_Net;

        public void Show(string id, bool intermediate)
        {
            if (m_Figure != null) Destroy(m_Figure);
            m_Net = null;
            m_FacePlayer = false;
            m_Socle.gameObject.SetActive(true);
            m_Holder.gameObject.SetActive(true);
            m_Holder.SetPositionAndRotation(home, m_HomeRotation);

            m_Figure = ShapeFactory.Build(id, intermediate);
            m_Figure.transform.SetParent(m_Holder, false);

            // La zone à attraper suit la taille de la figure.
            var bounds = new Bounds(m_Holder.position, Vector3.zero);
            foreach (var r in m_Figure.GetComponentsInChildren<Renderer>())
                if (r.GetComponent<TMPro.TMP_Text>() == null && r.GetComponent<TMPro.TMP_SubMesh>() == null) bounds.Encapsulate(r.bounds);
            m_Collider.center = m_Holder.InverseTransformPoint(bounds.center);
            m_Collider.size = Vector3.Max(m_Holder.InverseTransformVector(bounds.size).Abs(), Vector3.one * 0.15f);

            StartCoroutine(PopIn(m_Figure.transform));
            GeoAudio.Play(GeoAudio.Show, 0.5f);
        }

        /// <summary>Remplace le solide par son patron, encore replié (il ressemble au solide).</summary>
        public void ShowNet(string id)
        {
            if (m_Figure != null) Destroy(m_Figure);
            m_Net = NetFigure.Build(id);
            m_Figure = m_Net.gameObject;
            m_Figure.transform.SetParent(m_Holder, false);
            m_Collider.center = Vector3.zero;
            m_Collider.size = new Vector3(0.5f, 0.5f, 0.4f);
        }

        /// <summary>Déplie (true) ou replie (false) le patron. À plat, il se tourne vers le joueur et ne tourne plus.</summary>
        public void Unfold(bool flat)
        {
            if (m_Net == null) return;
            m_Net.SetFlat(flat);
            m_FacePlayer = flat;
            if (flat && !m_Grab.isSelected) ReturnHome();
        }

        float m_CelebrateUntil;

        /// <summary>Bonne réponse au défi : la figure fait deux tours rapides.</summary>
        public void Celebrate() => m_CelebrateUntil = Time.time + 0.8f;

        public void Clear()
        {
            if (m_Figure != null) Destroy(m_Figure);
            m_Net = null;
            m_FacePlayer = false;
            m_Holder.gameObject.SetActive(false);
            m_Socle.gameObject.SetActive(false);
        }

        public void ResetPose()
        {
            if (m_Grab.isSelected) return;
            ReturnHome();
        }

        void ReturnHome()
        {
            if (m_Return != null) StopCoroutine(m_Return);
            m_Returning = false;
            m_Return = StartCoroutine(MoveHome());
        }

        IEnumerator MoveHome()
        {
            m_Returning = true;
            Vector3 from = m_Holder.position;
            Quaternion rotation = m_Holder.rotation;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                float e = t * t * (3f - 2f * t);
                m_Holder.position = Vector3.Lerp(from, home, e);
                m_Holder.rotation = Quaternion.Slerp(rotation, m_HomeRotation, e);
                yield return null;
            }
            m_Holder.SetPositionAndRotation(home, m_HomeRotation);
            m_Returning = false;
        }

        static IEnumerator PopIn(Transform figure)
        {
            for (float t = 0f; t < 1f && figure != null; t += Time.deltaTime / 0.45f)
            {
                float overshoot = 1f + 0.15f * Mathf.Sin(t * Mathf.PI);
                figure.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, t) * overshoot;
                yield return null;
            }
            if (figure != null) figure.localScale = Vector3.one;
        }

        void Update()
        {
            if (!m_Holder.gameObject.activeSelf) return;
            if (GeoApp.Desktop) MouseRotate();
            if (m_Grab.isSelected || m_Dragging || m_Returning) return;
            if (m_FacePlayer)
            {
                // Patron à plat : face au joueur, pour bien voir toutes les faces.
                m_HomeRotation = Quaternion.Slerp(m_HomeRotation, Quaternion.identity, 1f - Mathf.Exp(-5f * Time.deltaTime));
                m_Holder.rotation = m_HomeRotation;
                return;
            }
            if (Time.time < m_CelebrateUntil) m_HomeRotation = Quaternion.AngleAxis(900f * Time.deltaTime, Vector3.up) * m_HomeRotation;
            if (AutoSpin) m_HomeRotation = Quaternion.AngleAxis(25f * Time.deltaTime, Vector3.up) * m_HomeRotation;
            m_Holder.rotation = m_HomeRotation;
        }

        /// <summary>Sur écran : glisser la souris ou le doigt sur la figure la fait tourner.</summary>
        void MouseRotate()
        {
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer == null) return;
            Vector3 position = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame)
            {
                var ray = Camera.main.ScreenPointToRay(position);
                m_Dragging = m_Collider.Raycast(ray, out _, 10f);
                m_LastMouse = position;
            }
            if (pointer.press.wasReleasedThisFrame || !pointer.press.isPressed) m_Dragging = false;
            if (!m_Dragging) return;
            var delta = position - m_LastMouse;
            m_LastMouse = position;
            // Même vitesse quelle que soit la taille de l'écran.
            float speed = 480f / Mathf.Max(Screen.height, 1);
            var camera = Camera.main.transform;
            m_HomeRotation = Quaternion.AngleAxis(-delta.x * speed, Vector3.up) * Quaternion.AngleAxis(delta.y * speed, camera.right) * m_HomeRotation;
            m_Holder.rotation = m_HomeRotation;
        }

        /// <summary>Vrai si une figure est affichée à cet endroit de l'écran.</summary>
        public static bool IsFigureAt(Vector2 screenPosition)
        {
            if (s_Active == null || !s_Active.m_Holder.gameObject.activeSelf || Camera.main == null) return false;
            return s_Active.m_Collider.Raycast(Camera.main.ScreenPointToRay(screenPosition), out _, 10f);
        }
    }

    static class VectorExtensions
    {
        public static Vector3 Abs(this Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
    }
}
