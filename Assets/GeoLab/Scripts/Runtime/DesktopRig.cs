using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.XR;

namespace GeoLab
{
    /// <summary>
    /// Sans casque, GeoLab se joue sur un écran :
    /// - sur ordinateur : clic gauche pour les boutons, clic droit maintenu pour regarder autour ;
    /// - sur téléphone : on touche les boutons, on glisse le doigt dans le vide pour regarder autour.
    /// </summary>
    public class DesktopRig : MonoBehaviour
    {
        public float eyeHeight = 1.6f;
        /// <summary>Champ de vision sur téléphone : le panneau remplit l'écran en paysage.</summary>
        public float phoneFieldOfView = 46f;
        /// <summary>Sur téléphone, on baisse un peu le regard : le panneau est sous les yeux.</summary>
        public float phonePitch = 4f;

        Transform m_Camera;
        float m_Yaw, m_Pitch;
        bool m_Looking;
        Vector2 m_LastTouch;
        readonly List<RaycastResult> m_Hits = new();

        void Awake()
        {
            // Le projet n'utilise que le nouveau système d'entrée (Input System) : le module VR doit le lire lui aussi.
            var module = FindAnyObjectByType<XRUIInputModule>();
            if (module != null) module.activeInputMode = XRUIInputModule.ActiveInputMode.InputSystemActions;
        }

        IEnumerator Start()
        {
            GeoApp.StudyOpen = false;
            // On laisse à OpenXR le temps de démarrer le casque.
            yield return new WaitForSeconds(0.5f);
            // Pas de casque si aucun module XR n'est chargé (éditeur, PC, téléphone).
            var xr = UnityEngine.XR.Management.XRGeneralSettings.Instance;
            bool simulated = VrTestInEditor();
            bool headset = simulated || (xr != null && xr.Manager != null && xr.Manager.activeLoader != null && XRSettings.isDeviceActive);
            GeoApp.Desktop = !headset;
            GeoApp.Touch = !headset && (Application.isMobilePlatform || PhoneTestInEditor());
            Debug.Log("GeoLab : " + (headset ? "casque détecté (" + XRSettings.loadedDeviceName + ")"
                : GeoApp.Touch ? "mode téléphone, écran tactile" : "mode ordinateur, sans casque"));
            if (headset)
            {
                // Dans le casque, seuls les lasers des manettes cliquent : on coupe la souris.
                foreach (var raycaster in FindObjectsByType<UnityEngine.UI.GraphicRaycaster>(FindObjectsSortMode.None))
                    if (raycaster.GetType() == typeof(UnityEngine.UI.GraphicRaycaster)) raycaster.enabled = false;
                if (simulated && Camera.main != null)
                {
                    // Casque simulé dans l'éditeur : tête à 1,60 m, champ de vision proche de celui du Quest.
                    var head = Camera.main;
                    foreach (var behaviour in head.GetComponents<Behaviour>())
                        if (behaviour.GetType().Name.Contains("TrackedPoseDriver")) behaviour.enabled = false;
                    head.transform.SetPositionAndRotation(new Vector3(0f, eyeHeight, 0f), Quaternion.identity);
                    head.fieldOfView = 90f;
                    Debug.Log("GeoLab : casque simulé dans l'éditeur");
                }
                // Mode assis : la vue est remontée dès le départ.
                if (GeoSettings.Seated)
                {
                    yield return new WaitForSeconds(0.5f);
                    GeoComfort.Recenter();
                }
                yield break;
            }

            var camera = Camera.main;
            if (camera == null) yield break;
            m_Camera = camera.transform;
            foreach (var behaviour in camera.GetComponents<Behaviour>())
                if (behaviour.GetType().Name.Contains("TrackedPoseDriver")) behaviour.enabled = false;
            m_Camera.position = new Vector3(0f, eyeHeight, 0f);
            m_Camera.rotation = Quaternion.identity;

            // Les manettes n'ont pas de position sans casque : on les cache.
            foreach (var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if (t.name.Contains("Controller") && t.parent != null && t.parent.name.Contains("Camera Offset")) t.gameObject.SetActive(false);

            UseScreenInput();
            // Sur un écran plat (téléphone ou ordinateur), les panneaux deviennent une interface collée à l'écran :
            // les textes restent lisibles, et la scène 3D (figure, bulles) occupe le reste de l'écran.
            camera.fieldOfView = phoneFieldOfView;
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (canvas.name == "Écran GeoLab") GeoApp.MoveToScreen(canvas, false);
                else if (canvas.name == "Panneau d'étude" || canvas.name == "Panneau du défi") GeoApp.MoveToScreen(canvas, true);
            }
            if (GeoApp.Touch)
            {
                m_Pitch = phonePitch;
                m_Camera.rotation = Quaternion.Euler(m_Pitch, 0f, 0f);
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Application.targetFrameRate = 60;
            }
        }

