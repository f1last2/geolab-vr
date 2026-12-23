using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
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

        IEnumerator Start()
        {
            GeoApp.StudyOpen = false;
            // On laisse à OpenXR le temps de démarrer le casque.
            yield return new WaitForSeconds(0.5f);
            // Pas de casque si aucun module XR n'est chargé (éditeur, PC, téléphone).
            var xr = UnityEngine.XR.Management.XRGeneralSettings.Instance;
            bool headset = xr != null && xr.Manager != null && xr.Manager.activeLoader != null && XRSettings.isDeviceActive;
            GeoApp.Desktop = !headset;
            GeoApp.Touch = !headset && (Application.isMobilePlatform || PhoneTestInEditor());
            Debug.Log("GeoLab : " + (headset ? "casque détecté (" + XRSettings.loadedDeviceName + ")"
                : GeoApp.Touch ? "mode téléphone, écran tactile" : "mode ordinateur, sans casque"));
            if (headset)
            {
                // Dans le casque, seuls les lasers des manettes cliquent : on coupe la souris.
                foreach (var raycaster in FindObjectsByType<UnityEngine.UI.GraphicRaycaster>(FindObjectsSortMode.None))
                    if (raycaster.GetType() == typeof(UnityEngine.UI.GraphicRaycaster)) raycaster.enabled = false;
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

            if (GeoApp.Touch)
            {
                camera.fieldOfView = phoneFieldOfView;
                m_Pitch = phonePitch;
                m_Camera.rotation = Quaternion.Euler(m_Pitch, 0f, 0f);
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Application.targetFrameRate = 60;
                UseTouchInput();
            }
        }

        /// <summary>
        /// Sur téléphone, on garde le module d'entrée de la VR (XRUIInputModule) et on lui fait lire
        /// le toucher de l'écran avec l'ancien système d'entrée, plus simple et fiable pour des tapes rapides.
        /// </summary>
        static void UseTouchInput()
        {
            var system = EventSystem.current != null ? EventSystem.current : FindAnyObjectByType<EventSystem>();
            if (system == null) return;
            var module = system.GetComponent<UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule>();
            if (module == null) return;
            module.activeInputMode = UnityEngine.XR.Interaction.Toolkit.UI.XRUIInputModule.ActiveInputMode.InputManagerBindings;
            module.enableTouchInput = true;
            module.enableMouseInput = true;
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
            if (!GeoApp.Desktop || m_Camera == null) return;
            if (GeoApp.Touch)
            {
                // Sur téléphone, on recule pendant l'étude pour voir le panneau et la figure en entier.
                var target = new Vector3(0f, eyeHeight, GeoApp.StudyOpen ? -0.45f : 0f);
                m_Camera.position = Vector3.Lerp(m_Camera.position, target, 1f - Mathf.Exp(-6f * Time.deltaTime));
            }
            Vector2 delta = Vector2.zero;
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) delta = mouse.delta.ReadValue() * 0.15f;
            else if (GeoApp.Touch) delta = TouchLook();
            if (delta == Vector2.zero) return;
            m_Yaw += delta.x;
            m_Pitch = Mathf.Clamp(m_Pitch - delta.y, -60f, 60f);
            m_Camera.rotation = Quaternion.Euler(m_Pitch, m_Yaw, 0f);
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
