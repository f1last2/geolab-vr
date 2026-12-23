using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GeoLab
{
    /// <summary>
    /// Panneau d'étude, à gauche du joueur : nom de la figure, leçon, propriété à retenir,
    /// et boutons pour passer d'une figure à l'autre. La figure s'affiche à droite, sur son socle.
    /// </summary>
    public class StudyPanel : MonoBehaviour
    {
        const float Width = 760f, Height = 1000f;

        GeoApp m_App;
        FigureViewer m_Viewer;
        Canvas m_Canvas;
        TextMeshProUGUI m_Topic, m_Name, m_Counter, m_Lesson, m_MoreTitle, m_More, m_Hint, m_SpinLabel, m_NetLabel, m_ListenLabel;
        Image m_MoreFrame;
        Button m_NetButton, m_ListenButton;

        Topic m_Current;
        int m_Index, m_Level;
        bool m_Intermediate;

        public void Build(GeoApp app, FigureViewer viewer)
        {
            m_App = app;
            m_Viewer = viewer;
            // Panneau tourné vers le joueur, sur sa gauche.
            m_Canvas = GeoApp.CreateCanvas("Panneau d'étude", Width, Height, new Vector3(-0.62f, 1.5f, 1.55f), Quaternion.Euler(0f, -28f, 0f), 0.00105f);
            m_Canvas.transform.SetParent(transform, true);
            var root = m_Canvas.transform;

            GeoUI.Image(root, "Fond", Width / 2f, Height / 2f, Width, Height, GeoUI.RoundedFill, new Color(0f, 0f, 0f, 0.97f));
            GeoUI.Image(root, "Cadre", Width / 2f, Height / 2f, Width + 6f, Height + 6f, GeoUI.PanelFrame, Color.white);

            m_Topic = GeoUI.GradientTitle(root, "", 34f, Width / 2f, 70f, Width - 60f, 60f);
            m_Name = GeoUI.Text(root, "", GeoUI.TechFont, 40f, Width / 2f, 150f, Width - 60f, 70f);
            m_Name.fontStyle = FontStyles.Bold;
            m_Counter = GeoUI.Text(root, "", GeoUI.BodyFont, 22f, Width / 2f, 205f, Width - 60f, 34f);
            m_Counter.color = new Color(1f, 1f, 1f, 0.6f);

            m_Lesson = GeoUI.Text(root, "", GeoUI.BodyFont, 30f, Width / 2f, 350f, Width - 90f, 190f, TextAlignmentOptions.TopLeft);

            m_MoreFrame = GeoUI.Image(root, "À retenir", Width / 2f, 525f, Width - 80f, 150f, GeoUI.FieldSprite, GeoUI.Blue);
            m_MoreTitle = GeoUI.Text(root, "À RETENIR", GeoUI.TechFont, 20f, Width / 2f, 474f, Width - 120f, 30f, TextAlignmentOptions.Left);
            m_MoreTitle.color = GeoUI.Blue;
            m_MoreTitle.fontStyle = FontStyles.Bold;
            m_More = GeoUI.Text(root, "", GeoUI.BodyFont, 27f, Width / 2f, 540f, Width - 120f, 100f, TextAlignmentOptions.TopLeft);

            m_Hint = GeoUI.Text(root, "", GeoUI.BodyFont, 21f, Width / 2f, 632f, Width - 90f, 50f);
            m_Hint.color = new Color(1f, 1f, 1f, 0.6f);

            // Écouter la leçon, et déplier le patron des solides.
            m_ListenButton = GeoUI.SecondaryButton(root, "ÉCOUTER", 200f, 702f, 300f, 66f, Listen);
            m_ListenLabel = m_ListenButton.GetComponentInChildren<TextMeshProUGUI>();
            m_ListenButton.gameObject.SetActive(GeoVoice.Supported);
            m_NetButton = GeoUI.GradientButton(root, "DÉPLIER LE PATRON", 560f, 702f, 300f, 66f, 0f, ToggleNet);
            m_NetLabel = m_NetButton.GetComponentInChildren<TextMeshProUGUI>();

            GeoUI.GradientButton(root, "PRÉCÉDENTE", 200f, 784f, 300f, 66f, 0f, () => Move(-1));
            GeoUI.GradientButton(root, "SUIVANTE", 560f, 784f, 300f, 66f, 0f, () => Move(1));
            var spin = GeoUI.SecondaryButton(root, "", 200f, 866f, 300f, 66f, ToggleSpin);
            spin.name = "Bouton ROTATION";
            m_SpinLabel = spin.GetComponentInChildren<TextMeshProUGUI>();
            GeoUI.SecondaryButton(root, "REPLACER", 560f, 866f, 300f, 66f, () => { GeoAudio.Play(GeoAudio.Click); m_Viewer.ResetPose(); });
            GeoUI.SecondaryButton(root, "RETOUR AUX THÈMES", Width / 2f, 945f, 400f, 58f, () => m_App.CloseStudy());

            m_Canvas.gameObject.SetActive(false);
            RefreshSpin();
        }

        public void Open(int level, Topic topic, bool intermediate)
        {
            m_Level = level;
            m_Current = topic;
            m_Intermediate = intermediate;
            m_Index = 0;
            m_Canvas.gameObject.SetActive(true);
            GeoTrophies.Studied(level);
            m_Hint.text = GeoApp.Touch
                ? "Glisse le doigt sur la figure pour la tourner."
                : GeoApp.Desktop
                ? "Clic gauche maintenu sur la figure pour la tourner."
                : "Vise la figure et serre la gâchette arrière pour l'attraper et la tourner.";
            ShowFigure();
        }

        public void Close()
        {
            GeoVoice.Stop();
            m_Canvas.gameObject.SetActive(false);
        }

        /// <summary>Pour le test automatique.</summary>
        public bool NetButtonVisible => m_NetButton.gameObject.activeSelf;
        public string NetButtonText => m_NetLabel.text;
        public string CurrentFigure => m_Current != null ? m_Current.Figures[m_Index].Id : "";

        void Listen()
        {
            GeoAudio.Play(GeoAudio.Click);
            var figure = m_Current.Figures[m_Index];
            string text = figure.Name + ". " + figure.Simple + (m_Intermediate ? " À retenir : " + figure.More : "");
            m_ListenLabel.text = GeoVoice.Speak(text) ? "ÉCOUTER" : "VOIX ABSENTE";
        }

        /// <summary>Déplie le solide en patron, ou le replie.</summary>
        void ToggleNet()
        {
            GeoAudio.Play(GeoAudio.Click);
            var figure = m_Current.Figures[m_Index];
            if (m_Viewer.Net == null) m_Viewer.ShowNet(figure.Id);
            bool flat = !m_Viewer.Net.Flat;
            m_Viewer.Unfold(flat);
            if (flat) GeoTrophies.Unlock("plieur");
            m_NetLabel.text = flat ? "REPLIER LE SOLIDE" : "DÉPLIER LE PATRON";
        }

        void Move(int step)
        {
            GeoAudio.Play(GeoAudio.Click);
            int count = m_Current.Figures.Length;
            m_Index = (m_Index + step + count) % count;
            ShowFigure();
        }

        void ShowFigure()
        {
            var figure = m_Current.Figures[m_Index];
            string topic = m_Current.Name == "SYMETRIES" ? "SYMÉTRIES" : m_Current.Name;
            m_Topic.text = $"NIVEAU {m_Level}  ·  {topic}";
            m_Name.text = figure.Name.ToUpper();
            m_Counter.text = $"Figure {m_Index + 1} sur {m_Current.Figures.Length}  ·  {(m_Intermediate ? "Intermédiaire" : "Débutant")}";
            m_Lesson.text = figure.Simple;
            m_More.text = figure.More;
            // La propriété « à retenir » est réservée au niveau intermédiaire.
            m_MoreFrame.gameObject.SetActive(m_Intermediate);
            m_MoreTitle.gameObject.SetActive(m_Intermediate);
            m_More.gameObject.SetActive(m_Intermediate);
            m_Viewer.Show(figure.Id, m_Intermediate);
            bool solid = NetFigure.Supports(figure.Id);
            m_NetButton.gameObject.SetActive(solid);
            // Sans patron, « Écouter » se centre : la rangée reste équilibrée.
            ((RectTransform)m_ListenButton.transform).anchoredPosition = new Vector2(solid ? 200f : Width / 2f, -702f);
            m_NetLabel.text = "DÉPLIER LE PATRON";
            m_ListenLabel.text = "ÉCOUTER";
            if (GeoSettings.Voice) GeoVoice.Speak(figure.Name + ". " + figure.Simple);
        }

        void ToggleSpin()
        {
            GeoAudio.Play(GeoAudio.Click);
            m_Viewer.AutoSpin = !m_Viewer.AutoSpin;
            RefreshSpin();
        }

        void RefreshSpin()
        {
            if (m_SpinLabel != null) m_SpinLabel.text = m_Viewer.AutoSpin ? "ROTATION : OUI" : "ROTATION : NON";
        }
    }
}
