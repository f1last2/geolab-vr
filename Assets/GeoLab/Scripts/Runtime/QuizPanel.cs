using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GeoLab
{
    /// <summary>
    /// Le défi de fin de niveau, sous forme de mini-jeu (un par niveau, voir GeoQuiz.Game) :
    /// - intro avec la règle du jeu, puis compte à rebours 3, 2, 1, GO ;
    /// - les bulles-réponses bougent (rails, pluie, manège, météores), plus vite pour les questions difficiles ;
    /// - on tire : un projectile part du joueur et fait éclater la bulle visée ;
    /// - la question s'affiche sur le panneau de gauche, la figure en 3D sur le socle ;
    /// - les 4 réponses sont des bulles qui flottent à droite : on tire sur la bonne ;
    /// - points : 100 par bonne réponse, plus un bonus de vitesse et un combo ;
    /// - à la fin : étoiles, record, et 100 % de bonnes réponses débloque le niveau suivant.
    /// </summary>
    public class QuizPanel : MonoBehaviour
    {
        const float Width = 760f, Height = 1000f;
        const int BasePoints = 100, MaxSpeedBonus = 50, ComboStep = 25, MaxCombo = 100;
        /// <summary>Durée du bonus de vitesse. Après, on peut encore répondre, sans bonus.</summary>
        const float BonusTime = 30f;

        /// <summary>Place des 4 bulles, à droite de la figure (mètres).</summary>
        static readonly Vector3[] BubblePositions =
        {
            new Vector3(0.84f, 1.72f, 1.4f), new Vector3(1.19f, 1.72f, 1.4f),
            new Vector3(0.84f, 1.37f, 1.4f), new Vector3(1.19f, 1.37f, 1.4f),
        };

        /// <summary>Centre de la zone de jeu, à droite de la figure (mètres).</summary>
        static readonly Vector3 PlayCenter = new Vector3(1.15f, 1.52f, 1.45f);

        Image m_Background;
        RectTransform m_PauseGroup;
        Button m_HintButton, m_PauseButton, m_ListenButton;
        TextMeshProUGUI m_Badges, m_ListenLabel;
        bool m_Practice, m_Paused, m_HintUsed;
        float m_PauseStart;
        int m_HintsUsed, m_LastGain;
        readonly bool[] m_Removed = new bool[4];
        const int HintCost = 50;
        RectTransform m_IntroGroup;
        TextMeshProUGUI m_IntroName, m_IntroLevel, m_IntroRule, m_IntroHow, m_Countdown;
        Button m_PlayButton;
        MiniGame m_Game;
        Transform m_Decor;
        float m_GameTime, m_Speed = 1f;
        bool m_Playing, m_Firing;
        readonly float[] m_Offsets = new float[4];

        GeoApp m_App;
        FigureViewer m_Viewer;
        Canvas m_Canvas;
        RectTransform m_QuestionGroup, m_ResultGroup, m_Steps, m_TimerFill;
        TextMeshProUGUI m_Title, m_PointsLabel, m_Combo, m_Counter, m_Question, m_Hint, m_TimerLabel, m_Feedback, m_NextLabel;
        TextMeshProUGUI m_ResultTitle, m_ResultLine, m_ResultPoints, m_Record, m_Message, m_Review, m_PrimaryLabel;
        Image[] m_Stars = new Image[3];
        Button m_Next, m_Secondary, m_RestartNow;
        string m_How = "";
        readonly AnswerBubble[] m_Bubbles = new AnswerBubble[4];
        readonly List<Image> m_StepImages = new List<Image>();

        Question[] m_Questions;
        int m_Level, m_Index, m_Correct, m_Points, m_ShownPoints, m_Streak, m_SpeedTotal;
        bool m_Intermediate, m_Answered, m_Passed, m_Open;
        float m_QuestionStart;
        readonly int[] m_Order = new int[4];
        readonly List<bool> m_Results = new List<bool>();
        readonly List<string> m_Missed = new List<string>();
        readonly List<string> m_MissedFigures = new List<string>();
        Button m_QuitButton, m_Review2, m_BackLevels, m_BackLevel, m_SoundButton, m_MusicButton;
        TextMeshProUGUI m_QuitLabel;
        float m_QuitArmedUntil;

        public void Build(GeoApp app, FigureViewer viewer)
        {
            m_App = app;
            m_Viewer = viewer;
            // Même place que le panneau d'étude : à gauche du joueur, tourné vers lui.
            m_Canvas = GeoApp.CreateCanvas("Panneau du défi", Width, Height, new Vector3(-0.62f, 1.5f, 1.55f), Quaternion.Euler(0f, -28f, 0f), 0.00105f);
            m_Canvas.transform.SetParent(transform, true);
            var root = m_Canvas.transform;

            m_Background = GeoUI.Image(root, "Fond", Width / 2f, Height / 2f, Width, Height, GeoUI.RoundedFill, new Color(0f, 0f, 0f, 0.97f));
            GeoUI.Image(root, "Cadre", Width / 2f, Height / 2f, Width + 6f, Height + 6f, GeoUI.PanelFrame, Color.white);
            m_Title = GeoUI.GradientTitle(root, "", 34f, Width / 2f, 58f, Width - 60f, 56f);

            BuildIntro(root);
            BuildQuestion(root);
            BuildResult(root);
            BuildPause(root);

            for (int i = 0; i < 4; i++)
            {
                int index = i;
                m_Bubbles[i] = AnswerBubble.Create(transform, BubblePositions[i], () => Choose(index));
                m_Bubbles[i].Hide();
            }
            m_Canvas.gameObject.SetActive(false);
        }

        void BuildIntro(Transform root)
        {
            m_IntroGroup = GeoUI.Stretch(root, "Intro du mini-jeu");
            var page = m_IntroGroup;
            var label = GeoUI.Text(page, "MINI-JEU", GeoUI.TechFont, 22f, Width / 2f, 130f, Width - 60f, 34f);
            label.color = new Color(1f, 1f, 1f, 0.6f);
            m_IntroName = GeoUI.GradientTitle(page, "", 50f, Width / 2f, 195f, Width - 40f, 70f);
            m_IntroLevel = GeoUI.Text(page, "", GeoUI.BodyFont, 24f, Width / 2f, 252f, Width - 60f, 34f);
            m_IntroLevel.color = QuizColors.Gold;
            m_IntroRule = GeoUI.Text(page, "", GeoUI.BodyFont, 30f, Width / 2f, 380f, Width - 100f, 170f);
            m_IntroRule.fontStyle = FontStyles.Bold;
            m_IntroHow = GeoUI.Text(page, "", GeoUI.BodyFont, 23f, Width / 2f, 535f, Width - 100f, 110f);
            m_IntroHow.color = new Color(1f, 1f, 1f, 0.75f);
            m_IntroHow.richText = true;
            m_Countdown = GeoUI.GradientTitle(page, "", 150f, Width / 2f, 730f, Width - 60f, 190f);
            m_PlayButton = GeoUI.GradientButton(page, "JOUER", Width / 2f, 740f, 360f, 96f, 0f, StartCountdown);
            GeoUI.SecondaryButton(page, "QUITTER LE DÉFI", Width / 2f, 945f, 360f, 58f, () => m_App.CloseQuiz(GeoApp.QuizExit.Level));
        }

        void BuildQuestion(Transform root)
        {
            m_QuestionGroup = GeoUI.Stretch(root, "Question");
            var page = m_QuestionGroup;

            var scoreLabel = GeoUI.Text(page, "SCORE", GeoUI.TechFont, 18f, Width / 2f, 108f, 300f, 28f);
            scoreLabel.color = new Color(1f, 1f, 1f, 0.6f);
            m_PointsLabel = GeoUI.GradientTitle(page, "0", 64f, Width / 2f, 160f, Width - 60f, 76f);
            // Chiffres en Montserrat : le zéro des polices techniques est barré (on dirait Ø).
            m_PointsLabel.font = GeoUI.BodyFont;
            m_PointsLabel.fontStyle = FontStyles.Bold;
            m_Combo = GeoUI.Text(page, "", GeoUI.BodyFont, 24f, Width / 2f, 214f, Width - 60f, 34f);
            m_Combo.color = QuizColors.Gold;
            m_Combo.fontStyle = FontStyles.Bold;

            m_Counter = GeoUI.Text(page, "", GeoUI.BodyFont, 23f, Width / 2f, 262f, Width - 60f, 34f);
            m_Counter.richText = true;
            m_Steps = GeoUI.Rect(page, "Progression", Width / 2f, 300f, Width - 120f, 12f);

            m_Question = GeoUI.Text(page, "", GeoUI.BodyFont, 30f, Width / 2f, 405f, Width - 90f, 160f, TextAlignmentOptions.TopLeft);
            m_Question.fontStyle = FontStyles.Bold;
            m_Hint = GeoUI.Text(page, "", GeoUI.BodyFont, 21f, Width / 2f, 515f, Width - 90f, 34f, TextAlignmentOptions.Left);
            m_Hint.color = new Color(1f, 1f, 1f, 0.6f);
            m_Hint.enableAutoSizing = true;
            m_Hint.fontSizeMin = 15f;
            m_Hint.fontSizeMax = 21f;

            m_TimerLabel = GeoUI.Text(page, "BONUS VITESSE", GeoUI.BodyFont, 17f, Width / 2f, 566f, Width - 120f, 24f, TextAlignmentOptions.Left);
            m_TimerLabel.color = QuizColors.Gold;
            GeoUI.Image(page, "Barre vide", Width / 2f, 594f, Width - 120f, 14f, GeoUI.RoundedFill, new Color(1f, 1f, 1f, 0.12f));
            var fill = GeoUI.Image(page, "Barre", 60f + (Width - 120f) / 2f, 594f, Width - 120f, 14f, GeoUI.RoundedFill, QuizColors.Gold);
            m_TimerFill = fill.rectTransform;
            m_TimerFill.pivot = new Vector2(0f, 0.5f);
            m_TimerFill.anchoredPosition = new Vector2(60f, -594f);

            m_Feedback = GeoUI.Text(page, "", GeoUI.BodyFont, 23f, Width / 2f, 690f, Width - 90f, 120f);
            m_Feedback.enableAutoSizing = true;
            m_Feedback.fontSizeMin = 17f;
            m_Feedback.richText = true;

            // Indice : retire 2 mauvaises réponses, contre 50 points.
            m_HintButton = GeoUI.SecondaryButton(page, "INDICE", Width / 2f, 830f, 440f, 76f, UseHint);
            m_HintButton.gameObject.AddComponent<CanvasGroup>();
            m_PauseButton = GeoUI.SecondaryButton(page, "PAUSE", 105f, 112f, 160f, 50f, Pause);
            m_ListenButton = GeoUI.SecondaryButton(page, "ÉCOUTER", Width - 105f, 112f, 160f, 50f, ListenQuestion);
            m_ListenLabel = m_ListenButton.GetComponentInChildren<TextMeshProUGUI>();
            m_ListenButton.gameObject.SetActive(GeoVoice.Supported);

            m_Next = GeoUI.GradientButton(page, "QUESTION SUIVANTE", Width / 2f, 805f, 440f, 70f, 0f, Next);
            // Après la première erreur d'un défi : recommencer tout de suite, sans passer par la pause.
            m_RestartNow = GeoUI.SecondaryButton(page, "RECOMMENCER LE DÉFI", Width / 2f, 885f, 440f, 54f, Restart);
            m_RestartNow.gameObject.SetActive(false);
            m_NextLabel = m_Next.GetComponentInChildren<TextMeshProUGUI>();
            // En pleine partie, il faut toucher deux fois pour quitter : un toucher à côté de « Indice » ne fait rien perdre.
            m_QuitButton = GeoUI.SecondaryButton(page, "QUITTER LE DÉFI", Width / 2f, 955f, 440f, 50f, AskQuit);
            m_QuitLabel = m_QuitButton.GetComponentInChildren<TextMeshProUGUI>();
        }

        void BuildResult(Transform root)
        {
            m_ResultGroup = GeoUI.Stretch(root, "Résultat");
            var page = m_ResultGroup;

            m_ResultTitle = GeoUI.Text(page, "", GeoUI.TechFont, 40f, Width / 2f, 150f, Width - 60f, 60f);
            m_ResultTitle.fontStyle = FontStyles.Bold;
            for (int i = 0; i < 3; i++)
                m_Stars[i] = GeoUI.Image(page, "Étoile " + (i + 1), Width / 2f + (i - 1) * 140f, i == 1 ? 250f : 270f, i == 1 ? 130f : 110f, i == 1 ? 130f : 110f, StarSprite, Color.white);
            m_ResultLine = GeoUI.Text(page, "", GeoUI.BodyFont, 28f, Width / 2f, 370f, Width - 60f, 44f);
            m_ResultLine.richText = true;
            m_ResultPoints = GeoUI.GradientTitle(page, "", 44f, Width / 2f, 432f, Width - 60f, 60f);
            m_ResultPoints.font = GeoUI.BodyFont;
            m_ResultPoints.fontStyle = FontStyles.Bold;
            m_Record = GeoUI.Text(page, "", GeoUI.TechFont, 20f, Width / 2f, 482f, Width - 60f, 30f);
            m_Record.color = QuizColors.Gold;
            m_Badges = GeoUI.Text(page, "", GeoUI.TechFont, 19f, Width / 2f, 522f, Width - 60f, 34f);
            m_Badges.color = GeoUI.Pink;
            m_Badges.fontStyle = FontStyles.Bold;
            m_Badges.textWrappingMode = TextWrappingModes.NoWrap;
            m_Badges.enableAutoSizing = true;
            m_Badges.fontSizeMin = 12f;
            m_Badges.fontSizeMax = 19f;
            m_Message = GeoUI.Text(page, "", GeoUI.BodyFont, 25f, Width / 2f, 548f, Width - 90f, 76f);
            m_Message.richText = true;
            m_Message.enableAutoSizing = true;
            m_Message.fontSizeMin = 18f;
            m_Message.fontSizeMax = 25f;
            // Les questions ratées, avec la bonne réponse.
            m_Review = GeoUI.Text(page, "", GeoUI.BodyFont, 22f, Width / 2f, 656f, Width - 80f, 128f, TextAlignmentOptions.Top);
            m_Review.color = new Color(1f, 1f, 1f, 0.85f);
            m_Review.richText = true;
            m_Review.enableAutoSizing = true;
            m_Review.fontSizeMin = 18f;
            m_Review.fontSizeMax = 22f;

            var primary = GeoUI.GradientButton(page, "", Width / 2f, 770f, 460f, 70f, 0f, PrimaryAction);
            primary.name = "Bouton ACTION DU RÉSULTAT";
            m_PrimaryLabel = primary.GetComponentInChildren<TextMeshProUGUI>();
            m_Secondary = GeoUI.SecondaryButton(page, "RETOUR AUX NIVEAUX", Width / 2f, 850f, 460f, 70f, SecondaryAction);
            m_SecondaryLabel = m_Secondary.GetComponentInChildren<TextMeshProUGUI>();
            // Revoir la leçon de la première notion ratée, ou revenir au niveau.
            m_Review2 = GeoUI.SecondaryButton(page, "REVOIR LA LEÇON", Width / 2f, 850f, 460f, 70f, ReviewLesson);
            m_BackLevel = GeoUI.SecondaryButton(page, "RETOUR AU NIVEAU", Width / 2f, 930f, 460f, 70f, () => m_App.CloseQuiz(GeoApp.QuizExit.Level));
        }

        TextMeshProUGUI m_SecondaryLabel;

        void RefreshPauseSettings()
        {
            m_SoundButton.GetComponentInChildren<TextMeshProUGUI>().text = GeoSettings.LevelName(GeoSettings.SoundLevel);
            m_MusicButton.GetComponentInChildren<TextMeshProUGUI>().text = GeoSettings.LevelName(GeoSettings.MusicLevel);
            GeoUI.SetButtonStyle(m_SoundButton, GeoSettings.SoundLevel > 0);
            GeoUI.SetButtonStyle(m_MusicButton, GeoSettings.MusicLevel > 0);
        }

        /// <summary>Premier toucher : demande de confirmation pendant 3 secondes. Deuxième : on quitte.</summary>
        void AskQuit()
        {
            if (Time.time < m_QuitArmedUntil) { m_App.CloseQuiz(GeoApp.QuizExit.Level); return; }
            m_QuitArmedUntil = Time.time + 3f;
            m_QuitLabel.text = GeoApp.Verb("TOUCHE", "CLIQUE", "APPUIE") + " ENCORE POUR QUITTER";
            m_QuitLabel.color = QuizColors.Bad;
            GeoAudio.Play(GeoAudio.Error, 0.3f);
        }

        void DisarmQuit()
        {
            m_QuitArmedUntil = 0f;
            m_QuitLabel.text = "QUITTER LE DÉFI";
            m_QuitLabel.color = Color.white;
        }

        /// <summary>Ouvre la leçon de la première figure ratée.</summary>
        void ReviewLesson()
        {
            if (m_MissedFigures.Count == 0) return;
            m_App.ReviewFigure(m_Level, m_MissedFigures[0]);
        }

        /// <summary>Menu de pause, par-dessus la question : les bulles sont cachées, le temps est arrêté.</summary>
        void BuildPause(Transform root)
        {
            m_PauseGroup = GeoUI.Stretch(root, "Pause");
            var page = m_PauseGroup;
            var veil = GeoUI.Image(page, "Voile", Width / 2f, Height / 2f, Width, Height, GeoUI.RoundedFill, new Color(0.02f, 0.01f, 0.06f, 1f));
            veil.raycastTarget = true;
            GeoUI.GradientTitle(page, "PAUSE", 80f, Width / 2f, 230f, Width - 60f, 110f);
            var info = GeoUI.Text(page, "Le temps est arrêté. Les bulles t'attendent !", GeoUI.BodyFont, 26f, Width / 2f, 330f, Width - 100f, 80f);
            info.color = new Color(1f, 1f, 1f, 0.75f);
            GeoUI.GradientButton(page, "REPRENDRE", Width / 2f, 480f, 420f, 96f, 0f, Resume);
            GeoUI.SecondaryButton(page, "RECOMMENCER", Width / 2f, 600f, 420f, 76f, Restart);
            GeoUI.SecondaryButton(page, "QUITTER LE DÉFI", Width / 2f, 700f, 420f, 76f, () => m_App.CloseQuiz(GeoApp.QuizExit.Level));
            // Réglages rapides, sans quitter la partie.
            var sound = GeoUI.Text(page, "SONS", GeoUI.TechFont, 18f, 200f, 800f, 300f, 30f);
            sound.color = new Color(1f, 1f, 1f, 0.7f);
            var music = GeoUI.Text(page, "MUSIQUE", GeoUI.TechFont, 18f, 560f, 800f, 300f, 30f);
            music.color = new Color(1f, 1f, 1f, 0.7f);
            m_SoundButton = GeoUI.SecondaryButton(page, "VOLUME DES SONS", 200f, 850f, 300f, 64f, () => { GeoSettings.SoundLevel = (GeoSettings.SoundLevel + 1) % 4; GeoAudio.Play(GeoAudio.Click); RefreshPauseSettings(); });
            m_MusicButton = GeoUI.SecondaryButton(page, "VOLUME DE LA MUSIQUE", 560f, 850f, 300f, 64f, () => { GeoSettings.MusicLevel = (GeoSettings.MusicLevel + 1) % 4; GeoAudio.Play(GeoAudio.Click); RefreshPauseSettings(); });
            m_PauseGroup.gameObject.SetActive(false);
        }

        // ---------- État, pour le test automatique ----------

        public bool IntroVisible => m_Open && m_IntroGroup.gameObject.activeSelf;
        public bool QuestionVisible => m_Open && m_QuestionGroup.gameObject.activeSelf;
        public bool ResultVisible => m_Open && m_ResultGroup.gameObject.activeSelf;
        public bool CanAnswer => m_Playing && !m_Paused && !m_Answered && !m_Firing && Time.time > m_QuestionStart;
        public bool Passed => m_Passed;
        public int CorrectCount => m_Correct;
        public int Points => m_Points;
        public int AnsweredCount => m_Results.Count;
        public string GameName => m_Game != null ? m_Game.Name : "";
        public int CorrectBubble => System.Array.IndexOf(m_Order, 0);
        public AnswerBubble Bubble(int index) => m_Bubbles[index];
        public string ResultMessage => m_Message.text;
        public string IntroLevelText => m_IntroLevel.text;
        public string PrimaryText => m_PrimaryLabel.text;
        public RectTransform PanelRect => m_Background.rectTransform;
        public bool Paused => m_Paused;
        public bool RestartVisible => m_RestartNow.gameObject.activeSelf;
        public string HintLine => m_Hint.text;
        public bool QuitArmed => Time.time < m_QuitArmedUntil;
        public string QuitText => m_QuitLabel.text;
        public string FirstMissedFigure => m_MissedFigures.Count > 0 ? m_MissedFigures[0] : "";
        public string FeedbackText => m_Feedback.text;
        public string RecordText => m_Record.text;
        public bool Practice => m_Practice;
        public float GameTime => m_GameTime;
        public int HintsUsed => m_HintsUsed;
        public int LastGain => m_LastGain;
        public bool Removed(int index) => m_Removed[index];
        public bool HintAvailable => m_HintButton.gameObject.activeInHierarchy && m_HintButton.interactable;
        public float Speed => m_Speed;
        public string BadgeText => m_Badges.text;
        public int[] QuestionDifficulties => m_Questions == null ? new int[0] : System.Array.ConvertAll(m_Questions, q => q.Difficulty);
        public string[] QuestionTexts => m_Questions == null ? new string[0] : System.Array.ConvertAll(m_Questions, q => q.Text);
        public string CurrentQuestion => m_Questions != null && m_Index < m_Questions.Length ? m_Questions[m_Index].Text : "";

        // ---------- Déroulement ----------

        public void Open(int level, bool intermediate, bool practice = false)
        {
            m_Level = level;
            m_Intermediate = intermediate;
            m_Practice = practice;
            m_Questions = practice ? GeoQuiz.Practice(level, intermediate) : GeoQuiz.Draw(level, intermediate);
            m_Index = m_Correct = m_Points = m_ShownPoints = m_Streak = m_SpeedTotal = m_HintsUsed = m_LastGain = 0;
            m_Paused = false;
            m_PauseGroup.gameObject.SetActive(false);
            GeoTrophies.TakeNew();
            m_Results.Clear();
            m_Missed.Clear();
            m_MissedLines.Clear();
            m_MissedFigures.Clear();
            float textScale = GeoSettings.LargeText ? 1.15f : 1f;
            m_Question.fontSize = 30f * textScale;
            m_Feedback.fontSize = 23f * textScale;
            m_Feedback.fontSizeMax = 23f * textScale;
            m_Game = GeoQuiz.Game(level);
            // Au niveau intermédiaire, les cibles vont un peu plus vite.
            // Le réglage « vitesse des cibles » s'ajoute par-dessus.
            m_Speed = (intermediate ? 1.25f : 1f) * GeoSettings.SpeedFactor;
            m_Title.text = practice ? $"ENTRAÎNEMENT  ·  NIVEAU {level}" : $"DÉFI  ·  NIVEAU {level}";
            m_PointsLabel.text = "0";
            string how = GeoApp.Touch ? "Touche la bonne bulle avec le doigt."
                : GeoApp.Desktop ? "Clique sur la bonne bulle, ou appuie sur sa touche (1 à 4)."
                : "Vise la bonne bulle avec le laser et appuie sur la gâchette.";
            m_How = how;
            m_Hint.text = how;
            m_IntroName.text = m_Game.Name;
            m_IntroLevel.text = practice
                ? $"Entraînement du niveau {level}  ·  questions au hasard, sans enjeu"
                : $"Défi du niveau {level}  ·  {(intermediate ? "Intermédiaire : questions plus dures, cibles plus rapides" : "Débutant")}";
            m_IntroRule.text = m_Game.Rule;
            m_IntroHow.text = practice
                ? $"{how}\n<color=#FFC83D>6 questions au hasard  ·  rien n'est enregistré</color>"
                : $"{how}\n<color=#FFC83D>6 questions  ·  100 % de bonnes réponses pour gagner</color>";
            m_Countdown.text = "";
            m_PlayButton.gameObject.SetActive(true);
            foreach (var bubble in m_Bubbles) { bubble.SetGlow(m_Game.Glow); bubble.Hide(); }
            BuildDecor();
            BuildSteps();
            m_Canvas.gameObject.SetActive(true);
            m_IntroGroup.gameObject.SetActive(true);
            m_QuestionGroup.gameObject.SetActive(false);
            m_ResultGroup.gameObject.SetActive(false);
            m_Playing = m_Firing = false;
            m_Open = true;
            // Pendant l'intro, le socle reste vide : la première figure n'arrive qu'avec la première question.
            m_Viewer.Clear();
        }

        void StartCountdown()
        {
            GeoAudio.Play(GeoAudio.Click);
            m_PlayButton.gameObject.SetActive(false);
            StartCoroutine(Countdown());
        }

        System.Collections.IEnumerator Countdown()
        {
            for (int n = 3; n >= 1; n--)
            {
                m_Countdown.text = n.ToString();
                m_Countdown.gameObject.AddComponent<PopIn>();
                GeoAudio.Play(GeoAudio.Hover, 0.9f);
                yield return new WaitForSeconds(0.7f);
                if (!m_Open) yield break;
            }
            m_Countdown.text = "GO !";
            m_Countdown.gameObject.AddComponent<PopIn>();
            GeoAudio.Play(GeoAudio.Combo, 0.6f);
            yield return new WaitForSeconds(0.6f);
            if (!m_Open) yield break;
            m_IntroGroup.gameObject.SetActive(false);
            m_QuestionGroup.gameObject.SetActive(true);
            m_Playing = true;
            ShowQuestion();
        }

        public void Close()
        {
            m_Open = false;
            m_Playing = false;
            m_Paused = false;
            m_PauseGroup.gameObject.SetActive(false);
            GeoVoice.Stop();
            StopAllCoroutines();
            if (m_Decor != null) Destroy(m_Decor.gameObject);
            m_Canvas.gameObject.SetActive(false);
            foreach (var bubble in m_Bubbles) bubble.Hide();
        }

        void Update()
        {
            if (!m_Open) return;
            // Le score défile jusqu'à sa nouvelle valeur.
            if (m_ShownPoints != m_Points)
            {
                m_ShownPoints = (int)Mathf.MoveTowards(m_ShownPoints, m_Points, Mathf.Max(4f, 600f * Time.deltaTime));
                m_PointsLabel.text = m_ShownPoints.ToString();
            }
            KeyboardShortcuts();
            if (m_QuitArmedUntil > 0f && Time.time > m_QuitArmedUntil) DisarmQuit();
            if (m_Paused) return;
            if (!m_Answered && m_QuestionGroup.gameObject.activeSelf)
                m_TimerFill.localScale = new Vector3(SpeedFactor(), 1f, 1f);
            if (m_Playing)
            {
                // Les bulles s'arrêtent dès qu'on a tiré, pour qu'on voie bien la réponse.
                if (!m_Answered) m_GameTime += Time.deltaTime * m_Speed * DifficultySpeed();
                MoveBubbles();
            }
        }

        /// <summary>Le téléphone passe en arrière-plan (appel, autre appli) : le défi se met en pause.</summary>
        void OnApplicationPause(bool paused)
        {
            if (paused) Pause();
        }

        /// <summary>Sur ordinateur : touches 1 à 4 pour les bulles, Entrée pour continuer.</summary>
        void KeyboardShortcuts()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null || !GeoApp.Desktop) return;
            // Échap (ou le bouton « retour » du téléphone) : pause.
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (m_Paused) Resume();
                else Pause();
                return;
            }
            if (m_Paused) return;
            if (m_IntroGroup.gameObject.activeSelf)
            {
                if (m_PlayButton.gameObject.activeSelf && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
                    StartCountdown();
            }
            else if (m_QuestionGroup.gameObject.activeSelf)
            {
                if (!m_Answered)
                {
                    if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame) Choose(0);
                    else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame) Choose(1);
                    else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame) Choose(2);
                    else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame) Choose(3);
                    else if (keyboard.hKey.wasPressedThisFrame) UseHint();
                }
                else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) Next();
            }
            else if (m_ResultGroup.gameObject.activeSelf && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
                PrimaryAction();
        }

        float DifficultySpeed()
        {
            if (m_Index >= m_Questions.Length) return 1f;
            int difficulty = m_Questions[m_Index].Difficulty;
            return difficulty <= 1 ? 0.75f : difficulty == 2 ? 1f : 1.35f;
        }

        // ---------- Les 4 mini-jeux ----------

        void MoveBubbles()
        {
            float t = m_GameTime;
            for (int i = 0; i < 4; i++)
            {
                Vector3 position;
                float scale = 1f;
                switch (m_Game.Kind)
                {
                    case GameKind.Forain:
                    {
                        // Deux rails : les cibles d'un rail glissent ensemble, l'autre rail va dans l'autre sens.
                        bool top = i < 2;
                        float slide = Mathf.Sin(t * 1.1f + (top ? 0f : Mathf.PI)) * 0.13f;
                        position = PlayCenter + new Vector3((i % 2 == 0 ? -0.18f : 0.18f) + slide, top ? 0.18f : -0.18f, 0f);
                        break;
                    }
                    case GameKind.Pluie:
                    {
                        // 4 couloirs ; chaque bulle tombe puis repart d'en haut.
                        const float top = 1.93f, range = 0.83f;
                        float fall = Mathf.Repeat(t * 0.12f + m_Offsets[i], 1f);
                        position = new Vector3(PlayCenter.x + (i - 1.5f) * 0.24f, top - fall * range, PlayCenter.z);
                        scale = Mathf.Clamp01(Mathf.Min(fall, 1f - fall) / 0.08f);
                        break;
                    }
                    case GameKind.Carrousel:
                    {
                        // Manège : les 4 bulles tournent autour du centre.
                        float angle = t * 0.55f + i * Mathf.PI / 2f;
                        position = PlayCenter + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.27f;
                        break;
                    }
                    default:
                    {
                        // Météores : ils arrivent du fond, passent près du joueur, puis repartent au fond.
                        const float far = 2.5f, near = 1.3f;
                        float travel = Mathf.Repeat(t * 0.16f + m_Offsets[i], 1f);
                        // Le bon météore est passé sans être détruit : le bonus vitesse fond, l'écran clignote.
                        if (m_Playing && !m_Answered && !m_Firing && m_Order[i] == 0 && travel < m_Travel[i] - 0.5f) MeteorEscaped(i);
                        m_Travel[i] = travel;
                        var lane = new Vector3(i % 2 == 0 ? -0.21f : 0.21f, i < 2 ? 0.2f : -0.2f, 0f);
                        float wobble = Mathf.Sin(t * 2f + i) * 0.03f;
                        position = new Vector3(PlayCenter.x + lane.x + wobble, PlayCenter.y + lane.y, Mathf.Lerp(far, near, travel));
                        // Un météore lointain est un peu agrandi : son texte reste lisible.
                        scale = Mathf.Clamp01(Mathf.Min(travel, 1f - travel) / 0.06f) * Mathf.Lerp(1.3f, 1f, travel);
                        break;
                    }
                }
                m_Bubbles[i].SetHome(position, scale);
            }
        }

        readonly float[] m_Travel = new float[4];
        int m_Escaped;
        public int MeteorsEscaped => m_Escaped;

        void MeteorEscaped(int index)
        {
            m_Escaped++;
            m_QuestionStart -= 6f;
            GeoAudio.Play(GeoAudio.Error, 0.35f);
            GeoHaptics.Pulse(0.4f, 0.1f);
            Fx.FloatingText(PlayCenter + new Vector3(0f, 0.36f, 0f), "-6 s", QuizColors.Bad);
            m_Hint.text = "<color=#FF4D4D>Le bon météore t'a échappé : ton bonus vitesse baisse !</color>";
            StartCoroutine(Flash());
        }

        /// <summary>Le cadre du panneau clignote en rouge une fois.</summary>
        System.Collections.IEnumerator Flash()
        {
            var flash = GeoUI.Image(m_Canvas.transform, "Éclair", Width / 2f, Height / 2f, Width + 6f, Height + 6f, GeoUI.PanelFrame, QuizColors.Bad);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.6f)
            {
                flash.color = new Color(QuizColors.Bad.r, QuizColors.Bad.g, QuizColors.Bad.b, 1f - t);
                yield return null;
            }
            Destroy(flash.gameObject);
        }

        /// <summary>Décor du mini-jeu : rails du stand de tir, sol de la pluie, anneau du manège.</summary>
        void BuildDecor()
        {
            if (m_Decor != null) Destroy(m_Decor.gameObject);
            m_Decor = new GameObject("Décor du mini-jeu").transform;
            m_Decor.SetParent(transform, false);
            var color = m_Game.Glow;
            switch (m_Game.Kind)
            {
                case GameKind.Forain:
                    Fx.Bar(m_Decor, PlayCenter + new Vector3(-0.4f, 0.06f, 0.05f), PlayCenter + new Vector3(0.44f, 0.06f, 0.05f), color);
                    Fx.Bar(m_Decor, PlayCenter + new Vector3(-0.4f, -0.30f, 0.05f), PlayCenter + new Vector3(0.44f, -0.30f, 0.05f), color);
                    break;
                case GameKind.Pluie:
                    Fx.Bar(m_Decor, new Vector3(PlayCenter.x - 0.45f, 1.05f, PlayCenter.z), new Vector3(PlayCenter.x + 0.45f, 1.05f, PlayCenter.z), color);
                    break;
                case GameKind.Carrousel:
                    for (int k = 0; k < 32; k++)
                    {
                        float a = k * Mathf.PI * 2f / 32f, b = (k + 1) * Mathf.PI * 2f / 32f;
                        Fx.Bar(m_Decor, PlayCenter + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0.04f) * 0.27f + new Vector3(0, 0, 0.04f),
                            PlayCenter + new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * 0.27f + new Vector3(0, 0, 0.04f), color, 0.006f);
                    }
                    break;
                default:
                    // Les couloirs des météores, qui partent vers le fond.
                    for (int i = 0; i < 4; i++)
                    {
                        var lane = new Vector3(i % 2 == 0 ? -0.21f : 0.21f, i < 2 ? 0.2f : -0.2f, 0f);
                        Fx.Bar(m_Decor, new Vector3(PlayCenter.x + lane.x, PlayCenter.y + lane.y - 0.14f, 1.3f),
                            new Vector3(PlayCenter.x + lane.x, PlayCenter.y + lane.y - 0.14f, 2.5f), new Color(color.r, color.g, color.b, 0.6f), 0.004f);
                    }
                    break;
            }
            for (int i = 0; i < 4; i++) m_Offsets[i] = (i * 0.27f + Random.Range(0f, 0.08f)) % 1f;
            if (m_Game.Kind == GameKind.Meteores)
            {
                // Les deux météores d'une rangée avancent côte à côte : ils ne se cachent jamais l'un l'autre.
                float start = Random.Range(0f, 0.2f);
                m_Offsets[0] = m_Offsets[1] = start;
                m_Offsets[2] = m_Offsets[3] = start + 0.5f;
            }
        }

        float SpeedFactor() => Mathf.Clamp01(1f - (Time.time - m_QuestionStart) / BonusTime);

        /// <summary>Une petite barre par question : verte si réussie, rouge si ratée.</summary>
        void BuildSteps()
        {
            foreach (Transform child in m_Steps) Destroy(child.gameObject);
            m_StepImages.Clear();
            int count = m_Questions.Length;
            float total = Width - 120f, gap = 10f, width = (total - gap * (count - 1)) / count;
            for (int i = 0; i < count; i++)
                m_StepImages.Add(GeoUI.Image(m_Steps, "Étape " + (i + 1), width / 2f + i * (width + gap), 6f, width, 12f, GeoUI.RoundedFill, Color.white));
        }

        void RefreshSteps()
        {
            for (int i = 0; i < m_StepImages.Count; i++)
                m_StepImages[i].color = i < m_Results.Count ? (m_Results[i] ? QuizColors.Good : QuizColors.Bad)
                    : i == m_Index ? Color.white : new Color(1f, 1f, 1f, 0.2f);
        }

        void ShowQuestion()
        {
            var question = m_Questions[m_Index];
            string color = question.Difficulty <= 1 ? "#2ECC71" : question.Difficulty == 2 ? "#F5B041" : "#FF4D4D";
            m_Counter.text = $"Question {m_Index + 1} sur {m_Questions.Length}  ·  <color={color}>{GeoQuiz.DifficultyName(question.Difficulty)}</color>";
            m_Question.text = question.Text;

            // Les réponses changent de bulle à chaque partie : impossible de les apprendre par cœur.
            for (int i = 0; i < 4; i++) m_Order[i] = i;
            for (int i = 3; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (m_Order[i], m_Order[j]) = (m_Order[j], m_Order[i]);
            }
            m_GameTime = Random.Range(0f, 3f);
            m_Firing = false;
            for (int i = 0; i < 4; i++) m_Travel[i] = 0f;
            MoveBubbles();
            for (int i = 0; i < 4; i++) m_Travel[i] = Mathf.Repeat(m_GameTime * 0.16f + m_Offsets[i], 1f);
            for (int i = 0; i < 4; i++)
                m_Bubbles[i].Show(question.Answers[m_Order[i]], 0.25f + i * 0.12f, GeoApp.Desktop && !GeoApp.Touch ? (i + 1).ToString() : "");

            m_Answered = false;
            m_Feedback.text = "";
            m_Combo.text = m_Streak >= 2 ? $"COMBO x{m_Streak}" : "";
            m_Next.gameObject.SetActive(false);
            m_RestartNow.gameObject.SetActive(false);
            m_Hint.text = !m_Practice && m_Missed.Count > 0 ? "Défi perdu : cette partie sert d'entraînement." : m_How;
            m_HintUsed = false;
            for (int i = 0; i < 4; i++) m_Removed[i] = false;
            m_HintButton.gameObject.SetActive(true);
            SetHintEnabled(true);
            m_HintButton.GetComponentInChildren<TextMeshProUGUI>().text = $"INDICE  (-{HintCost} POINTS)";
            DisarmQuit();
            m_PauseButton.gameObject.SetActive(true);
            m_ListenLabel.text = "ÉCOUTER";
            if (GeoSettings.Voice) ListenQuestion();
            m_TimerLabel.text = "BONUS VITESSE";
            m_TimerFill.localScale = Vector3.one;
            m_QuestionStart = Time.time + 0.6f;
            RefreshSteps();
            m_Viewer.Show(question.FigureId, false, true);
        }

        /// <summary>On tire : un projectile part du joueur vers la bulle, puis la réponse est jugée à l'impact.</summary>
        void Choose(int index)
        {
            if (m_Answered || !m_Open || !m_Playing || m_Firing || m_Paused || m_Removed[index]) return;
            m_Answered = true;
            m_HintButton.gameObject.SetActive(false);
            m_PauseButton.gameObject.SetActive(false);
            m_Firing = true;
            foreach (var bubble in m_Bubbles) bubble.Interactable = false;
            StartCoroutine(Fire(index));
        }

        System.Collections.IEnumerator Fire(int index)
        {
            var camera = Camera.main != null ? Camera.main.transform : transform;
            var start = camera.position - camera.up * 0.22f + camera.forward * 0.25f;
            var shot = Fx.Orb(start, QuizColors.Gold, 0.045f);
            GeoAudio.Play(GeoAudio.Shoot, 0.6f);
            GeoHaptics.Pulse(0.25f, 0.05f);
            float elapsed = 0f;
            const float duration = 0.22f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                shot.position = Vector3.Lerp(start, m_Bubbles[index].Center, elapsed / duration);
                yield return null;
            }
            Destroy(shot.gameObject);
            m_Firing = false;
            Resolve(index);
        }

        void Resolve(int index)
        {
            var question = m_Questions[m_Index];
            bool correct = m_Order[index] == 0;
            m_Results.Add(correct);

            for (int i = 0; i < 4; i++)
            {
                if (m_Order[i] == 0) m_Bubbles[i].MarkGood(correct && i == index);
                else if (i == index) m_Bubbles[i].MarkWrong();
                else if (m_Removed[i]) continue;
                else m_Bubbles[i].Dim();
            }

            if (correct)
            {
                m_Correct++;
                m_Streak++;
                int speed = Mathf.RoundToInt(MaxSpeedBonus * SpeedFactor());
                int combo = m_Streak >= 2 ? Mathf.Min(ComboStep * (m_Streak - 1), MaxCombo) : 0;
                int gained = BasePoints + speed + combo;
                if (m_HintUsed) gained = Mathf.Max(0, gained - HintCost);
                m_LastGain = gained;
                m_SpeedTotal += speed;
                m_Points += gained;
                Fx.FloatingText(m_Bubbles[index].Center + Vector3.up * 0.12f, "+" + gained, QuizColors.Gold);
                m_TimerLabel.text = $"BONUS VITESSE  +{speed}";
                m_Combo.text = m_Streak >= 2 ? $"COMBO x{m_Streak}  +{combo}" : "";
                m_Viewer.Celebrate();
                GeoAudio.Play(GeoAudio.Success, 0.7f);
                GeoHaptics.Pulse(0.5f, 0.12f);
                if (m_Streak >= 2) GeoAudio.Play(GeoAudio.Combo, 0.4f);
                m_Feedback.text = $"<color=#2ECC71><b>{Cheer()}</b></color> {question.Explanation}"
                    + (m_HintUsed ? $" <color=#FFC83D>(indice : -{HintCost} points)</color>" : "");
            }
            else
            {
                m_Streak = 0;
                m_Missed.Add(question.Notion);
                m_MissedLines.Add($"{question.Text}  <color=#2ECC71><b>→ {question.Answers[0]}</b></color>");
                m_MissedFigures.Add(question.FigureId);
                m_Combo.text = "";
                m_TimerLabel.text = "BONUS VITESSE";
                GeoAudio.Play(GeoAudio.Error, 0.6f);
                GeoHaptics.Pulse(0.9f, 0.3f);
                m_LastGain = 0;
                m_Feedback.text = $"<color=#FF4D4D><b>Raté !</b></color> La bonne bulle est en vert. {question.Explanation}";
                // Première erreur d'un défi : on prévient tout de suite que les 100 % ne sont plus possibles.
                if (!m_Practice && m_Missed.Count == 1 && m_Index < m_Questions.Length - 1)
                {
                    m_Feedback.text += "\n<color=#FFC83D>Les 100 % ne sont plus possibles : continue pour t'entraîner, ou recommence tout de suite.</color>";
                }
            }

            bool last = m_Index == m_Questions.Length - 1;
            m_NextLabel.text = last ? "VOIR MON RÉSULTAT" : "QUESTION SUIVANTE";
            m_Next.gameObject.SetActive(true);
            m_Hint.text = "";
            m_RestartNow.gameObject.SetActive(!m_Practice && m_Missed.Count > 0 && !last);
            RefreshSteps();
        }

        string Cheer()
        {
            string[] words = m_Streak >= 4 ? new[] { "Incroyable !", "Imbattable !", "Quelle série !" }
                : m_Streak >= 2 ? new[] { "Super !", "Encore bravo !", "Tu enchaînes !" }
                : new[] { "Bien joué !", "Bonne réponse !", "Exact !" };
            return words[Random.Range(0, words.Length)];
        }

        void Next()
        {
            if (!m_Answered || m_Firing) return;
            GeoAudio.Play(GeoAudio.Click);
            m_Index++;
            if (m_Index < m_Questions.Length) ShowQuestion();
            else ShowResult();
        }

        void ShowResult()
        {
            int total = m_Questions.Length;
            m_Passed = m_Correct == total;
            m_Playing = false;
            if (m_Decor != null) Destroy(m_Decor.gameObject);
            // 3 étoiles : tout juste et rapide ; 2 : tout juste ; 1 : au moins la moitié.
            int stars = m_Passed ? (m_SpeedTotal >= total * MaxSpeedBonus / 2 ? 3 : 2) : m_Correct * 2 >= total ? 1 : 0;
            // L'entraînement n'enregistre rien : ni progression, ni record.
            bool record = !m_Practice && GeoProgress.Record(m_Level, m_Intermediate, m_Correct, total, m_Points, stars);
            if (m_Practice) GeoTrophies.AddPractice();
            else
            {
                if (m_Passed) GeoTrophies.Unlock("premier");
                if (stars == 3) GeoTrophies.Unlock("etoiles");
                if (m_Passed && m_HintsUsed == 0) GeoTrophies.Unlock("sansindice");
                if (m_Points >= 1000) GeoTrophies.Unlock("mille");
                if (GeoProgress.AllPassed(m_Intermediate)) GeoTrophies.Unlock("champion");
            }
            var badges = GeoTrophies.TakeNew();
            m_Badges.text = badges.Count == 0 ? "" : (badges.Count == 1 ? "NOUVEAU TROPHÉE : " : "NOUVEAUX TROPHÉES : ") + string.Join(", ", badges.ConvertAll(b => b.Name));
            // Défi raté : la figure de la première erreur reste sur le socle. Réussi : place aux confettis.
            if (!m_Passed && m_MissedFigures.Count > 0) m_Viewer.Show(m_MissedFigures[0], m_Intermediate);
            else m_Viewer.Clear();
            foreach (var bubble in m_Bubbles) bubble.Hide();
            m_PointsLabel.text = m_Points.ToString();
            m_ShownPoints = m_Points;

            for (int i = 0; i < 3; i++)
            {
                m_Stars[i].color = i < stars ? QuizColors.Gold : new Color(1f, 1f, 1f, 0.15f);
                m_Stars[i].gameObject.AddComponent<PopIn>().delay = 0.3f + i * 0.25f;
            }

            m_QuestionGroup.gameObject.SetActive(false);
            m_ResultGroup.gameObject.SetActive(true);
            m_ResultTitle.text = m_Passed ? "MISSION RÉUSSIE !" : "MISSION À REFAIRE";
            m_ResultTitle.color = m_Passed ? QuizColors.Good : QuizColors.Bad;
            string percentColor = m_Passed ? "#2ECC71" : "#FF4D4D";
            m_ResultLine.text = $"{m_Correct} / {total} bonnes réponses  ·  <color={percentColor}><b>{Mathf.RoundToInt(100f * m_Correct / total)} %</b></color>";
            m_ResultPoints.text = m_Points + " points";
            int best = GeoProgress.BestPoints(m_Level, m_Intermediate);
            // Le record ne compte que les défis réussis : pas de « nouveau record » sur une mission ratée.
            m_Record.text = m_Practice ? (m_HintsUsed > 0 ? $"{m_HintsUsed} indice(s) utilisé(s)" : "")
                : record ? "NOUVEAU RECORD !" : best > 0 ? $"Record : {best} points" : "";
            m_SecondaryLabel.text = "RETOUR AUX NIVEAUX";
            bool canReview = m_MissedFigures.Count > 0 && m_App.CanReview(m_Level, m_MissedFigures[0]);

            bool lastLevel = m_Level >= GeoProgress.LevelCount;
            if (m_Practice)
            {
                m_ResultTitle.text = "ENTRAÎNEMENT TERMINÉ";
                m_ResultTitle.color = QuizColors.Gold;
                m_Message.text = m_Passed
                    ? "<b>Parfait !</b> Tu es prêt pour le défi."
                    : "Rejoue pour voir d'autres questions. L'entraînement ne compte pas pour la progression.";
                m_Review.text = ReviewText();
                m_PrimaryLabel.text = "REJOUER";
                LayoutResultButtons(false, canReview, true);
                if (m_Passed) Fx.Confetti(PlayCenter + new Vector3(0f, 0.2f, 0f), 50);
                GeoAudio.Play(m_Passed ? GeoAudio.Win : GeoAudio.Click, 0.6f);
            }
            else if (m_Passed)
            {
                m_Message.text = lastLevel
                    ? "<b>Bravo !</b> Tu as réussi tous les défis de GeoLab."
                    : $"<b>Bravo !</b> Le niveau {m_Level + 1} est débloqué.";
                m_Review.text = "";
                m_PrimaryLabel.text = lastLevel ? "RETOUR AUX NIVEAUX" : "NIVEAU SUIVANT";
                LayoutResultButtons(!lastLevel, false, false);
                Fx.Confetti(PlayCenter + new Vector3(0f, 0.2f, 0f));
                GeoAudio.Play(GeoAudio.Win, 0.7f);
            }
            else
            {
                m_Message.text = "Il faut <b>100 %</b> pour débloquer le niveau suivant. Revois la leçon, puis relance le défi.";
                m_Review.text = ReviewText();
                m_PrimaryLabel.text = "RELANCER LE DÉFI";
                LayoutResultButtons(false, canReview, true);
                GeoAudio.Play(GeoAudio.Error, 0.6f);
            }
        }

        readonly List<string> m_MissedLines = new List<string>();

        /// <summary>Questions ratées (2 au plus), avec la bonne réponse en vert.</summary>
        string ReviewText()
        {
            if (m_MissedLines.Count == 0) return "";
            var lines = m_MissedLines.GetRange(0, Mathf.Min(2, m_MissedLines.Count));
            string more = m_MissedLines.Count > 2 ? $"\n<color=#FFFFFF99>… et {m_MissedLines.Count - 2} autre(s)</color>" : "";
            return "<color=#FFC83D><b>À REVOIR</b></color>\n" + string.Join("\n", lines) + more;
        }

        public string ReviewShown => m_Review.text;

        void PrimaryAction()
        {
            if (m_Practice) { Restart(); return; }
            if (!m_Passed) { Restart(); return; }
            else if (m_Level >= GeoProgress.LevelCount) m_App.CloseQuiz(GeoApp.QuizExit.Levels);
            else m_App.CloseQuiz(GeoApp.QuizExit.NextLevel);
        }

        /// <summary>Range les boutons du résultat les uns sous les autres, sans trou.</summary>
        void LayoutResultButtons(bool backLevels, bool review, bool backLevel)
        {
            float y = 850f;
            foreach (var (button, show) in new[] { (m_Secondary, backLevels), (m_Review2, review), (m_BackLevel, backLevel) })
            {
                button.gameObject.SetActive(show);
                if (!show) continue;
                ((RectTransform)button.transform).anchoredPosition = new Vector2(Width / 2f, -y);
                y += 80f;
            }
        }

        void SecondaryAction() => m_App.CloseQuiz(m_Practice ? GeoApp.QuizExit.Level : GeoApp.QuizExit.Levels);

        // ---------- Indice, pause, voix ----------

        /// <summary>Indice : deux mauvaises réponses s'effacent. Une fois par question, contre 50 points.</summary>
        void UseHint()
        {
            if (m_HintUsed || m_Answered || !m_Playing || m_Paused || m_Firing) return;
            m_HintUsed = true;
            m_HintsUsed++;
            GeoAudio.Play(GeoAudio.Back, 0.5f);
            var wrong = new List<int>();
            for (int i = 0; i < 4; i++) if (m_Order[i] != 0) wrong.Add(i);
            for (int n = 0; n < 2; n++)
            {
                int pick = wrong[Random.Range(0, wrong.Count)];
                wrong.Remove(pick);
                m_Removed[pick] = true;
                m_Bubbles[pick].SwitchOff();
                Fx.Sparks(m_Bubbles[pick].Center, Color.white, 8, 0.4f);
            }
            SetHintEnabled(false);
            m_HintButton.GetComponentInChildren<TextMeshProUGUI>().text = "INDICE UTILISÉ";
            m_Feedback.text = $"<color=#FFC83D><b>Indice :</b></color> deux mauvaises bulles sont éteintes. Choisis parmi les deux qui restent (-{HintCost} points si tu trouves).";
        }

        void SetHintEnabled(bool enabled)
        {
            m_HintButton.interactable = enabled;
            m_HintButton.GetComponent<CanvasGroup>().alpha = enabled ? 1f : 0.45f;
        }

        void Pause()
        {
            if (!m_Open || !m_Playing || m_Paused || m_Firing || !m_QuestionGroup.gameObject.activeSelf) return;
            m_Paused = true;
            m_PauseStart = Time.time;
            GeoAudio.Play(GeoAudio.Click);
            GeoVoice.Stop();
            foreach (var bubble in m_Bubbles) bubble.gameObject.SetActive(false);
            // La question est cachée aussi : la pause ne sert pas à réfléchir sans le chrono.
            m_QuestionGroup.gameObject.SetActive(false);
            m_PauseGroup.gameObject.SetActive(true);
            m_PauseGroup.SetAsLastSibling();
            RefreshPauseSettings();
        }

        void Resume()
        {
            if (!m_Paused) return;
            m_Paused = false;
            // Le bonus de vitesse ne compte pas le temps passé en pause.
            m_QuestionStart += Time.time - m_PauseStart;
            GeoAudio.Play(GeoAudio.Click);
            m_PauseGroup.gameObject.SetActive(false);
            m_QuestionGroup.gameObject.SetActive(true);
            foreach (var bubble in m_Bubbles) bubble.gameObject.SetActive(true);
        }

        /// <summary>Recommence la partie depuis l'intro (nouveau tirage de questions).</summary>
        void Restart()
        {
            GeoAudio.Play(GeoAudio.Click);
            bool practice = m_Practice;
            Close();
            Open(m_Level, m_Intermediate, practice);
        }

        void ListenQuestion()
        {
            if (m_Questions == null || m_Index >= m_Questions.Length) return;
            var question = m_Questions[m_Index];
            var answers = new List<string>();
            for (int i = 0; i < 4; i++) if (!m_Removed[i]) answers.Add(question.Answers[m_Order[i]]);
            bool ok = GeoVoice.Speak(question.Text + " Les réponses : " + string.Join(" ; ", answers) + ".");
            m_ListenLabel.text = ok ? "ÉCOUTER" : "VOIX ABSENTE";
        }

        // ---------- Étoile dessinée par le code ----------

        static Sprite s_Star;
        public static Sprite StarSprite => s_Star != null ? s_Star : s_Star = MakeStar(128);

        static Sprite MakeStar(int size)
        {
            var points = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float radius = (i % 2 == 0 ? 0.48f : 0.2f) * size;
                points[i] = new Vector2(size / 2f + Mathf.Cos(angle) * radius, size / 2f + Mathf.Sin(angle) * radius - size * 0.03f);
            }
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // 4 échantillons par pixel pour des bords lisses.
                int inside = 0;
                for (int s = 0; s < 4; s++)
                    if (Inside(points, new Vector2(x + 0.25f + 0.5f * (s % 2), y + 0.25f + 0.5f * (s / 2)))) inside++;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, inside / 4f));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f);
        }

        static bool Inside(Vector2[] polygon, Vector2 p)
        {
            bool inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
                if ((polygon[i].y > p.y) != (polygon[j].y > p.y) &&
                    p.x < (polygon[j].x - polygon[i].x) * (p.y - polygon[i].y) / (polygon[j].y - polygon[i].y) + polygon[i].x)
                    inside = !inside;
            return inside;
        }
    }

    /// <summary>L'élément apparaît en rebondissant après un délai (étoiles du résultat).</summary>
    public class PopIn : MonoBehaviour
    {
        public float delay;
        float m_Start;
        void OnEnable() => m_Start = Time.time;
        void Update()
        {
            float t = (Time.time - m_Start - delay) / 0.35f;
            if (t >= 1f) { transform.localScale = Vector3.one; Destroy(this); return; }
            if (t < 0f) { transform.localScale = Vector3.zero; return; }
            const float back = 2.2f;
            float u = t - 1f;
            transform.localScale = Vector3.one * (1f + (back + 1f) * u * u * u + back * u * u);
        }
    }
}