        /// <summary>
        /// Sans casque, le module d'entrée de l'Input System gère la souris et le toucher de l'écran.
        /// Le module VR est coupé : il ne sert qu'aux lasers des manettes.
        /// </summary>
        static void UseScreenInput()
        {
            var system = EventSystem.current != null ? EventSystem.current : FindAnyObjectByType<EventSystem>();
            if (system == null) return;
            foreach (var module in system.GetComponents<BaseInputModule>()) module.enabled = false;
            var screen = system.GetComponent<InputSystemUIInputModule>();
            if (screen == null) screen = system.gameObject.AddComponent<InputSystemUIInputModule>();
            screen.AssignDefaultActions();
            screen.enabled = true;
        }

        /// <summary>Test dans l'éditeur : on fait comme si un casque était branché (menu GeoLab > Tests).</summary>
        static bool VrTestInEditor()
        {
#if UNITY_EDITOR
            return UnityEditor.EditorPrefs.GetBool("GeoLab.TestCasque", false);
#else
            return false;
#endif
        }

        static bool PhoneTestInEditor()
        {
#if UNITY_EDITOR
            return UnityEditor.EditorPrefs.GetBool("GeoLab.TestTelephone", false);
#else
            return false;
#endif
        }

        void Update()
        {
#if UNITY_EDITOR
            // F12 : capture de la vue de jeu, en pleine définition, dans Logs/Captures.
            var keys = Keyboard.current;
            if (keys != null && keys.f12Key.wasPressedThisFrame)
            {
                System.IO.Directory.CreateDirectory("Logs/Captures");
                ScreenCapture.CaptureScreenshot($"Logs/Captures/geolab-{System.DateTime.Now:HHmmss}.png");
            }
#endif
            if (!GeoApp.Desktop || m_Camera == null) return;
            float blend = 1f - Mathf.Exp(-6f * Time.deltaTime);
            if (GeoApp.StudyOpen)
            {
                // Écran plat, pendant l'étude ou le défi : le panneau est collé à gauche de l'écran,
                // la caméra cadre la figure et la zone de jeu sur la droite.
                m_Camera.position = Vector3.Lerp(m_Camera.position, PhoneStudyPosition(), blend);
                m_Camera.rotation = Quaternion.Slerp(m_Camera.rotation, Quaternion.identity, blend);
                return;
            }
            m_Camera.position = Vector3.Lerp(m_Camera.position, new Vector3(0f, eyeHeight, 0f), blend);
            Vector2 delta = Vector2.zero;
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) delta = mouse.delta.ReadValue() * 0.15f;
            else if (GeoApp.Touch) delta = TouchLook();
            m_Yaw += delta.x;
            m_Pitch = Mathf.Clamp(m_Pitch - delta.y, -60f, 60f);
            m_Camera.rotation = Quaternion.Slerp(m_Camera.rotation, Quaternion.Euler(m_Pitch, m_Yaw, 0f), GeoApp.Touch ? blend : 1f);
        }

        /// <summary>Zone 3D à montrer sur téléphone : la figure (à gauche) et la zone de jeu du défi (à droite).</summary>
        static readonly Vector2 ContentX = new Vector2(-0.02f, 1.66f), ContentY = new Vector2(0.95f, 2.08f);
        const float ContentDepth = 1.45f;

        /// <summary>
        /// Place de la caméra du téléphone pendant l'étude et le défi, calculée selon la forme de l'écran :
        /// le panneau occupe la gauche (760 / 1000 de la hauteur), la zone 3D doit tenir dans le reste.
        /// </summary>
        Vector3 PhoneStudyPosition()
        {
            float aspect = Mathf.Max(1.2f, Screen.width / (float)Mathf.Max(1, Screen.height));
            float tanV = Mathf.Tan(phoneFieldOfView * 0.5f * Mathf.Deg2Rad), tanH = tanV * aspect;
            float panel = 0.76f / aspect, margin = 0.04f;
            float distance = (ContentX.y - ContentX.x) / (tanH * (2f - 2f * panel - 2f * margin));
            distance = Mathf.Max(distance, (ContentY.y - ContentY.x) / (2f * tanV * (1f - margin)));
            float x = ContentX.y - distance * tanH * (1f - margin);
            return new Vector3(x, (ContentY.x + ContentY.y) / 2f, ContentDepth - distance);
        }

        /// <summary>Un doigt qui glisse hors des panneaux et de la figure fait tourner la vue.</summary>
        Vector2 TouchLook()
        {
            var screen = Touchscreen.current;
            if (screen == null) return Vector2.zero;
            var touch = screen.primaryTouch;
            Vector2 position = touch.position.ReadValue();
            if (touch.press.wasPressedThisFrame)
            {
                m_Looking = !OverPanel(position) && !FigureViewer.IsFigureAt(position);
                m_LastTouch = position;
                return Vector2.zero;
            }
            if (!touch.press.isPressed || !m_Looking) { m_Looking = false; return Vector2.zero; }
            var delta = position - m_LastTouch;
            m_LastTouch = position;
            // On « tire » le décor : le doigt vers la droite tourne la vue vers la gauche.
            return -delta * (90f / Screen.height);
        }

        bool OverPanel(Vector2 position)
        {
            var system = EventSystem.current;
            if (system == null) return false;
            m_Hits.Clear();
            system.RaycastAll(new PointerEventData(system) { position = position }, m_Hits);
            return m_Hits.Count > 0;
        }
    }
}
