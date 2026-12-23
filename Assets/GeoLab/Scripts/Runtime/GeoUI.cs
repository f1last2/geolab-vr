using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GeoLab
{
    /// <summary>
    /// Couleurs, polices et petites fonctions pour construire l'interface par le code,
    /// avec les mêmes mesures que la maquette Figma (cadre de 1512 x 982 pixels).
    /// </summary>
    public static class GeoUI
    {
        public const float FrameWidth = 1512f, FrameHeight = 982f;

        // Couleurs relevées sur la maquette.
        public static readonly Color Blue = Hex("#3FA9F5");
        public static readonly Color Purple = Hex("#8E44C9");
        public static readonly Color Pink = Hex("#FF0A8C");
        public static readonly Color ButtonLeft = Hex("#EC169C");
        public static readonly Color ButtonMiddle = Hex("#8E3EBF");
        public static readonly Color ButtonRight = Hex("#0A5562");
        public static readonly Color Line = new Color(1f, 1f, 1f, 0.75f);
        public static readonly Color FieldLine = new Color(1f, 1f, 1f, 0.9f);
        public static readonly Color LinkBlue = Hex("#14227A");

        static TMP_FontAsset s_Title, s_Tech, s_Body;
        static Sprite s_Button, s_Field, s_White, s_Rounded, s_Splash, s_Panel, s_Bubble, s_Ring, s_Disc;

        /// <summary>Police des grands titres (GEOLAB, NIVEAU 1).</summary>
        public static TMP_FontAsset TitleFont => s_Title != null ? s_Title : s_Title = Load("Audiowide");
        /// <summary>Police technique des boutons et des consignes.</summary>
        public static TMP_FontAsset TechFont => s_Tech != null ? s_Tech : s_Tech = Load("Orbitron");
        /// <summary>Police des formulaires (comme Montserrat dans la maquette).</summary>
        public static TMP_FontAsset BodyFont => s_Body != null ? s_Body : s_Body = Load("Montserrat");

        static TMP_FontAsset Load(string name)
        {
            var font = Resources.Load<TMP_FontAsset>("GeoLab/Polices/" + name);
            return font != null ? font : TMP_Settings.defaultFontAsset;
        }

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var color);
            return color;
        }

        // ---------- Images créées par le code ----------

        /// <summary>Bouton arrondi avec le dégradé rose, violet, bleu canard de la maquette.</summary>
        public static Sprite ButtonSprite => s_Button != null ? s_Button : s_Button = RoundedSprite(256, 64, 14f, 0f, uv =>
            uv.x < 0.5f ? Color.Lerp(ButtonLeft, ButtonMiddle, uv.x * 2f) : Color.Lerp(ButtonMiddle, ButtonRight, (uv.x - 0.5f) * 2f));

        /// <summary>Contour fin et arrondi des champs de saisie.</summary>
        public static Sprite FieldSprite => s_Field != null ? s_Field : s_Field = RoundedSprite(64, 64, 7f, 1.6f, _ => Color.white);

        /// <summary>Rectangle arrondi plein, coloré ensuite par l'Image.</summary>
        /// <summary>Cadre de l'écran d'accueil : dégradé bleu en haut, rouge en bas.</summary>
        public static Sprite SplashFrame => s_Splash != null ? s_Splash : s_Splash = RoundedSprite(128, 128, 26f, 2f, uv =>
            Color.Lerp(Hex("#E5193A"), Blue, uv.y));

        /// <summary>Cadre des panneaux : dégradé bleu, violet, rose.</summary>
        public static Sprite PanelFrame => s_Panel != null ? s_Panel : s_Panel = RoundedSprite(128, 128, 18f, 3f, uv =>
            uv.x < 0.5f ? Color.Lerp(Blue, Purple, uv.x * 2f) : Color.Lerp(Purple, Pink, uv.x * 2f - 1f));

        /// <summary>Disque plein avec le dégradé des boutons (bulles du défi).</summary>
        public static Sprite BubbleSprite => s_Bubble != null ? s_Bubble : s_Bubble = RoundedSprite(256, 256, 128f, 0f, uv =>
            Color.Lerp(Color.Lerp(ButtonLeft, ButtonMiddle, uv.x), Color.Lerp(ButtonMiddle, ButtonRight, uv.x), 1f - uv.y));

        /// <summary>Anneau fin, coloré ensuite par l'Image.</summary>
        public static Sprite RingSprite => s_Ring != null ? s_Ring : s_Ring = RoundedSprite(256, 256, 128f, 5f, _ => Color.white);

        /// <summary>Disque blanc plein, coloré ensuite par l'Image.</summary>
        public static Sprite DiscSprite => s_Disc != null ? s_Disc : s_Disc = RoundedSprite(128, 128, 64f, 0f, _ => Color.white);

        public static Sprite RoundedFill => s_Rounded != null ? s_Rounded : s_Rounded = RoundedSprite(64, 64, 8f, 0f, _ => Color.white);

        public static Sprite White
        {
            get
            {
                if (s_White != null) return s_White;
                var texture = new Texture2D(4, 4);
                var pixels = new Color[16];
                for (int i = 0; i < 16; i++) pixels[i] = Color.white;
                texture.SetPixels(pixels);
                texture.Apply();
                return s_White = Sprite.Create(texture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
            }
        }

        /// <param name="outline">0 pour un rectangle plein, sinon l'épaisseur du contour en pixels.</param>
        static Sprite RoundedSprite(int width, int height, float radius, float outline, System.Func<Vector2, Color> colorAt)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                // Distance au bord du rectangle arrondi (négative à l'intérieur).
                float px = Mathf.Abs(x + 0.5f - width / 2f) - (width / 2f - radius);
                float py = Mathf.Abs(y + 0.5f - height / 2f) - (height / 2f - radius);
                float outside = new Vector2(Mathf.Max(px, 0f), Mathf.Max(py, 0f)).magnitude + Mathf.Min(Mathf.Max(px, py), 0f) - radius;
                float alpha = Mathf.Clamp01(0.5f - outside);
                if (outline > 0f) alpha *= Mathf.Clamp01(outline + 0.5f + outside);
                var color = colorAt(new Vector2((x + 0.5f) / width, (y + 0.5f) / height));
                color.a = alpha;
                texture.SetPixel(x, y, color);
            }
            texture.Apply();
            float border = radius + 2f;
            return Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * 0.5f, 100f, 0, SpriteMeshType.FullRect,
                Vector4.one * border);
        }

        // ---------- Construction ----------

        /// <summary>
        /// Place un élément comme dans Figma : (x, y) est le centre de l'élément,
        /// mesuré depuis le coin en haut à gauche du cadre.
        /// </summary>
        public static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = Vector2.one * 0.5f;
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        public static RectTransform Stretch(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static Image Image(Transform parent, string name, float x, float y, float width, float height, Sprite sprite, Color color)
        {
            var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.type = sprite != null && sprite.border != Vector4.zero ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static TextMeshProUGUI Text(Transform parent, string text, TMP_FontAsset font, float size, float x, float y, float width, float height,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var label = Rect(parent, "Texte", x, y, width, height).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.color = Color.white;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        /// <summary>Texte avec le dégradé bleu, violet, rose du logo GEOLAB.</summary>
        public static TextMeshProUGUI GradientTitle(Transform parent, string text, float size, float x, float y, float width, float height,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var label = Text(parent, text, TitleFont, size, x, y, width, height, alignment);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.gameObject.AddComponent<GradientText>();
            return label;
        }

        /// <summary>Bouton dégradé de la maquette. Grossit un peu quand le laser le vise.</summary>
        public static Button GradientButton(Transform parent, string text, float x, float y, float width, float height, float fontSize, UnityAction action)
        {
            var image = Image(parent, "Bouton " + text, x, y, width, height, ButtonSprite, Color.white);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(action);
            image.gameObject.AddComponent<HoverGrow>();
            var label = Text(image.transform, text, TechFont, fontSize, width / 2f, height / 2f, width, height);
            label.fontStyle = FontStyles.Bold;
            label.characterSpacing = 6f;
            return button;
        }

        /// <summary>Bouton blanc plein (« SE CONNECTER »).</summary>
        public static Button WhiteButton(Transform parent, string text, float x, float y, float width, float height, UnityAction action)
        {
            var image = Image(parent, "Bouton " + text, x, y, width, height, RoundedFill, Color.white);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.highlightedColor = new Color(0.85f, 0.88f, 1f);
            colors.pressedColor = new Color(0.7f, 0.75f, 0.95f);
            colors.selectedColor = Color.white;
            button.colors = colors;
            button.onClick.AddListener(action);
            image.gameObject.AddComponent<HoverGrow>();
            var label = Text(image.transform, text, TechFont, 24f, width / 2f, height / 2f, width, height);
            label.color = LinkBlue;
            label.fontStyle = FontStyles.Bold;
            label.characterSpacing = 4f;
            return button;
        }

        /// <summary>Texte cliquable sans fond (« RETOUR », « Mot de passe oublié ? »).</summary>
        public static Button TextButton(Transform parent, string text, TMP_FontAsset font, float size, float x, float y, float width, float height,
            UnityAction action, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var image = Image(parent, "Lien " + text, x, y, width, height, White, new Color(1f, 1f, 1f, 0f));
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(action);
            var label = Text(image.transform, text, font, size, width / 2f, height / 2f, width, height, alignment);
            button.targetGraphic = label;
            var colors = button.colors;
            colors.highlightedColor = Blue;
            colors.pressedColor = Pink;
            colors.selectedColor = Color.white;
            button.colors = colors;
            return button;
        }

        /// <summary>
        /// Champ du formulaire : contour fin, icône et texte d'aide.
        /// Les champs sont décoratifs : un clic les met juste en surbrillance.
        /// </summary>
        public static Image Field(Transform parent, string placeholder, bool lockIcon, float x, float y, float width, float height)
        {
            var frame = Image(parent, "Champ " + placeholder, x, y, width, height, FieldSprite, FieldLine);
            frame.raycastTarget = true;
            var button = frame.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = button.colors;
            colors.highlightedColor = Blue;
            colors.pressedColor = Pink;
            colors.selectedColor = Blue;
            button.colors = colors;
            Icon(frame.transform, lockIcon, 34f, height / 2f);
            var label = Text(frame.transform, placeholder, BodyFont, 17f, 100f + (width - 100f) / 2f - 10f, height / 2f, width - 120f, height, TextAlignmentOptions.Left);
            label.color = new Color(1f, 1f, 1f, 0.8f);
            return frame;
        }

        /// <summary>Petite icône « personne » ou « cadenas » dessinée avec des traits.</summary>
        static void Icon(Transform parent, bool lockIcon, float x, float y)
        {
            var color = new Color(1f, 1f, 1f, 0.85f);
            if (lockIcon)
            {
                Image(parent, "Cadenas", x, y + 5f, 22f, 16f, FieldSprite, color);
                Image(parent, "Anse", x, y - 6f, 14f, 16f, FieldSprite, color);
            }
            else
            {
                Image(parent, "Tête", x, y - 6f, 12f, 12f, FieldSprite, color);
                Image(parent, "Épaules", x, y + 8f, 22f, 12f, FieldSprite, color);
            }
        }

        /// <summary>Trait fin entre deux points (coordonnées Figma).</summary>
        public static Image Segment(Transform parent, Vector2 from, Vector2 to, float thickness, Color color)
        {
            var delta = to - from;
            var image = Image(parent, "Trait", (from.x + to.x) / 2f, (from.y + to.y) / 2f, delta.magnitude, thickness, White, color);
            image.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
            return image;
        }

        /// <summary>Trait coudé qui relie un bouton au reste de l'écran, comme dans la maquette.</summary>
        public static void Connector(Transform parent, float buttonLeft, float y, int bend)
        {
            float end = buttonLeft - 63f, start = end - 216f;
            Segment(parent, new Vector2(start, y), new Vector2(end, y), 3f, Line);
            if (bend != 0) Segment(parent, new Vector2(start - 22f, y - bend * 32f), new Vector2(start, y), 3f, Line);
        }
    }
}
