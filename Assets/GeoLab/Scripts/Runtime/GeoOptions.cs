using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace GeoLab
{
    /// <summary>Réglages du joueur, enregistrés sur l'appareil (page « Réglages »).</summary>
    public static class GeoSettings
    {
        static bool Get(string name, bool fallback) => PlayerPrefs.GetInt("GeoLab.Reglage." + name, fallback ? 1 : 0) == 1;

        static void Set(string name, bool value)
        {
            PlayerPrefs.SetInt("GeoLab.Reglage." + name, value ? 1 : 0);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Appelé quand un réglage change (la musique s'arrête ou repart, par exemple).</summary>
        public static event System.Action Changed;

        static int Level(string name) => Mathf.Clamp(PlayerPrefs.GetInt("GeoLab.Reglage." + name, 3), 0, 3);

        static void SetLevel(string name, int value)
        {
            PlayerPrefs.SetInt("GeoLab.Reglage." + name, (value % 4 + 4) % 4);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }

        /// <summary>Volume des sons : 0 coupé, 1 faible, 2 moyen, 3 fort.</summary>
        public static int SoundLevel { get => Level("Sons"); set => SetLevel("Sons", value); }
        /// <summary>Volume de la musique : 0 coupée, 1 faible, 2 moyenne, 3 forte.</summary>
        public static int MusicLevel { get => Level("Musique"); set => SetLevel("Musique", value); }

        public static bool Sound { get => SoundLevel > 0; set => SoundLevel = value ? 3 : 0; }
        public static bool Music { get => MusicLevel > 0; set => MusicLevel = value ? 3 : 0; }

        /// <summary>Volume relatif d'un niveau (0 à 1).</summary>
        public static float Volume(int level) => level <= 0 ? 0f : level == 1 ? 0.35f : level == 2 ? 0.65f : 1f;
        public static string LevelName(int level) => level <= 0 ? "COUPÉ" : level == 1 ? "FAIBLE" : level == 2 ? "MOYEN" : "FORT";

        /// <summary>Textes des leçons et des questions en plus grand.</summary>
        public static bool LargeText { get => Get("GrandTexte", false); set => Set("GrandTexte", value); }
        public static bool Vibration { get => Get("Vibrations", true); set => Set("Vibrations", value); }
        /// <summary>Lecture à voix haute automatique des leçons et des questions.</summary>
        public static bool Voice { get => Get("Voix", false); set => Set("Voix", value); }
        /// <summary>Casque : le joueur est assis, la vue est remontée à hauteur d'un adulte debout.</summary>
        public static bool Seated { get => Get("Assis", false); set => Set("Assis", value); }

        /// <summary>Vitesse des cibles du défi : 0 lente, 1 normale, 2 rapide.</summary>
        public static int Speed
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt("GeoLab.Reglage.Vitesse", 1), 0, 2);
            set
            {
                PlayerPrefs.SetInt("GeoLab.Reglage.Vitesse", (value % 3 + 3) % 3);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static float SpeedFactor => Speed == 0 ? 0.7f : Speed == 2 ? 1.3f : 1f;
        public static string SpeedName => Speed == 0 ? "LENTE" : Speed == 2 ? "RAPIDE" : "NORMALE";

        public static void ResetDefaults()
        {
            foreach (var name in new[] { "Sons", "Musique", "Vibrations", "Voix", "Assis", "Vitesse", "GrandTexte" })
                PlayerPrefs.DeleteKey("GeoLab.Reglage." + name);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }

    /// <summary>Un trophée à gagner (page « Mes trophées »).</summary>
    public class Badge
    {
        public string Id, Name, Description;
        public Color Color;
    }

    /// <summary>Les 8 trophées, enregistrés sur l'appareil. Ils restent même si on efface la progression.</summary>
    public static class GeoTrophies
    {
        public static readonly Badge[] All =
        {
            new Badge { Id = "premier", Name = "PREMIER DÉFI", Description = "Réussir un défi à 100 %", Color = GeoUI.Hex("#2ECC71") },
            new Badge { Id = "etoiles", Name = "3 ÉTOILES", Description = "Gagner 3 étoiles à un défi", Color = GeoUI.Hex("#FFC83D") },
            new Badge { Id = "sansindice", Name = "SANS INDICE", Description = "Réussir un défi sans aucun indice", Color = GeoUI.Hex("#3FA9F5") },
            new Badge { Id = "mille", Name = "MILLE POINTS", Description = "Marquer 1000 points en un seul défi", Color = GeoUI.Hex("#FF0A8C") },
            new Badge { Id = "explorateur", Name = "EXPLORATEUR", Description = "Étudier un thème dans chacun des 4 niveaux", Color = GeoUI.Hex("#8E44C9") },
            new Badge { Id = "sportif", Name = "SPORTIF", Description = "Faire 5 entraînements", Color = GeoUI.Hex("#FF8A1F") },
            new Badge { Id = "plieur", Name = "PLIEUR", Description = "Déplier le patron d'un solide", Color = GeoUI.Hex("#1ABC9C") },
            new Badge { Id = "champion", Name = "CHAMPION", Description = "Réussir les 4 défis d'un profil", Color = GeoUI.Hex("#E74C3C") },
        };

        static readonly List<Badge> s_New = new List<Badge>();

        public static bool Has(string id) => PlayerPrefs.GetInt("GeoLab.Trophee." + id, 0) == 1;

        public static int Count
        {
            get
            {
                int n = 0;
                foreach (var badge in All) if (Has(badge.Id)) n++;
                return n;
            }
        }

        /// <summary>Gagne un trophée. Renvoie vrai s'il est nouveau.</summary>
        public static bool Unlock(string id)
        {
            if (Has(id)) return false;
            PlayerPrefs.SetInt("GeoLab.Trophee." + id, 1);
            PlayerPrefs.Save();
            foreach (var badge in All) if (badge.Id == id) s_New.Add(badge);
            return true;
        }

        /// <summary>Les trophées gagnés depuis le dernier appel (pour les annoncer).</summary>
        public static List<Badge> TakeNew()
        {
            var list = new List<Badge>(s_New);
            s_New.Clear();
            return list;
        }

        public static int PracticeCount => PlayerPrefs.GetInt("GeoLab.Entrainements", 0);

        public static void AddPractice()
        {
            PlayerPrefs.SetInt("GeoLab.Entrainements", PracticeCount + 1);
            PlayerPrefs.Save();
            if (PracticeCount >= 5) Unlock("sportif");
        }

        /// <summary>Un thème du niveau a été étudié.</summary>
        public static void Studied(int level)
        {
            PlayerPrefs.SetInt("GeoLab.Etudie" + level, 1);
            PlayerPrefs.Save();
            for (int l = 1; l <= GeoProgress.LevelCount; l++)
                if (PlayerPrefs.GetInt("GeoLab.Etudie" + l, 0) == 0) return;
            Unlock("explorateur");
        }

        /// <summary>Avancement d'un trophée qui se gagne petit à petit (« 2 / 5 »), vide pour les autres.</summary>
        public static string Progress(string id)
        {
            switch (id)
            {
                case "sportif": return $"{Mathf.Min(PracticeCount, 5)} / 5";
                case "explorateur":
                {
                    int studied = 0;
                    for (int l = 1; l <= GeoProgress.LevelCount; l++) if (PlayerPrefs.GetInt("GeoLab.Etudie" + l, 0) == 1) studied++;
                    return $"{studied} / {GeoProgress.LevelCount}";
                }
                case "champion":
                {
                    int best = 0;
                    foreach (bool intermediate in new[] { false, true })
                    {
                        int passed = 0;
                        for (int l = 1; l <= GeoProgress.LevelCount; l++) if (GeoProgress.IsPassed(l, intermediate)) passed++;
                        best = Mathf.Max(best, passed);
                    }
                    return $"{best} / {GeoProgress.LevelCount}";
                }
                default: return "";
            }
        }

        public static void ResetAll()
        {
            foreach (var badge in All) PlayerPrefs.DeleteKey("GeoLab.Trophee." + badge.Id);
            for (int l = 1; l <= GeoProgress.LevelCount; l++) PlayerPrefs.DeleteKey("GeoLab.Etudie" + l);
            PlayerPrefs.DeleteKey("GeoLab.Entrainements");
            PlayerPrefs.Save();
            s_New.Clear();
        }
    }

    /// <summary>
    /// Musique de fond douce, fabriquée par le code (pas de fichier audio) :
    /// 4 accords (la mineur, fa, do, sol) joués en nappe, avec un petit arpège, en boucle.
    /// </summary>
    public static class GeoMusic
    {
        static AudioSource s_Source;
        public const float Volume = 0.16f;

        public static bool Playing => s_Source != null && s_Source.isPlaying;

        /// <summary>Lance ou arrête la musique selon le réglage.</summary>
        public static void Apply()
        {
            if (!GeoSettings.Music)
            {
                if (s_Source != null) s_Source.Stop();
                return;
            }
            if (s_Source != null) s_Source.volume = Volume * GeoSettings.Volume(GeoSettings.MusicLevel);
            if (s_Source == null)
            {
                var go = new GameObject("Musique de fond");
                Object.DontDestroyOnLoad(go);
                s_Source = go.AddComponent<AudioSource>();
                s_Source.clip = Compose();
                s_Source.loop = true;
                s_Source.spatialBlend = 0f;
                s_Source.volume = Volume * GeoSettings.Volume(GeoSettings.MusicLevel);
            }
            if (!s_Source.isPlaying) s_Source.Play();
        }

        static AudioClip Compose()
        {
            const int rate = 22050;
            const float chord = 3f;
            // Fréquences des notes de chaque accord (nappe) et de l'arpège.
            float[][] chords =
            {
                new[] { 220.00f, 261.63f, 329.63f }, // la mineur
                new[] { 174.61f, 220.00f, 261.63f }, // fa majeur
                new[] { 196.00f, 261.63f, 329.63f }, // do majeur
                new[] { 196.00f, 246.94f, 293.66f }, // sol majeur
            };
            int per = Mathf.RoundToInt(chord * rate);
            var data = new float[per * chords.Length];
            for (int c = 0; c < chords.Length; c++)
            {
                var notes = chords[c];
                for (int i = 0; i < per; i++)
                {
                    float t = i / (float)rate;
                    // Nappe : montée et descente douces, pour que les accords s'enchaînent sans clic.
                    float pad = Mathf.Sin(Mathf.PI * i / per);
                    float sample = 0f;
                    foreach (var f in notes) sample += Mathf.Sin(2f * Mathf.PI * f * t) * 0.16f * pad;
                    // Arpège : une note toutes les 0,375 s, une octave plus haut, qui s'éteint vite.
                    float step = 0.375f;
                    int index = Mathf.FloorToInt(t / step);
                    float local = t - index * step;
                    float pluck = Mathf.Exp(-local * 9f) * Mathf.Min(1f, local * 200f);
                    float note = notes[index % notes.Length] * 2f;
                    sample += Mathf.Sin(2f * Mathf.PI * note * t) * 0.12f * pluck;
                    data[c * per + i] = sample;
                }
            }
            var clip = AudioClip.Create("musique GeoLab", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }

    /// <summary>Petites vibrations : manettes du casque, ou vibreur du téléphone.</summary>
    public static class GeoHaptics
    {
        /// <summary>Nombre de vibrations demandées (pour le test automatique).</summary>
        public static int Count { get; private set; }
        static readonly List<UnityEngine.XR.InputDevice> s_Devices = new List<UnityEngine.XR.InputDevice>();

        /// <param name="strength">0 à 1.</param>
        public static void Pulse(float strength, float seconds)
        {
            if (!GeoSettings.Vibration) return;
            Count++;
            if (!GeoApp.Desktop)
            {
                s_Devices.Clear();
                InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, s_Devices);
                foreach (var device in s_Devices)
                    if (device.TryGetHapticCapabilities(out var caps) && caps.supportsImpulse)
                        device.SendHapticImpulse(0u, Mathf.Clamp01(strength), seconds);
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!GeoApp.Touch) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                vibrator.Call("vibrate", (long)Mathf.Max(10f, seconds * 1000f));
            }
            catch (System.Exception)
            {
                Handheld.Vibrate();
            }
#endif
        }
    }

    /// <summary>
    /// Lecture à voix haute (voix du téléphone Android). Sur un appareil sans voix française,
    /// le bouton « Écouter » l'indique. Dans l'éditeur, le texte lu est seulement noté.
    /// </summary>
    public static class GeoVoice
    {
        /// <summary>Dernier texte lu (pour le test automatique).</summary>
        public static string LastSpoken { get; private set; } = "";

        /// <summary>Vrai si l'appareil peut avoir une voix (Android, ou éditeur pour les tests).</summary>
        public static bool Supported => Application.platform == RuntimePlatform.Android || Application.isEditor;

        /// <summary>Vrai si la voix est prête à parler.</summary>
        public static bool Ready => Application.isEditor || s_Status == 1;

        /// <summary>0 : en préparation, 1 : prête, -1 : indisponible sur cet appareil.</summary>
        static int s_Status;
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject s_Engine;
        static bool s_LanguageSet;

        class InitListener : AndroidJavaProxy
        {
            public InitListener() : base("android.speech.tts.TextToSpeech$OnInitListener") { }
            public void onInit(int status) => s_Status = status == 0 ? 1 : -1;
        }
#endif

        /// <summary>Prépare la voix au démarrage (elle met une ou deux secondes à être prête).</summary>
        public static void Init()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (s_Engine != null) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                s_Engine = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, new InitListener());
            }
            catch (System.Exception e)
            {
                s_Status = -1;
                Debug.LogWarning("GeoLab : voix indisponible : " + e.Message);
            }
#endif
        }

        /// <summary>Lit le texte. Renvoie faux si la voix n'est pas disponible.</summary>
        public static bool Speak(string text)
        {
            LastSpoken = Clean(text);
            if (Application.isEditor)
            {
                Debug.Log("GeoLab : lecture à voix haute : " + LastSpoken);
                return true;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            if (s_Engine == null) Init();
            if (s_Status != 1) return false;
            try
            {
                if (!s_LanguageSet)
                {
                    using var locale = new AndroidJavaObject("java.util.Locale", "fr", "FR");
                    int result = s_Engine.Call<int>("setLanguage", locale);
                    // -1 : langue manquante, -2 : langue non prise en charge.
                    if (result < 0) { s_Status = -1; return false; }
                    s_LanguageSet = true;
                }
                using var parameters = new AndroidJavaObject("android.os.Bundle");
                s_Engine.Call<int>("speak", LastSpoken, 0, parameters, "geolab");
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("GeoLab : lecture impossible : " + e.Message);
                s_Status = -1;
                return false;
            }
#else
            return false;
#endif
        }

        public static void Stop()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { if (s_Engine != null) s_Engine.Call<int>("stop"); } catch (System.Exception) { }
#endif
        }

        /// <summary>Texte lisible par la voix : sans balises, avec les symboles écrits en mots.</summary>
        public static string Clean(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var s = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", "");
            s = s.Replace("cm²", " centimètres carrés").Replace("cm³", " centimètres cubes").Replace("dm³", " décimètre cube")
                .Replace("²", " au carré").Replace("³", " au cube").Replace("×", " fois ").Replace("÷", " divisé par ")
                .Replace("π", "pi").Replace("°", " degrés").Replace("≈", " environ ").Replace("…", "...")
                .Replace("[AB]", "segment A B").Replace("(AB)", "droite A B").Replace("[AB)", "demi-droite A B").Replace("//", " parallèle à ");
            s = System.Text.RegularExpressions.Regex.Replace(s, "(\\d) cm\\b", "$1 centimètres");
            return System.Text.RegularExpressions.Regex.Replace(s, "\\s+", " ").Trim();
        }
    }

    /// <summary>Confort dans le casque : recentrer la vue, mode assis.</summary>
    public static class GeoComfort
    {
        public const float StandingEyes = 1.6f;

        /// <summary>
        /// Replace le joueur face aux panneaux, à l'endroit prévu. En mode assis, la vue est
        /// aussi remontée à 1,60 m pour que les panneaux soient à hauteur des yeux.
        /// </summary>
        public static bool Recenter()
        {
            var origin = Object.FindAnyObjectByType<Unity.XR.CoreUtils.XROrigin>();
            var camera = Camera.main;
            if (origin == null || camera == null) return false;
            origin.MatchOriginUpCameraForward(Vector3.up, Vector3.forward);
            float height = GeoSettings.Seated ? StandingEyes : camera.transform.position.y;
            origin.MoveCameraToWorldLocation(new Vector3(0f, height, 0f));
            return true;
        }
    }
}
