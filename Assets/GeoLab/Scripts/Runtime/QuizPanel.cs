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
        const float BonusTime = 20f;

        /// <summary>Place des 4 bulles, à droite de la figure (mètres).</summary>
        static readonly Vector3[] BubblePositions =
        {
            new Vector3(0.84f, 1.72f, 1.4f), new Vector3(1.19f, 1.72f, 1.4f),
            new Vector3(0.84f, 1.37f, 1.4f), new Vector3(1.19f, 1.37f, 1.4f),
        };

        /// <summary>Centre de la zone de jeu, à droite de la figure (mètres).</summary>
        static readonly Vector3 PlayCenter = new Vector3(1.15f, 1.52f, 1.45f);

        Image m_Background;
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
        Button m_Next, m_Secondary;
        readonly AnswerBubble[] m_Bubbles = new AnswerBubble[4];
        readonly List<Image> m_StepImages = new List<Image>();

        Question[] m_Questions;
        int m_Level, m_Index, m_Correct, m_Points, m_ShownPoints, m_Streak, m_SpeedTotal;
        bool m_Intermediate, m_Answered, m_Passed, m_Open;
        float m_QuestionStart;
        readonly int[] m_Order = new int[4];
        readonly List<bool> m_Results = new List<bool>();
        readonly List<string> m_Missed = new List<string>();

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
            m_PlayButton = GeoUI.GradientButton(page, "JOUER", Width / 2f, 740f, 360f, 96f, 34f, StartCountdown);
            GeoUI.TextButton(page, "QUITTER LE DÉFI", GeoUI.TitleFont, 20f, Width / 2f, 950f, 400f, 44f, () => m_App.CloseQuiz(GeoApp.QuizExit.Level));
        }

        void BuildQuestion(Transform root)
        {
            m_QuestionGroup = GeoUI.Stretch(root, "Question");
            var page = m_QuestionGroup;

            var scoreLabel = GeoUI.Text(page, "SCORE", GeoUI.TechFont, 18f, Width / 2f, 108f, 300f, 28f);
            scoreLabel.color = new Color(1f, 1f, 1f, 0.6f);
            m_PointsLabel = GeoUI.GradientTitle(page, "0", 64f, Width / 2f, 160f, Width - 60f, 76f);
            m_Combo = GeoUI.Text(page, "", GeoUI.TechFont, 24f, Width / 2f, 214f, Width - 60f, 34f);
            m_Combo.color = QuizColors.Gold;
            m_Combo.fontStyle = FontStyles.Bold;

            m_Counter = GeoUI.Text(page, "", GeoUI.BodyFont, 23f, Width / 2f, 262f, Width - 60f, 34f);
            m_Counter.richText = true;
            m_Steps = GeoUI.Rect(page, "Progression", Width / 2f, 300f, Width - 120f, 12f);

            m_Question = GeoUI.Text(page, "", GeoUI.BodyFont, 30f, Width / 2f, 405f, Width - 90f, 160f, TextAlignmentOptions.TopLeft);
            m_Question.fontStyle = FontStyles.Bold;
            m_Hint = GeoUI.Text(page, "", GeoUI.BodyFont, 21f, Width / 2f, 515f, Width - 90f, 34f, TextAlignmentOptions.Left);
            m_Hint.color = new Color(1f, 1f, 1f, 0.6f);

            m_TimerLabel = GeoUI.Text(page, "BONUS VITESSE", GeoUI.TechFont, 16f, Width / 2f, 566f, Width - 120f, 24f, TextAlignmentOptions.Left);
            m_TimerLabel.color = QuizColors.Gold;
            GeoUI.Image(page, "Barre vide", Width / 2f, 594f, Width - 120f, 14f, GeoUI.RoundedFill, new Color(1f, 1f, 1f, 0.12f));
            var fill = GeoUI.Image(page, "Barre", 60f + (Width - 120f) / 2f, 594f, Width - 120f, 14f, GeoUI.RoundedFill, QuizColors.Gold);
            m_TimerFill = fill.rectTransform;
            m_TimerFill.pivot = new Vector2(0f, 0.5f);
            m_TimerFill.anchoredPosition = new Vector2(60f, -594f);

            m_Feedback = GeoUI.Text(page, "", GeoUI.BodyFont, 23f, Width / 2f, 700f, Width - 90f, 130f);
            m_Feedback.richText = true;

            m_Next = GeoUI.GradientButton(page, "QUESTION SUIVANTE", Width / 2f, 845f, 440f, 80f, 22f, Next);
            m_NextLabel = m_Next.GetComponentInChildren<TextMeshProUGUI>();
            GeoUI.TextButton(page, "QUITTER LE DÉFI", GeoUI.TitleFont, 20f, Width / 2f, 950f, 400f, 44f, () => m_App.CloseQuiz(GeoApp.QuizExit.Level));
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
            m_Record = GeoUI.Text(page, "", GeoUI.TechFont, 20f, Width / 2f, 482f, Width - 60f, 30f);
            m_Record.color = QuizColors.Gold;
            m_Message = GeoUI.Text(page, "", GeoUI.BodyFont, 26f, Width / 2f, 578f, Width - 90f, 110f);
            m_Message.richText = true;
            m_Review = GeoUI.Text(page, "", GeoUI.BodyFont, 21f, Width / 2f, 680f, Width - 90f, 90f);
            m_Review.color = new Color(1f, 1f, 1f, 0.75f);

            var primary = GeoUI.GradientButton(page, "", Width / 2f, 800f, 480f, 84f, 22f, PrimaryAction);
            primary.name = "Bouton ACTION DU RÉSULTAT";
            m_PrimaryLabel = primary.GetComponentInChildren<TextMeshProUGUI>();
            m_Secondary = GeoUI.WhiteButton(page, "RETOUR AUX NIVEAUX", Width / 2f, 905f, 420f, 70f, () => m_App.CloseQuiz(GeoApp.QuizExit.Levels));
            m_Secondary.GetComponentInChildren<TextMeshProUGUI>().fontSize = 20f;
        }

        // ---------- État, pour le test automatique ----------

        public bool IntroVisible => m_Open && m_IntroGroup.gameObject.activeSelf;
        public bool QuestionVisible => m_Open && m_QuestionGroup.gameObject.activeSelf;
        public bool ResultVisible => m_Open && m_ResultGroup.gameObject.activeSelf;
        public bool CanAnswer => m_Playing && !m_Answered && !m_Firing && Time.time > m_QuestionStart;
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

        // ---------- Déroulement ----------

        public void Open(int level, bool intermediate)
        {
            m_Level = level;
            m_Intermediate = intermediate;
            m_Questions = GeoQuiz.Levels[level];
            m_Index = m_Correct = m_Points = m_ShownPoints = m_Streak = m_SpeedTotal = 0;
            m_Results.Clear();
            m_Missed.Clear();
            m_Game = GeoQuiz.Game(level);
            // Au niveau intermédiaire, les cibles vont un peu plus vite.
            m_Speed = intermediate ? 1.25f : 1f;
            m_Title.text = $"DÉFI  ·  NIVEAU {level}";
            m_PointsLabel.text = "0";
            string how = GeoApp.Touch ? "Touche la bonne bulle avec le doigt."
                : GeoApp.Desktop ? "Clique sur la bonne bulle, ou appuie sur sa touche (1 à 4)."
                : "Vise la bonne bulle avec le laser et appuie sur la gâchette.";
            m_Hint.text = how;
            m_IntroName.text = m_Game.Name;
            m_IntroLevel.text = $"Défi du niveau {level}  ·  {(intermediate ? "Intermédiaire : cibles plus rapides" : "Débutant")}";
            m_IntroRule.text = m_Game.Rule;
            m_IntroHow.text = $"{how}\n<color=#FFC83D>6 questions  ·  100 % de bonnes réponses pour gagner</color>";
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
            // La première figure est déjà là pendant l'intro.
            m_Viewer.Show(m_Questions[0].FigureId, false);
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
            if (!m_Answered && m_QuestionGroup.gameObject.activeSelf)
                m_TimerFill.localScale = new Vector3(SpeedFactor(), 1f, 1f);
            if (m_Playing)
            {
                // Les bulles s'arrêtent dès qu'on a tiré, pour qu'on voie bien la réponse.
                if (!m_Answered) m_GameTime += Time.deltaTime * m_Speed * DifficultySpeed();
                MoveBubbles();
            }
            KeyboardShortcuts();
        }

        /// <summary>Sur ordinateur : touches 1 à 4 pour les bulles, Entrée pour continuer.</summary>
        void KeyboardShortcuts()
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null || !GeoApp.Desktop) return;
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
                        const float far = 2.9f, near = 1.3f;
                        float travel = Mathf.Repeat(t * 0.16f + m_Offsets[i], 1f);
                        var lane = new Vector3(i % 2 == 0 ? -0.21f : 0.21f, i < 2 ? 0.2f : -0.2f, 0f);
                        float wobble = Mathf.Sin(t * 2f + i) * 0.03f;
                        position = new Vector3(PlayCenter.x + lane.x + wobble, PlayCenter.y + lane.y, Mathf.Lerp(far, near, travel));
                        scale = Mathf.Clamp01(Mathf.Min(travel, 1f - travel) / 0.06f);
                        break;
                    }
                }
                m_Bubbles[i].SetHome(position, scale);
            }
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
                            new Vector3(PlayCenter.x + lane.x, PlayCenter.y + lane.y - 0.14f, 2.9f), new Color(color.r, color.g, color.b, 0.6f), 0.004f);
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
            MoveBubbles();
            for (int i = 0; i < 4; i++)
                m_Bubbles[i].Show(question.Answers[m_Order[i]], 0.25f + i * 0.12f, GeoApp.Desktop && !GeoApp.Touch ? (i + 1).ToString() : "");

            m_Answered = false;
            m_Feedback.text = "";
            m_Combo.text = m_Streak >= 2 ? $"COMBO x{m_Streak}" : "";
            m_Next.gameObject.SetActive(false);
            m_TimerLabel.text = "BONUS VITESSE";
            m_TimerFill.localScale = Vector3.one;
            m_QuestionStart = Time.time + 0.6f;
            RefreshSteps();
            m_Viewer.Show(question.FigureId, false);
        }

        /// <summary>On tire : un projectile part du joueur vers la bulle, puis la réponse est jugée à l'impact.</summary>
        void Choose(int index)
        {
            if (m_Answered || !m_Open || !m_Playing || m_Firing) return;
            m_Answered = true;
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
                else m_Bubbles[i].Dim();
            }

            if (correct)
            {
                m_Correct++;
                m_Streak++;
                int speed = Mathf.RoundToInt(MaxSpeedBonus * SpeedFactor());
                int combo = m_Streak >= 2 ? Mathf.Min(ComboStep * (m_Streak - 1), MaxCombo) : 0;
                int gained = BasePoints + speed + combo;
                m_SpeedTotal += speed;
                m_Points += gained;
                Fx.FloatingText(m_Bubbles[index].Center + Vector3.up * 0.12f, "+" + gained, QuizColors.Gold);
                m_TimerLabel.text = $"BONUS VITESSE  +{speed}";
                m_Combo.text = m_Streak >= 2 ? $"COMBO x{m_Streak}  +{combo}" : "";
                m_Viewer.Celebrate();
                GeoAudio.Play(GeoAudio.Success, 0.7f);
                if (m_Streak >= 2) GeoAudio.Play(GeoAudio.Combo, 0.4f);
                m_Feedback.text = $"<color=#2ECC71><b>{Cheer()}</b></color> {question.Explanation}";
            }
            else
            {
                m_Streak = 0;
                m_Missed.Add(question.Notion);
                m_Combo.text = "";
                m_TimerLabel.text = "BONUS VITESSE";
                GeoAudio.Play(GeoAudio.Error, 0.6f);
                m_Feedback.text = $"<color=#FF4D4D><b>Raté !</b></color> La bonne bulle est en vert. {question.Explanation}";
            }

            bool last = m_Index == m_Questions.Length - 1;
            m_NextLabel.text = last ? "VOIR MON RÉSULTAT" : "QUESTION SUIVANTE";
            m_Next.gameObject.SetActive(true);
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
            bool record = GeoProgress.Record(m_Level, m_Intermediate, m_Correct, total, m_Points);
            m_Viewer.Clear();
            foreach (var bubble in m_Bubbles) bubble.Hide();
            m_PointsLabel.text = m_Points.ToString();
            m_ShownPoints = m_Points;

            // 3 étoiles : tout juste et rapide ; 2 : tout juste ; 1 : au moins la moitié.
            int stars = m_Passed ? (m_SpeedTotal >= total * MaxSpeedBonus / 2 ? 3 : 2) : m_Correct * 2 >= total ? 1 : 0;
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
            m_Record.text = record ? "NOUVEAU RECORD !" : $"Record : {GeoProgress.BestPoints(m_Level, m_Intermediate)} points";

            bool lastLevel = m_Level >= GeoProgress.LevelCount;
            if (m_Passed)
            {
                m_Message.text = lastLevel
                    ? "<b>Bravo !</b> Tu as réussi tous les défis de GeoLab."
                    : $"<b>Bravo !</b> Le niveau {m_Level + 1} est débloqué.";
                m_Review.text = "";
                m_PrimaryLabel.text = lastLevel ? "RETOUR AUX NIVEAUX" : "NIVEAU SUIVANT";
                m_Secondary.gameObject.SetActive(!lastLevel);
                Fx.Confetti(PlayCenter + new Vector3(0f, 0.2f, 0f));
                GeoAudio.Play(GeoAudio.Win, 0.7f);
            }
            else
            {
                m_Message.text = $"Il faut <b>100 %</b> pour débloquer le niveau suivant. Reprends le niveau {m_Level}, puis relance le défi.";
                m_Review.text = "À revoir : " + string.Join("  ·  ", m_Missed);
                m_PrimaryLabel.text = "REPRENDRE LE NIVEAU";
                m_Secondary.gameObject.SetActive(true);
                GeoAudio.Play(GeoAudio.Error, 0.6f);
            }
        }

        void PrimaryAction()
        {
            if (!m_Passed) m_App.CloseQuiz(GeoApp.QuizExit.Level);
            else if (m_Level >= GeoProgress.LevelCount) m_App.CloseQuiz(GeoApp.QuizExit.Levels);
            else m_App.CloseQuiz(GeoApp.QuizExit.NextLevel);
        }

        // ---------- Étoile dessinée par le code ----------

        static Sprite s_Star;
        static Sprite StarSprite => s_Star != null ? s_Star : s_Star = MakeStar(128);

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
