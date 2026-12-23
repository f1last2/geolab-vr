using System.Collections;
using UnityEngine;
using UnityEngine.XR;

namespace GeoLab
{
    /// <summary>
    /// La salle virtuelle : fond sombre comme la maquette, sol quadrillé
    /// et grandes formes néon qui flottent au loin.
    /// </summary>
    public class Scenery : MonoBehaviour
    {
        public static readonly Color Night = GeoUI.Hex("#03050D");
        readonly System.Collections.Generic.List<GameObject> m_Decor = new System.Collections.Generic.List<GameObject>();

        /// <summary>
        /// Pendant l'étude et les défis, les grandes formes du décor disparaissent :
        /// elles ne doivent pas se mêler à la figure étudiée ni aux bulles-réponses.
        /// </summary>
        void Update()
        {
            bool show = !GeoApp.StudyOpen;
            foreach (var shape in m_Decor)
                if (shape.activeSelf != show) shape.SetActive(show);
        }

        void Start()
        {
            var camera = Camera.main;
            if (camera != null)
            {
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Night;
                camera.nearClipPlane = 0.05f;
            }
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = Night;
            RenderSettings.fogDensity = 0.045f;
            RenderSettings.ambientLight = new Color(0.35f, 0.35f, 0.45f);

            BuildFloor();
            Float("cube", new Vector3(-9f, 4f, 13f), 4f, new Vector3(8f, 14f, 4f));
            Float("pyramide", new Vector3(10f, 3f, 12f), 4f, new Vector3(0f, -12f, 0f));
            Float("sphere", new Vector3(-12f, 5f, 0f), 4f, new Vector3(0f, 10f, 0f));
            Float("prisme", new Vector3(12f, 5f, -2f), 4f, new Vector3(10f, 8f, 0f));
            Float("cone", new Vector3(2f, 8f, 16f), 4f, new Vector3(0f, 9f, 6f));
        }

        void BuildFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Sol quadrillé";
            Destroy(floor.GetComponent<Collider>());
            floor.transform.SetParent(transform, false);
            floor.transform.localScale = Vector3.one * 6f;

            // Quadrillage de 50 cm, dessiné par le code.
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
            var line = new Color(0.25f, 0.3f, 0.7f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                texture.SetPixel(x, y, x < 2 || y < 2 ? line : new Color(0.02f, 0.03f, 0.07f));
            texture.Apply();

            var renderer = floor.GetComponent<Renderer>();
            renderer.sharedMaterial = Resources.Load<Material>("GeoLab/Materiaux/Lumiere");
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", Color.white);
            block.SetTexture("_BaseMap", texture);
            block.SetVector("_BaseMap_ST", new Vector4(120f, 120f, 0f, 0f));
            renderer.SetPropertyBlock(block);
        }

        void Float(string id, Vector3 position, float scale, Vector3 spin)
        {
            var shape = ShapeFactory.Build(id, false);
            shape.name = "Décor " + id;
            shape.transform.SetParent(transform, false);
            shape.transform.position = position;
            shape.transform.localScale = Vector3.one * scale;
            var turn = shape.AddComponent<Spin>();
            turn.speed = spin;
            turn.bob = 0.25f;
            m_Decor.Add(shape);
        }
    }
}
