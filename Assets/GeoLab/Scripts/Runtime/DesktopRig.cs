using System.Collections;
using UnityEngine;
using UnityEngine.XR;

namespace GeoLab
{
    /// <summary>
    /// Sans casque branché, on joue sur ordinateur : la caméra est mise à hauteur d'yeux,
    /// on clique avec la souris et on tourne la tête avec le clic droit.
    /// </summary>
    public class DesktopRig : MonoBehaviour
    {
        public float eyeHeight = 1.6f;
        Transform m_Camera;
        float m_Yaw, m_Pitch;

        IEnumerator Start()
        {
            // On laisse à OpenXR le temps de démarrer le casque.
            yield return new WaitForSeconds(0.5f);
            // Pas de casque si aucun module XR n'est chargé (cas de l'éditeur et du PC).
            var xr = UnityEngine.XR.Management.XRGeneralSettings.Instance;
            bool headset = xr != null && xr.Manager != null && xr.Manager.activeLoader != null && XRSettings.isDeviceActive;
            GeoApp.Desktop = !headset;
            Debug.Log($"GeoLab : {(headset ? "casque détecté (" + XRSettings.loadedDeviceName + ")" : "mode ordinateur, sans casque")}");
            if (!GeoApp.Desktop)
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
        }

        void Update()
        {
            if (!GeoApp.Desktop || m_Camera == null) return;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse == null || !mouse.rightButton.isPressed) return;
            var delta = mouse.delta.ReadValue() * 0.15f;
            m_Yaw += delta.x;
            m_Pitch = Mathf.Clamp(m_Pitch - delta.y, -60f, 60f);
            m_Camera.rotation = Quaternion.Euler(m_Pitch, m_Yaw, 0f);
        }
    }
}
