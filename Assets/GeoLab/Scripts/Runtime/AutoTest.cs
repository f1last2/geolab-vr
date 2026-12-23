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

            yield return Shot("demarrage");
            yield return Click("Passer");
            Check(Active("Connexion"), "Le démarrage mène à la connexion");
            yield return Shot("connexion");
            yield return Click("Bouton SE CONNECTER");
            Check(Active("Type"), "Se connecter mène au choix du profil");
            yield return Shot("profil");
            yield return Click("Bouton DÉBUTANT");
            Check(Active("Niveaux"), "Débutant mène au choix du niveau");

            if (!m_Short) yield return TestReset();
            yield return Shot("niveaux-verrouilles");
            Check(!GeoProgress.IsUnlocked(2, false), "Le niveau 2 est verrouillé au départ");
            yield return Click("Bouton NIVEAU 2");
            Check(Active("Niveaux") && GeoApp.LastToast.Contains("verrouillé"), "Toucher un niveau verrouillé affiche un message et ne l'ouvre pas");

            // Niveau 1 : tout juste.
            yield return Click("Bouton NIVEAU 1");
            Check(Active("Niveau choisi"), "Le niveau 1 s'ouvre");
            CheckDarkLabel("Bouton LANCER LE DÉFI");
            yield return Shot("niveau1");
            yield return PlayChallenge(1, AllRight, "niveau1");
            if (m_Short) { yield return Finish(); yield break; }
            Check(GeoProgress.IsUnlocked(2, false), "Réussir le défi 1 débloque le niveau 2");
            yield return ClickResult("NIVEAU SUIVANT");
            Check(Active("Niveau choisi"), "« Niveau suivant » ouvre le niveau 2");

            // Niveau 2 : une erreur, puis on recommence.
            yield return PlayChallenge(2, new[] { false, true, true, true, true, true }, "niveau2-rate");
            Check(!GeoProgress.IsUnlocked(3, false), "Une erreur au défi 2 laisse le niveau 3 verrouillé");
            yield return ClickResult("REPRENDRE LE NIVEAU");
            Check(Active("Niveau choisi"), "« Reprendre le niveau » ramène au niveau 2");
            yield return PlayChallenge(2, AllRight, "niveau2");
            Check(GeoProgress.IsUnlocked(3, false), "Réussir le défi 2 débloque le niveau 3");
            yield return ClickResult("NIVEAU SUIVANT");

            yield return PlayChallenge(3, AllRight, "niveau3");
            Check(GeoProgress.IsUnlocked(4, false), "Réussir le défi 3 débloque le niveau 4");
            yield return ClickResult("NIVEAU SUIVANT");

            yield return PlayChallenge(4, AllRight, "niveau4");
            Check(m_Quiz.ResultMessage.Contains("tous les défis"), "Le défi 4 annonce la fin de GeoLab");
            yield return ClickResult("RETOUR AUX NIVEAUX");
            Check(Active("Niveaux"), "Retour au choix des niveaux");
            yield return Shot("niveaux-tous-reussis");

            // Étude d'une figure, puis retour.
            yield return Click("Bouton NIVEAU 1");
            yield return Click("Bouton LIGNES");
            yield return new WaitForSeconds(1f);
            yield return Shot("etude-lignes");
            yield return Click("Lien RETOUR AUX THÈMES");
            Check(Active("Niveau choisi"), "Le panneau d'étude revient aux thèmes");

            // Quitter un défi pendant l'intro.
            yield return Click("Bouton LANCER LE DÉFI");
            yield return Click("Lien QUITTER LE DÉFI");
            Check(Active("Niveau choisi") && !m_Quiz.IntroVisible, "« Quitter le défi » ramène au niveau");

            // Profil intermédiaire : progression séparée, cibles plus rapides.
            yield return Click("Lien RETOUR");
            yield return Click("Lien RETOUR");
            Check(Active("Type"), "Retour au choix du profil");
            yield return Click("Bouton INTERMÉDIAIRE");
            Check(!GeoProgress.IsUnlocked(2, true), "Le profil intermédiaire a sa propre progression (niveau 2 fermé)");
            yield return Shot("niveaux-intermediaire");
            yield return Click("Bouton NIVEAU 1");
            yield return PlayChallenge(1, AllRight, "intermediaire-niveau1", true);

            yield return Finish();
        }

        static readonly bool[] AllRight = { true, true, true, true, true, true };

        IEnumerator TestReset()
        {
            GeoProgress.Record(1, false, 6, 6, 500);
            yield return Click("Bouton RETOUR".Replace("Bouton", "Lien"));
            yield return Click("Bouton DÉBUTANT");
            Check(GeoProgress.IsUnlocked(2, false), "Préparation : le niveau 2 est ouvert avant l'effacement");
            yield return Click("Lien Effacer ma progression");
            var label = FindButton("Lien Effacer ma progression").GetComponentInChildren<TMP_Text>();
            Check(label.text.Contains("confirmer"), "Premier toucher sur « Effacer » : demande de confirmation");
            yield return Shot("effacer-confirmation");
            yield return Click("Lien Effacer ma progression");
            Check(!GeoProgress.IsUnlocked(2, false) && GeoApp.LastToast.Contains("effacée"), "Deuxième toucher : progression effacée");
        }

        IEnumerator PlayChallenge(int level, bool[] plan, string tag, bool intermediate = false)
        {
            yield return Click("Bouton LANCER LE DÉFI");
            yield return new WaitForSeconds(0.4f);
            Check(m_Quiz.IntroVisible, $"Défi {level} : l'intro du mini-jeu « {m_Quiz.GameName} » s'affiche");
            if (intermediate) Check(m_Quiz.IntroLevelText.Contains("plus rapides"), "Intermédiaire : l'intro annonce des cibles plus rapides");
            yield return Shot($"{tag}-intro");
            yield return Click("Bouton JOUER");
            yield return new WaitForSeconds(0.3f);
            yield return Shot($"{tag}-compte-a-rebours");
            float wait = 0f;
            while (!m_Quiz.QuestionVisible && wait < 5f) { wait += Time.deltaTime; yield return null; }
            Check(m_Quiz.QuestionVisible, $"Défi {level} : le jeu démarre après « 3, 2, 1, GO »");

            int expected = 0;
            for (int q = 0; q < plan.Length; q++)
            {
                wait = 0f;
                while (!m_Quiz.CanAnswer && wait < 4f) { wait += Time.deltaTime; yield return null; }
                if (!m_Quiz.CanAnswer) { Fail($"Défi {level}, question {q + 1} : impossible de répondre"); yield break; }
                // On regarde le mini-jeu bouger pendant 1,5 s : les bulles doivent rester visibles.
                yield return WatchBubbles(level, q, 1.5f);
                if (q == 0 || q == 4) yield return Shot($"{tag}-q{q + 1}-jeu");
                int target = plan[q] ? m_Quiz.CorrectBubble : (m_Quiz.CorrectBubble + 1) % 4;
                // Comme un joueur : on attend que la bulle visée soit bien visible (pas en train d'entrer ou de sortir du jeu).
                wait = 0f;
                while ((m_Quiz.Bubble(target).VisibleScale < 0.9f || !Uncovered(m_Quiz.Bubble(target).Target)) && wait < 8f) { wait += Time.deltaTime; yield return null; }
                yield return Press(m_Quiz.Bubble(target).Target, $"Défi {level}, question {q + 1} : bulle", 0.08f);
                if (q == 0) yield return Shot($"{tag}-q1-tir");
                yield return new WaitForSeconds(0.45f);
                if (plan[q]) expected++;
                Check(m_Quiz.AnsweredCount == q + 1 && m_Quiz.CorrectCount == expected,
                    $"Défi {level}, question {q + 1} : réponse {(plan[q] ? "juste" : "fausse")} bien comptée");
                if (q == 0 || !plan[q] || q == 5) yield return Shot($"{tag}-q{q + 1}-{(plan[q] ? "juste" : "faux")}");
                yield return Click("Bouton QUESTION SUIVANTE");
            }
            yield return new WaitForSeconds(0.9f);
            bool all = expected == plan.Length;
            Check(m_Quiz.ResultVisible && m_Quiz.Passed == all, $"Défi {level} : résultat {(all ? "réussi" : "raté")} ({m_Quiz.CorrectCount}/6, {m_Quiz.Points} points)");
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
        IEnumerator Press(GameObject target, string label, float after)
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
                ExecuteEvents.ExecuteHierarchy(m_Hits[0].gameObject, data, ExecuteEvents.pointerClickHandler);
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

        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(Folder, $"{++m_Shot:00}-{name}.png"));
            yield return null;
        }

        IEnumerator Finish()
        {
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
