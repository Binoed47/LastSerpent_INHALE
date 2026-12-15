using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonoPath.Editor
{
    public static partial class MonoPathBuilder
    {
        [InitializeOnLoadMethod]
        private static void OnEditorLoad()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;

            EditorApplication.delayCall += () =>
            {
                EnsureWaterMaterial();
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if (!SessionState.GetBool("MonoPath_BakedScenesV25", false))
                    {
                        SessionState.SetBool("MonoPath_BakedScenesV25", true);
                        SetupAllScenes();
                    }
                    else
                    {
                        SetupSceneHierarchy();
                    }
                }
                PlayerSettings.productName = "LastSerpent_INHALE";
                PlayerSettings.companyName = "MonoPathStudio";
                PlayerSettings.runInBackground = true;
                PlayerSettings.defaultScreenWidth = 1280;
                PlayerSettings.defaultScreenHeight = 720;
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
                PlayerSettings.WebGL.decompressionFallback = true;
            };
        }

        private static void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
        {
            Shader.SetGlobalFloat("_SkipRetroPass",
                (cam != null && (cam.cameraType == CameraType.SceneView || cam.cameraType == CameraType.Preview)) ? 1f : 0f);
        }

        [MenuItem("MonoPath/Setup All Scenes")]
        public static void SetupAllScenes()
        {
            Selection.activeObject = null;
            BakeProceduralSpritesToAssets();
            EnsureWaterMaterial();

            const string menuPath = "Assets/Scenes/MainMenu.unity";
            const string level1Path = "Assets/Scenes/SampleScene.unity";
            const string level2Path = "Assets/Scenes/Level2.unity";

            BakeLevelScene(level1Path, 0, "1. THE HOLLOW", -6f, 136f);
            BakeLevelScene(level2Path, 1, "2. THE FOUNDRY", -6f, 140f);

            var menuScene = File.Exists(menuPath)
                ? EditorSceneManager.OpenScene(menuPath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var oldBackdrop = GameObject.Find("Backdrop");
            if (oldBackdrop != null) UnityEngine.Object.DestroyImmediate(oldBackdrop);
            LevelBuilder.BuildRoomBackdrop(null);
            SetupSceneHierarchy(true);
            if (UnityEngine.Object.FindAnyObjectByType<MenuSkaterBackground>() == null)
            {
                new GameObject("MenuSkaterBackground").AddComponent<MenuSkaterBackground>();
            }
            EditorSceneManager.MarkSceneDirty(menuScene);
            EditorSceneManager.SaveScene(menuScene, menuPath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(menuPath, true),
                new EditorBuildSettingsScene(level1Path, true),
                new EditorBuildSettingsScene(level2Path, true)
            };
        }

        private static void BakeLevelScene(string scenePath, int levelIdx, string levelName, float minX, float maxX)
        {
            var scene = File.Exists(scenePath)
                ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            ClearOldLevelRoots();
            var data = LevelBuilder.BuildLevel(levelIdx);
            SetupSceneHierarchy(true);
            var gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                gm.levelIndex = levelIdx;
                gm.levelName = levelName;
                gm.minX = minX;
                gm.maxX = maxX;
                gm.scenePlayer = data.player;
                gm.sceneFinishPortal = UnityEngine.Object.FindAnyObjectByType<FinishPortal>();
                EditorUtility.SetDirty(gm);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void ClearOldLevelRoots()
        {
            var l1 = GameObject.Find("Level_1");
            if (l1 != null) UnityEngine.Object.DestroyImmediate(l1);
            var l2 = GameObject.Find("Level_2");
            if (l2 != null) UnityEngine.Object.DestroyImmediate(l2);
        }

        [MenuItem("MonoPath/Setup Scene Hierarchy")]
        public static void SetupSceneHierarchyMenu() => SetupSceneHierarchy(true);

        public static void SetupSceneHierarchy(bool forceRefresh = false)
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;

            bool dirty = false;
            CameraController2D camCtrl = SetupMainCameraAndPostProcess(ref dirty);

            var gm = EnsureSceneManager<GameManager>("GameManager", ref dirty);
            var am = EnsureSceneManager<AudioManager>("AudioManager", ref dirty);
            var ui = EnsureSceneManager<UIManager>("UIManager", ref dirty);

            if (ui != null && (!ui.HasHierarchyUI || forceRefresh))
            {
                ui.BuildHierarchyUI();
                EditorUtility.SetDirty(ui);
                dirty = true;
            }

            if (gm != null)
            {
                if (gm.audioManager != am) { gm.audioManager = am; dirty = true; }
                if (gm.uiManager != ui) { gm.uiManager = ui; dirty = true; }
                if (gm.cameraController != camCtrl) { gm.cameraController = camCtrl; dirty = true; }
                if (dirty) EditorUtility.SetDirty(gm);
            }

            if (dirty)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }

        private static CameraController2D SetupMainCameraAndPostProcess(ref bool dirty)
        {
            var mainCam = Camera.main;
            CameraController2D camCtrl = null;
            if (mainCam != null)
            {
                camCtrl = mainCam.GetComponent<CameraController2D>();
                if (camCtrl == null) { camCtrl = mainCam.gameObject.AddComponent<CameraController2D>(); dirty = true; }
                var uac = mainCam.GetComponent<UniversalAdditionalCameraData>();
                if (uac == null) { uac = mainCam.gameObject.AddComponent<UniversalAdditionalCameraData>(); dirty = true; }
                if (!uac.renderPostProcessing) { uac.renderPostProcessing = true; EditorUtility.SetDirty(uac); dirty = true; }
            }

            var ppProfile = EnsurePostProcessProfile();
            var ppGo = GameObject.Find("GlobalPostProcessVolume");
            if (ppGo == null) { ppGo = new GameObject("GlobalPostProcessVolume"); dirty = true; }
            var vol = ppGo.GetComponent<Volume>();
            if (vol == null) { vol = ppGo.AddComponent<Volume>(); dirty = true; }
            if (!vol.isGlobal || Mathf.Abs(vol.priority - 1f) > 0.01f || vol.sharedProfile != ppProfile)
            {
                vol.isGlobal = true;
                vol.priority = 1f;
                vol.sharedProfile = ppProfile;
                EditorUtility.SetDirty(vol);
                dirty = true;
            }
            return camCtrl;
        }

        private static T EnsureSceneManager<T>(string objName, ref bool dirty) where T : Component
        {
            var existing = UnityEngine.Object.FindAnyObjectByType<T>();
            if (existing != null) return existing;
            var go = new GameObject(objName);
            dirty = true;
            return go.AddComponent<T>();
        }

        public static void PerformWebGLBuild()
        {
            EnsureWaterMaterial();
            PlayerSettings.productName = "LastSerpent_INHALE";
            PlayerSettings.companyName = "MonoPathStudio";
            PlayerSettings.runInBackground = true;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;

            string outPath = "Build/WebGL";
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-buildOutput") { outPath = args[i + 1]; break; }
            }

            var scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/SampleScene.unity", "Assets/Scenes/Level2.unity" };
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"WebGL Build failed: {report.summary.result} (Errors: {report.summary.totalErrors})");
                EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log($"WebGL Build succeeded: {outPath} ({report.summary.totalSize / (1024f * 1024f):F2} MB)");
            }
        }
    }
}
