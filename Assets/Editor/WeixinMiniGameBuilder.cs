using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using WeChatWASM;

public static class WeixinMiniGameBuilder
{
    public const string TargetAppId = "wx2d10f756ca7074ea";
    public const string RelativeExportDir = "Build/WeixinMiniGame";

    [MenuItem("Quarantine/1. Switch Platform to WeixinMiniGame")]
    public static bool SwitchToWeixinMiniGamePlatform()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WeixinMiniGame)
        {
            return EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WeixinMiniGame, BuildTarget.WeixinMiniGame);
        }
        return true;
    }

    [MenuItem("Quarantine/2. Build WeChat MiniGame (wx2d10f756ca7074ea)")]
    public static string ConfigureAndBuildWeixinMiniGame()
    {
        if (EditorBuildSettings.scenes == null || EditorBuildSettings.scenes.Length == 0)
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MainGame.unity", true) };
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WeixinMiniGame)
        {
            SwitchToWeixinMiniGamePlatform();
        }

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        EnsureHdSpriteImporterSettings();

        // Ensure embedded Chinese font includes raw TrueType font data for Wasm dynamic rendering
        const string fontAssetPath = "Assets/Resources/Fonts/GameChinese.ttf";
        AssetDatabase.ImportAsset(fontAssetPath, ImportAssetOptions.ForceUpdate);
        if (AssetImporter.GetAtPath(fontAssetPath) is TrueTypeFontImporter fontImporter)
        {
            bool fontDirty = false;
            if (!fontImporter.includeFontData)
            {
                fontImporter.includeFontData = true;
                fontDirty = true;
            }
            if (fontImporter.fontTextureCase != FontTextureCase.Dynamic)
            {
                fontImporter.fontTextureCase = FontTextureCase.Dynamic;
                fontDirty = true;
            }
            if (fontDirty)
            {
                fontImporter.SaveAndReimport();
            }
        }

        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string exportAbsDir = Path.Combine(projectRoot, RelativeExportDir);
        Directory.CreateDirectory(exportAbsDir);
        string statusFile = Path.Combine(exportAbsDir, "build_status.txt");
        File.WriteAllText(statusFile, "BUILDING");

        WXEditorScriptObject conf = WXConvertCore.config;
        conf.ProjectConf.projectName = "无限列车守则";
        conf.ProjectConf.Appid = TargetAppId;
        conf.ProjectConf.Orientation = WXScreenOritation.Portrait;
        conf.ProjectConf.relativeDST = RelativeExportDir;
        conf.ProjectConf.DST = exportAbsDir;
        string customSplash = "Assets/Editor/wx_splash_bg.jpg";
        conf.ProjectConf.bgImageSrc = File.Exists(Path.Combine(projectRoot, customSplash))
            ? customSplash
            : WXConvertCore.defaultImgSrc;
        // assetLoadType = 1 => "小游戏包内" (all first-bundle data packed inside minigame subpackage, zero external CDN needed!)
        conf.ProjectConf.assetLoadType = 1;
        conf.ProjectConf.compressDataPackage = true;
        conf.ProjectConf.CDN = "";
        conf.ProjectConf.MemorySize = 256;

        conf.SDKOptions.PreloadWXFont = false;
        conf.CompileOptions.DevelopBuild = false;
        conf.CompileOptions.CleanBuild = false;
        conf.CompileOptions.enableRenderThread = false;
        conf.CompileOptions.Webgl2 = true;
        conf.CompileOptions.Il2CppOptimizeSize = true;
        conf.CompileOptions.autoAdaptScreen = true;

        EditorUtility.SetDirty(conf);
        AssetDatabase.SaveAssets();

        WXConvertCore.RefreshEnableRenderThread();
        WXConvertCore.WXExportError result = WXConvertCore.DoExport(true);
        if (result != WXConvertCore.WXExportError.SUCCEED)
        {
            File.WriteAllText(statusFile, "FAILED: " + result);
            throw new Exception("WXConvertCore.DoExport failed with error: " + result);
        }

        string miniGameOut = Path.Combine(exportAbsDir, "minigame");
        File.WriteAllText(statusFile, "SUCCEED: " + miniGameOut);
        Debug.Log("[WeixinMiniGameBuilder] Export SUCCEEDED => " + miniGameOut);
        return miniGameOut;
    }

    [MenuItem("Quarantine/Ensure HD 2D Sprite Settings")]
    public static int EnsureHdSpriteImporterSettings()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprites" });
        int updated = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;

            string fname = Path.GetFileNameWithoutExtension(path);
            int w = 256;
            byte[] hdr = File.ReadAllBytes(path);
            if (hdr.Length >= 24 && hdr[0] == 0x89 && hdr[1] == 0x50)
            {
                w = (hdr[16] << 24) | (hdr[17] << 16) | (hdr[18] << 8) | hdr[19];
            }

            bool isFullScreenPoster = fname == "ui_loading_bg" || fname == "ui_lobby_stage" || fname == "ui_prep_berth_stage";
            bool isLargeUiTexture = fname.StartsWith("ui_paper_") || fname.StartsWith("ui_ribbon_") || fname.StartsWith("ui_btn_") ||
                                    fname.StartsWith("ui_smoke_") || fname.StartsWith("ui_tab_") || fname.StartsWith("ui_obj_") ||
                                    fname.StartsWith("ui_nav_") || fname.StartsWith("ui_card_") || fname.StartsWith("ui_slot_") ||
                                    fname == "ui_blood_orb";
            float targetPpu = isFullScreenPoster ? 100f : ((fname.StartsWith("tile_") || fname.StartsWith("decal_") || fname.StartsWith("wall_")) ? Mathf.Max(64f, w) : 256f);
            var targetComp = (isFullScreenPoster || isLargeUiTexture) ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            bool targetAlpha = !isFullScreenPoster;
            int minMaxSize = isFullScreenPoster ? 2048 : 1024;

            bool dirty = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; dirty = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (Mathf.Abs(ti.spritePixelsToUnits - targetPpu) > 0.1f) { ti.spritePixelsToUnits = targetPpu; dirty = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; dirty = true; }
            if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; dirty = true; }
            if (ti.alphaIsTransparency != targetAlpha) { ti.alphaIsTransparency = targetAlpha; dirty = true; }
            if (ti.crunchedCompression) { ti.crunchedCompression = false; dirty = true; }
            if (ti.textureCompression != targetComp) { ti.textureCompression = targetComp; dirty = true; }
            if (ti.maxTextureSize < minMaxSize) { ti.maxTextureSize = minMaxSize; dirty = true; }

            // Clear any WebGL/WeixinMiniGame low-res platform override that could downscale or crunch!
            foreach (string plat in new[] { "WebGL", "WeixinMiniGame" })
            {
                var ps = ti.GetPlatformTextureSettings(plat);
                if (ps != null && ps.overridden)
                {
                    ps.overridden = false;
                    ti.SetPlatformTextureSettings(ps);
                    dirty = true;
                }
            }

            if (dirty)
            {
                ti.SaveAndReimport();
                updated++;
            }
        }
        Debug.Log($"[WeixinMiniGameBuilder] EnsureHdSpriteImporterSettings updated {updated}/{guids.Length} sprites.");
        return updated;
    }
}
