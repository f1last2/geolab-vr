using System.Collections.Generic;
using System.IO;
using System.Linq;
using GeoLab;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.XR.Interaction.Toolkit.UI;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;

/// <summary>
/// Menu « GeoLab » de Unity : prépare le projet pour le Meta Quest, construit la scène
/// et exporte l'APK. Chaque étape écrit son résultat dans Logs/geolab.txt.
/// </summary>
public static class GeoLabSetup
{
    const string Report = "Logs/geolab.txt";
    /// <summary>Version affichée de l'application (Android : versionName).</summary>
    const string AppVersion = "1.6";
    const string ScenePath = "Assets/GeoLab/Scenes/GeoLab.unity";
    const string ResourceFolder = "Assets/GeoLab/Resources/GeoLab";

    // ---------- 1. Préparer le projet ----------

    [MenuItem("GeoLab/1. Préparer la VR (Meta Quest)", priority = 0)]
    public static void Prepare()
    {
        var log = new List<string>();
        ImportSamples(log);
        ConfigureOpenXR(log);
        ConfigurePlayer(log);
        CreateMaterials(log);
        CreateFonts(log);
        AssetDatabase.SaveAssets();
        Write(log);
    }

    static void ImportSamples(List<string> log)
    {
        foreach (var sample in Sample.FindByPackage("com.unity.xr.interaction.toolkit", null))
        {
            if (sample.displayName != "Starter Assets") continue;
            if (!sample.isImported) sample.Import(Sample.ImportOptions.OverridePreviousImports);
            log.Add("Exemples XR importés : " + sample.displayName);
        }
    }

