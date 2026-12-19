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
            transform.rotation = Quaternion.LookRotation(transform.position - camera.transform.position, camera.transform.up);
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
        static AudioClip s_Hover, s_Click, s_Back, s_Show;

        public static AudioClip Hover => s_Hover != null ? s_Hover : s_Hover = Tone("survol", 0.04f, 1400f, 1600f);
        public static AudioClip Click => s_Click != null ? s_Click : s_Click = Tone("clic", 0.09f, 700f, 1100f);
        public static AudioClip Back => s_Back != null ? s_Back : s_Back = Tone("retour", 0.1f, 900f, 500f);
        public static AudioClip Show => s_Show != null ? s_Show : s_Show = Tone("figure", 0.35f, 440f, 880f);

        public static void Play(AudioClip clip, float volume = 0.6f)
        {
            if (s_Source == null)
            {
                var go = new GameObject("Sons de l'interface");
                Object.DontDestroyOnLoad(go);
                s_Source = go.AddComponent<AudioSource>();
                s_Source.spatialBlend = 0f;
            }
            s_Source.PlayOneShot(clip, volume);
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
