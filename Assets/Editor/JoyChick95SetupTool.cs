using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;

namespace JoyChick95.Editor
{
    /// <summary>
    /// Automates Unity 6000.5 project setup: pixel-art TextureImporter settings (Point / No Compression),
    /// URP 2D Custom Axis (0, 1, 0) Y-Sort, VT323 TMP Vietnamese font generation, ScriptableObjects,
    /// WebGL Brotli settings, and MainStoreScene.unity creation.
    /// </summary>
    public static class JoyChick95SetupTool
    {
        public static void RunFullSetup()
        {
            ConfigurePixelArtTextures();
            ConfigureRenderer2DYSort();
            CreateMenuConfigs();
            BuildVT323FontAsset();
            CreateMainStoreScene();
            ConfigurePlayerSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[JoyChick95] Full project setup completed cleanly.");
        }

        [MenuItem("JoyChick95/1. Run Full Project Setup")]
        public static void MenuRunFullSetup() => RunFullSetup();

        private static void ConfigurePixelArtTextures()
        {
            string[] folders = { "Assets/Resources/Art/Sprites", "Assets/Resources/Art/Icons", "Assets/Resources/Art/Tiles" };
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue;
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spritePixelsPerUnit = 32;
                    importer.filterMode = FilterMode.Point;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.isReadable = true;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }
            }
        }

        private static void ConfigureRenderer2DYSort()
        {
            const string rendererPath = "Assets/Settings/Renderer2D.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableObject>(rendererPath);
            if (renderer == null) return;
            var so = new SerializedObject(renderer);
            var modeProp = so.FindProperty("m_TransparencySortMode");
            var axisProp = so.FindProperty("m_TransparencySortAxis");
            if (modeProp != null) modeProp.intValue = (int)TransparencySortMode.CustomAxis;
            if (axisProp != null) axisProp.vector3Value = new Vector3(0f, 1f, 0f);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
        }

        private static void CreateMenuConfigs()
        {
            const string cfgDir = "Assets/Resources/Configs";
            if (!Directory.Exists(cfgDir)) Directory.CreateDirectory(cfgDir);

            CreateMenuAsset($"{cfgDir}/Menu_Crispy95.asset", MenuItemType.Crispy95, "Crispy 95", "Gà Giòn 95", 55000, StationCode.Fryman);
            CreateMenuAsset($"{cfgDir}/Menu_SunnyPasta.asset", MenuItemType.SunnyPasta, "Sunny Pasta", "Mì Sốt Nắng", 45000, StationCode.Pantry);
            CreateMenuAsset($"{cfgDir}/Menu_ChickRiceBurger.asset", MenuItemType.ChickRiceBurger, "Chick Rice / Burger", "Cơm / Burger Gà", 50000, StationCode.RiceBurger);
            CreateMenuAsset($"{cfgDir}/Menu_FriesSoda.asset", MenuItemType.FriesSoda, "Golden Fries & Soda", "Khoai & Soda", 35000, StationCode.Fries);
        }

        private static void CreateMenuAsset(string path, MenuItemType type, string en, string vi, int price, StationCode src)
        {
            var existing = AssetDatabase.LoadAssetAtPath<MenuItemSO>(path);
            var asset = existing != null ? existing : ScriptableObject.CreateInstance<MenuItemSO>();
            asset.itemType = type;
            asset.displayNameEn = en;
            asset.displayNameVi = vi;
            asset.priceVnd = price;
            asset.sourceStation = src;
            if (existing == null) AssetDatabase.CreateAsset(asset, path);
            else EditorUtility.SetDirty(asset);
        }

        private static void BuildVT323FontAsset()
        {
            EnsureTMPEssentialResources();
            const string ttfPath = "Assets/Resources/Fonts/VT323-Regular.ttf";
            const string sdfPath = "Assets/Resources/Fonts/VT323-Regular SDF.asset";
            var font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (font == null) return;

            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(sdfPath);
            var tmp = existing != null
                ? existing
                : TMP_FontAsset.CreateFontAsset(font, 48, 4, GlyphRenderMode.RASTER, 1024, 1024);

            if (existing == null)
            {
                AssetDatabase.CreateAsset(tmp, sdfPath);
                if (tmp.material != null) AssetDatabase.AddObjectToAsset(tmp.material, tmp);
                if (tmp.atlasTexture != null) AssetDatabase.AddObjectToAsset(tmp.atlasTexture, tmp);
            }

            const string viChars =
                " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~" +
                "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯư" +
                "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ" +
                "–—•↔→←▲▼◀▶✓";
            tmp.TryAddCharacters(viChars, out _);
            EditorUtility.SetDirty(tmp);
        }

        private static void EnsureTMPEssentialResources()
        {
            const string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            if (File.Exists(settingsPath)) return;

            const string cacheDir = "Library/PackageCache";
            if (!Directory.Exists(cacheDir)) return;
            foreach (string uguiDir in Directory.GetDirectories(cacheDir, "com.unity.ugui*"))
            {
                string pkgPath = Path.Combine(uguiDir, "Package Resources", "TMP Essential Resources.unitypackage");
                if (File.Exists(pkgPath))
                {
                    AssetDatabase.ImportPackage(pkgPath, false);
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    break;
                }
            }
        }

        private static void CreateMainStoreScene()
        {
            const string templatePath = "Assets/Settings/Scenes/URP2DSceneTemplate.unity";
            const string scenePath = "Assets/Scenes/MainStoreScene.unity";
            var scene = File.Exists(templatePath)
                ? EditorSceneManager.OpenScene(templatePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = GameObject.FindWithTag("MainCamera");
            if (camGo == null)
            {
                camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(UniversalAdditionalCameraData));
                camGo.tag = "MainCamera";
            }
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 7.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = DesignPalette.Ink;
            cam.transparencySortMode = TransparencySortMode.CustomAxis;
            cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            if (camGo.GetComponent<CameraConfinerController>() is { } staleCamCtrl)
                Object.DestroyImmediate(staleCamCtrl);

            if (Object.FindAnyObjectByType<GameBootstrap>() == null)
            {
                var boot = new GameObject("JoyChick95_Bootstrap");
                boot.AddComponent<GameBootstrap>();
            }

            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        }

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "KaitoDeus";
            PlayerSettings.productName = "JoyChick 95";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.stripEngineCode = false;
            PlayerSettings.SetManagedStrippingLevel(UnityEditor.Build.NamedBuildTarget.WebGL, ManagedStrippingLevel.Minimal);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.template = "PROJECT:JoyChick95";
            PlayerSettings.WebGL.nameFilesAsHashes = false;
        }
    }
}