    static void ConfigureOpenXR(List<string> log)
    {
        EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget);
        if (perTarget == null)
        {
            Directory.CreateDirectory("Assets/XR");
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
        }
        if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.Android)) perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
        if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android)) perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        var manager = perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        bool assigned = XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android);
        log.Add("OpenXR sur Android : " + (assigned || manager.activeLoaders.Count > 0 ? "oui" : "ÉCHEC"));

        FeatureHelpers.RefreshFeatures(BuildTargetGroup.Android);
        var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
        var wanted = new[] { "MetaQuestFeature", "OculusTouchControllerProfile", "MetaQuestTouchPlusControllerProfile", "MetaQuestTouchProControllerProfile" };
        foreach (var feature in settings.GetFeatures())
            if (wanted.Contains(feature.GetType().Name))
            {
                feature.enabled = true;
                log.Add("Fonction OpenXR activée : " + feature.GetType().Name);
            }
        settings.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
        EditorUtility.SetDirty(settings);
        EditorUtility.SetDirty(manager);
    }

    static void ConfigurePlayer(List<string> log)
    {
        PlayerSettings.companyName = "Siruise Boilat";
        PlayerSettings.productName = "GeoLab";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.siruiseboilat.geolab");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.bundleVersion = AppVersion;
        // Un seul système d'entrée : l'Input System (Android déconseille d'utiliser les deux).
        var player = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var handler = player.FindProperty("activeInputHandler");
        if (handler != null && handler.intValue != 1)
        {
            handler.intValue = 1;
            player.ApplyModifiedProperties();
            log.Add("Système d'entrée : Input System seul (redémarrer Unity)");
        }
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
        log.Add("Réglages Android : IL2CPP, ARM64, Vulkan, Android 12 minimum");
    }

    static void CreateMaterials(List<string> log)
    {
        Directory.CreateDirectory(ResourceFolder + "/Materiaux");

        // Faces transparentes, visibles des deux côtés.
        var face = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Face" };
        face.SetFloat("_Surface", 1f);
        face.SetFloat("_Blend", 0f);
        face.SetFloat("_Cull", 0f);
        face.SetFloat("_ZWrite", 0f);
        face.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        face.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        face.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
        face.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
        // Peu brillant : aucune face ne devient toute blanche sous la lumière.
        face.SetFloat("_Smoothness", 0.4f);
        face.SetOverrideTag("RenderType", "Transparent");
        face.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        face.renderQueue = (int)RenderQueue.Transparent;
        face.SetColor("_BaseColor", new Color(0.55f, 0.27f, 0.85f, 0.45f));
        Save(face, ResourceFolder + "/Materiaux/Face.mat");

        // Arêtes et points lumineux, sans ombre ni éclairage.
        var glow = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "Lumiere" };
        glow.SetColor("_BaseColor", Color.white);
        Save(glow, ResourceFolder + "/Materiaux/Lumiere.mat");
        log.Add("Matériaux créés : Face, Lumiere");
    }

    static void Save(Object asset, string path)
    {
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(asset, path);
    }

    /// <summary>Crée une police TextMesh Pro pour chaque fichier .ttf du dossier GeoLab/Polices.</summary>
    /// <summary>Toutes les lettres et tous les symboles dont GeoLab a besoin, rangés d'avance dans l'atlas.</summary>
    const string Charset =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
        "àâäçéèêëîïôöùûüÿœæÀÂÄÇÉÈÊËÎÏÔÖÙÛÜŸŒÆ«»“”‘’…–—·×÷±²³°π√≈≤≥€";

    static void CreateFonts(List<string> log)
    {
        Directory.CreateDirectory(ResourceFolder + "/Polices");
        foreach (var path in Directory.GetFiles("Assets/GeoLab/Polices", "*.ttf"))
        {
            string name = Path.GetFileNameWithoutExtension(path).Split('-', '[')[0];
            if (File.Exists($"{ResourceFolder}/Polices/{name}.asset")) continue;
            BuildFont(path, name, log);
        }
    }

    /// <summary>
    /// Recrée les polices en atlas statique : une seule page de 2048 x 2048 qui contient d'avance tous les caractères.
    /// (Avec un atlas dynamique sur plusieurs pages, des lettres fines comme « l » pouvaient disparaître.)
    /// </summary>
    [MenuItem("GeoLab/Régénérer les polices", priority = 10)]
    static void RebuildFonts()
    {
        var log = new List<string>();
        foreach (var path in Directory.GetFiles("Assets/GeoLab/Polices", "*.ttf"))
        {
            string name = Path.GetFileNameWithoutExtension(path).Split('-', '[')[0];
            AssetDatabase.DeleteAsset($"{ResourceFolder}/Polices/{name}.asset");
            BuildFont(path, name, log);
        }
        AssetDatabase.SaveAssets();
        Write(log);
    }

    static void BuildFont(string path, string name, List<string> log)
    {
        string target = $"{ResourceFolder}/Polices/{name}.asset";
        var font = AssetDatabase.LoadAssetAtPath<Font>(path.Replace('\\', '/'));
        var asset = TMP_FontAsset.CreateFontAsset(font, 64, 7, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, false);
        asset.name = name;
        asset.TryAddCharacters(Charset, out string missing);
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        AssetDatabase.CreateAsset(asset, target);
        asset.atlasTextures[0].name = name + " Atlas";
        AssetDatabase.AddObjectToAsset(asset.atlasTextures[0], asset);
        asset.material.name = name + " Material";
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        if (TMP_Settings.defaultFontAsset != null) asset.fallbackFontAssetTable = new List<TMP_FontAsset> { TMP_Settings.defaultFontAsset };
        EditorUtility.SetDirty(asset);
        log.Add($"Police {name} : {asset.characterTable.Count} caractères" + (string.IsNullOrEmpty(missing) ? "" : $", absents de la police : {missing}"));
    }

    // ---------- 2. Construire la scène ----------

    [MenuItem("GeoLab/2. Construire la scène", priority = 1)]
    public static void BuildScene()
    {
        var log = new List<string>();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var light = new GameObject("Lumière", typeof(Light)).GetComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.None;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var rig = AssetDatabase.FindAssets("\"XR Origin (XR Rig)\" t:Prefab")
            .Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => p.Contains("Starter Assets"));
        if (rig != null)
        {
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(rig));
            log.Add("Joueur VR ajouté : " + rig);
        }
        else
        {
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
            camera.transform.position = new Vector3(0f, 1.6f, 0f);
            log.Add("ATTENTION : XR Origin introuvable, caméra simple ajoutée. Lance d'abord l'étape 1.");
        }

        var events = new GameObject("EventSystem", typeof(EventSystem), typeof(XRUIInputModule));
        // Le projet n'utilise que le nouveau système d'entrée.
        events.GetComponent<XRUIInputModule>().activeInputMode = XRUIInputModule.ActiveInputMode.InputSystemActions;
        var app = new GameObject("GeoLab");
        app.AddComponent<DesktopRig>();
        app.AddComponent<Scenery>();
        app.AddComponent<GeoApp>();

        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        log.Add("Scène enregistrée : " + ScenePath);
        Write(log);
    }

    // ---------- 3. Capture et export ----------

    [MenuItem("GeoLab/Capture de la vue de jeu", priority = 20)]
    static void Capture()
    {
        Directory.CreateDirectory("Logs/Captures");
        string path = $"Logs/Captures/geolab-{System.DateTime.Now:HHmmss}.png";
        ScreenCapture.CaptureScreenshot(path);
        File.WriteAllText(Report, "Capture : " + path);
    }

    [MenuItem("GeoLab/Exporter l'APK Meta Quest", priority = 40)]
    static void Export()
    {
        File.WriteAllText(Report, "En cours");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.Android.bundleVersionCode++;
        PlayerSettings.bundleVersion = AppVersion;
        EditorUserBuildSettings.buildAppBundle = false;
        AssetDatabase.SaveAssets();
        EditorApplication.delayCall += () =>
        {
            Directory.CreateDirectory("Builds");
            var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/GeoLab.apk", BuildTarget.Android, BuildOptions.None);
            string text = $"{report.summary.result} en {report.summary.totalTime:mm\\:ss}, {report.summary.totalErrors} erreur(s)\n";
            foreach (var step in report.steps)
            foreach (var message in step.messages)
                if (message.type == LogType.Error || message.type == LogType.Exception) text += $"[{step.name}] {message.content}\n";
            File.WriteAllText(Report, text);
        };
    }

    // ---------- Tests ----------

    [MenuItem("GeoLab/Tests/Débloquer tous les niveaux", priority = 60)]
    static void UnlockAll()
    {
        foreach (bool intermediate in new[] { false, true })
            for (int level = 1; level < GeoProgress.LevelCount; level++)
                GeoProgress.Record(level, intermediate, GeoQuiz.QuestionCount, GeoQuiz.QuestionCount, 0, 2);
        File.WriteAllText(Report, "Tests : niveaux 1 à 3 marqués réussis, tous les niveaux sont ouverts.");
    }

    /// <summary>Joue tout le jeu comme un élève sur téléphone : rapport et captures dans Logs/AutoTest.</summary>
    [MenuItem("GeoLab/Tests/Test automatique complet (téléphone)", priority = 50)]
    static void AutoTestPhone() => RunAutoTest(true);

    /// <summary>Version courte en mode ordinateur : connexion, niveau 1 et son défi.</summary>
    [MenuItem("GeoLab/Tests/Test automatique court (ordinateur)", priority = 51)]
    static void AutoTestDesktop() => RunAutoTest(false);

    /// <summary>Joue tout le jeu comme dans le casque : laser depuis la main droite, champ de vision du Quest.</summary>
    [MenuItem("GeoLab/Tests/Test automatique complet (casque simulé)", priority = 52)]
    static void AutoTestHeadset()
    {
        EditorPrefs.SetBool("GeoLab.TestCasque", true);
        EditorPrefs.SetBool(AutoTest.LayoutFlag, false);
        EditorPrefs.SetBool(PhoneTestKey, false);
        EditorPrefs.SetBool(AutoTest.Flag, true);
        File.WriteAllText(Report, "Test automatique lancé (casque simulé), voir Logs/AutoTest/rapport.txt");
        EditorApplication.isPlaying = true;
    }

    /// <summary>Pages Niveaux et Thèmes, pour les deux profils et les 4 niveaux : captures et contrôle du centrage.</summary>
    [MenuItem("GeoLab/Tests/Vérifier la mise en page (téléphone)", priority = 53)]
    static void AutoTestLayout()
    {
        EditorPrefs.SetBool(AutoTest.LayoutFlag, true);
        RunAutoTest(true, true);
    }

    static void RunAutoTest(bool phone, bool layout = false)
    {
        if (!layout) EditorPrefs.SetBool(AutoTest.LayoutFlag, false);
        EditorPrefs.SetBool("GeoLab.TestCasque", false);
        EditorPrefs.SetBool(PhoneTestKey, phone);
        EditorPrefs.SetBool(AutoTest.Flag, true);
        File.WriteAllText(Report, "Test automatique lancé (" + (phone ? "téléphone" : "ordinateur") + "), voir Logs/AutoTest/rapport.txt");
        EditorApplication.isPlaying = true;
    }

    [MenuItem("GeoLab/Tests/Effacer la progression", priority = 61)]
    static void ResetAll()
    {
        GeoProgress.Reset(false);
        GeoProgress.Reset(true);
        File.WriteAllText(Report, "Tests : progression effacée pour les deux profils.");
    }

    // ---------- 4. Version téléphone ----------

    const string PhoneTestKey = "GeoLab.TestTelephone";

    /// <summary>Quand la case est cochée, le bouton Play lance GeoLab comme sur un téléphone.</summary>
    [MenuItem("GeoLab/Tester en mode téléphone", priority = 30)]
    static void TogglePhoneTest()
    {
        bool on = !EditorPrefs.GetBool(PhoneTestKey, false);
        EditorPrefs.SetBool(PhoneTestKey, on);
        File.WriteAllText(Report, "Test en mode téléphone : " + (on ? "oui" : "non"));
    }

    [MenuItem("GeoLab/Tester en mode téléphone", true)]
    static bool TogglePhoneTestCheck()
    {
        Menu.SetChecked("GeoLab/Tester en mode téléphone", EditorPrefs.GetBool(PhoneTestKey, false));
        return true;
    }

    /// <summary>
    /// Exporte une version pour téléphone Android, sans réalité virtuelle :
    /// OpenXR est retiré le temps de l'export, puis tous les réglages Quest sont remis.
    /// </summary>
    [MenuItem("GeoLab/Exporter l'APK téléphone Android", priority = 41)]
    static void ExportPhone()
    {
        File.WriteAllText(Report, "En cours (téléphone)");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        EditorApplication.delayCall += () =>
        {
            var target = NamedBuildTarget.Android;
            string id = PlayerSettings.GetApplicationIdentifier(target);
            string name = PlayerSettings.productName;
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            var preloaded = PlayerSettings.GetPreloadedAssets();
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget);
            var general = perTarget != null ? perTarget.SettingsForBuildTarget(BuildTargetGroup.Android) : null;
            var manager = perTarget != null ? perTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.Android) : null;
            bool hadLoader = manager != null && manager.activeLoaders.Count > 0;
            bool initOnStart = general != null && general.InitManagerOnStart;
            string text;
            try
            {
                // Une autre application : elle s'installe à côté de la version Quest.
                PlayerSettings.SetApplicationIdentifier(target, "com.siruiseboilat.geolab.mobile");
                PlayerSettings.productName = "GeoLab Mobile";
                PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
                if (manager != null) XRPackageMetadataStore.RemoveLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android);
                if (general != null) general.InitManagerOnStart = false;
                PlayerSettings.Android.bundleVersionCode++;
                PlayerSettings.bundleVersion = AppVersion;
                EditorUserBuildSettings.buildAppBundle = false;
                AssetDatabase.SaveAssets();

                Directory.CreateDirectory("Builds");
                var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/GeoLab-Android.apk", BuildTarget.Android, BuildOptions.None);
                text = $"Téléphone : {report.summary.result} en {report.summary.totalTime:mm\\:ss}, {report.summary.totalErrors} erreur(s)\n";
                foreach (var step in report.steps)
                foreach (var message in step.messages)
                    if (message.type == LogType.Error || message.type == LogType.Exception) text += $"[{step.name}] {message.content}\n";
            }
            finally
            {
                // On remet la version Meta Quest telle qu'elle était.
                PlayerSettings.SetApplicationIdentifier(target, id);
                PlayerSettings.productName = name;
                PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, apis);
                PlayerSettings.SetPreloadedAssets(preloaded);
                if (manager != null && hadLoader) XRPackageMetadataStore.AssignLoader(manager, "UnityEngine.XR.OpenXR.OpenXRLoader", BuildTargetGroup.Android);
                if (general != null) { general.InitManagerOnStart = initOnStart; EditorUtility.SetDirty(general); }
                if (manager != null) EditorUtility.SetDirty(manager);
                AssetDatabase.SaveAssets();
            }
            text += $"Réglages Quest remis : {id}, OpenXR {(manager != null && manager.activeLoaders.Count > 0 ? "actif" : "absent")}";
            File.WriteAllText(Report, text);
        };
    }

    static void Write(List<string> log)
    {
        Directory.CreateDirectory("Logs");
        File.WriteAllText(Report, string.Join("\n", log));
        Debug.Log("GeoLab :\n" + string.Join("\n", log));
    }
}
