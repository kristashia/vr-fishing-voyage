using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Creates the URP asset (HDR, MSAA, soft shadows) and assigns it to every quality level.</summary>
public static class UrpSetup
{
    const string Folder = "Assets/Settings";
    const string AssetPath = Folder + "/URP.asset";

    public static void Configure()
    {
        System.IO.Directory.CreateDirectory(Folder);
        var asset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AssetPath);
        if (asset == null)
        {
            var create = typeof(UniversalRenderPipelineAsset).GetMethod("CreateRendererAsset", BindingFlags.NonPublic | BindingFlags.Static);
            var rendererData = (ScriptableRendererData)create.Invoke(null, new object[] { AssetPath, RendererType.UniversalRenderer, true, "Renderer" });
            asset = UniversalRenderPipelineAsset.Create(rendererData);
            AssetDatabase.CreateAsset(asset, AssetPath);
        }
        asset.supportsHDR = true;
        asset.msaaSampleCount = 4;
        asset.shadowDistance = 90f;
        asset.shadowCascadeCount = 2;
        asset.shadowDepthBias = 2f;
        asset.shadowNormalBias = 1.5f;
        EditorUtility.SetDirty(asset);
        GraphicsSettings.defaultRenderPipeline = asset;
        for (int i = 0; i < QualitySettings.names.Length; i++)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.renderPipeline = asset;
        }
        AssetDatabase.SaveAssets();
    }
}
