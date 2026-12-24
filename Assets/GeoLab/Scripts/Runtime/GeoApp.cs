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
        TextMeshProUGUI m_Toast, m_SplashHint, m_ProfileLabel;
        Image m_ToastBack;
        readonly Image[] m_LevelLocks = new Image[GeoProgress.LevelCount];
        readonly Image[] m_LevelStatusBack = new Image[GeoProgress.LevelCount];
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

        /// <summary>Le bon verbe pour l'appareil : « Touche » (téléphone), « Clique » (ordinateur), « Appuie » (casque).</summary>
        public static string Verb(string touch, string desktop, string headset) => Touch ? touch : Desktop ? desktop : headset;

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

            // Messages : texte blanc sur une pastille sombre, un peu au-dessus du bas de l'écran.
            m_ToastBack = GeoUI.Image(m_Main.transform, "Fond du message", 756f, 952f, 900f, 56f, GeoUI.RoundedFill, new Color(0.05f, 0.03f, 0.12f, 0.95f));
            m_Toast = GeoUI.Text(m_Main.transform, "", GeoUI.BodyFont, 23f, 756f, 952f, 1240f, 56f);
            m_Toast.color = Color.white;
            m_ToastBack.gameObject.SetActive(false);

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
            if (m_ResetLabel == null) return;
            m_ResetLabel.text = "EFFACER";
            m_ResetLabel.color = Color.white;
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
                m_ToastBack.gameObject.SetActive(false);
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
            m_ToastBack.gameObject.SetActive(false);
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

        /// <summary>Message en bas de l'écran. Il reste plus longtemps s'il est long (3 s + 1 s par 20 caractères).</summary>
        void Toast(string text)
        {
            LastToast = text;
            m_Toast.text = text;
            m_Toast.ForceMeshUpdate();
            m_ToastBack.rectTransform.sizeDelta = new Vector2(Mathf.Min(m_Toast.preferredWidth, 1240f) + 48f, 58f);
            m_ToastBack.gameObject.SetActive(true);
            m_ToastBack.transform.SetAsLastSibling();
            m_Toast.transform.SetAsLastSibling();
            m_ToastUntil = Time.time + 3f + text.Length / 20f;
        }

        RectTransform NewPage(string name) => GeoUI.Stretch(m_Main.transform, name);

        // ---------- Écran de démarrage ----------

        IEnumerator LeaveSplash()
        {
            // Le mode (casque, téléphone, ordinateur) est connu après une demi-seconde : la consigne s'adapte.
            yield return new WaitForSeconds(0.7f);
            m_SplashHint.text = Touch ? "Touche l'écran pour commencer" : Desktop ? "Clique n'importe où pour commencer" : "Appuie sur la gâchette pour commencer";
            yield return new WaitForSeconds(5.3f);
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

            m_SplashHint = GeoUI.Text(page, "", GeoUI.BodyFont, 20f, 1040f, 905f, 665f, 40f);
            m_SplashHint.color = new Color(1f, 1f, 1f, 0.6f);
            m_SplashHint.gameObject.AddComponent<Pulse>();
            return page;
        }

        // ---------- Connexion et inscription ----------

        RectTransform BuildLogin()
        {
            var page = NewPage("Connexion");
            GeoUI.GradientTitle(page, "GEOLAB", 60f, 756f, 307f, 400f, 80f);
            // Version de démonstration : les champs ne se remplissent pas, on le dit clairement.
            DemoField(GeoUI.Field(page, "NOM D'UTILISATEUR", false, 753f, 446f, 482f, 62f));
            DemoField(GeoUI.Field(page, "MOT DE PASSE", true, 753f, 536f, 482f, 62f));
            var demo = GeoUI.Text(page, "Démo : pas besoin de compte, les champs restent vides.", GeoUI.BodyFont, 19f, 753f, 602f, 560f, 30f);
            demo.color = QuizColors.Gold;
            GeoUI.GradientButton(page, "SE CONNECTER", 753f, 683f, 482f, 64f, 0f, () => { Toast("Connexion de démonstration : bienvenue !"); Go(Page.Type); });
            GeoUI.TextButton(page, "Mot de passe oublié ?", GeoUI.BodyFont, 20f, 880f, 742f, 240f, 40f,
                () => Toast("Cette version de démonstration n'enregistre pas de compte : " + Verb("touche", "clique sur", "choisis") + " « SE CONNECTER »."), TextAlignmentOptions.Right);
            GeoUI.TextButton(page, "C'est ma première fois !", GeoUI.BodyFont, 21f, 753f, 845f, 360f, 44f, () => Go(Page.SignUp));
            return page;
        }

        /// <summary>Toucher un champ explique qu'il n'y a rien à écrire dans la démo.</summary>
        void DemoField(Image field) => field.GetComponent<Button>().onClick.AddListener(() =>
            Toast("Démo : rien à écrire ici. " + Verb("Touche", "Clique sur", "Choisis") + " le grand bouton pour continuer."));

        RectTransform BuildSignUp()
        {
            var page = NewPage("Inscription");
            GeoUI.GradientTitle(page, "GEOLAB", 60f, 756f, 257f, 400f, 80f);
            DemoField(GeoUI.Field(page, "NOM D'UTILISATEUR", false, 753f, 396f, 482f, 62f));
            DemoField(GeoUI.Field(page, "ADRESSE E-MAIL", GeoUI.FieldIcon.Mail, 753f, 490f, 482f, 62f));
            DemoField(GeoUI.Field(page, "MOT DE PASSE", true, 753f, 581f, 482f, 62f));
            DemoField(GeoUI.Field(page, "CONFIRMER LE MOT DE PASSE", true, 753f, 673f, 482f, 62f));
            GeoUI.GradientButton(page, "S'INSCRIRE", 753f, 794f, 482f, 64f, 0f, () => { Toast("Inscription de démonstration : bienvenue !"); Go(Page.Type); });
            GeoUI.TextButton(page, "J'ai déjà un compte", GeoUI.BodyFont, 21f, 753f, 880f, 360f, 44f, () => Back(Page.Login));
            return page;
        }

        // ---------- Débutant ou intermédiaire ----------

        RectTransform BuildType()
        {
            var page = NewPage("Type");
            GeoUI.Text(page, "DIS-NOUS TON NIVEAU", GeoUI.TechFont, 40f, 756f, 195f, 1200f, 70f).fontStyle = FontStyles.Bold;
            GeoUI.GradientButton(page, "DÉBUTANT", 756f, 380f, 460f, 96f, 0f, () => ChooseType(false));
            var easy = GeoUI.Text(page, "Les bases, avec des explications simples", GeoUI.BodyFont, 21f, 756f, 452f, 700f, 34f);
            easy.color = new Color(1f, 1f, 1f, 0.7f);
            GeoUI.GradientButton(page, "INTERMÉDIAIRE", 756f, 560f, 460f, 96f, 0f, () => ChooseType(true));
            var hard = GeoUI.Text(page, "Formules, calculs et questions plus dures", GeoUI.BodyFont, 21f, 756f, 632f, 700f, 34f);
            hard.color = new Color(1f, 1f, 1f, 0.7f);
            GeoUI.SecondaryButton(page, "RETOUR", 756f, 760f, 240f, 58f, () => Back(Page.Login));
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

        /// <summary>Centre de la zone gauche des pages Niveaux et Thèmes (entre le bord du panneau et le début des traits).</summary>
        const float LeftColumn = 313f;

        RectTransform BuildLevels()
        {
            var page = NewPage("Niveaux");
            GeoUI.Text(page, "Choisis un niveau !", GeoUI.TechFont, 34f, 756f, 110f, 1200f, 60f).fontStyle = FontStyles.Bold;
            // Mise en page en deux colonnes sur la même bande verticale (de y = 200 à y = 860) :
            // à droite les 4 niveaux, à gauche le bloc GEOLAB, centré dans la zone gauche (x = 313) et réparti sur toute la bande.
            GeoUI.GradientTitle(page, "GEOLAB", 60f, LeftColumn, 245f, 420f, 90f);
            m_ProfileLabel = GeoUI.Text(page, "", GeoUI.TechFont, 19f, LeftColumn, 305f, 420f, 30f);
            m_ProfileLabel.color = new Color(1f, 1f, 1f, 0.75f);
            float[] rows = { 248f, 422f, 596f, 770f };
            for (int i = 0; i < 4; i++)
            {
                int level = i + 1;
                GeoUI.Connector(page, 927f, rows[i], i < 2 ? -1 : 1);
                m_LevelButtons[i] = GeoUI.GradientButton(page, "NIVEAU " + level, 1154f, rows[i], 456f, 96f, 0f, () => OpenLevel(level));
                m_LevelButtons[i].gameObject.AddComponent<CanvasGroup>();
                // Cadenas sur les niveaux fermés.
                m_LevelLocks[i] = GeoUI.Image(m_LevelButtons[i].transform, "Cadenas", 44f, 48f, 34f, 34f, GeoUI.LockSprite, Color.white);
                m_LevelStatusBack[i] = GeoUI.Image(page, "Fond du statut", 1154f, rows[i] + 72f, 600f, 36f, GeoUI.RoundedFill, new Color(0.01f, 0.01f, 0.03f, 0.92f));
                m_LevelStatus[i] = GeoUI.Text(page, "", GeoUI.BodyFont, 20f, 1154f, rows[i] + 72f, 600f, 32f);
            }
            GeoUI.SecondaryButton(page, "MES TROPHÉES", LeftColumn, 470f, 320f, 64f, () => Go(Page.Trophies));
            GeoUI.SecondaryButton(page, "RÉGLAGES", LeftColumn, 652f, 320f, 64f, () => Go(Page.Settings));
            GeoUI.SecondaryButton(page, "CHANGER DE PROFIL", LeftColumn, 831f, 320f, 58f, () => Back(Page.Type));
            return page;
        }

        /// <summary>Niveaux verrouillés en transparence, défis réussis signalés sous chaque bouton.</summary>
        void RefreshLevels()
        {
            for (int i = 0; i < GeoProgress.LevelCount; i++)
            {
                int level = i + 1;
                bool open = GeoProgress.IsUnlocked(level, m_Intermediate);
                // Niveau fermé : bouton sombre et opaque (le décor ne passe pas à travers), avec un cadenas.
                m_LevelButtons[i].GetComponent<CanvasGroup>().alpha = 1f;
                GeoUI.SetButtonStyle(m_LevelButtons[i], open);
                m_LevelLocks[i].gameObject.SetActive(!open);
                var status = m_LevelStatus[i];
                if (!open)
                {
                    status.text = $"Verrouillé : réussis le défi du niveau {level - 1}";
                    status.color = new Color(1f, 1f, 1f, 0.7f);
                }
                else if (GeoProgress.IsPassed(level, m_Intermediate))
                {
                    int record = GeoProgress.BestPoints(level, m_Intermediate);
                    status.text = record > 0 ? $"Défi réussi  ·  record : {record} points" : "Défi réussi";
                    status.color = QuizColors.Good;
                }
                else
                {
                    int best = GeoProgress.BestScore(level, m_Intermediate);
                    status.text = best < 0 ? "Nouveau !" : $"Défi en cours  ·  meilleur score : {best} / {GeoQuiz.QuestionCount}";
                    status.color = QuizColors.Gold;
                }
                // Pastille sombre à la taille du texte : les lignes du décor ne passent plus dessus.
                // (GetPreferredValues marche aussi quand la page est encore cachée.)
                float width = status.GetPreferredValues(status.text, 600f, 32f).x;
                m_LevelStatusBack[i].rectTransform.sizeDelta = new Vector2(Mathf.Min(width + 32f, 640f), 36f);
            }
            m_ProfileLabel.text = "PROFIL : " + (m_Intermediate ? "INTERMÉDIAIRE" : "DÉBUTANT");
        }

        /// <summary>Il faut toucher deux fois pour tout effacer.</summary>
        void ResetProgress()
        {
            if (Time.time > m_ResetArmedUntil)
            {
                m_ResetArmedUntil = Time.time + 5f;
                GeoAudio.Play(GeoAudio.Click);
                if (m_ResetLabel != null) { m_ResetLabel.text = "CONFIRMER ?"; m_ResetLabel.color = QuizColors.Bad; }
                Toast(Verb("Touche", "Clique", "Appuie") + " encore une fois pour effacer toute ta progression.");
                return;
            }
            m_ResetArmedUntil = 0f;
            DisarmReset();
            GeoProgress.Reset(m_Intermediate);
            GeoAudio.Play(GeoAudio.Back);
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

            GeoUI.Text(page, "Choisis un thème !", GeoUI.TechFont, 34f, 756f, 110f, 1200f, 60f).fontStyle = FontStyles.Bold;
            // Même bande verticale que la page des niveaux (y = 200 à 860) : le bloc de gauche commence à la hauteur
            // du premier thème et finit à la hauteur du dernier, avec des espaces égaux entre ses parties.
            GeoUI.GradientTitle(page, "NIVEAU " + level, 66f, LeftColumn, 250f, 460f, 100f);
            var type = GeoUI.Text(page, m_Intermediate ? "INTERMÉDIAIRE" : "DÉBUTANT", GeoUI.TechFont, 24f, LeftColumn, 320f, 460f, 40f);
            type.color = new Color(1f, 1f, 1f, 0.7f);

            // Le défi de fin de niveau : un jeu de 6 questions.
            GeoUI.GradientButton(page, "LANCER LE DÉFI", LeftColumn, 455f, 400f, 76f, 0f, OpenQuiz);
            int count = GeoQuiz.QuestionCount;
            string next = level < GeoProgress.LevelCount ? $"débloque le niveau {level + 1}" : "termine GeoLab";
            var status = GeoUI.Text(page, "", GeoUI.BodyFont, 20f, LeftColumn, 518f, 460f, 30f);
            status.enableAutoSizing = true;
            status.fontSizeMin = 15f;
            status.fontSizeMax = 20f;
            // Entraînement : rejouer le mini-jeu librement, sans enjeu.
            GeoUI.SecondaryButton(page, "ENTRAÎNEMENT", LeftColumn, 648f, 400f, 76f, OpenPractice);
            var practiceInfo = GeoUI.Text(page, "Questions au hasard, rien n'est enregistré", GeoUI.BodyFont, 18f, LeftColumn, 709f, 460f, 30f);
            practiceInfo.color = new Color(1f, 1f, 1f, 0.55f);
            if (GeoProgress.IsPassed(level, m_Intermediate))
            {
                int record = GeoProgress.BestPoints(level, m_Intermediate);
                status.text = record > 0 ? $"Défi réussi !  Record : {record} points" : "Défi réussi !";
                status.color = QuizColors.Good;
            }
            else
            {
                status.text = $"{count} questions  ·  100 % {next}";
                status.color = QuizColors.Gold;
            }

            var topics = GeoContent.Levels[level];
            float[] rows = topics.Length == 3 ? new[] { 248f, 530f, 812f } : new[] { 248f, 812f };
            for (int i = 0; i < topics.Length; i++)
            {
                var topic = topics[i];
                int bend = topics.Length == 3 ? i - 1 : i == 0 ? -1 : 1;
                GeoUI.Connector(page, 927f, rows[i], bend);
                GeoUI.GradientButton(page, Spaced(topic.Name), 1155f, rows[i], 456f, 96f, 0f, () => OpenTopic(topic));
            }
            GeoUI.SecondaryButton(page, "RETOUR", LeftColumn, 831f, 240f, 58f, () => Back(Page.Levels));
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

        /// <summary>Trouve le thème qui contient une figure : d'abord dans le niveau donné, puis dans les autres.</summary>
        static bool FindFigure(int level, string figureId, out int foundLevel, out Topic topic, out int index)
        {
            var levels = new List<int> { level };
            for (int l = 1; l <= GeoProgress.LevelCount; l++) if (l != level) levels.Add(l);
            foreach (int l in levels)
                foreach (var t in GeoContent.Levels[l])
                    for (int i = 0; i < t.Figures.Length; i++)
                        if (t.Figures[i].Id == figureId) { foundLevel = l; topic = t; index = i; return true; }
            foundLevel = level; topic = null; index = 0;
            return false;
        }

        /// <summary>Vrai si une leçon existe pour cette figure (bouton « Revoir la leçon »).</summary>
        public bool CanReview(int level, string figureId) => FindFigure(level, figureId, out _, out _, out _);

        /// <summary>Après un défi raté : ouvre directement la leçon de la figure ratée.</summary>
        public void ReviewFigure(int level, string figureId)
        {
            if (!FindFigure(level, figureId, out int foundLevel, out var topic, out int index)) return;
            m_RetryLevel = level;
            m_Quiz.Close();
            m_Viewer.Clear();
            GeoAudio.Play(GeoAudio.Click);
            // Le retour de la leçon ramène à la page du niveau de la figure.
            OpenLevel(foundLevel);
            Show(Page.Study);
            StudyOpen = true;
            m_Study.Open(foundLevel, topic, m_Intermediate, index, true);
        }

        int m_RetryLevel = 1;

        /// <summary>Depuis la leçon : « Faire le défi » (niveau en cours) ou « Relancer le défi » (le défi qui vient d'être raté).</summary>
        public void StartQuizFromStudy(bool retry)
        {
            m_Study.Close();
            m_Viewer.Clear();
            if (retry && m_RetryLevel != m_Level) OpenLevel(m_RetryLevel);
            OpenQuiz();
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
            m_ResetLabel = null;
            m_ResetArmedUntil = 0f;
            // Fond sombre : les lignes du décor ne passent plus derrière les textes.
            GeoUI.Image(page, "Fond des réglages", 756f, 500f, 1260f, 800f, GeoUI.RoundedFill, new Color(0.01f, 0.01f, 0.03f, 0.9f));
            GeoUI.GradientTitle(page, "RÉGLAGES", 60f, 756f, 100f, 800f, 90f);

            bool vr = !Desktop;
            var rows = new List<(string name, string label, string help, System.Func<string> value, UnityEngine.Events.UnityAction action)>
            {
                ("Sons", "VOLUME DES SONS", "Les petits sons des boutons et du défi", () => GeoSettings.LevelName(GeoSettings.SoundLevel), () => GeoSettings.SoundLevel = (GeoSettings.SoundLevel + 1) % 4),
                ("Musique", "VOLUME DE LA MUSIQUE", "Une musique douce en fond", () => GeoSettings.LevelName(GeoSettings.MusicLevel), () => GeoSettings.MusicLevel = (GeoSettings.MusicLevel + 1) % 4),
                ("Vitesse", "VITESSE DES CIBLES", "Les bulles du défi bougent plus ou moins vite", () => GeoSettings.SpeedName, () => GeoSettings.Speed = (GeoSettings.Speed + 1) % 3),
                ("Texte", "GRAND TEXTE", "Les leçons et les questions écrites plus grand", () => OnOff(GeoSettings.LargeText), () => GeoSettings.LargeText = !GeoSettings.LargeText),
            };
            if (vr || Touch)
                rows.Add(("Vibrations", "VIBRATIONS", vr ? "Les manettes vibrent quand tu tires" : "Le téléphone vibre quand tu réponds",
                    () => OnOff(GeoSettings.Vibration), () => GeoSettings.Vibration = !GeoSettings.Vibration));
            if (GeoVoice.Supported)
                rows.Add(("Voix", "LECTURE À VOIX HAUTE", "Les leçons et les questions sont lues tout haut", () => OnOff(GeoSettings.Voice), () => GeoSettings.Voice = !GeoSettings.Voice));
            if (vr)
                rows.Add(("Assis", "MODE ASSIS", "Tu joues assis : la vue est remontée", () => OnOff(GeoSettings.Seated),
                    () => { GeoSettings.Seated = !GeoSettings.Seated; GeoComfort.Recenter(); }));

            float top = 185f, step = 80f;
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                float y = top + i * step;
                var label = GeoUI.Text(page, row.label, GeoUI.TechFont, 24f, 560f, y - 12f, 600f, 36f, TextAlignmentOptions.Left);
                label.fontStyle = FontStyles.Bold;
                var help = GeoUI.Text(page, row.help, GeoUI.BodyFont, 18f, 560f, y + 18f, 600f, 28f, TextAlignmentOptions.Left);
                help.color = new Color(1f, 1f, 1f, 0.6f);
                var button = GeoUI.SecondaryButton(page, row.value(), 1080f, y, 300f, 60f, null);
                button.name = "Réglage " + row.name;
                var text = button.GetComponentInChildren<TextMeshProUGUI>();
                var value = row.value;
                var action = row.action;
                // Réglage activé : bouton principal (dégradé) ; désactivé (NON, COUPÉ) : bouton secondaire.
                GeoUI.SetButtonStyle(button, IsOn(value()));
                button.onClick.AddListener(() =>
                {
                    action();
                    GeoAudio.Play(GeoAudio.Click);
                    text.text = value();
                    GeoUI.SetButtonStyle(button, IsOn(value()));
                });
            }

            // Effacer la progression : deux touchers, comme avant, mais rangé ici plutôt que sur l'écran des niveaux.
            float resetY = top + rows.Count * step;
            var resetTitle = GeoUI.Text(page, "MA PROGRESSION", GeoUI.TechFont, 24f, 560f, resetY - 12f, 600f, 36f, TextAlignmentOptions.Left);
            resetTitle.fontStyle = FontStyles.Bold;
            var resetHelp = GeoUI.Text(page, $"Efface les niveaux réussis du profil {(m_Intermediate ? "intermédiaire" : "débutant")}", GeoUI.BodyFont, 18f, 560f, resetY + 18f, 600f, 28f, TextAlignmentOptions.Left);
            resetHelp.color = new Color(1f, 1f, 1f, 0.6f);
            var reset = GeoUI.SecondaryButton(page, "EFFACER", 1080f, resetY, 300f, 60f, ResetProgress);
            m_ResetLabel = reset.GetComponentInChildren<TextMeshProUGUI>();

            float bottom = resetY + step + 20f;
            if (vr)
            {
                var recenter = GeoUI.GradientButton(page, "RECENTRER LA VUE", 560f, bottom, 420f, 72f, 0f, () =>
                {
                    GeoAudio.Play(GeoAudio.Click);
                    Toast(GeoComfort.Recenter() ? "Vue recentrée : les panneaux sont devant toi." : "Impossible de recentrer la vue.");
                });
                recenter.name = "Bouton RECENTRER LA VUE";
            }
            GeoUI.SecondaryButton(page, "REVOIR LE TUTORIEL", vr ? 1010f : 756f, bottom, 420f, 72f, () => OpenTutorial(Page.Settings));
            // Le retour suit juste après les réglages : pas de grand vide en bas de l'écran.
            GeoUI.SecondaryButton(page, "RETOUR", 756f, Mathf.Min(bottom + 92f, 935f), 240f, 58f, () => Back(Page.Levels));
        }

        static string OnOff(bool value) => value ? "OUI" : "NON";
        static bool IsOn(string value) => value != "NON" && value != "COUPÉ";

        // ---------- Trophées ----------

        void BuildTrophies()
        {
            var page = m_Pages[Page.Trophies];
            foreach (Transform child in page) Destroy(child.gameObject);
            GeoUI.Image(page, "Fond des trophées", 756f, 490f, 1320f, 820f, GeoUI.RoundedFill, new Color(0.01f, 0.01f, 0.03f, 0.9f));
            GeoUI.GradientTitle(page, "MES TROPHÉES", 56f, 756f, 85f, 900f, 80f);
            var summary = GeoUI.Text(page, $"{GeoTrophies.Count} trophée{(GeoTrophies.Count > 1 ? "s" : "")} sur {GeoTrophies.All.Length}   ·   étoiles : débutant {GeoProgress.TotalStars(false)} / 12, intermédiaire {GeoProgress.TotalStars(true)} / 12",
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
                float x = 340f + (i % 4) * 278f, y = i < 4 ? 445f : 700f;
                var color = has ? badge.Color : new Color(1f, 1f, 1f, 0.12f);
                GeoUI.Image(page, "Halo du trophée", x, y, 136f, 136f, GeoUI.DiscSprite, new Color(color.r, color.g, color.b, has ? 0.3f : 0.06f));
                var disc = GeoUI.Image(page, "Trophée " + badge.Name, x, y, 112f, 112f, GeoUI.DiscSprite, has ? color : new Color(0.2f, 0.2f, 0.28f, 1f));
                disc.name = (has ? "Trophée gagné " : "Trophée à gagner ") + badge.Id;
                BadgeIcon(page, badge.Id, x, y, has ? Color.white : new Color(1f, 1f, 1f, 0.25f));
                var title = GeoUI.Text(page, badge.Name, GeoUI.TechFont, 19f, x, y + 88f, 260f, 30f);
                title.fontStyle = FontStyles.Bold;
                title.color = has ? Color.white : new Color(1f, 1f, 1f, 0.45f);
                var info = GeoUI.Text(page, badge.Description, GeoUI.BodyFont, 17f, x, y + 128f, 250f, 50f);
                info.color = new Color(1f, 1f, 1f, has ? 0.8f : 0.45f);
                // Trophées qui se gagnent petit à petit : où on en est.
                string progress = has ? "" : GeoTrophies.Progress(badge.Id);
                if (progress != "")
                {
                    var step = GeoUI.Text(page, progress, GeoUI.BodyFont, 18f, x, y + 166f, 200f, 28f);
                    step.color = QuizColors.Gold;
                    step.fontStyle = FontStyles.Bold;
                    step.name = "Progression " + badge.Id;
                }
            }
            GeoUI.SecondaryButton(page, "RETOUR", 756f, 932f, 240f, 56f, () => Back(Page.Levels));
        }

        /// <summary>Une icône différente pour chaque trophée, dessinée avec des formes simples.</summary>
        static void BadgeIcon(Transform page, string id, float x, float y, Color color)
        {
            TextMeshProUGUI Big(string text, float size)
            {
                var t = GeoUI.Text(page, text, GeoUI.BodyFont, size, x, y, 110f, 80f);
                t.fontStyle = FontStyles.Bold;
                t.color = color;
                return t;
            }
            switch (id)
            {
                case "premier": Big("1er", 40f); break;
                case "etoiles":
                    for (int k = 0; k < 3; k++)
                        GeoUI.Image(page, "Étoile", x + (k - 1) * 30f, y + (k == 1 ? -6f : 6f), k == 1 ? 40f : 32f, k == 1 ? 40f : 32f, QuizPanel.StarSprite, color);
                    break;
                case "sansindice":
                    Big("?", 54f);
                    var bar = GeoUI.Image(page, "Barre", x, y, 74f, 7f, GeoUI.RoundedFill, color);
                    bar.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    break;
                case "mille": Big("1000", 30f); break;
                case "explorateur": Big("4/4", 36f); break;
                case "sportif": Big("×5", 40f); break;
                case "plieur":
                    // Patron du cube en croix.
                    foreach (var (cx, cy) in new[] { (0, -1), (0, 0), (0, 1), (0, 2), (-1, 0), (1, 0) })
                        GeoUI.Image(page, "Face", x + cx * 17f, y - 8f + cy * 17f, 15f, 15f, GeoUI.RoundedFill, color);
                    break;
                default:
                    GeoUI.Image(page, "Étoile", x, y + 4f, 58f, 58f, QuizPanel.StarSprite, color);
                    var top = Big("4", 20f);
                    top.color = new Color(0.1f, 0.05f, 0.2f, color.a);
                    top.rectTransform.anchoredPosition = new Vector2(x, -(y + 8f));
                    break;
            }
        }

        // ---------- Tutoriel ----------

        int m_TutorialStep;
        Page m_TutorialReturn;
        TextMeshProUGUI m_TutorialCounter, m_TutorialTitle, m_TutorialBody, m_TutorialNext;
        readonly List<Image> m_TutorialDots = new List<Image>();

        /// <summary>Le tutoriel est-il affiché ? (test automatique)</summary>
        public static bool TutorialVisible { get; private set; }

        const int TutorialCount = 4;
        RectTransform m_TutorialArt;
        Button m_TutorialSkip, m_TutorialBack;

        string[][] TutorialSteps()
        {
            string handle = Touch ? "Glisse le doigt sur la figure pour la faire tourner."
                : Desktop ? "Maintiens le clic gauche sur la figure pour la faire tourner."
                : "Vise la figure et serre la gâchette arrière pour l'attraper, puis tourne la main.";
            string shoot = Touch ? "Touche la bonne bulle" : Desktop ? "Clique sur la bonne bulle (ou touches 1 à 4)" : "Vise la bonne bulle avec le laser et appuie sur la gâchette";
            return new[]
            {
                new[] { "CHOISIS UN NIVEAU", "GeoLab a 4 niveaux. Chaque niveau a des thèmes : lignes, polygones, solides, mesures… " + Verb("Touche", "Clique sur", "Choisis") + " un thème pour découvrir ses figures en 3D, avec une petite leçon." },
                new[] { "MANIPULE LES FIGURES", handle + " Les solides (cube, pavé, pyramide, prisme) se déplient aussi en patron." },
                new[] { "RELÈVE LE DÉFI", $"Chaque niveau finit par un mini-jeu de 6 questions. {shoot} ! Il faut 100 % pour ouvrir le niveau suivant. Besoin d'aide ? Prends un indice." },
                new[] { "PROGRESSE À TON RYTHME", "Entraîne-toi sans enjeu, mets le défi en pause quand tu veux, gagne des étoiles et des trophées. Sons, musique, vitesse et grand texte se règlent dans Réglages." },
            };
        }

        void OpenTutorial(Page returnTo)
        {
            m_TutorialReturn = returnTo;
            m_TutorialStep = 0;
            var page = m_Pages[Page.Tutorial];
            foreach (Transform child in page) Destroy(child.gameObject);
            m_TutorialDots.Clear();
            GeoUI.Image(page, "Fond du tutoriel", 756f, 470f, 1320f, 760f, GeoUI.RoundedFill, new Color(0.01f, 0.01f, 0.03f, 0.9f));
            GeoUI.GradientTitle(page, "BIENVENUE DANS GEOLAB", 52f, 756f, 140f, 1100f, 80f);
            m_TutorialArt = GeoUI.Rect(page, "Illustration", 400f, 460f, 420f, 340f);
            m_TutorialCounter = GeoUI.Text(page, "", GeoUI.BodyFont, 22f, 1000f, 290f, 760f, 34f, TextAlignmentOptions.Left);
            m_TutorialCounter.color = QuizColors.Gold;
            m_TutorialTitle = GeoUI.Text(page, "", GeoUI.TechFont, 38f, 1000f, 345f, 760f, 60f, TextAlignmentOptions.Left);
            m_TutorialTitle.fontStyle = FontStyles.Bold;
            m_TutorialTitle.textWrappingMode = TextWrappingModes.NoWrap;
            m_TutorialTitle.enableAutoSizing = true;
            m_TutorialTitle.fontSizeMin = 24f;
            m_TutorialTitle.fontSizeMax = 38f;
            m_TutorialBody = GeoUI.Text(page, "", GeoUI.BodyFont, 28f, 1000f, 500f, 760f, 220f, TextAlignmentOptions.TopLeft);
            for (int i = 0; i < TutorialCount; i++)
                m_TutorialDots.Add(GeoUI.Image(page, "Point", 696f + i * 40f, 690f, 20f, 20f, GeoUI.DiscSprite, Color.white));
            // Deux boutons de même taille, centrés sous le texte.
            m_TutorialSkip = GeoUI.SecondaryButton(page, "PASSER", 556f, 790f, 360f, 90f, FinishTutorial);
            m_TutorialBack = GeoUI.SecondaryButton(page, "PRÉCÉDENT", 556f, 790f, 360f, 90f, PreviousTutorialStep);
            var next = GeoUI.GradientButton(page, "SUIVANT", 956f, 790f, 360f, 90f, 0f, NextTutorialStep);
            m_TutorialNext = next.GetComponentInChildren<TextMeshProUGUI>();
            RefreshTutorial();
            Go(Page.Tutorial);
            TutorialVisible = true;
        }

        /// <summary>Étape affichée (test automatique).</summary>
        public static int TutorialStep { get; private set; }

        void RefreshTutorial()
        {
            TutorialStep = m_TutorialStep;
            var step = TutorialSteps()[m_TutorialStep];
            m_TutorialCounter.text = $"Étape {m_TutorialStep + 1} sur {TutorialCount}";
            m_TutorialTitle.text = step[0];
            m_TutorialBody.text = step[1];
            for (int i = 0; i < m_TutorialDots.Count; i++)
                m_TutorialDots[i].color = i == m_TutorialStep ? GeoUI.Pink : new Color(1f, 1f, 1f, 0.3f);
            m_TutorialNext.text = m_TutorialStep == TutorialCount - 1 ? "C'EST PARTI !" : "SUIVANT";
            // Première étape : « Passer ». Ensuite : « Précédent ».
            m_TutorialSkip.gameObject.SetActive(m_TutorialStep == 0);
            m_TutorialBack.gameObject.SetActive(m_TutorialStep > 0);
            DrawTutorialArt(m_TutorialStep);
            if (GeoSettings.Voice) GeoVoice.Speak(step[0] + ". " + step[1]);
        }

        /// <summary>Petite illustration de chaque étape, faite de formes simples.</summary>
        void DrawTutorialArt(int step)
        {
            foreach (Transform child in m_TutorialArt) Destroy(child.gameObject);
            var art = m_TutorialArt;
            switch (step)
            {
                case 0:
                    for (int i = 0; i < 4; i++)
                    {
                        var b = GeoUI.Image(art, "Niveau", 210f, 60f + i * 74f, 300f, 58f, i < 2 ? GeoUI.ButtonSprite : GeoUI.ButtonFill, i < 2 ? Color.white : GeoUI.SecondaryFillColor);
                        var t = GeoUI.Text(b.transform, "NIVEAU " + (i + 1), GeoUI.TechFont, 20f, 150f, 29f, 300f, 58f);
                        t.fontStyle = FontStyles.Bold;
                        if (i >= 2) GeoUI.Image(b.transform, "Cadenas", 32f, 29f, 26f, 26f, GeoUI.LockSprite, new Color(1f, 1f, 1f, 0.7f));
                    }
                    break;
                case 1:
                    foreach (var (cx, cy) in new[] { (0, -1), (0, 0), (0, 1), (0, 2), (-1, 0), (1, 0) })
                        GeoUI.Image(art, "Face", 210f + cx * 64f, 130f + cy * 64f, 60f, 60f, GeoUI.RoundedFill, cx == 0 && cy == 0 ? GeoUI.Purple : GeoUI.Blue);
                    break;
                case 2:
                    for (int i = 0; i < 4; i++)
                    {
                        float bx = 120f + (i % 2) * 180f, by = 90f + (i / 2) * 160f;
                        GeoUI.Image(art, "Bulle", bx, by, 140f, 140f, i == 1 ? GeoUI.DiscSprite : GeoUI.BubbleSprite, i == 1 ? QuizColors.Good : Color.white);
                        var t = GeoUI.Text(art, new[] { "3", "4", "5", "6" }[i], GeoUI.BodyFont, 40f, bx, by, 140f, 80f);
                        t.fontStyle = FontStyles.Bold;
                    }
                    break;
                default:
                    for (int k = 0; k < 3; k++)
                        GeoUI.Image(art, "Étoile", 110f + k * 100f, k == 1 ? 90f : 110f, k == 1 ? 110f : 90f, k == 1 ? 110f : 90f, QuizPanel.StarSprite, QuizColors.Gold);
                    GeoUI.Image(art, "Trophée", 210f, 260f, 120f, 120f, GeoUI.DiscSprite, GeoUI.Pink);
                    GeoUI.Image(art, "Étoile", 210f, 260f, 70f, 70f, QuizPanel.StarSprite, Color.white);
                    break;
            }
        }

        void NextTutorialStep()
        {
            if (m_TutorialStep >= TutorialCount - 1) { FinishTutorial(); return; }
            GeoAudio.Play(GeoAudio.Click);
            m_TutorialStep++;
            RefreshTutorial();
        }

        void PreviousTutorialStep()
        {
            if (m_TutorialStep <= 0) return;
            GeoAudio.Play(GeoAudio.Back);
            m_TutorialStep--;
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
