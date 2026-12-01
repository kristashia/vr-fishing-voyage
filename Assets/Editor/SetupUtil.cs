using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Shared batch-mode helpers for configuring Unity projects without the GUI.</summary>
public static class SetupUtil
{
    /// <summary>Switches Active Input Handling to the Input System package (value 1).</summary>
    public static void UseInputSystemOnly()
    {
        var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0];
        var so = new SerializedObject(settings);
        var prop = so.FindProperty("activeInputHandler");
        if (prop != null) { prop.intValue = 1; so.ApplyModifiedProperties(); }
    }

    public static void AlwaysIncludeShaders(params string[] names)
    {
        var graphics = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
        var so = new SerializedObject(graphics);
        var arr = so.FindProperty("m_AlwaysIncludedShaders");
        foreach (var name in names)
        {
            var shader = Shader.Find(name);
            if (shader == null) { Debug.LogWarning($"[Setup] Shader not found: {name}"); continue; }
            bool present = Enumerable.Range(0, arr.arraySize).Any(i => arr.GetArrayElementAtIndex(i).objectReferenceValue == shader);
            if (present) continue;
            arr.InsertArrayElementAtIndex(arr.arraySize);
            arr.GetArrayElementAtIndex(arr.arraySize - 1).objectReferenceValue = shader;
        }
        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
    }

    public static bool Build(string scene, string output, BuildTarget target, BuildTargetGroup group)
    {
        if (EditorUserBuildSettings.activeBuildTarget != target) EditorUserBuildSettings.SwitchActiveBuildTarget(group, target);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scene },
            locationPathName = output,
            target = target,
            targetGroup = group,
            options = BuildOptions.None,
        });
        Debug.Log($"[Setup] Build {output}: {report.summary.result}, {report.summary.totalErrors} errors, {report.summary.totalSize / (1024 * 1024)} MB");
        return report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
    }

    /// <summary>Exits with a status code when running in batch mode.</summary>
    public static void Finish(bool ok)
    {
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
    }
}
