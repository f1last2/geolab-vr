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
        const float ButtonWidth = 320f, ColumnLeft = Width / 2f - 170f, ColumnRight = Width / 2f + 170f;

        GeoApp m_App;
        FigureViewer m_Viewer;
        Canvas m_Canvas;
        TextMeshProUGUI m_Topic, m_Name, m_Counter, m_Lesson, m_MoreTitle, m_More, m_Hint, m_SpinLabel, m_NetLabel, m_ListenLabel;
        Image m_MoreFrame;
        Button m_NetButton, m_ListenButton, m_Previous, m_Next, m_Back, m_Retry;
        TextMeshProUGUI m_NextLabel;
        bool m_FromQuiz;
        RectTransform m_Dots;
        readonly System.Collections.Generic.List<Image> m_DotImages = new System.Collections.Generic.List<Image>();

        /// <summary>Phrase montrée quand le patron est déplié.</summary>
        static string NetText(string id) => id switch
        {
            "cube" => "Le patron du cube : 6 carrés identiques. En les repliant, on retrouve le cube.",
            "pave" => "Le patron du pavé droit : 6 rectangles, identiques deux par deux.",
            "pyramide" => "Le patron de la pyramide : 1 carré pour la base et 4 triangles identiques.",
            _ => "Le patron du prisme : 2 triangles pour les bases et 3 rectangles.",
        };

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

            // Haut : thème, nom de la figure (une seule ligne), compteur et pastilles.
            m_Topic = GeoUI.GradientTitle(root, "", 34f, Width / 2f, 66f, Width - 60f, 56f);
            m_Name = GeoUI.Text(root, "", GeoUI.TechFont, 40f, Width / 2f, 136f, Width - 60f, 60f);
            m_Name.fontStyle = FontStyles.Bold;
            m_Name.textWrappingMode = TextWrappingModes.NoWrap;
            m_Name.enableAutoSizing = true;
            m_Name.fontSizeMin = 24f;
            m_Name.fontSizeMax = 40f;
            m_Counter = GeoUI.Text(root, "", GeoUI.BodyFont, 22f, Width / 2f, 186f, Width - 60f, 32f);
            m_Counter.color = new Color(1f, 1f, 1f, 0.6f);
            // Pastilles : une par figure du thème, la figure affichée en rose.
            m_Dots = GeoUI.Rect(root, "Pastilles", Width / 2f, 218f, Width - 60f, 14f);

            // Milieu : la leçon, puis l'encadré (comment faire / à retenir).
            m_Lesson = GeoUI.Text(root, "", GeoUI.BodyFont, 30f, Width / 2f, 312f, Width - 90f, 140f, TextAlignmentOptions.TopLeft);
            m_Lesson.enableAutoSizing = true;
            m_Lesson.fontSizeMin = 20f;

            m_MoreFrame = GeoUI.Image(root, "À retenir", Width / 2f, 474f, Width - 80f, 156f, GeoUI.FieldSprite, GeoUI.Blue);
            m_MoreTitle = GeoUI.Text(root, "À RETENIR", GeoUI.TechFont, 20f, Width / 2f, 418f, Width - 120f, 30f, TextAlignmentOptions.Left);
            m_MoreTitle.color = GeoUI.Blue;
            m_MoreTitle.fontStyle = FontStyles.Bold;
            m_More = GeoUI.Text(root, "", GeoUI.BodyFont, 25f, Width / 2f, 494f, Width - 120f, 106f, TextAlignmentOptions.TopLeft);
            m_More.enableAutoSizing = true;
            m_More.fontSizeMin = 16f;

            m_Hint = GeoUI.Text(root, "", GeoUI.BodyFont, 20f, Width / 2f, 577f, Width - 90f, 38f);
            m_Hint.color = new Color(1f, 1f, 1f, 0.6f);

            // Bas : trois rangées de deux boutons de même taille, puis le retour.
            m_ListenButton = GeoUI.SecondaryButton(root, "ÉCOUTER", ColumnLeft, 648f, ButtonWidth, 64f, Listen);
            m_ListenLabel = m_ListenButton.GetComponentInChildren<TextMeshProUGUI>();
            m_ListenButton.gameObject.SetActive(GeoVoice.Supported);
            m_NetButton = GeoUI.GradientButton(root, "DÉPLIER LE PATRON", ColumnRight, 648f, ButtonWidth, 64f, 0f, ToggleNet);
            m_NetLabel = m_NetButton.GetComponentInChildren<TextMeshProUGUI>();

            m_Previous = GeoUI.GradientButton(root, "PRÉCÉDENTE", ColumnLeft, 728f, ButtonWidth, 64f, 0f, () => Move(-1));
            m_Next = GeoUI.GradientButton(root, "SUIVANTE", ColumnRight, 728f, ButtonWidth, 64f, 0f, NextOrFinish);
            m_NextLabel = m_Next.GetComponentInChildren<TextMeshProUGUI>();
            m_Previous.gameObject.AddComponent<CanvasGroup>();
            m_Next.gameObject.AddComponent<CanvasGroup>();
            var spin = GeoUI.SecondaryButton(root, "", ColumnLeft, 808f, ButtonWidth, 64f, ToggleSpin);
            spin.name = "Bouton ROTATION";
            m_SpinLabel = spin.GetComponentInChildren<TextMeshProUGUI>();
            GeoUI.SecondaryButton(root, "REPLACER", ColumnRight, 808f, ButtonWidth, 64f, () => { GeoAudio.Play(GeoAudio.Click); m_Viewer.ResetPose(); });
            m_Back = GeoUI.SecondaryButton(root, "RETOUR AUX THÈMES", Width / 2f, 910f, ButtonWidth, 58f, () => m_App.CloseStudy());
            // Leçon ouverte depuis un défi raté : on peut relancer le défi tout de suite.
            m_Retry = GeoUI.GradientButton(root, "RELANCER LE DÉFI", ColumnRight, 910f, ButtonWidth, 58f, 0f, () => m_App.StartQuizFromStudy(true));

            m_Canvas.gameObject.SetActive(false);
            RefreshSpin();
        }

        /// <param name="fromQuiz">Ouverte par « Revoir la leçon » après un défi raté.</param>
        public void Open(int level, Topic topic, bool intermediate, int start = 0, bool fromQuiz = false)
        {
            m_FromQuiz = fromQuiz;
            m_Level = level;
            m_Current = topic;
            m_Intermediate = intermediate;
            m_Index = Mathf.Clamp(start, 0, topic.Figures.Length - 1);
            float scale = GeoSettings.LargeText ? 1.15f : 1f;
            m_Lesson.fontSizeMax = 30f * scale;
            m_More.fontSizeMax = 25f * scale;
            m_Hint.fontSize = 20f * scale;
            m_Retry.gameObject.SetActive(fromQuiz);
            ((RectTransform)m_Back.transform).anchoredPosition = new Vector2(fromQuiz ? ColumnLeft : Width / 2f, -910f);
            BuildDots();
            m_Canvas.gameObject.SetActive(true);
            GeoTrophies.Studied(level);
            m_Hint.text = GeoApp.Touch
                ? "Glisse le doigt sur la figure pour la tourner."
                : GeoApp.Desktop
                ? "Garde le clic gauche appuyé sur la figure et bouge la souris pour la tourner."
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
        public bool PreviousEnabled => m_Previous.interactable;
        public bool NextEnabled => m_Next.interactable;
        public string NextText => m_NextLabel.text;
        public bool RetryVisible => m_Retry.gameObject.activeSelf;
        public string MoreText => m_More.text;
        public string LessonText => m_Lesson.text;
        public bool Visible => m_Canvas.gameObject.activeSelf;

        void BuildDots()
        {
            foreach (Transform child in m_Dots) Destroy(child.gameObject);
            m_DotImages.Clear();
            int count = m_Current.Figures.Length;
            float total = count * 14f + (count - 1) * 10f, start = (Width - 60f) / 2f - total / 2f + 7f;
            for (int i = 0; i < count; i++)
                m_DotImages.Add(GeoUI.Image(m_Dots, "Pastille", start + i * 24f, 7f, 14f, 14f, GeoUI.DiscSprite, Color.white));
        }

        /// <summary>Bouton grisé : il prend le style secondaire et pâlit, pour qu'on voie qu'il ne marche pas.</summary>
        static void SetEnabled(Button button, bool enabled)
        {
            button.interactable = enabled;
            GeoUI.SetButtonStyle(button, enabled);
            button.GetComponent<CanvasGroup>().alpha = enabled ? 1f : 0.4f;
        }

        /// <summary>Thème suivant du même niveau (null pour le dernier thème).</summary>
        Topic NextTopic()
        {
            var topics = GeoContent.Levels[m_Level];
            int i = System.Array.IndexOf(topics, m_Current);
            return i >= 0 && i < topics.Length - 1 ? topics[i + 1] : null;
        }

        /// <summary>« Suivante » ; sur la dernière figure : thème suivant, ou le défi après le dernier thème.</summary>
        void NextOrFinish()
        {
            if (m_Index < m_Current.Figures.Length - 1) { Move(1); return; }
            if (m_FromQuiz) return;
            GeoAudio.Play(GeoAudio.Click);
            var next = NextTopic();
            if (next != null && !m_FromQuiz) Open(m_Level, next, m_Intermediate);
            else m_App.StartQuizFromStudy(m_FromQuiz);
        }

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
            // La leçon explique le patron tant qu'il est déplié ; l'encadré dit comment le replier.
            m_Lesson.text = flat ? NetText(figure.Id) : figure.Simple;
            if (!m_Intermediate) m_More.text = flat
                ? $"Voici les faces à plat. {Verb("Touche", "Clique sur", "Appuie sur")} « Replier le solide » pour le reconstruire."
                : HowText(true);
        }

        void Move(int step)
        {
            GeoAudio.Play(GeoAudio.Click);
            int index = m_Index + step;
            if (index < 0 || index >= m_Current.Figures.Length) return;
            m_Index = index;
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
            bool solid = NetFigure.Supports(figure.Id);
            // Intermédiaire : la propriété « à retenir ». Débutant : l'encadré explique comment manipuler la figure.
            m_MoreTitle.text = m_Intermediate ? "À RETENIR" : "COMMENT FAIRE";
            m_More.text = m_Intermediate ? figure.More : HowText(solid);
            m_Hint.gameObject.SetActive(m_Intermediate);
            m_Viewer.Show(figure.Id, m_Intermediate);
            SetEnabled(m_Previous, m_Index > 0);
            // Le bouton de droite n'est jamais bloqué : sur la dernière figure, il mène à la suite.
            bool last = m_Index == m_Current.Figures.Length - 1;
            // Après un défi raté, « Relancer le défi » est déjà en bas : pas de deuxième bouton qui fait la même chose.
            SetEnabled(m_Next, !(last && m_FromQuiz));
            m_NextLabel.text = !last || m_FromQuiz ? "SUIVANTE" : NextTopic() != null ? "THÈME SUIVANT" : "FAIRE LE DÉFI";
            for (int i = 0; i < m_DotImages.Count; i++)
                m_DotImages[i].color = i == m_Index ? GeoUI.Pink : i < m_Index ? new Color(1f, 1f, 1f, 0.7f) : new Color(1f, 1f, 1f, 0.25f);
            m_NetButton.gameObject.SetActive(solid);
            // Sans patron, « Écouter » se centre : la rangée reste équilibrée.
            ((RectTransform)m_ListenButton.transform).anchoredPosition = new Vector2(solid ? ColumnLeft : Width / 2f, -648f);
            m_NetLabel.text = "DÉPLIER LE PATRON";
            m_ListenLabel.text = "ÉCOUTER";
            if (GeoSettings.Voice) GeoVoice.Speak(figure.Name + ". " + figure.Simple);
        }

        /// <summary>Consigne de l'encadré pour les débutants, avec le bon verbe pour l'appareil.</summary>
        string HowText(bool solid) => m_Hint.text + (solid ? $" {Verb("Touche", "Clique sur", "Appuie sur")} « Déplier le patron » pour voir ses faces à plat." : "");

        static string Verb(string touch, string desktop, string headset) => GeoApp.Touch ? touch : GeoApp.Desktop ? desktop : headset;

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
