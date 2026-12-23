using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GeoLab
{
    /// <summary>
    /// Dégradé bleu, violet, rose sur tout le mot, et non lettre par lettre :
    /// la couleur de chaque sommet dépend de sa position horizontale dans le texte.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class GradientText : MonoBehaviour
    {
        public Color left = GeoUI.Blue, middle = GeoUI.Purple, right = GeoUI.Pink;
        TMP_Text m_Text;

        void OnEnable()
        {
            m_Text = GetComponent<TMP_Text>();
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
            m_Text.ForceMeshUpdate();
            Apply();
        }

        void OnDisable() => TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);

        void OnTextChanged(Object changed)
        {
            if (changed == m_Text) Apply();
        }

        void Apply()
        {
            var info = m_Text.textInfo;
            if (info == null || info.characterCount == 0) return;
            float min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < info.characterCount; i++)
            {
                if (!info.characterInfo[i].isVisible) continue;
                min = Mathf.Min(min, info.characterInfo[i].bottomLeft.x);
                max = Mathf.Max(max, info.characterInfo[i].topRight.x);
            }
            if (max <= min) return;

            for (int i = 0; i < info.characterCount; i++)
            {
                var character = info.characterInfo[i];
                if (!character.isVisible) continue;
                var colors = info.meshInfo[character.materialReferenceIndex].colors32;
                var vertices = info.meshInfo[character.materialReferenceIndex].vertices;
                for (int v = 0; v < 4; v++)
                {
                    float t = Mathf.InverseLerp(min, max, vertices[character.vertexIndex + v].x);
                    colors[character.vertexIndex + v] = t < 0.5f ? Color.Lerp(left, middle, t * 2f) : Color.Lerp(middle, right, t * 2f - 1f);
                }
            }
            m_Text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }
    }

    /// <summary>Le bouton grossit légèrement quand le laser ou la souris le survole.</summary>
    public class HoverGrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        float m_Target = 1f;

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_Target = 1.05f;
            GeoAudio.Play(GeoAudio.Hover, 0.25f);
        }

        public void OnPointerExit(PointerEventData eventData) => m_Target = 1f;

        void OnDisable()
        {
            m_Target = 1f;
            transform.localScale = Vector3.one;
        }

        void Update() => transform.localScale = Vector3.one * Mathf.Lerp(transform.localScale.x, m_Target, Time.unscaledDeltaTime * 14f);
    }

    /// <summary>Garde une étiquette tournée vers le joueur.</summary>
    public class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            var camera = Camera.main;
            if (camera == null) return;
            // Écran plat : parallèle à l'écran, donc bien rond même sur les bords (pas de déformation de la perspective).
            // Casque : tourné vers les yeux du joueur.
            transform.rotation = GeoApp.Desktop ? camera.transform.rotation
                : Quaternion.LookRotation(transform.position - camera.transform.position, camera.transform.up);
        }
    }

    /// <summary>Fait tourner doucement un objet du décor sur lui-même.</summary>
    public class Spin : MonoBehaviour
    {
        public Vector3 speed = new Vector3(0f, 20f, 0f);
        public float bob, bobSpeed = 0.6f;
        Vector3 m_Start;

        void Start() => m_Start = transform.localPosition;

        void Update()
        {
            transform.Rotate(speed * Time.deltaTime, Space.Self);
            if (bob > 0f) transform.localPosition = m_Start + Vector3.up * Mathf.Sin(Time.time * bobSpeed + m_Start.x) * bob;
        }
    }

    /// <summary>Petits sons d'interface, générés par le code : aucun fichier audio à fournir.</summary>
    public static class GeoAudio
    {
        static AudioSource s_Source;
        static AudioClip s_Hover, s_Click, s_Back, s_Show, s_Success, s_Error, s_Win, s_Combo, s_Shoot;

        public static AudioClip Hover => s_Hover != null ? s_Hover : s_Hover = Tone("survol", 0.04f, 1400f, 1600f);
        public static AudioClip Click => s_Click != null ? s_Click : s_Click = Tone("clic", 0.09f, 700f, 1100f);
        public static AudioClip Back => s_Back != null ? s_Back : s_Back = Tone("retour", 0.1f, 900f, 500f);
        public static AudioClip Show => s_Show != null ? s_Show : s_Show = Tone("figure", 0.35f, 440f, 880f);

        /// <summary>Bonne réponse : deux notes qui montent.</summary>
        public static AudioClip Success => s_Success != null ? s_Success : s_Success = Notes("bonne réponse", 0.09f, 784f, 1175f);
        /// <summary>Mauvaise réponse : son grave qui descend.</summary>
        public static AudioClip Error => s_Error != null ? s_Error : s_Error = Tone("erreur", 0.3f, 260f, 140f);
        /// <summary>Mission réussie : petit arpège joyeux.</summary>
        public static AudioClip Win => s_Win != null ? s_Win : s_Win = Notes("victoire", 0.12f, 523f, 659f, 784f, 1047f, 1319f);
        /// <summary>Tir : son « piou » qui descend très vite.</summary>
        public static AudioClip Shoot => s_Shoot != null ? s_Shoot : s_Shoot = Tone("tir", 0.16f, 1800f, 350f);
        /// <summary>Combo : trois notes rapides.</summary>
        public static AudioClip Combo => s_Combo != null ? s_Combo : s_Combo = Notes("combo", 0.06f, 1047f, 1319f, 1568f);

        public static void Play(AudioClip clip, float volume = 0.6f)
        {
            if (!GeoSettings.Sound) return;
            volume *= GeoSettings.Volume(GeoSettings.SoundLevel);
            if (s_Source == null)
            {
                var go = new GameObject("Sons de l'interface");
                Object.DontDestroyOnLoad(go);
                s_Source = go.AddComponent<AudioSource>();
                s_Source.spatialBlend = 0f;
            }
            s_Source.PlayOneShot(clip, volume);
        }

        /// <summary>Suite de notes courtes, jouées l'une après l'autre.</summary>
        static AudioClip Notes(string name, float noteDuration, params float[] frequencies)
        {
            const int rate = 44100;
            int per = Mathf.CeilToInt(noteDuration * rate);
            var data = new float[per * frequencies.Length + rate / 10];
            for (int n = 0; n < frequencies.Length; n++)
            {
                // La dernière note dure plus longtemps.
                int length = n == frequencies.Length - 1 ? per + rate / 10 : per;
                for (int i = 0; i < length; i++)
                {
                    float t = i / (float)length;
                    float envelope = Mathf.Min(1f, t * 30f) * (1f - t);
                    float time = i / (float)rate;
                    data[n * per + i] += (Mathf.Sin(2f * Mathf.PI * frequencies[n] * time) + 0.3f * Mathf.Sin(4f * Mathf.PI * frequencies[n] * time)) * envelope * 0.35f;
                }
            }
            var clip = AudioClip.Create(name, data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Bip doux qui glisse d'une fréquence à l'autre.</summary>
        static AudioClip Tone(string name, float duration, float from, float to)
        {
            const int rate = 44100;
            int count = Mathf.CeilToInt(duration * rate);
            var data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                phase += 2f * Mathf.PI * Mathf.Lerp(from, to, t) / rate;
                float envelope = Mathf.Min(1f, t * 20f) * (1f - t) * (1f - t);
                data[i] = Mathf.Sin(phase) * envelope * 0.5f;
            }
            var clip = AudioClip.Create(name, count, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}

namespace GeoLab
{
    /// <summary>
    /// Effets du défi : étincelles, confettis et texte de points qui s'envole.
    /// Tout est créé par le code avec le matériau lumineux des figures.
    /// </summary>
    public static class Fx
    {
        static Material s_Glow;
        static Material Glow => s_Glow != null ? s_Glow : s_Glow = Resources.Load<Material>("GeoLab/Materiaux/Lumiere");

        static readonly Color[] Party = { GeoUI.Blue, GeoUI.Purple, GeoUI.Pink, QuizColors.Good, QuizColors.Gold };

        /// <summary>Gerbe d'étincelles qui partent dans tous les sens.</summary>
        public static void Sparks(Vector3 position, Color color, int count = 18, float speed = 1.2f)
        {
            var root = new GameObject("Étincelles").AddComponent<Particles>();
            root.transform.position = position;
            for (int i = 0; i < count; i++)
                root.Add(PrimitiveType.Sphere, i % 3 == 0 ? Color.white : color, 0.025f, Random.onUnitSphere * speed * Random.Range(0.6f, 1.2f), 0f, 0.7f);
        }

        /// <summary>Pluie de confettis colorés au-dessus du joueur.</summary>
        public static void Confetti(Vector3 center, int count = 90)
        {
            var root = new GameObject("Confettis").AddComponent<Particles>();
            root.transform.position = center;
            for (int i = 0; i < count; i++)
            {
                var velocity = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.4f, 1.3f), Random.Range(-0.4f, 0.4f));
                root.Add(PrimitiveType.Cube, Party[i % Party.Length], Random.Range(0.025f, 0.045f), velocity, 1.2f, 3.2f);
            }
        }

        /// <summary>Petite boule lumineuse (le projectile du défi).</summary>
        public static Transform Orb(Vector3 position, Color color, float size)
        {
            var orb = Piece(PrimitiveType.Sphere, color);
            orb.position = position;
            orb.localScale = Vector3.one * size;
            orb.name = "Projectile";
            return orb;
        }

        /// <summary>Barre lumineuse entre deux points (rails, sol, anneau du manège).</summary>
        public static Transform Bar(Transform parent, Vector3 from, Vector3 to, Color color, float radius = 0.008f)
        {
            var bar = Piece(PrimitiveType.Cylinder, color);
            bar.SetParent(parent, false);
            bar.position = (from + to) / 2f;
            bar.up = (to - from).normalized;
            bar.localScale = new Vector3(radius * 2f, (to - from).magnitude / 2f, radius * 2f);
            bar.name = "Barre";
            return bar;
        }

        static Transform Piece(PrimitiveType type, Color color)
        {
            var piece = GameObject.CreatePrimitive(type);
            Object.Destroy(piece.GetComponent<Collider>());
            var renderer = piece.GetComponent<Renderer>();
            renderer.sharedMaterial = Glow;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(block);
            return piece.transform;
        }

        /// <summary>Texte qui monte et s'efface, par exemple « +150 ».</summary>
        public static void FloatingText(Vector3 position, string text, Color color, float size = 0.09f)
        {
            var label = new GameObject("Points " + text).AddComponent<TMPro.TextMeshPro>();
            // Chiffres en Montserrat : le zéro des polices techniques est barré (on dirait Ø).
            label.font = GeoUI.BodyFont;
            label.fontStyle = TMPro.FontStyles.Bold;
            label.text = text;
            label.fontSize = 10f;
            label.color = color;
            label.alignment = TMPro.TextAlignmentOptions.Center;
            label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            label.rectTransform.sizeDelta = new Vector2(30f, 6f);
            label.transform.position = position;
            label.transform.localScale = Vector3.one * size;
            label.gameObject.AddComponent<Billboard>();
            label.gameObject.AddComponent<RiseAndFade>();
        }

        /// <summary>Petits morceaux qui volent, tombent un peu et rétrécissent.</summary>
        class Particles : MonoBehaviour
        {
            readonly System.Collections.Generic.List<(Transform t, Vector3 v, float size)> m_Items = new();
            float m_Gravity, m_Life, m_Age;

            public void Add(PrimitiveType type, Color color, float size, Vector3 velocity, float gravity, float life)
            {
                var piece = GameObject.CreatePrimitive(type);
                Object.Destroy(piece.GetComponent<Collider>());
                piece.transform.SetParent(transform, false);
                piece.transform.localScale = Vector3.one * size;
                piece.transform.rotation = Random.rotation;
                var renderer = piece.GetComponent<Renderer>();
                renderer.sharedMaterial = Glow;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var block = new MaterialPropertyBlock();
                block.SetColor("_BaseColor", color);
                renderer.SetPropertyBlock(block);
                m_Items.Add((piece.transform, velocity, size));
                m_Gravity = gravity;
                m_Life = life;
            }

            void Update()
            {
                m_Age += Time.deltaTime;
                float k = Mathf.Clamp01(m_Age / m_Life);
                for (int i = 0; i < m_Items.Count; i++)
                {
                    var (t, v, size) = m_Items[i];
                    v += Vector3.down * m_Gravity * Time.deltaTime;
                    v *= 1f - 1.5f * Time.deltaTime;
                    t.position += v * Time.deltaTime;
                    t.Rotate(200f * Time.deltaTime, 140f * Time.deltaTime, 0f);
                    t.localScale = Vector3.one * size * (1f - k * k);
                    m_Items[i] = (t, v, size);
                }
                if (m_Age >= m_Life) Destroy(gameObject);
            }
        }

        class RiseAndFade : MonoBehaviour
        {
            TMPro.TMP_Text m_Text;
            float m_Age;
            void Awake() => m_Text = GetComponent<TMPro.TMP_Text>();
            void Update()
            {
                m_Age += Time.deltaTime;
                transform.position += Vector3.up * 0.25f * Time.deltaTime;
                m_Text.alpha = 1f - Mathf.Clamp01((m_Age - 0.6f) / 0.6f);
                if (m_Age > 1.2f) Destroy(gameObject);
            }
        }
    }

    /// <summary>Couleurs du défi.</summary>
    public static class QuizColors
    {
        public static readonly Color Good = GeoUI.Hex("#2ECC71");
        public static readonly Color Bad = GeoUI.Hex("#FF4D4D");
        public static readonly Color Gold = GeoUI.Hex("#FFC83D");
    }
}
