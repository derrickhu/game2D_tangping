using System;
using System.IO;
using System.Reflection;
using MCPForUnity.Editor.Services;
using MCPForUnity.Editor.Services.Transport;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneBuilder
{
    [InitializeOnLoadMethod]
    private static void AutoConnectMcpAndScene()
    {
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.defaultScreenWidth = 1080;
        PlayerSettings.defaultScreenHeight = 1920;

        EditorApplication.update += () =>
        {
            if (EditorApplication.isPlaying)
            {
                EditorApplication.QueuePlayerLoopUpdate();
            }
        };
        EditorApplication.delayCall += () =>
        {
            if (!File.Exists("Assets/Scenes/MainGame.unity") && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                SetupMainGameScene();
            }
            EnsurePortrait1080x1920GameView();
            EnsureMcpConnected();
        };
    }

    public static void BootstrapEditorSession()
    {
        if (!File.Exists("Assets/Scenes/MainGame.unity"))
        {
            SetupMainGameScene();
        }
        else
        {
            EditorSceneManager.OpenScene("Assets/Scenes/MainGame.unity", OpenSceneMode.Single);
        }
        EnsurePortrait1080x1920GameView();
        EnsureMcpConnected();
    }

    [MenuItem("Quarantine/Lock 1080x1920 Portrait GameView")]
    public static void EnsurePortrait1080x1920GameView()
    {
        try
        {
            Assembly editorAsm = typeof(Editor).Assembly;
            Type gvSizesType = editorAsm.GetType("UnityEditor.GameViewSizes");
            Type singleType = typeof(ScriptableSingleton<>).MakeGenericType(gvSizesType);
            object sizesInst = singleType.GetProperty("instance").GetValue(null, null);
            object currentGroup = gvSizesType.GetProperty("currentGroup").GetValue(sizesInst, null);

            MethodInfo getTotalCount = currentGroup.GetType().GetMethod("GetTotalCount");
            MethodInfo getGameViewSize = currentGroup.GetType().GetMethod("GetGameViewSize");
            int total = (int)getTotalCount.Invoke(currentGroup, null);

            int foundIdx = -1;
            for (int i = 0; i < total; i++)
            {
                object gvs = getGameViewSize.Invoke(currentGroup, new object[] { i });
                int w = (int)gvs.GetType().GetProperty("width").GetValue(gvs, null);
                int h = (int)gvs.GetType().GetProperty("height").GetValue(gvs, null);
                string sizeType = gvs.GetType().GetProperty("sizeType").GetValue(gvs, null).ToString();
                if (w == 1080 && h == 1920 && sizeType == "FixedResolution")
                {
                    foundIdx = i;
                    break;
                }
            }

            if (foundIdx < 0)
            {
                Type gvsType = editorAsm.GetType("UnityEditor.GameViewSize");
                Type gvsEnumType = editorAsm.GetType("UnityEditor.GameViewSizeType");
                object fixedEnum = Enum.Parse(gvsEnumType, "FixedResolution");
                ConstructorInfo ctor = gvsType.GetConstructor(new[] { gvsEnumType, typeof(int), typeof(int), typeof(string) });
                object newSize = ctor.Invoke(new object[] { fixedEnum, 1080, 1920, "Phone 1080x1920" });
                currentGroup.GetType().GetMethod("AddCustomSize").Invoke(currentGroup, new[] { newSize });
                foundIdx = (int)getTotalCount.Invoke(currentGroup, null) - 1;
            }

            Type gvType = editorAsm.GetType("UnityEditor.GameView");
            UnityEngine.Object[] views = Resources.FindObjectsOfTypeAll(gvType);
            foreach (var v in views)
            {
                PropertyInfo selProp = gvType.GetProperty("selectedSizeIndex", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                selProp?.SetValue(v, foundIdx, null);

                PropertyInfo minScaleProp = gvType.GetProperty("minScale", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                MethodInfo snapZoom = gvType.GetMethod("SnapZoom", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (minScaleProp != null && snapZoom != null)
                {
                    float minScale = (float)minScaleProp.GetValue(v, null);
                    snapZoom.Invoke(v, new object[] { minScale });
                }
                (v as EditorWindow)?.Repaint();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[SceneBuilder] EnsurePortrait1080x1920GameView warning: " + ex.Message);
        }
    }

    private static async void EnsureMcpConnected()
    {
        try
        {
            if (!MCPServiceLocator.TransportManager.IsRunning(TransportMode.Http))
            {
                bool ok = await MCPServiceLocator.Bridge.StartAsync();
                Debug.Log("[SceneBuilder] MCPForUnity HTTP Bridge StartAsync => " + ok);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[SceneBuilder] MCP connect warning: " + ex.Message);
        }
    }

    [MenuItem("Quarantine/Setup MainGame Scene")]
    public static string SetupMainGameScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        Camera cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6.2f;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.07f, 1f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        camGo.transform.position = new Vector3(12.5f, 15.5f, -10f);
        camGo.AddComponent<AudioListener>();

        GameObject lightGo = new GameObject("Directional Light");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.8f;

        GameObject bootGo = new GameObject("GameBootstrap");
        bootGo.AddComponent<QuarantineTp.GameBootstrap>();

        string scenePath = "Assets/Scenes/MainGame.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();
        return "Saved and registered " + scenePath;
    }
}
