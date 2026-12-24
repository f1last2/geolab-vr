#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GeoLab
{
    /// <summary>
    /// Test automatique de tout le jeu, dans l'éditeur seulement (menu GeoLab > Tests > Test automatique complet).
    /// Il joue à la place d'un élève : chaque clic est envoyé à l'endroit où le bouton se trouve à l'écran,
    /// après avoir vérifié que rien ne le cache. Il joue les 4 mini-jeux, vérifie la visibilité des bulles,
    /// prend des captures dans Logs/AutoTest et écrit le rapport Logs/AutoTest/rapport.txt.
    /// </summary>
    public class AutoTest : MonoBehaviour
    {
        public const string Flag = "GeoLab.AutoTest";
        /// <summary>Mode « mise en page » : seulement les pages Niveaux et Thèmes, pour les deux profils et les 4 niveaux.</summary>
        public const string LayoutFlag = "GeoLab.TestMiseEnPage";
        const string Folder = "Logs/AutoTest";

        readonly StringBuilder m_Log = new StringBuilder();
        readonly List<RaycastResult> m_Hits = new List<RaycastResult>();
        int m_Pass, m_Fail, m_Shot;
        QuizPanel m_Quiz;
        bool m_Short, m_Vr;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!UnityEditor.EditorPrefs.GetBool(Flag, false)) return;
            new GameObject("Test automatique").AddComponent<AutoTest>();
        }

        IEnumerator Start()
        {
            Directory.CreateDirectory(Folder);
            foreach (var file in Directory.GetFiles(Folder)) File.Delete(file);
            yield return new WaitForSeconds(1.5f);
            m_Quiz = FindAnyObjectByType<QuizPanel>();
            m_Vr = !GeoApp.Desktop;
            m_Short = !GeoApp.Touch && !m_Vr;
            string mode = GeoApp.Touch ? "téléphone" : GeoApp.Desktop ? "ordinateur" : "casque (simulé)";
            Note($"=== Test automatique GeoLab : mode {mode}, écran {Screen.width} x {Screen.height} ===");
            GeoProgress.Reset(false);
            GeoProgress.Reset(true);
            GeoTrophies.ResetAll();
            GeoSettings.ResetDefaults();
            GeoProgress.TutorialSeen = false;
            GeoQuiz.ForgetHistory();
            m_Study = FindAnyObjectByType<StudyPanel>();
            m_Viewer = FindAnyObjectByType<FigureViewer>();

            TestBank();
            yield return Shot("demarrage");
            yield return Click("Passer");
            Check(Active("Connexion"), "Le démarrage mène à la connexion");
            yield return Shot("connexion");
            yield return Click("Bouton SE CONNECTER");
            Check(Active("Type"), "Se connecter mène au choix du profil");
            yield return Shot("profil");
            yield return Click("Bouton DÉBUTANT");
            yield return TestTutorial();
            if (UnityEditor.EditorPrefs.GetBool(LayoutFlag, false))
            {
                yield return TestLayout();
                yield return Finish();
                yield break;
            }

            if (!m_Short)
            {
                yield return TestReset();
                yield return TestSettings();
            }
            yield return Shot("niveaux-verrouilles");
            Check(!GeoProgress.IsUnlocked(2, false), "Le niveau 2 est verrouillé au départ");
            yield return Click("Bouton NIVEAU 2");
            Check(Active("Niveaux") && GeoApp.LastToast.Contains("verrouillé"), "Toucher un niveau verrouillé affiche un message et ne l'ouvre pas");

            // Niveau 1 : tout juste, avec la voix, une pause et un indice.
            yield return Click("Bouton NIVEAU 1");
            Check(Active("Niveau choisi"), "Le niveau 1 s'ouvre");
            yield return Shot("niveau1");
            yield return PlayChallenge(1, AllRight, "niveau1", listenAt: 0, pauseAt: 1, hintAt: 2);
            if (m_Short) { yield return Finish(); yield break; }
            Check(GeoProgress.IsUnlocked(2, false), "Réussir le défi 1 débloque le niveau 2");
            Check(GeoTrophies.Has("premier") && !GeoTrophies.Has("sansindice"), "Trophée « Premier défi » gagné (et pas « Sans indice », car un indice a servi)");
            Check(m_Quiz.BadgeText.Contains("PREMIER DÉFI"), "Le résultat annonce le nouveau trophée");
            yield return ClickResult("NIVEAU SUIVANT");
            Check(Active("Niveau choisi"), "« Niveau suivant » ouvre le niveau 2");

            // Niveau 2 : une erreur, puis on recommence avec d'autres questions.
            yield return PlayChallenge(2, new[] { false, true, true, true, true, true }, "niveau2-rate");
            var first = new List<string>(m_LastQuestions);
            Check(!GeoProgress.IsUnlocked(3, false), "Une erreur au défi 2 laisse le niveau 3 verrouillé");
            Check(m_Quiz.PrimaryText == "RELANCER LE DÉFI", $"Défi raté : le bouton principal propose « RELANCER LE DÉFI » (il dit « {m_Quiz.PrimaryText} »)");
            Check(!m_Quiz.RecordText.Contains("NOUVEAU"), "Défi raté : pas de « nouveau record »");
            string missed = m_Quiz.FirstMissedFigure;
            Check(m_Viewer.Figure != null && m_Viewer.Figure.name.EndsWith(missed), $"Défi raté : la figure ratée ({missed}) reste sur le socle");
            Check(m_Quiz.ReviewShown.Contains("À REVOIR") && m_Quiz.ReviewShown.Contains("→"), "Défi raté : le résultat rappelle la question ratée avec sa bonne réponse");
            yield return Shot("niveau2-rate-resultat-figure");
            yield return Click("Bouton REVOIR LA LEÇON");
            Check(m_Study.Visible && m_Study.CurrentFigure == missed, $"« Revoir la leçon » ouvre la leçon de la figure ratée ({m_Study.CurrentFigure})");
            Check(m_Study.RetryVisible, "Leçon ouverte après un défi raté : le bouton « Relancer le défi » est là");
            yield return Shot("revoir-la-lecon");
            yield return Click("Bouton RELANCER LE DÉFI");
            yield return PlayChallenge(2, AllRight, "niveau2", launch: false);
            int changed = 0;
            foreach (var text in m_LastQuestions) if (!first.Contains(text)) changed++;
            Check(changed >= 4, $"Deuxième partie du défi 2 : de nouvelles questions sont tirées ({changed} sur 6 changent)");
            Check(GeoProgress.IsUnlocked(3, false), "Réussir le défi 2 débloque le niveau 3");
            Check(GeoTrophies.Has("sansindice"), "Trophée « Sans indice » gagné au défi 2");
            yield return ClickResult("NIVEAU SUIVANT");

            yield return PlayChallenge(3, AllRight, "niveau3", quitTestAt: 0);
            Check(GeoProgress.IsUnlocked(4, false), "Réussir le défi 3 débloque le niveau 4");
            yield return ClickResult("NIVEAU SUIVANT");

            yield return PlayChallenge(4, AllRight, "niveau4", meteorAt: 1);
            Check(m_Quiz.ResultMessage.Contains("tous les défis"), "Le défi 4 annonce la fin de GeoLab");
            Check(GeoTrophies.Has("champion"), "Trophée « Champion » gagné après les 4 défis");
            yield return ClickResult("RETOUR AUX NIVEAUX");
            Check(Active("Niveaux"), "Retour au choix des niveaux");
            yield return Shot("niveaux-tous-reussis");

            // Entraînement : on joue, rien n'est enregistré.
            yield return Click("Bouton NIVEAU 1");
            int record = GeoProgress.BestPoints(1, false), stars = GeoProgress.BestStars(1, false);
            yield return PlayChallenge(1, new[] { true, false, true, true, true, true }, "entrainement", practice: true);
            Check(GeoProgress.BestPoints(1, false) == record && GeoProgress.BestStars(1, false) == stars && GeoProgress.IsPassed(1, false),
                "L'entraînement ne change ni le record, ni les étoiles, ni la progression");
            Check(GeoTrophies.PracticeCount == 1, "L'entraînement est compté (trophée « Sportif » à 5)");
            Check(m_Quiz.PrimaryText == "REJOUER", "Le résultat de l'entraînement propose « REJOUER »");
            yield return Click("Bouton RETOUR AU NIVEAU");
            Check(Active("Niveau choisi"), "« Retour au niveau » après l'entraînement");

            yield return TestStudy();

            // Trophées.
            yield return Click("Bouton RETOUR");
            yield return Click("Bouton MES TROPHÉES");
            Check(Active("Trophées"), "La page « Mes trophées » s'ouvre");
            Check(Active("Trophée gagné premier") && Active("Trophée gagné plieur") && Active("Trophée gagné explorateur") && Active("Trophée à gagner sportif"),
                "Les trophées gagnés sont en couleur, les autres en gris");
            yield return Shot("trophees");
            yield return Click("Bouton RETOUR");
            Check(Active("Niveaux"), "Retour des trophées au choix des niveaux");

            // Quitter un défi pendant l'intro.
            yield return Click("Bouton NIVEAU 1");
            yield return Click("Bouton LANCER LE DÉFI");
            yield return Click("Bouton QUITTER LE DÉFI");
            Check(Active("Niveau choisi") && !m_Quiz.IntroVisible, "« Quitter le défi » ramène au niveau");

            // Profil intermédiaire : progression séparée, questions plus dures, cibles plus rapides.
            yield return Click("Bouton RETOUR");
            yield return Click("Bouton CHANGER DE PROFIL");
            Check(Active("Type"), "Retour au choix du profil");
            yield return Click("Bouton INTERMÉDIAIRE");
            Check(!GeoProgress.IsUnlocked(2, true), "Le profil intermédiaire a sa propre progression (niveau 2 fermé)");
            yield return Shot("niveaux-intermediaire");
            yield return Click("Bouton NIVEAU 1");
            yield return PlayChallenge(1, AllRight, "intermediaire-niveau1", true);
            var pool = GeoQuiz.Pool(1, true).ConvertAll(q => q.Text);
            Check(m_LastQuestions.TrueForAll(pool.Contains), "Intermédiaire : les questions viennent de la banque intermédiaire (plus dures)");

            yield return Finish();
        }

        StudyPanel m_Study;
        FigureViewer m_Viewer;
        List<string> m_LastQuestions = new List<string>();

        /// <summary>La banque de questions est complète et chaque figure existe.</summary>
        void TestBank()
        {
            var problems = GeoQuiz.Validate();
            foreach (var problem in problems) Note("         " + problem);
            Check(GeoQuiz.BankLoaded && problems.Count == 0, "La banque de questions (questions.json) est valide");
            for (int level = 1; level <= GeoProgress.LevelCount; level++)
                Check(GeoQuiz.PoolSize(level, false) >= 12 && GeoQuiz.PoolSize(level, true) >= 9,
                    $"Niveau {level} : {GeoQuiz.PoolSize(level, false)} questions débutant et {GeoQuiz.PoolSize(level, true)} intermédiaire");
            var missing = new List<string>();
            var seen = new HashSet<string>();
            for (int level = 1; level <= GeoProgress.LevelCount; level++)
                foreach (bool intermediate in new[] { false, true })
                    foreach (var q in GeoQuiz.Pool(level, intermediate))
                    {
                        if (!seen.Add(q.FigureId)) continue;
                        var figure = ShapeFactory.Build(q.FigureId, false);
                        if (figure.GetComponentsInChildren<Renderer>().Length == 0) missing.Add(q.FigureId);
                        Destroy(figure);
                    }
            Check(missing.Count == 0, $"Chaque question a une figure 3D ({seen.Count} figures){(missing.Count > 0 ? " ; manquantes : " + string.Join(", ", missing) : "")}");
            // Pendant un défi, aucune figure n'affiche de mesure ou de résultat.
            var revealing = new List<string>();
            foreach (var id in seen)
            {
                var figure = ShapeFactory.Build(id, false, true);
                foreach (var label in figure.GetComponentsInChildren<TMP_Text>(true))
                    if (label.text.Contains("=") || label.text.Contains("cm") || label.text.Contains("°") || label.text.Contains("cubes") || label.text.Contains("carreaux"))
                        revealing.Add($"{id} (« {label.text} »)");
                Destroy(figure);
            }
            Check(revealing.Count == 0, $"En défi, aucune figure n'affiche la réponse{(revealing.Count > 0 ? " ; à corriger : " + string.Join(", ", revealing) : "")}");
            // Police Montserrat : les lettres fines (I, l, tiret) ont une vraie épaisseur.
            var body = GeoUI.BodyFont;
            float thin = Mathf.Min(GlyphWidth(body, 'I'), GlyphWidth(body, 'l'));
            Check(thin > 4f, $"Police des textes : les lettres fines sont assez épaisses pour s'afficher (I et l : {thin:0.0} px dans l'atlas)");
            var draw = GeoQuiz.Draw(1, false);
            var d = System.Array.ConvertAll(draw, q => q.Difficulty);
            Check(draw.Length == 6 && string.Join(",", d) == "1,1,2,2,3,3", $"Un tirage donne 2 questions faciles, 2 moyennes, 2 difficiles ({string.Join(",", d)})");
            // Variété : sur 30 tirages par niveau et par profil, jamais deux questions jumelles (même début) dans une partie.
            int twins = 0;
            for (int level = 1; level <= GeoProgress.LevelCount; level++)
                foreach (bool intermediate in new[] { false, true })
                    for (int k = 0; k < 30; k++)
                    {
                        var stems = new HashSet<string>();
                        foreach (var q in GeoQuiz.Draw(level, intermediate)) if (!stems.Add(GeoQuiz.Stem(q.Text))) twins++;
                    }
            Check(twins == 0, $"Variété : aucune partie n'a deux questions qui commencent pareil ({twins} trouvée(s) sur 240 parties)");
            GeoQuiz.ForgetHistory();
        }

        static float GlyphWidth(TMP_FontAsset font, char c) =>
            font.characterLookupTable.TryGetValue(c, out var character) ? character.glyph.metrics.width : 0f;

        IEnumerator TestTutorial()
        {
            Check(GeoApp.TutorialVisible && Active("Tutoriel") && GeoApp.TutorialStep == 0, "Premier lancement : le tutoriel s'affiche");
            yield return Shot("tutoriel-1");
            yield return Click("Bouton SUIVANT");
            Check(GeoApp.TutorialStep == 1 && FindButton("Bouton PRÉCÉDENT") != null && FindButton("Bouton PASSER") == null, "Tutoriel : « Passer » devient « Précédent » après la première étape");
            yield return Click("Bouton PRÉCÉDENT");
            Check(GeoApp.TutorialStep == 0, "« Précédent » revient à l'étape d'avant");
            yield return Click("Bouton SUIVANT");
            yield return Shot("tutoriel-2");
            yield return Click("Bouton SUIVANT");
            yield return Shot("tutoriel-3");
            yield return Click("Bouton SUIVANT");
            Check(GeoApp.TutorialStep == 3, "Le tutoriel a 4 étapes");
            yield return Shot("tutoriel-4");
            yield return Click("Bouton SUIVANT");
            Check(Active("Niveaux") && GeoProgress.TutorialSeen && !GeoApp.TutorialVisible, "« C'est parti ! » ferme le tutoriel et ouvre le choix des niveaux");
        }

        IEnumerator TestSettings()
        {
            yield return Click("Bouton RÉGLAGES");
            Check(Active("Réglages"), "La page « Réglages » s'ouvre");
            yield return Shot("reglages");
            yield return Click("Réglage Vitesse");
            Check(GeoSettings.Speed == 2, "Vitesse des cibles : NORMALE devient RAPIDE");
            yield return Click("Réglage Vitesse");
            Check(GeoSettings.Speed == 0, "Vitesse des cibles : RAPIDE devient LENTE");
            yield return Click("Réglage Vitesse");
            Check(GeoSettings.Speed == 1, "Vitesse des cibles : retour à NORMALE");
            Check(GeoMusic.Playing, "La musique de fond joue");
            yield return Click("Réglage Musique");
            Check(!GeoSettings.Music && !GeoMusic.Playing, "« Volume de la musique : COUPÉ » arrête la musique");
            yield return Click("Réglage Musique");
            Check(GeoSettings.Music && GeoMusic.Playing, "La musique repart au volume « FAIBLE »");
            yield return Click("Réglage Sons");
            Check(!GeoSettings.Sound, "« Volume des sons : COUPÉ » coupe les sons");
            yield return Click("Réglage Sons");
            Check(GeoSettings.Sound && GeoSettings.SoundLevel == 1, "Le volume des sons repart à « FAIBLE », puis MOYEN, puis FORT");
            yield return Click("Réglage Texte");
            Check(GeoSettings.LargeText, "« Grand texte : OUI »");
            yield return Click("Réglage Texte");
            Check(!GeoSettings.LargeText, "« Grand texte : NON »");
            yield return Click("Réglage Voix");
            Check(GeoSettings.Voice, "« Lecture à voix haute : OUI »");
            yield return Click("Réglage Voix");
            Check(!GeoSettings.Voice, "« Lecture à voix haute : NON »");
            if (GeoApp.Touch || m_Vr)
            {
                yield return Click("Réglage Vibrations");
                Check(!GeoSettings.Vibration, "« Vibrations : NON »");
                yield return Click("Réglage Vibrations");
                Check(GeoSettings.Vibration, "« Vibrations : OUI »");
            }
            if (m_Vr)
            {
                // Le joueur a tourné la tête : « Recentrer » le remet face aux panneaux.
                var head = Camera.main.transform;
                head.rotation = Quaternion.Euler(0f, 25f, 0f);
                yield return null;
                yield return Click("Bouton RECENTRER LA VUE");
                float angle = Vector3.Angle(Vector3.ProjectOnPlane(head.forward, Vector3.up), Vector3.forward);
                Check(angle < 2f && Vector3.Distance(new Vector3(head.position.x, 0f, head.position.z), Vector3.zero) < 0.02f,
                    $"« Recentrer la vue » remet le joueur face aux panneaux (écart {angle:0.0}°)");
                // Joueur assis : sa tête est à 1,15 m. Le mode assis remonte la vue à 1,60 m.
                head.position = new Vector3(0f, 1.15f, 0f);
                yield return Click("Réglage Assis");
                Check(GeoSettings.Seated && Mathf.Abs(head.position.y - GeoComfort.StandingEyes) < 0.02f,
                    $"« Mode assis : OUI » remonte la vue à 1,60 m (yeux à {head.position.y:0.00} m)");
                yield return Shot("reglages-mode-assis");
                yield return Click("Réglage Assis");
                Check(!GeoSettings.Seated, "« Mode assis : NON »");
            }
            yield return Click("Bouton RETOUR");
            Check(Active("Niveaux"), "Retour des réglages au choix des niveaux");
        }

        /// <summary>Étude : écouter une leçon, déplier les patrons des 4 solides.</summary>
        IEnumerator TestStudy()
        {
            yield return Click("Bouton LIGNES");
            yield return new WaitForSeconds(1f);
            yield return Shot("etude-lignes");
            yield return Click("Bouton ÉCOUTER");
            Check(GeoVoice.LastSpoken.Contains("segment"), $"« Écouter » lit la leçon (« {Short(GeoVoice.LastSpoken)} »)");
            Check(!m_Study.NetButtonVisible, "Pas de bouton « Déplier » pour une figure plane");
            Check(!m_Study.PreviousEnabled && m_Study.NextEnabled, "Première figure : « Précédente » est grisé, « Suivante » est actif");
            for (int k = 0; k < 3; k++) yield return Click("Bouton SUIVANTE");
            yield return new WaitForSeconds(1f);
            Check(m_Study.CurrentFigure == "paralleles" && m_Viewer.Planar, "Les droites parallèles : figure plane, qui se balance au lieu de tourner");
            CheckOnScreen(m_Viewer.Figure, "Les droites parallèles (grande figure, réduite)");
            CheckSocle("Les droites parallèles");
            yield return Shot("etude-paralleles");
            for (int k = 0; k < 2; k++) yield return Click("Bouton SUIVANTE");
            Check(m_Study.CurrentFigure == "secantes" && m_Study.NextEnabled && m_Study.NextText == "THÈME SUIVANT",
                $"Dernière figure du thème : le bouton de droite devient « Thème suivant » (il dit « {m_Study.NextText} »)");
            yield return Shot("etude-derniere-figure");
            yield return Click("Bouton SUIVANTE");
            yield return new WaitForSeconds(0.8f);
            Check(m_Study.CurrentFigure == "triangle", $"« Thème suivant » ouvre le thème Polygones ({m_Study.CurrentFigure})");
            CheckSocle("Le triangle");
            yield return Shot("etude-triangle");
            yield return Click("Bouton RETOUR AUX THÈMES");
            Check(Active("Niveau choisi"), "Le panneau d'étude revient aux thèmes");

            yield return Click("Bouton RETOUR");
            yield return Click("Bouton NIVEAU 2");
            yield return Click("Bouton SOLIDES");
            yield return new WaitForSeconds(0.8f);
            yield return Unfold("cube", 6);
            yield return Click("Bouton SUIVANTE");
            yield return new WaitForSeconds(0.8f);
            yield return Unfold("pave", 6);
            yield return Click("Bouton RETOUR AUX THÈMES");
            yield return Click("Bouton RETOUR");
            yield return Click("Bouton NIVEAU 3");
            yield return Click("Bouton SOLIDES");
            yield return new WaitForSeconds(0.8f);
            yield return Unfold("pyramide", 5);
            yield return Click("Bouton SUIVANTE");
            yield return new WaitForSeconds(0.8f);
            yield return Unfold("prisme", 5);
            yield return Click("Bouton RETOUR AUX THÈMES");
            yield return Click("Bouton RETOUR");
            Check(!GeoTrophies.Has("explorateur"), "« Explorateur » pas encore gagné (niveau 4 pas étudié)");
            yield return Click("Bouton NIVEAU 4");
            yield return Click("Bouton MESURES");
            yield return new WaitForSeconds(0.5f);
            Check(GeoTrophies.Has("explorateur"), "Trophée « Explorateur » gagné après un thème dans chaque niveau");
            yield return Click("Bouton RETOUR AUX THÈMES");
        }

        /// <summary>La figure est posée juste au-dessus du socle (pas perdue dans le vide).</summary>
        void CheckSocle(string label)
        {
            if (m_Viewer.Figure == null) { Fail(label + " : pas de figure"); return; }
            float bottom = float.MaxValue;
            foreach (var r in m_Viewer.Figure.GetComponentsInChildren<Renderer>())
                if (r.GetComponent<TMPro.TMP_Text>() == null && r.GetComponent<TMPro.TMP_SubMesh>() == null) bottom = Mathf.Min(bottom, r.bounds.min.y);
            float gap = bottom - m_Viewer.SocleTop;
            Check(gap > -0.02f && gap < 0.16f, $"{label} : la figure est posée juste au-dessus du socle (écart {gap * 100f:0} cm)");
        }

        IEnumerator Unfold(string id, int faces)
        {
            Check(m_Study.CurrentFigure == id && m_Study.NetButtonVisible, $"Étude du solide « {id} » : le bouton « Déplier le patron » est là");
            yield return Click("Bouton DÉPLIER LE PATRON");
            yield return new WaitForSeconds(2.4f);
            var net = m_Viewer.Net;
            Check(net != null && net.Fold < 0.01f && net.FaceCount == faces, $"Patron du {id} déplié à plat : {(net != null ? net.FaceCount : 0)} faces (attendu {faces})");
            Check(m_Study.NetButtonText.StartsWith("REPLIER") && m_Study.LessonText.StartsWith("Le patron") && m_Study.MoreText.Contains("Replier"),
                "Le bouton devient « Replier le solide », la leçon décrit le patron et l'encadré explique comment le replier");
            if (net != null) CheckOnScreen(net.gameObject, $"Patron du {id}");
            yield return Shot($"patron-{id}");
            if (id == "cube") Check(GeoTrophies.Has("plieur"), "Trophée « Plieur » gagné");
            yield return Click("Bouton DÉPLIER LE PATRON");
            yield return new WaitForSeconds(1.0f);
            if (id == "cube") yield return Shot("patron-cube-repliage");
            yield return new WaitForSeconds(1.4f);
            Check(m_Viewer.Net != null && m_Viewer.Net.Fold > 0.99f, $"Le patron du {id} se replie en solide");
        }

        /// <summary>Le patron à plat reste entier dans l'écran (ou dans la vue du casque) et ne passe pas sous le panneau.</summary>
        void CheckOnScreen(GameObject figure, string label)
        {
            var bounds = new Bounds(figure.transform.position, Vector3.zero);
            foreach (var r in figure.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(r.bounds);
            if (m_Vr)
            {
                Check(InView(bounds.min) && InView(bounds.max), $"{label} : entier dans la vue du casque");
                return;
            }
            var camera = Camera.main;
            var panel = ScreenRect((RectTransform)m_Study.GetComponentInChildren<Canvas>(true).transform.Find("Contenu/Fond"), camera);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 8; i++)
            {
                var corner = new Vector3(i % 2 == 0 ? bounds.min.x : bounds.max.x, (i / 2) % 2 == 0 ? bounds.min.y : bounds.max.y, i < 4 ? bounds.min.z : bounds.max.z);
                Vector2 p = camera.WorldToScreenPoint(corner);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            bool inside = min.x >= 0 && min.y >= 0 && max.x <= Screen.width && max.y <= Screen.height;
            Check(inside && min.x >= panel.xMax - 2f, $"{label} : entier à l'écran, à droite du panneau");
        }

        static string Short(string text) => text.Length > 60 ? text.Substring(0, 60) + "…" : text;

        static readonly bool[] AllRight = { true, true, true, true, true, true };

        IEnumerator TestReset()
        {
            GeoProgress.Record(1, false, 6, 6, 500);
            yield return Click("Bouton CHANGER DE PROFIL");
            Check(Active("Type"), "« Changer de profil » ramène au choix du profil");
            yield return Click("Bouton DÉBUTANT");
            Check(Active("Niveaux") && !GeoApp.TutorialVisible, "Le tutoriel ne revient pas au deuxième passage");
            Check(GeoProgress.IsUnlocked(2, false), "Préparation : le niveau 2 est ouvert avant l'effacement");
            yield return Click("Bouton RÉGLAGES");
            yield return Click("Bouton EFFACER");
            var label = FindButton("Bouton EFFACER").GetComponentInChildren<TMP_Text>();
            Check(label.text.Contains("CONFIRMER") && GeoProgress.IsUnlocked(2, false), "Réglages, premier toucher sur « Effacer » : demande de confirmation, rien n'est effacé");
            yield return Shot("effacer-confirmation");
            yield return Click("Bouton EFFACER");
            Check(!GeoProgress.IsUnlocked(2, false) && GeoApp.LastToast.Contains("effacée"), "Deuxième toucher : progression effacée");
            yield return Click("Bouton RETOUR");
        }

        IEnumerator PlayChallenge(int level, bool[] plan, string tag, bool intermediate = false, bool practice = false,
            int listenAt = -1, int pauseAt = -1, int hintAt = -1, int quitTestAt = -1, bool launch = true, int meteorAt = -1)
        {
            if (launch) yield return Click(practice ? "Bouton ENTRAÎNEMENT" : "Bouton LANCER LE DÉFI");
            yield return new WaitForSeconds(0.4f);
            string what = practice ? $"Entraînement {level}" : $"Défi {level}";
            Check(m_Quiz.IntroVisible && m_Quiz.Practice == practice, $"{what} : l'intro du mini-jeu « {m_Quiz.GameName} » s'affiche");
            m_LastQuestions = new List<string>(m_Quiz.QuestionTexts);
            Check(m_LastQuestions.Count == 6 && string.Join(",", m_Quiz.QuestionDifficulties) == "1,1,2,2,3,3" || practice && m_LastQuestions.Count == 6,
                $"{what} : 6 questions de la plus facile à la plus difficile ({string.Join(",", m_Quiz.QuestionDifficulties)})");
            if (intermediate) Check(m_Quiz.IntroLevelText.Contains("plus rapides"), "Intermédiaire : l'intro annonce des questions plus dures et des cibles plus rapides");
            Check(m_Viewer.Figure == null, $"{what} : pendant l'intro, le socle est vide (la figure de la première question n'est pas dévoilée)");
            yield return Shot($"{tag}-intro");
            yield return Click("Bouton JOUER");
            yield return new WaitForSeconds(0.3f);
            yield return Shot($"{tag}-compte-a-rebours");
            float wait = 0f;
            while (!m_Quiz.QuestionVisible && wait < 5f) { wait += Time.deltaTime; yield return null; }
            Check(m_Quiz.QuestionVisible, $"{what} : le jeu démarre après « 3, 2, 1, GO »");

            int expected = 0;
            for (int q = 0; q < plan.Length; q++)
            {
                wait = 0f;
                while (!m_Quiz.CanAnswer && wait < 4f) { wait += Time.deltaTime; yield return null; }
                if (!m_Quiz.CanAnswer) { Fail($"{what}, question {q + 1} : impossible de répondre"); yield break; }
                // On regarde le mini-jeu bouger pendant 1,5 s : les bulles doivent rester visibles.
                yield return WatchBubbles(level, q, 1.5f);
                if (q == 0 || q == 4) yield return Shot($"{tag}-q{q + 1}-jeu");

                if (q == listenAt)
                {
                    yield return Click("Bouton ÉCOUTER");
                    string start = GeoVoice.Clean(m_Quiz.CurrentQuestion);
                    start = start.Substring(0, Mathf.Min(20, start.Length));
                    Check(GeoVoice.LastSpoken.StartsWith(start) && GeoVoice.LastSpoken.Contains("Les réponses"), $"« Écouter » lit la question et ses réponses (« {Short(GeoVoice.LastSpoken)} »)");
                }
                if (q == pauseAt)
                {
                    yield return Click("Bouton PAUSE");
                    bool hidden = true;
                    for (int i = 0; i < 4; i++) if (m_Quiz.Bubble(i).gameObject.activeSelf) hidden = false;
                    float time = m_Quiz.GameTime;
                    yield return new WaitForSeconds(0.6f);
                    Check(m_Quiz.Paused && hidden && Mathf.Approximately(time, m_Quiz.GameTime), "Pause : les bulles sont cachées et le jeu est arrêté");
                    yield return Shot($"{tag}-pause");
                    yield return Click("Bouton REPRENDRE");
                    bool shown = true;
                    for (int i = 0; i < 4; i++) if (!m_Quiz.Bubble(i).gameObject.activeSelf) shown = false;
                    Check(!m_Quiz.Paused && shown, "« Reprendre » : les bulles reviennent et le jeu repart");
                }
                if (q == quitTestAt)
                {
                    yield return Click("Bouton QUITTER LE DÉFI");
                    Check(m_Quiz.QuestionVisible && m_Quiz.QuitArmed && m_Quiz.QuitText.Contains("ENCORE"), "« Quitter le défi » en pleine partie : un premier toucher demande confirmation, la partie continue");
                    yield return Shot($"{tag}-quitter-confirmation");
                    yield return new WaitForSeconds(3.3f);
                    Check(!m_Quiz.QuitArmed && m_Quiz.QuitText == "QUITTER LE DÉFI", "Sans deuxième toucher, la demande s'annule toute seule");
                }
                if (q == hintAt)
                {
                    yield return Click("Bouton INDICE");
                    int removed = 0;
                    for (int i = 0; i < 4; i++) if (m_Quiz.Removed(i)) removed++;
                    Check(m_Quiz.HintsUsed == 1 && removed == 2 && !m_Quiz.Removed(m_Quiz.CorrectBubble) && !m_Quiz.HintAvailable,
                        "Indice : deux mauvaises réponses s'effacent, la bonne reste, un seul indice par question");
                    yield return new WaitForSeconds(0.4f);
                    yield return Shot($"{tag}-indice");
                    // Toucher une bulle éteinte ne compte pas comme une réponse.
                    int off = -1;
                    for (int i = 0; i < 4; i++) if (m_Quiz.Removed(i)) off = i;
                    yield return Press(m_Quiz.Bubble(off).Target, "Bulle éteinte par l'indice", 0.3f, true);
                    Check(m_Quiz.AnsweredCount == q && m_Quiz.CanAnswer, "Une bulle éteinte par l'indice ne peut pas être choisie");
                }
                if (q == meteorAt)
                {
                    // On laisse passer le bon météore : le bonus vitesse baisse et le joueur est prévenu.
                    int escaped = m_Quiz.MeteorsEscaped;
                    wait = 0f;
                    while (m_Quiz.MeteorsEscaped == escaped && wait < 14f) { wait += Time.deltaTime; yield return null; }
                    Check(m_Quiz.MeteorsEscaped > escaped && m_Quiz.HintLine.Contains("échappé"), "Pluie de météores : laisser passer le bon météore fait baisser le bonus et prévient le joueur");
                    yield return Shot($"{tag}-meteore-passe");
                }

                int target = plan[q] ? m_Quiz.CorrectBubble : (m_Quiz.CorrectBubble + 1) % 4;
                // Comme un joueur : on attend que la bulle visée soit bien visible (pas en train d'entrer ou de sortir du jeu).
                wait = 0f;
                while ((m_Quiz.Bubble(target).VisibleScale < 0.9f || !Uncovered(m_Quiz.Bubble(target).Target)) && wait < 8f) { wait += Time.deltaTime; yield return null; }
                int pulses = GeoHaptics.Count;
                // Une question sur deux, la bulle est seulement « appuyée » (sans relâcher dessus) : elle doit répondre quand même.
                yield return Press(m_Quiz.Bubble(target).Target, $"{what}, question {q + 1} : bulle", 0.08f, q % 2 == 1);
                if (q == 0) yield return Shot($"{tag}-q1-tir");
                yield return new WaitForSeconds(0.45f);
                if (plan[q]) expected++;
                Check(m_Quiz.AnsweredCount == q + 1 && m_Quiz.CorrectCount == expected,
                    $"{what}, question {q + 1} : réponse {(plan[q] ? "juste" : "fausse")} bien comptée");
                if (q == 0) Check(GeoHaptics.Count > pulses, "Une vibration accompagne le tir et la réponse");
                if (!plan[q] && !practice && q < plan.Length - 1 && System.Array.IndexOf(plan, false) == q)
                {
                    Check(m_Quiz.FeedbackText.Contains("plus possibles") && m_Quiz.RestartVisible && m_Quiz.HintLine == "",
                        "Première erreur : le jeu annonce que les 100 % ne sont plus possibles, propose « Recommencer le défi », sans répéter « Défi perdu »");
                }
                if (q == hintAt) Check(m_Quiz.LastGain > 0 && m_Quiz.LastGain <= 200, $"Avec l'indice, la bonne réponse rapporte 50 points de moins ({m_Quiz.LastGain} points)");
                if (q == 0 || !plan[q] || q == 5) yield return Shot($"{tag}-q{q + 1}-{(plan[q] ? "juste" : "faux")}");
                yield return Click("Bouton QUESTION SUIVANTE");
            }
            yield return new WaitForSeconds(0.9f);
            bool all = expected == plan.Length;
            Check(m_Quiz.ResultVisible && m_Quiz.Passed == all, $"{what} : résultat {(all ? "réussi" : "raté")} ({m_Quiz.CorrectCount}/6, {m_Quiz.Points} points)");
            yield return Shot($"{tag}-resultat");
        }

        /// <summary>Pendant le jeu, chaque bulle doit rester dans l'écran et ne pas trop chevaucher les autres.</summary>
        IEnumerator WatchBubbles(int level, int question, float duration)
        {
            var camera = Camera.main;
            float end = Time.time + duration;
            bool outside = false, overlap = false, hidden = false;
            var panel = ScreenRect(m_Quiz.PanelRect, camera);
            if (m_Vr)
            {
                // Casque : chaque bulle doit rester dans le champ de vision et atteignable au laser.
                while (Time.time < end)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        var bubble = m_Quiz.Bubble(i);
                        if (bubble.VisibleScale < 0.9f) continue;
                        if (!InView(bubble.Center)) outside = true;
                        if (!Uncovered(bubble.Target)) hidden = true;
                    }
                    yield return null;
                }
                if (question == 0 || outside || hidden)
                {
                    Check(!outside, $"Défi {level} ({m_Quiz.GameName}), question {question + 1} : les bulles restent dans le champ de vision du casque");
                    Check(!hidden, $"Défi {level} ({m_Quiz.GameName}), question {question + 1} : le laser atteint chaque bulle (rien ne la cache)");
                }
                yield break;
            }
            while (Time.time < end)
            {
                var rects = new Rect[4];
                for (int i = 0; i < 4; i++)
                {
                    rects[i] = ScreenRect((RectTransform)m_Quiz.Bubble(i).Target.transform, camera);
                    if (rects[i].width < 4f) continue; // bulle qui entre ou sort du jeu
                    if (rects[i].xMin < 0 || rects[i].yMin < 0 || rects[i].xMax > Screen.width || rects[i].yMax > Screen.height) outside = true;
                    if (rects[i].Overlaps(panel)) hidden = true;
                }
                for (int i = 0; i < 4; i++)
                for (int j = i + 1; j < 4; j++)
                {
                    if (rects[i].width < 4f || rects[j].width < 4f) continue;
                    float distance = Vector2.Distance(rects[i].center, rects[j].center);
                    if (distance < 0.6f * (rects[i].width + rects[j].width) / 2f) overlap = true;
                }
                yield return null;
            }
            if (question == 0 || outside || overlap || hidden)
            {
                Check(!hidden, $"Défi {level} ({m_Quiz.GameName}), question {question + 1} : les bulles ne passent pas sur le panneau");
                Check(!outside, $"Défi {level} ({m_Quiz.GameName}), question {question + 1} : les bulles restent dans l'écran");
                Check(!overlap, $"Défi {level} ({m_Quiz.GameName}), question {question + 1} : les bulles ne se cachent pas entre elles");
            }
        }

        /// <summary>Caméra pour passer de la scène à l'écran : aucune pour une interface collée à l'écran.</summary>
        static Camera CameraFor(Transform element)
        {
            var canvas = element.GetComponentInParent<Canvas>();
            return canvas != null && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : Camera.main;
        }

        static Rect ScreenRect(RectTransform rect, Camera unused)
        {
            var camera = CameraFor(rect);
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var corner in corners)
            {
                Vector2 p = RectTransformUtility.WorldToScreenPoint(camera, corner);
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        // ---------- Clics ----------

        static Button FindButton(string name)
        {
            foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (button.name == name && button.gameObject.activeInHierarchy) return button;
            return null;
        }

        /// <summary>Le grand bouton de l'écran de résultat : on vérifie son texte avant de cliquer.</summary>
        IEnumerator ClickResult(string expected)
        {
            Check(m_Quiz.PrimaryText == expected, $"Le bouton du résultat dit « {expected} » (il dit « {m_Quiz.PrimaryText} »)");
            yield return Click("Bouton ACTION DU RÉSULTAT");
        }

        IEnumerator Click(string name)
        {
            var button = FindButton(name);
            if (button == null)
            {
                Fail($"Bouton introuvable à l'écran : « {name} »");
                yield break;
            }
            yield return Press(button.gameObject, $"« {name.Replace("Bouton ", "").Replace("Lien ", "")} »", 0.7f);
        }

        /// <summary>Clique au centre de l'élément, à l'écran, comme un doigt : on vérifie d'abord que rien ne le cache.</summary>
        /// <param name="down">Envoie seulement « appui » (sans relâcher dessus), comme un doigt sur une bulle qui bouge.</param>
        IEnumerator Press(GameObject target, string label, float after, bool down = false)
        {
            var rect = (RectTransform)target.transform;
            var system = EventSystem.current;
            PointerEventData data;
            bool inside;
            if (m_Vr)
            {
                // Casque : un laser part de la main droite vers le centre de l'élément.
                data = Laser(rect.TransformPoint(rect.rect.center));
                inside = InView(rect.TransformPoint(rect.rect.center));
            }
            else
            {
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(CameraFor(rect), rect.TransformPoint(rect.rect.center));
                data = new PointerEventData(system) { position = screen, button = PointerEventData.InputButton.Left };
                inside = screen.x >= 0 && screen.y >= 0 && screen.x <= Screen.width && screen.y <= Screen.height;
            }
            m_Hits.Clear();
            system.RaycastAll(data, m_Hits);
            bool reached = m_Hits.Count > 0 && (m_Hits[0].gameObject == target || m_Hits[0].gameObject.transform.IsChildOf(target.transform));
            if (!inside) Fail($"{label} : hors de {(m_Vr ? "la vue du casque" : "l'écran")}");
            else if (!reached) Fail($"{label} : le toucher tombe sur « {(m_Hits.Count > 0 ? m_Hits[0].gameObject.name : "rien")} »");
            else m_Pass++;
            if (m_Hits.Count > 0)
            {
                data.pointerCurrentRaycast = data.pointerPressRaycast = m_Hits[0];
                if (down) ExecuteEvents.ExecuteHierarchy(m_Hits[0].gameObject, data, ExecuteEvents.pointerDownHandler);
                else ExecuteEvents.ExecuteHierarchy(m_Hits[0].gameObject, data, ExecuteEvents.pointerClickHandler);
            }
            yield return new WaitForSeconds(after);
        }

        /// <summary>Vrai si rien ne cache l'élément à l'écran (une autre bulle devant, par exemple).</summary>
        bool Uncovered(GameObject target)
        {
            var rect = (RectTransform)target.transform;
            m_Hits.Clear();
            if (m_Vr) EventSystem.current.RaycastAll(Laser(rect.TransformPoint(rect.rect.center)), m_Hits);
            else
            {
                Vector2 screen = RectTransformUtility.WorldToScreenPoint(CameraFor(rect), rect.TransformPoint(rect.rect.center));
                EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screen }, m_Hits);
            }
            return m_Hits.Count > 0 && (m_Hits[0].gameObject == target || m_Hits[0].gameObject.transform.IsChildOf(target.transform));
        }

        /// <summary>Rayon de la manette droite (main un peu à droite et sous les yeux) vers un point.</summary>
        PointerEventData Laser(Vector3 point)
        {
            var head = Camera.main.transform;
            var hand = head.position + head.right * 0.2f - head.up * 0.35f + head.forward * 0.15f;
            var direction = (point - hand).normalized;
            return new UnityEngine.XR.Interaction.Toolkit.UI.TrackedDeviceEventData(EventSystem.current)
            {
                rayPoints = new List<Vector3> { hand, hand + direction * 20f },
                layerMask = ~0,
                button = PointerEventData.InputButton.Left,
            };
        }

        /// <summary>Vrai si le point est dans le champ de vision confortable du casque (50° de côté, 40° en hauteur).</summary>
        static bool InView(Vector3 point)
        {
            var local = Camera.main.transform.InverseTransformPoint(point);
            float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, pitch = Mathf.Atan2(local.y, local.z) * Mathf.Rad2Deg;
            return local.z > 0f && Mathf.Abs(yaw) < 50f && Mathf.Abs(pitch) < 40f;
        }

        // ---------- Vérifications ----------

        /// <summary>
        /// Pages Niveaux et Thèmes, débutant et intermédiaire, niveaux 1 à 4 : le bloc de gauche et la colonne de droite
        /// occupent la même bande verticale (même haut, même bas, même milieu), et le bloc de gauche est centré dans sa zone.
        /// </summary>
        IEnumerator TestLayout()
        {
            Note("— Mise en page des pages Niveaux et Thèmes —");
            foreach (bool intermediate in new[] { false, true })
            {
                string profile = intermediate ? "intermediaire" : "debutant";
                for (int level = 1; level <= GeoProgress.LevelCount; level++)
                    GeoProgress.Record(level, intermediate, GeoQuiz.QuestionCount, GeoQuiz.QuestionCount, 900, 3);
                if (intermediate)
                {
                    yield return Click("Bouton CHANGER DE PROFIL");
                    yield return Click("Bouton INTERMÉDIAIRE");
                }
                else
                {
                    // On revient sur la page pour qu'elle affiche les niveaux ouverts.
                    yield return Click("Bouton CHANGER DE PROFIL");
                    yield return Click("Bouton DÉBUTANT");
                }
                Check(Active("Niveaux"), $"Profil {profile} : page des niveaux");
                yield return new WaitForSeconds(0.4f);
                CheckColumns("Niveaux", $"Page « Choisis un niveau » ({profile})");
                yield return Shot($"mise-en-page-niveaux-{profile}");
                for (int level = 1; level <= GeoProgress.LevelCount; level++)
                {
                    yield return Click("Bouton NIVEAU " + level);
                    yield return new WaitForSeconds(0.4f);
                    CheckColumns("Niveau choisi", $"Page « Choisis un thème », niveau {level} ({profile})");
                    yield return Shot($"mise-en-page-niveau{level}-{profile}");
                    yield return Click("Bouton RETOUR");
                }
            }
        }

        /// <summary>Compare le bloc de gauche (x &lt; 640) et la colonne de droite (x &gt; 900) d'une page.</summary>
        void CheckColumns(string pageName, string label)
        {
            RectTransform page = null;
            foreach (var rect in FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (rect.name == pageName && rect.gameObject.activeInHierarchy) page = rect;
            if (page == null) { Fail(label + " : page introuvable"); return; }
            float leftTop = float.MaxValue, leftBottom = float.MinValue, rightTop = float.MaxValue, rightBottom = float.MinValue;
            float leftMin = float.MaxValue, leftMax = float.MinValue;
            var corners = new Vector3[4];
            foreach (Transform child in page)
            {
                if (!child.gameObject.activeSelf || child is not RectTransform rt) continue;
                var text = child.GetComponent<TMP_Text>();
                bool button = child.GetComponent<Button>() != null;
                if (!button && (text == null || string.IsNullOrWhiteSpace(text.text))) continue;
                rt.GetWorldCorners(corners);
                Vector3 a = page.InverseTransformPoint(corners[0]), b = page.InverseTransformPoint(corners[2]);
                // Coordonnées de la page : 0 en haut, vers le bas positif (comme dans GeoApp).
                float top = page.rect.yMax - Mathf.Max(a.y, b.y), bottom = page.rect.yMax - Mathf.Min(a.y, b.y);
                float x = (a.x + b.x) / 2f - page.rect.xMin;
                if (top < 160f) continue; // le titre « Choisis… » au-dessus des colonnes
                if (x < 640f)
                {
                    leftTop = Mathf.Min(leftTop, top); leftBottom = Mathf.Max(leftBottom, bottom);
                    if (button) { leftMin = Mathf.Min(leftMin, Mathf.Min(a.x, b.x) - page.rect.xMin); leftMax = Mathf.Max(leftMax, Mathf.Max(a.x, b.x) - page.rect.xMin); }
                }
                else if (x > 900f) { rightTop = Mathf.Min(rightTop, top); rightBottom = Mathf.Max(rightBottom, bottom); }
            }
            float leftMiddle = (leftTop + leftBottom) / 2f, rightMiddle = (rightTop + rightBottom) / 2f;
            Check(Mathf.Abs(leftTop - rightTop) <= 25f && Mathf.Abs(leftBottom - rightBottom) <= 25f && Mathf.Abs(leftMiddle - rightMiddle) <= 12f,
                $"{label} : même bande verticale à gauche ({leftTop:0} → {leftBottom:0}, milieu {leftMiddle:0}) et à droite ({rightTop:0} → {rightBottom:0}, milieu {rightMiddle:0})");
            float center = (leftMin + leftMax) / 2f;
            Check(Mathf.Abs(center - 313f) <= 12f, $"{label} : les boutons de gauche sont centrés dans leur zone (milieu x = {center:0}, attendu 313)");
        }

        static bool Active(string pageName)
        {
            foreach (var rect in FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (rect.name == pageName && rect.gameObject.activeInHierarchy) return true;
            return false;
        }

        void CheckDarkLabel(string buttonName)
        {
            var button = FindButton(buttonName);
            if (button == null) { Fail($"Bouton introuvable : {buttonName}"); return; }
            var color = button.GetComponentInChildren<TMP_Text>().color;
            Check(color.grayscale < 0.3f, $"Le texte du bouton doré « {buttonName.Replace("Bouton ", "")} » est foncé, donc lisible ({color.grayscale:0.00})");
        }

        void Check(bool condition, string message)
        {
            if (condition) { m_Pass++; Note("RÉUSSI  " + message); }
            else Fail(message);
        }

        void Fail(string message)
        {
            m_Fail++;
            Note("ÉCHEC   " + message);
        }

        void Note(string line)
        {
            m_Log.AppendLine(line);
            Debug.Log("GeoLab test : " + line);
            File.WriteAllText(Path.Combine(Folder, "rapport.txt"), m_Log + $"\n(en cours : {m_Pass} réussis, {m_Fail} échecs)\n");
        }

        readonly HashSet<string> m_OffStyle = new HashSet<string>();
        readonly HashSet<string> m_StyledButtons = new HashSet<string>();

        /// <summary>À chaque capture : tous les boutons visibles suivent le style commun (principal ou secondaire).</summary>
        void CheckButtonStyles()
        {
            foreach (var button in FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (!button.gameObject.activeInHierarchy || button.GetComponentInParent<AnswerBubble>() != null) continue;
                if (!button.name.StartsWith("Bouton") && !button.name.StartsWith("Réglage")) continue;
                m_StyledButtons.Add(button.name);
                if (!GeoUI.HasCommonStyle(button)) m_OffStyle.Add(button.name);
            }
        }

        IEnumerator Shot(string name)
        {
            CheckButtonStyles();
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(Folder, $"{++m_Shot:00}-{name}.png"));
            yield return null;
        }

        IEnumerator Finish()
        {
            Check(m_OffStyle.Count == 0, $"Boutons uniformes : {m_StyledButtons.Count} boutons différents vus, tous au style commun (dégradé ou contour){(m_OffStyle.Count > 0 ? " ; hors style : " + string.Join(", ", m_OffStyle) : "")}");
            m_Log.AppendLine($"\n=== TERMINÉ : {m_Pass} vérifications réussies, {m_Fail} échec(s), {m_Shot} captures ===");
            File.WriteAllText(Path.Combine(Folder, "rapport.txt"), m_Log.ToString());
            Debug.Log($"GeoLab test : terminé, {m_Pass} réussis, {m_Fail} échecs");
            yield return new WaitForSeconds(1f);
            UnityEditor.EditorPrefs.SetBool(Flag, false);
            UnityEditor.EditorPrefs.SetBool("GeoLab.TestCasque", false);
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
#endif
