using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GeoLab
{
    /// <summary>
    /// Bulle-réponse du défi : un disque lumineux qui flotte à côté de la figure.
    /// On la vise au laser, on clique dessus ou on la touche du doigt.
    /// C'est un petit panneau d'interface : les trois façons de jouer marchent sans code en plus.
    /// </summary>
    public class AnswerBubble : MonoBehaviour
    {
        const float Size = 240f, CanvasScale = 0.00105f;

        Image m_Glow, m_Disc, m_Ring;
        TextMeshProUGUI m_Label, m_Key;
        Button m_Button;
        Vector3 m_Home;
        float m_Phase, m_AppearAt, m_Shake, m_Target = 1f, m_Current, m_MotionScale = 1f;
        Color m_GlowColor = new Color(1f, 0.04f, 0.55f, 0.18f);
        bool m_Bursting;

        public bool Interactable { set => m_Button.interactable = value; }

        /// <summary>Le mini-jeu déplace la bulle : nouvelle position, et taille réduite quand elle entre ou sort du jeu.</summary>
        public void SetHome(Vector3 position, float scale = 1f)
        {
            m_Home = position;
            m_MotionScale = scale;
        }

        /// <summary>Couleur du halo, différente pour chaque mini-jeu.</summary>
        public void SetGlow(Color color) => m_GlowColor = new Color(color.r, color.g, color.b, 0.3f);
        public Vector3 Center => transform.position;
        /// <summary>Le disque cliquable (utilisé par le test automatique).</summary>
        public GameObject Target => m_Disc.gameObject;
        /// <summary>Taille actuelle de la bulle (0 : invisible, 1 : normale).</summary>
        public float VisibleScale => gameObject.activeSelf ? Mathf.Max(m_Current, 0f) * m_MotionScale : 0f;

        public static AnswerBubble Create(Transform parent, Vector3 position, UnityAction onClick)
        {
            var canvas = GeoApp.CreateCanvas("Bulle-réponse", Size, Size, position, Quaternion.identity, CanvasScale);
            canvas.transform.SetParent(parent, true);
            canvas.gameObject.AddComponent<Billboard>();
            var bubble = canvas.gameObject.AddComponent<AnswerBubble>();
            bubble.Build(onClick);
            bubble.m_Home = position;
            bubble.m_Phase = Random.Range(0f, 10f);
            return bubble;
        }

        void Build(UnityAction onClick)
        {
            var root = transform;
            m_Glow = Simple(GeoUI.Image(root, "Halo", Size / 2f, Size / 2f, Size + 30f, Size + 30f, GeoUI.DiscSprite, m_GlowColor));
            m_Disc = Simple(GeoUI.Image(root, "Bulle", Size / 2f, Size / 2f, Size - 20f, Size - 20f, GeoUI.BubbleSprite, Color.white));
            m_Disc.raycastTarget = true;
            m_Button = m_Disc.gameObject.AddComponent<Button>();
            m_Button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = m_Button.colors;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            colors.selectedColor = Color.white;
            colors.disabledColor = Color.white;
            m_Button.colors = colors;
            m_Button.onClick.AddListener(onClick);
            m_Disc.gameObject.AddComponent<HoverGrow>();

            float inner = Size - 20f;
            m_Ring = Simple(GeoUI.Image(m_Disc.transform, "Anneau", inner / 2f, inner / 2f, inner, inner, GeoUI.RingSprite, new Color(1f, 1f, 1f, 0.85f)));
            m_Label = GeoUI.Text(m_Disc.transform, "", GeoUI.BodyFont, 32f, inner / 2f, inner / 2f, inner - 50f, inner - 70f);
            m_Label.fontStyle = FontStyles.Bold;
            m_Label.enableAutoSizing = true;
            m_Label.fontSizeMin = 17f;
            m_Label.fontSizeMax = 40f;

            // Numéro de la touche du clavier, en haut de la bulle (mode ordinateur).
            m_Key = GeoUI.Text(m_Disc.transform, "", GeoUI.TechFont, 22f, inner / 2f, 26f, 60f, 30f);
            m_Key.color = new Color(1f, 1f, 1f, 0.75f);
            m_Key.fontStyle = FontStyles.Bold;
        }

        static Image Simple(Image image)
        {
            image.type = Image.Type.Simple;
            return image;
        }

        /// <summary>Nouvelle réponse : la bulle apparaît en rebondissant, après un petit délai.</summary>
        public void Show(string text, float delay, string key = "")
        {
            gameObject.SetActive(true);
            m_Label.text = text;
            m_Key.text = key;
            m_Disc.sprite = GeoUI.BubbleSprite;
            m_Disc.color = Color.white;
            m_Ring.color = new Color(1f, 1f, 1f, 0.85f);
            m_Glow.color = m_GlowColor;
            m_Label.color = Color.white;
            m_AppearAt = Time.time + delay;
            m_Current = 0f;
            m_Target = 1f;
            m_MotionScale = 1f;
            m_Shake = 0f;
            m_Bursting = false;
            m_Button.interactable = true;
        }

        public void Hide() => gameObject.SetActive(false);

        /// <summary>Bonne réponse : la bulle devient verte. Si c'est celle qui a été choisie, elle éclate.</summary>
        public void MarkGood(bool burst)
        {
            Paint(QuizColors.Good);
            if (!burst) return;
            m_Bursting = true;
            m_Current = 1.35f;
            Fx.Sparks(Center, QuizColors.Good, 26, 1.4f);
        }

        /// <summary>Mauvaise réponse choisie : la bulle devient rouge et tremble.</summary>
        public void MarkWrong()
        {
            Paint(QuizColors.Bad);
            m_Shake = 0.5f;
            Fx.Sparks(Center, QuizColors.Bad, 10, 0.6f);
        }

        /// <summary>Les autres bulles s'effacent un peu.</summary>
        public void Dim()
        {
            m_Disc.color = new Color(1f, 1f, 1f, 0.25f);
            m_Ring.color = new Color(1f, 1f, 1f, 0.2f);
            m_Glow.color = Color.clear;
            m_Label.color = new Color(1f, 1f, 1f, 0.35f);
            m_Target = 0.8f;
        }

        void Paint(Color color)
        {
            m_Disc.sprite = GeoUI.DiscSprite;
            m_Disc.color = new Color(color.r, color.g, color.b, 0.9f);
            m_Ring.color = Color.white;
            m_Glow.color = new Color(color.r, color.g, color.b, 0.35f);
            m_Target = 1.12f;
        }

        void Update()
        {
            float t = (Time.time - m_AppearAt) / 0.4f;
            if (t < 0f) { transform.localScale = Vector3.zero; return; }

            if (m_Bursting)
            {
                // La bulle choisie gonfle puis disparaît dans les étincelles.
                m_Current = Mathf.MoveTowards(m_Current, 0f, Time.deltaTime * 4f);
            }
            else if (t < 1f)
            {
                // Apparition avec un petit rebond.
                const float back = 1.9f;
                float u = t - 1f;
                m_Current = 1f + (back + 1f) * u * u * u + back * u * u;
            }
            else m_Current = Mathf.Lerp(m_Current, m_Target, Time.deltaTime * 10f);

            // Flottement doux, et tremblement après une erreur.
            var offset = Vector3.up * Mathf.Sin(Time.time * 1.7f + m_Phase) * 0.018f;
            if (m_Shake > 0f)
            {
                m_Shake -= Time.deltaTime;
                offset += Vector3.right * Mathf.Sin(Time.time * 60f) * 0.02f * (m_Shake / 0.5f);
            }
            transform.position = m_Home + offset;
            transform.localScale = Vector3.one * CanvasScale * Mathf.Max(m_Current, 0f) * m_MotionScale;
        }
    }
}
