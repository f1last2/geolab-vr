using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace GeoLab
{
    /// <summary>
    /// Application GeoLab : construit les écrans de la maquette Figma sur un grand panneau
    /// flottant, gère le parcours, puis ouvre le panneau d'étude d'une figure en 3D.
    /// Toutes les positions (x, y) sont celles de Figma, dans un cadre de 1512 x 982.
    /// </summary>
    public class GeoApp : MonoBehaviour
    {
        enum Page { Splash, Login, SignUp, Type, Levels, Level, Study, Settings, Trophies, Tutorial }

        /// <summary>Où aller en quittant le défi.</summary>
        public enum QuizExit { Level, Levels, NextLevel }

        [Header("Placement dans la pièce (mètres)")]
        public Vector3 panelPosition = new Vector3(0f, 1.45f, 1.9f);
        public float panelScale = 0.0013f;

        readonly Dictionary<Page, RectTransform> m_Pages = new Dictionary<Page, RectTransform>();
        Canvas m_Main;
        Image m_Background;
        Sprite m_MenuBackground, m_SplashBackground;
        FigureViewer m_Viewer;
        StudyPanel m_Study;
        QuizPanel m_Quiz;
        readonly Button[] m_LevelButtons = new Button[GeoProgress.LevelCount];
        readonly TextMeshProUGUI[] m_LevelStatus = new TextMeshProUGUI[GeoProgress.LevelCount];
        float m_ResetArmedUntil;
        TextMeshProUGUI m_ResetLabel;
        TextMeshProUGUI m_Toast;
        float m_ToastUntil;

        bool m_Intermediate;
        int m_Level = 1;
        RectTransform m_LevelPage;

        /// <summary>Vrai si aucun casque n'est branché : on joue à la souris.</summary>
        public static bool Desktop { get; set; }
        /// <summary>Vrai sur téléphone : on joue au doigt sur l'écran tactile.</summary>
        public static bool Touch { get; set; }
        /// <summary>Vrai pendant l'étude d'une figure.</summary>
        public static bool StudyOpen { get; set; }

        void Start()
        {
            m_MenuBackground = LoadSprite("fond_menu");
            m_SplashBackground = LoadSprite("fond_splash");
            m_Main = CreateCanvas("Écran GeoLab", GeoUI.FrameWidth, GeoUI.FrameHeight, panelPosition, Quaternion.identity, panelScale);

            m_Background = GeoUI.Image(m_Main.transform, "Fond", GeoUI.FrameWidth / 2f, GeoUI.FrameHeight / 2f, GeoUI.FrameWidth, GeoUI.FrameHeight, m_MenuBackground, Color.white);
            m_Background.type = Image.Type.Simple;
            var frame = GeoUI.Image(m_Main.transform, "Cadre", GeoUI.FrameWidth / 2f, GeoUI.FrameHeight / 2f, GeoUI.FrameWidth + 8f, GeoUI.FrameHeight + 8f, GeoUI.PanelFrame, new Color(1f, 1f, 1f, 0.7f));
            frame.transform.SetAsFirstSibling();

            m_Pages[Page.Splash] = BuildSplash();
            m_Pages[Page.Login] = BuildLogin();
            m_Pages[Page.SignUp] = BuildSignUp();
            m_Pages[Page.Type] = BuildType();
            m_Pages[Page.Levels] = BuildLevels();
            m_Pages[Page.Level] = GeoUI.Stretch(m_Main.transform, "Niveau choisi");
            m_Pages[Page.Settings] = GeoUI.Stretch(m_Main.transform, "Réglages");
            m_Pages[Page.Trophies] = GeoUI.Stretch(m_Main.transform, "Trophées");
            m_Pages[Page.Tutorial] = GeoUI.Stretch(m_Main.transform, "Tutoriel");

            m_Toast = GeoUI.Text(m_Main.transform, "", GeoUI.BodyFont, 22f, 756f, 950f, 1200f, 40f);
            m_Toast.color = GeoUI.Blue;

            m_Viewer = new GameObject("Visionneuse de figures").AddComponent<FigureViewer>();
            m_Study = new GameObject("Panneau d'étude").AddComponent<StudyPanel>();
            m_Study.Build(this, m_Viewer);
            m_Quiz = new GameObject("Défi").AddComponent<QuizPanel>();
            m_Quiz.Build(this, m_Viewer);

            GeoMusic.Apply();
            GeoVoice.Init();
            GeoSettings.Changed += GeoMusic.Apply;

            Show(Page.Splash);
            StartCoroutine(LeaveSplash());
        }

        void DisarmReset()
        {
            m_ResetLabel.text = "Effacer ma progression";
            m_ResetLabel.color = new Color(1f, 1f, 1f, 0.5f);
        }

        void Update()
        {
            if (m_ResetArmedUntil > 0f && Time.time > m_ResetArmedUntil)
            {
                m_ResetArmedUntil = 0f;
                DisarmReset();
            }
            if (m_ToastUntil > 0f && Time.time > m_ToastUntil)
            {
                m_ToastUntil = 0f;
                m_Toast.text = "";
            }
        }

        // ---------- Outils ----------

        public static Canvas CreateCanvas(string name, float width, float height, Vector3 position, Quaternion rotation, float scale)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(TrackedDeviceGraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            go.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(width, height);
            rect.SetPositionAndRotation(position, rotation);
            rect.localScale = Vector3.one * scale;
            return canvas;
        }

        /// <summary>
        /// Sur téléphone, un panneau flottant devient une interface collée à l'écran, à pleine hauteur :
        /// les textes restent lisibles sur un petit écran. Son contenu garde les mêmes positions.
        /// </summary>
        public static void MoveToScreen(Canvas canvas, bool alignLeft)
        {
            if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay) return;
            var root = (RectTransform)canvas.transform;
            Vector2 size = root.sizeDelta;
            var content = new GameObject("Contenu", typeof(RectTransform)).GetComponent<RectTransform>();
            var children = new List<Transform>();
            foreach (Transform child in root) children.Add(child);
            content.SetParent(root, false);
            content.sizeDelta = size;
            foreach (var child in children) child.SetParent(content, false);

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            root.localScale = Vector3.one;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = size;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            float x = alignLeft ? 0f : 0.5f;
            content.anchorMin = content.anchorMax = new Vector2(x, 0.5f);
            content.pivot = new Vector2(x, 0.5f);
            content.anchoredPosition = Vector2.zero;
            var tracked = canvas.GetComponent<TrackedDeviceGraphicRaycaster>();
            if (tracked != null) tracked.enabled = false;
        }

        static Sprite LoadSprite(string name)
        {
            var texture = Resources.Load<Texture2D>("GeoLab/" + name);
            return texture == null ? null : Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        }

        void Show(Page page)
        {
            foreach (var pair in m_Pages) pair.Value.gameObject.SetActive(pair.Key == page);
            m_Main.gameObject.SetActive(page != Page.Study);
            m_Background.sprite = page == Page.Splash ? m_SplashBackground : m_MenuBackground;
            m_Toast.text = "";
            if (page == Page.Levels) RefreshLevels();
            if (page == Page.Settings) BuildSettings();
            if (page == Page.Trophies) BuildTrophies();
        }

        void OnDestroy() => GeoSettings.Changed -= GeoMusic.Apply;

        void Go(Page page)
        {
            GeoAudio.Play(GeoAudio.Click);
            Show(page);
        }

        void Back(Page page)
        {
            GeoAudio.Play(GeoAudio.Back);
            Show(page);
        }

        /// <summary>Dernier message affiché en bas de l'écran (utilisé par le test automatique).</summary>
        public static string LastToast { get; private set; } = "";

        void Toast(string text)
        {
            LastToast = text;
            m_Toast.text = text;
            m_ToastUntil = Time.time + 3f;
        }

        RectTransform NewPage(string name) => GeoUI.Stretch(m_Main.transform, name);

        // ---------- Écran de démarrage ----------

        IEnumerator LeaveSplash()
        {
            yield return new WaitForSeconds(6f);
            if (m_Pages[Page.Splash].gameObject.activeSelf) Go(Page.Login);
        }

        RectTransform BuildSplash()
        {
            var page = NewPage("Démarrage");
            // Tout l'écran est cliquable pour passer au suivant.
            var skip = GeoUI.Image(page, "Passer", GeoUI.FrameWidth / 2f, GeoUI.FrameHeight / 2f, GeoUI.FrameWidth, GeoUI.FrameHeight, GeoUI.White, new Color(0f, 0f, 0f, 0f));
            skip.raycastTarget = true;
            skip.gameObject.AddComponent<Button>().onClick.AddListener(() => Go(Page.Login));

            GeoUI.GradientTitle(page, "GEOLAB", 108f, 347f, 455f, 600f, 130f);
            GeoUI.Text(page, "Comprendre les bases de la géométrie", GeoUI.TechFont, 17f, 340f, 541f, 560f, 40f);

            GeoUI.Image(page, "Cadre", 1040f, 491f, 665f, 727f, GeoUI.SplashFrame, Color.white);
            var text = GeoUI.Text(page,
                "GeoLab est une application qui aide les élèves à apprendre la géométrie avec un casque de réalité virtuelle.\n\n" +
                "On y voit en 3D des formes géométriques : droites, carrés, cercles, triangles, solides…\n\n" +
                "On peut les attraper et les faire tourner, comme dans un jeu vidéo. Une leçon explique chaque figure.",
                GeoUI.TechFont, 21f, 1040f, 480f, 540f, 520f, TextAlignmentOptions.Left);
            text.lineSpacing = 18f;

            var hint = GeoUI.Text(page, "Appuie sur la gâchette pour commencer", GeoUI.BodyFont, 20f, 1040f, 905f, 665f, 40f);
            hint.color = new Color(1f, 1f, 1f, 0.6f);
            hint.gameObject.AddComponent<Pulse>();
            return page;
        }

        // ---------- Connexion et inscription ----------

        RectTransform BuildLogin()
        {
            var page = NewPage("Connexion");
            GeoUI.GradientTitle(page, "GEOLAB", 60f, 756f, 307f, 400f, 80f);
            GeoUI.Field(page, "NOM D'UTILISATEUR", false, 753f, 471f, 482f, 62f);
            GeoUI.Field(page, "MOT DE PASSE", true, 753f, 561f, 482f, 62f);
            GeoUI.WhiteButton(page, "SE CONNECTER", 753f, 683f, 482f, 62f, () => Go(Page.Type));
            GeoUI.TextButton(page, "Mot de passe oublié ?", GeoUI.BodyFont, 20f, 880f, 742f, 240f, 40f,
                () => Toast("Cette version de démonstration n'enregistre pas de compte : touche « SE CONNECTER »."), TextAlignmentOptions.Right);
            GeoUI.TextButton(page, "C'est ma première fois !", GeoUI.BodyFont, 21f, 753f, 845f, 360f, 44f, () => Go(Page.SignUp));
            return page;
        }

        RectTransform BuildSignUp()
        {
            var page = NewPage("Inscription");
            GeoUI.GradientTitle(page, "GEOLAB", 60f, 756f, 257f, 400f, 80f);
            GeoUI.Field(page, "NOM D'UTILISATEUR", false, 753f, 396f, 482f, 62f);
            GeoUI.Field(page, "ADRESSE E-MAIL", false, 753f, 490f, 482f, 62f);
            GeoUI.Field(page, "MOT DE PASSE", true, 753f, 581f, 482f, 62f);
            GeoUI.Field(page, "CONFIRMER LE MOT DE PASSE", true, 753f, 673f, 482f, 62f);
            GeoUI.WhiteButton(page, "S'INSCRIRE", 753f, 794f, 482f, 62f, () => Go(Page.Type));
            GeoUI.TextButton(page, "J'ai déjà un compte", GeoUI.BodyFont, 21f, 753f, 880f, 360f, 44f, () => Back(Page.Login));
            return page;
        }

        // ---------- Débutant ou intermédiaire ----------

        RectTransform BuildType()
        {
            var page = NewPage("Type");
            GeoUI.Text(page, "DITES-NOUS VOTRE NIVEAU", GeoUI.TechFont, 40f, 756f, 195f, 1200f, 70f).fontStyle = FontStyles.Bold;
            GeoUI.GradientButton(page, "DÉBUTANT", 756f, 409f, 348f, 108f, 30f, () => ChooseType(false));
            GeoUI.GradientButton(page, "INTERMÉDIAIRE", 756f, 590f, 493f, 105f, 30f, () => ChooseType(true));
            GeoUI.TextButton(page, "RETOUR", GeoUI.TitleFont, 22f, 756f, 731f, 200f, 50f, () => Back(Page.Login));
            return page;
        }

        void ChooseType(bool intermediate)
        {
            m_Intermediate = intermediate;
            // Premier lancement : le tutoriel d'abord.
            if (!GeoProgress.TutorialSeen) OpenTutorial(Page.Levels);
            else Go(Page.Levels);
        }

        // ---------- Choix du niveau ----------

        RectTransform BuildLevels()
        {
            var page = NewPage("Niveaux");
            GeoUI.Text(page, "Veuillez choisir un niveau !", GeoUI.TechFont, 34f, 756f, 110f, 1200f, 60f).fontStyle = FontStyles.Bold;
            GeoUI.GradientTitle(page, "GEOLAB", 60f, 257f, 536f, 420f, 90f);
            float[] rows = { 263f, 448f, 632f, 817f };
            for (int i = 0; i < 4; i++)
            {
                int level = i + 1;
                GeoUI.Connector(page, 927f, rows[i], i < 2 ? -1 : 1);
                m_LevelButtons[i] = GeoUI.GradientButton(page, "NIVEAU " + level, 1154f, rows[i], 454f, 98f, 34f, () => OpenLevel(level));
                m_LevelButtons[i].gameObject.AddComponent<CanvasGroup>();
                m_LevelStatus[i] = GeoUI.Text(page, "", GeoUI.BodyFont, 20f, 1154f, rows[i] + 72f, 600f, 32f);
            }
            var trophies = GeoUI.WhiteButton(page, "MES TROPHÉES", 257f, 660f, 320f, 62f, () => Go(Page.Trophies));
            trophies.GetComponentInChildren<TextMeshProUGUI>().fontSize = 20f;
            var settings = GeoUI.WhiteButton(page, "RÉGLAGES", 257f, 750f, 320f, 62f, () => Go(Page.Settings));
            settings.GetComponentInChildren<TextMeshProUGUI>().fontSize = 20f;
            GeoUI.TextButton(page, "RETOUR", GeoUI.TitleFont, 22f, 229f, 892f, 200f, 50f, () => Back(Page.Type));
            var reset = GeoUI.TextButton(page, "Effacer ma progression", GeoUI.BodyFont, 18f, 1340f, 40f, 320f, 56f, ResetProgress);
            m_ResetLabel = reset.GetComponentInChildren<TextMeshProUGUI>();
            m_ResetLabel.color = new Color(1f, 1f, 1f, 0.5f);
            return page;
        }

        /// <summary>Niveaux verrouillés en transparence, défis réussis signalés sous chaque bouton.</summary>
        void RefreshLevels()
        {
            for (int i = 0; i < GeoProgress.LevelCount; i++)
            {
                int level = i + 1;
                bool open = GeoProgress.IsUnlocked(level, m_Intermediate);
                m_LevelButtons[i].GetComponent<CanvasGroup>().alpha = open ? 1f : 0.3f;
                var status = m_LevelStatus[i];
                if (!open)
                {
                    status.text = $"Verrouillé : réussis le défi du niveau {level - 1} à 100 %";
                    status.color = new Color(1f, 1f, 1f, 0.45f);
                }
                else if (GeoProgress.IsPassed(level, m_Intermediate))
                {
                    status.text = $"Défi réussi  ·  record : {GeoProgress.BestPoints(level, m_Intermediate)} points";
                    status.color = QuizColors.Good;
                }
                else
                {
                    int best = GeoProgress.BestScore(level, m_Intermediate);
                    status.text = best < 0 ? "Nouveau !" : $"Défi en cours  ·  meilleur score : {best} / {GeoQuiz.QuestionCount}";
                    status.color = QuizColors.Gold;
                }
            }
        }

        /// <summary>Il faut toucher deux fois pour tout effacer.</summary>
        void ResetProgress()
        {
            if (Time.time > m_ResetArmedUntil)
            {
                m_ResetArmedUntil = Time.time + 5f;
                GeoAudio.Play(GeoAudio.Click);
                m_ResetLabel.text = "Touche encore pour confirmer";
                m_ResetLabel.color = QuizColors.Bad;
                Toast("Touche encore une fois pour effacer toute ta progression.");
                return;
            }
            m_ResetArmedUntil = 0f;
            DisarmReset();
            GeoProgress.Reset(m_Intermediate);
            GeoAudio.Play(GeoAudio.Back);
            RefreshLevels();
            Toast("Progression effacée : seul le niveau 1 est ouvert.");
        }

        void OpenLevel(int level)
        {
            if (!GeoProgress.IsUnlocked(level, m_Intermediate))
            {
                GeoAudio.Play(GeoAudio.Error, 0.4f);
                Toast($"Niveau {level} verrouillé : réussis d'abord le défi du niveau {level - 1} avec 100 % de bonnes réponses.");
                return;
            }
            m_Level = level;
            var page = m_Pages[Page.Level];
            foreach (Transform child in page) Destroy(child.gameObject);

            GeoUI.Text(page, "Veuillez choisir un thème !", GeoUI.TechFont, 34f, 756f, 110f, 1200f, 60f).fontStyle = FontStyles.Bold;
            GeoUI.GradientTitle(page, "NIVEAU" + level, 66f, 278f, 455f, 460f, 100f);
            var type = GeoUI.Text(page, m_Intermediate ? "INTERMÉDIAIRE" : "DÉBUTANT", GeoUI.TechFont, 24f, 278f, 522f, 460f, 40f);
            type.color = new Color(1f, 1f, 1f, 0.7f);

            // Le défi de fin de niveau : un jeu de 6 questions.
            var challenge = GeoUI.WhiteButton(page, "LANCER LE DÉFI", 278f, 615f, 380f, 80f, OpenQuiz);
            challenge.GetComponent<Image>().color = QuizColors.Gold;
            var challengeLabel = challenge.GetComponentInChildren<TextMeshProUGUI>();
            challengeLabel.color = GeoUI.Hex("#1A0B2E");
            challengeLabel.fontSize = 26f;
            int count = GeoQuiz.QuestionCount;
            string next = level < GeoProgress.LevelCount ? $"débloque le niveau {level + 1}" : "termine GeoLab";
            var status = GeoUI.Text(page, "", GeoUI.BodyFont, 20f, 278f, 686f, 480f, 50f);
            // Entraînement : rejouer le mini-jeu librement, sans enjeu.
            var practice = GeoUI.WhiteButton(page, "ENTRAÎNEMENT", 278f, 775f, 380f, 66f, OpenPractice);
            practice.GetComponentInChildren<TextMeshProUGUI>().fontSize = 22f;
            var practiceInfo = GeoUI.Text(page, "Questions au hasard, rien n'est enregistré", GeoUI.BodyFont, 18f, 278f, 832f, 480f, 30f);
            practiceInfo.color = new Color(1f, 1f, 1f, 0.55f);
            if (GeoProgress.IsPassed(level, m_Intermediate))
            {
                status.text = $"Défi réussi !  Record : {GeoProgress.BestPoints(level, m_Intermediate)} points";
                status.color = QuizColors.Good;
            }
            else
            {
                status.text = $"{count} questions  ·  100 % {next}";
                status.color = QuizColors.Gold;
            }

            var topics = GeoContent.Levels[level];
            float[] rows = topics.Length == 3 ? new[] { 261f, 530f, 778f } : new[] { 390f, 680f };
            for (int i = 0; i < topics.Length; i++)
            {
                var topic = topics[i];
                int bend = topics.Length == 3 ? i - 1 : i == 0 ? -1 : 1;
                GeoUI.Connector(page, 927f, rows[i], bend);
                GeoUI.GradientButton(page, Spaced(topic.Name), 1155f, rows[i], 456f, 98f, 34f, () => OpenTopic(topic));
            }
            GeoUI.TextButton(page, "RETOUR", GeoUI.TitleFont, 22f, 229f, 890f, 200f, 50f, () => Back(Page.Levels));
            Go(Page.Level);
        }

        /// <summary>« SYMETRIES » devient « SYMÉTRIES » sur le bouton.</summary>
        static string Spaced(string name) => name == "SYMETRIES" ? "SYMÉTRIES" : name;

        void OpenTopic(Topic topic)
        {
            GeoAudio.Play(GeoAudio.Click);
            Show(Page.Study);
            StudyOpen = true;
            m_Study.Open(m_Level, topic, m_Intermediate);
        }

        void OpenQuiz()
        {
            GeoAudio.Play(GeoAudio.Click);
            Show(Page.Study);
            StudyOpen = true;
            m_Quiz.Open(m_Level, m_Intermediate);
        }

        void OpenPractice()
        {
            GeoAudio.Play(GeoAudio.Click);
            Show(Page.Study);
            StudyOpen = true;
            m_Quiz.Open(m_Level, m_Intermediate, true);
        }

        // ---------- Réglages ----------

        void BuildSettings()
        {
            var page = m_Pages[Page.Settings];
            foreach (Transform child in page) Destroy(child.gameObject);
            GeoUI.GradientTitle(page, "RÉGLAGES", 60f, 756f, 100f, 800f, 90f);

            bool vr = !Desktop;
            var rows = new List<(string name, string label, string help, System.Func<string> value, UnityEngine.Events.UnityAction action)>
            {
                ("Sons", "SONS", "Les petits sons des boutons et du défi", () => OnOff(GeoSettings.Sound), () => GeoSettings.Sound = !GeoSettings.Sound),
                ("Musique", "MUSIQUE", "Une musique douce en fond", () => OnOff(GeoSettings.Music), () => GeoSettings.Music = !GeoSettings.Music),
                ("Vitesse", "VITESSE DES CIBLES", "Les bulles du défi bougent plus ou moins vite", () => GeoSettings.SpeedName, () => GeoSettings.Speed = (GeoSettings.Speed + 1) % 3),
            };
            if (vr || Touch)
                rows.Add(("Vibrations", "VIBRATIONS", vr ? "Les manettes vibrent quand tu tires" : "Le téléphone vibre quand tu réponds",
                    () => OnOff(GeoSettings.Vibration), () => GeoSettings.Vibration = !GeoSettings.Vibration));
            if (GeoVoice.Supported)
                rows.Add(("Voix", "LECTURE À VOIX HAUTE", "Les leçons et les questions sont lues tout haut", () => OnOff(GeoSettings.Voice), () => GeoSettings.Voice = !GeoSettings.Voice));
            if (vr)
                rows.Add(("Assis", "MODE ASSIS", "Tu joues assis : la vue est remontée", () => OnOff(GeoSettings.Seated),
                    () => { GeoSettings.Seated = !GeoSettings.Seated; GeoComfort.Recenter(); }));

            float top = 205f, step = vr ? 92f : 100f;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                float y = top + i * step;
                var label = GeoUI.Text(page, row.label, GeoUI.TechFont, 26f, 560f, y - 14f, 560f, 40f, TextAlignmentOptions.Left);
                label.fontStyle = FontStyles.Bold;
                var help = GeoUI.Text(page, row.help, GeoUI.BodyFont, 19f, 560f, y + 22f, 560f, 30f, TextAlignmentOptions.Left);
                help.color = new Color(1f, 1f, 1f, 0.6f);
                var button = GeoUI.WhiteButton(page, row.value(), 1080f, y, 300f, 64f, () => { });
                button.name = "Réglage " + row.name;
                var text = button.GetComponentInChildren<TextMeshProUGUI>();
                var value = row.value;
                var action = row.action;
                button.onClick.AddListener(() =>
                {
                    action();
                    GeoAudio.Play(GeoAudio.Click);
                    text.text = value();
                });
            }

            float bottom = top + rows.Count * step + 30f;
            if (vr)
            {
                var recenter = GeoUI.GradientButton(page, "RECENTRER LA VUE", 560f, bottom, 420f, 76f, 20f, () =>
                {
                    GeoAudio.Play(GeoAudio.Click);
                    Toast(GeoComfort.Recenter() ? "Vue recentrée : les panneaux sont devant toi." : "Impossible de recentrer la vue.");
                });
                recenter.name = "Bouton RECENTRER LA VUE";
            }
            var tutorial = GeoUI.WhiteButton(page, "REVOIR LE TUTORIEL", vr ? 1010f : 756f, bottom, 420f, 70f, () => OpenTutorial(Page.Settings));
            tutorial.GetComponentInChildren<TextMeshProUGUI>().fontSize = 20f;
            GeoUI.TextButton(page, "RETOUR", GeoUI.TitleFont, 22f, 756f, 925f, 200f, 50f, () => Back(Page.Levels));
        }

        static string OnOff(bool value) => value ? "OUI" : "NON";

        // ---------- Trophées ----------

        void BuildTrophies()
        {
            var page = m_Pages[Page.Trophies];
            foreach (Transform child in page) Destroy(child.gameObject);
            GeoUI.GradientTitle(page, "MES TROPHÉES", 56f, 756f, 85f, 900f, 80f);
            var summary = GeoUI.Text(page, $"{GeoTrophies.Count} trophée(s) sur {GeoTrophies.All.Length}   ·   étoiles : débutant {GeoProgress.TotalStars(false)} / 12, intermédiaire {GeoProgress.TotalStars(true)} / 12",
                GeoUI.BodyFont, 22f, 756f, 145f, 1300f, 34f);
            summary.color = QuizColors.Gold;

            // Étoiles de chaque niveau, pour les deux profils.
            for (int level = 1; level <= GeoProgress.LevelCount; level++)
            {
                float x = 560f + (level - 1) * 230f;
                var head = GeoUI.Text(page, "NIVEAU " + level, GeoUI.TechFont, 18f, x, 200f, 220f, 30f);
                head.color = new Color(1f, 1f, 1f, 0.7f);
            }
            for (int row = 0; row < 2; row++)
            {
                bool intermediate = row == 1;
                float y = 248f + row * 58f;
                var name = GeoUI.Text(page, intermediate ? "INTERMÉDIAIRE" : "DÉBUTANT", GeoUI.TechFont, 20f, 300f, y, 300f, 40f, TextAlignmentOptions.Right);
                name.fontStyle = FontStyles.Bold;
                for (int level = 1; level <= GeoProgress.LevelCount; level++)
                {
                    int stars = GeoProgress.BestStars(level, intermediate);
                    float x = 560f + (level - 1) * 230f;
                    for (int k = 0; k < 3; k++)
                        GeoUI.Image(page, "Étoile", x + (k - 1) * 46f, y, 40f, 40f, QuizPanel.StarSprite, k < stars ? QuizColors.Gold : new Color(1f, 1f, 1f, 0.15f));
                }
            }

            // Les 8 trophées.
            for (int i = 0; i < GeoTrophies.All.Length; i++)
            {
                var badge = GeoTrophies.All[i];
                bool has = GeoTrophies.Has(badge.Id);
                float x = 340f + (i % 4) * 278f, y = i < 4 ? 470f : 720f;
                var color = has ? badge.Color : new Color(1f, 1f, 1f, 0.12f);
                GeoUI.Image(page, "Halo du trophée", x, y, 136f, 136f, GeoUI.DiscSprite, new Color(color.r, color.g, color.b, has ? 0.3f : 0.06f));
                var disc = GeoUI.Image(page, "Trophée " + badge.Name, x, y, 112f, 112f, GeoUI.DiscSprite, has ? color : new Color(0.2f, 0.2f, 0.28f, 1f));
                disc.name = (has ? "Trophée gagné " : "Trophée à gagner ") + badge.Id;
                GeoUI.Image(page, "Étoile", x, y, 64f, 64f, QuizPanel.StarSprite, has ? Color.white : new Color(1f, 1f, 1f, 0.2f));
                var title = GeoUI.Text(page, badge.Name, GeoUI.TechFont, 19f, x, y + 88f, 260f, 30f);
                title.fontStyle = FontStyles.Bold;
                title.color = has ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                var info = GeoUI.Text(page, badge.Description, GeoUI.BodyFont, 17f, x, y + 128f, 250f, 50f);
                info.color = new Color(1f, 1f, 1f, has ? 0.8f : 0.45f);
            }
            GeoUI.TextButton(page, "RETOUR", GeoUI.TitleFont, 22f, 756f, 935f, 200f, 50f, () => Back(Page.Levels));
        }

        // ---------- Tutoriel ----------

        int m_TutorialStep;
        Page m_TutorialReturn;
        TextMeshProUGUI m_TutorialCounter, m_TutorialTitle, m_TutorialBody, m_TutorialNext;
        readonly List<Image> m_TutorialDots = new List<Image>();

        /// <summary>Le tutoriel est-il affiché ? (test automatique)</summary>
        public static bool TutorialVisible { get; private set; }

        string[][] TutorialSteps()
        {
            string handle = Touch ? "Glisse le doigt sur la figure pour la faire tourner."
                : Desktop ? "Maintiens le clic gauche sur la figure pour la faire tourner."
                : "Vise la figure et serre la gâchette arrière pour l'attraper, puis tourne la main.";
            string shoot = Touch ? "Touche la bonne bulle" : Desktop ? "Clique sur la bonne bulle (ou touches 1 à 4)" : "Vise la bonne bulle avec le laser et appuie sur la gâchette";
            return new[]
            {
                new[] { "CHOISIS UN NIVEAU", "GeoLab a 4 niveaux. Chaque niveau a des thèmes : lignes, polygones, solides, mesures… Touche un thème pour découvrir ses figures en 3D, avec une petite leçon." },
                new[] { "MANIPULE LES FIGURES", handle + " Les solides (cube, pavé, pyramide, prisme) peuvent aussi se déplier en patron." },
                new[] { "RELÈVE LE DÉFI", $"Chaque niveau finit par un mini-jeu de 6 questions. {shoot} ! Il faut 100 % pour ouvrir le niveau suivant. Besoin d'aide ? Prends un indice." },
            };
        }

        void OpenTutorial(Page returnTo)
        {
            m_TutorialReturn = returnTo;
            m_TutorialStep = 0;
            var page = m_Pages[Page.Tutorial];
            foreach (Transform child in page) Destroy(child.gameObject);
            m_TutorialDots.Clear();
            GeoUI.GradientTitle(page, "BIENVENUE DANS GEOLAB", 52f, 756f, 120f, 1100f, 80f);
            m_TutorialCounter = GeoUI.Text(page, "", GeoUI.BodyFont, 22f, 756f, 200f, 600f, 34f);
            m_TutorialCounter.color = QuizColors.Gold;
            m_TutorialTitle = GeoUI.Text(page, "", GeoUI.TechFont, 44f, 756f, 300f, 1200f, 70f);
            m_TutorialTitle.fontStyle = FontStyles.Bold;
            m_TutorialBody = GeoUI.Text(page, "", GeoUI.BodyFont, 32f, 756f, 480f, 1050f, 240f);
            for (int i = 0; i < 3; i++)
                m_TutorialDots.Add(GeoUI.Image(page, "Point", 716f + i * 40f, 650f, 20f, 20f, GeoUI.DiscSprite, Color.white));
            GeoUI.TextButton(page, "PASSER", GeoUI.TitleFont, 24f, 470f, 790f, 240f, 60f, FinishTutorial);
            var next = GeoUI.GradientButton(page, "SUIVANT", 1040f, 790f, 400f, 98f, 30f, NextTutorialStep);
            m_TutorialNext = next.GetComponentInChildren<TextMeshProUGUI>();
            RefreshTutorial();
            Go(Page.Tutorial);
            TutorialVisible = true;
        }

        void RefreshTutorial()
        {
            var step = TutorialSteps()[m_TutorialStep];
            m_TutorialCounter.text = $"Étape {m_TutorialStep + 1} sur 3";
            m_TutorialTitle.text = step[0];
            m_TutorialBody.text = step[1];
            for (int i = 0; i < m_TutorialDots.Count; i++)
                m_TutorialDots[i].color = i == m_TutorialStep ? GeoUI.Pink : new Color(1f, 1f, 1f, 0.3f);
            m_TutorialNext.text = m_TutorialStep == 2 ? "C'EST PARTI !" : "SUIVANT";
            if (GeoSettings.Voice) GeoVoice.Speak(step[0] + ". " + step[1]);
        }

        void NextTutorialStep()
        {
            if (m_TutorialStep >= 2) { FinishTutorial(); return; }
            GeoAudio.Play(GeoAudio.Click);
            m_TutorialStep++;
            RefreshTutorial();
        }

        void FinishTutorial()
        {
            GeoProgress.TutorialSeen = true;
            TutorialVisible = false;
            GeoVoice.Stop();
            Go(m_TutorialReturn);
        }

        /// <summary>Appelé par le défi : retour au niveau, au choix des niveaux, ou niveau suivant.</summary>
        public void CloseQuiz(QuizExit exit)
        {
            m_Viewer.Clear();
            StudyOpen = false;
            m_Quiz.Close();
            if (exit == QuizExit.Levels) Back(Page.Levels);
            else if (exit == QuizExit.NextLevel && m_Level < GeoProgress.LevelCount) OpenLevel(m_Level + 1);
            else OpenLevel(m_Level);
        }

        /// <summary>Appelé par le panneau d'étude : on revient au choix du thème.</summary>
        public void CloseStudy()
        {
            m_Viewer.Clear();
            StudyOpen = false;
            m_Study.Close();
            Back(Page.Level);
        }
    }

    /// <summary>Fait respirer doucement un texte d'aide.</summary>
    public class Pulse : MonoBehaviour
    {
        TMP_Text m_Text;
        void Awake() => m_Text = GetComponent<TMP_Text>();
        void Update() => m_Text.alpha = 0.35f + 0.35f * (1f + Mathf.Sin(Time.time * 3f)) / 2f;
    }
}
