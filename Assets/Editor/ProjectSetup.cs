using FishingVoyage.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Configures player settings and generates the scene. Run from the menu or with -executeMethod.</summary>
public static class ProjectSetup
{
    const string ScenePath = "Assets/Scenes/FishingVoyage.unity";
    const string CompanyName = "Kristashia";
    const string ProductName = "Fishing Voyage";
    const string AppId = "com.kristashia.fishingvoyage";

    [MenuItem("Fishing Voyage/Configure Project And Scene")]
    public static void Configure()
    {
        PlayerSettings.companyName = CompanyName;
        PlayerSettings.productName = ProductName;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AppId);
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, AppId);
        PlayerSettings.iOS.targetOSVersionString = "15.0";

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, AppId);
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1600;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.resizableWindow = true;

        SetupUtil.UseInputSystemOnly();
        UrpSetup.Configure();
        CreateScene();
        AssetDatabase.SaveAssets();
        Debug.Log("[Setup] Fishing Voyage configured");
    }

    static void CreateScene()
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(45, -30, 0);
        new GameObject("Game", typeof(GameBootstrap));
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }

    static bool BuildAndroidApk() => SetupUtil.Build(ScenePath, "Builds/Android/FishingVoyage.apk", BuildTarget.Android, BuildTargetGroup.Android);
    static bool BuildWindowsPlayer() => SetupUtil.Build(ScenePath, "Builds/Windows/FishingVoyage.exe", BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone);
    static bool BuildMacPlayer() => SetupUtil.Build(ScenePath, "Builds/macOS/FishingVoyage.app", BuildTarget.StandaloneOSX, BuildTargetGroup.Standalone);
    static bool BuildLinuxPlayer() => SetupUtil.Build(ScenePath, "Builds/Linux/FishingVoyage.x86_64", BuildTarget.StandaloneLinux64, BuildTargetGroup.Standalone);
    static bool BuildIosProject() => SetupUtil.Build(ScenePath, "Builds/iOS", BuildTarget.iOS, BuildTargetGroup.iOS);

    // Web build for playing in a browser. Gzip with decompression fallback works on any static host
    // (GitHub Pages, itch.io or a plain web server) without special server settings.
    static bool BuildWebPlayer()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
        PlayerSettings.runInBackground = false;
        return SetupUtil.Build(ScenePath, "Builds/Web/FishingVoyage", BuildTarget.WebGL, BuildTargetGroup.WebGL);
    }

    [MenuItem("Fishing Voyage/Build Web (browser)")]
    public static void BuildWeb() => SetupUtil.Finish(BuildWebPlayer());

    [MenuItem("Fishing Voyage/Build Android APK")]
    public static void BuildAndroid() => SetupUtil.Finish(BuildAndroidApk());

    [MenuItem("Fishing Voyage/Build iOS Xcode Project")]
    public static void BuildIos() => SetupUtil.Finish(BuildIosProject());

    [MenuItem("Fishing Voyage/Build Windows")]
    public static void BuildWindows() => SetupUtil.Finish(BuildWindowsPlayer());

    [MenuItem("Fishing Voyage/Build macOS")]
    public static void BuildMac() => SetupUtil.Finish(BuildMacPlayer());

    [MenuItem("Fishing Voyage/Build Linux")]
    public static void BuildLinux() => SetupUtil.Finish(BuildLinuxPlayer());

    [MenuItem("Fishing Voyage/Build All Desktop")]
    public static void BuildAllDesktop()
    {
        bool ok = BuildWindowsPlayer();
        ok &= BuildMacPlayer();
        ok &= BuildLinuxPlayer();
        SetupUtil.Finish(ok);
    }
}
