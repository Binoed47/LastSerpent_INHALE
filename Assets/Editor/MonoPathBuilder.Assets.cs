using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MonoPath.Editor
{
    public static partial class MonoPathBuilder
    {
        private static void BakeProceduralSpritesToAssets()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Sprites"))
                AssetDatabase.CreateFolder("Assets/Resources", "Sprites");

            ProceduralSprites.ClearCache();
            SaveSpritePng("Square", ProceduralSprites.Square, 16f, false);
            SaveSpritePng("Circle", ProceduralSprites.Circle, 64f, false);
            SaveSpritePng("Triangle", ProceduralSprites.Triangle, 32f, false);
            SaveSpritePng("Crate", ProceduralSprites.Crate, 64f, false);
            SaveSpritePng("SpikeBall", ProceduralSprites.SpikeBall, 64f, false);
            SaveSpritePng("Glow", ProceduralSprites.Glow, 64f, false);
            SaveSpritePng("GradientSky", ProceduralSprites.GradientSky, 16f, true);
            SaveSpritePng("RedToGreenGradient", ProceduralSprites.RedToGreenGradient, 16f, true);
            ConfigureSpriteAsset("SawBlade", 130f, FilterMode.Point);
            ConfigureSpriteAsset("GuillotineBlade", 512f, FilterMode.Point);
            ConfigureSpriteAsset("StoneBall", 256f, FilterMode.Point);
            for (int i = 0; i < 8; i++)
            {
                ConfigureSpriteAsset($"NinjaSkater/Idle_{i}", 72f, FilterMode.Point);
                ConfigureSpriteAsset($"NinjaSkater/IdleAction_{i}", 72f, FilterMode.Point);
                ConfigureSpriteAsset($"NinjaSkater/Run_{i}", 72f, FilterMode.Point);
                ConfigureSpriteAsset($"NinjaSkater/Jump_{i}", 72f, FilterMode.Point);
                ConfigureSpriteAsset($"NinjaSkater/Swim_{i}", 72f, FilterMode.Point);
                ConfigureSpriteAsset($"NinjaSkater/WindBlown_{i}", 72f, FilterMode.Point);
            }
            AssetDatabase.Refresh();
            ProceduralSprites.ClearCache();
        }

        private static void ConfigureSpriteAsset(string name, float ppu, FilterMode filterMode)
        {
            string assetPath = $"Assets/Resources/Sprites/{name}.png";
            if (!File.Exists(assetPath)) return;
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                bool changed = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (Mathf.Abs(imp.spritePixelsPerUnit - ppu) > 0.01f) { imp.spritePixelsPerUnit = ppu; changed = true; }
                if (imp.filterMode != filterMode) { imp.filterMode = filterMode; changed = true; }
                if (changed) imp.SaveAndReimport();
            }
        }

        private static void SaveSpritePng(string name, Sprite src, float ppu, bool clamp)
        {
            if (src == null || src.texture == null) return;
            string assetPath = $"Assets/Resources/Sprites/{name}.png";
            if (!File.Exists(assetPath))
            {
                byte[] png = src.texture.EncodeToPNG();
                File.WriteAllBytes(assetPath, png);
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            }

            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp != null)
            {
                bool changed = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; changed = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; changed = true; }
                if (Mathf.Abs(imp.spritePixelsPerUnit - ppu) > 0.01f) { imp.spritePixelsPerUnit = ppu; changed = true; }
                if (clamp && imp.wrapMode != TextureWrapMode.Clamp) { imp.wrapMode = TextureWrapMode.Clamp; changed = true; }
                if (changed) imp.SaveAndReimport();
            }
        }

        private static VolumeProfile EnsurePostProcessProfile()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            const string profilePath = "Assets/Resources/MonoPathPostProcess.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, profilePath);
            }

            bool changed = false;

            if (!profile.TryGet<Bloom>(out var bloom))
            {
                bloom = profile.Add<Bloom>(true);
                bloom.threshold.overrideState = true; bloom.threshold.value = 0.85f;
                bloom.intensity.overrideState = true; bloom.intensity.value = 0.65f;
                bloom.scatter.overrideState = true; bloom.scatter.value = 0.72f;
                bloom.tint.overrideState = true; bloom.tint.value = new Color(1f, 0.95f, 0.88f, 1f);
                changed = true;
            }

            if (!profile.TryGet<Tonemapping>(out var tone))
            {
                tone = profile.Add<Tonemapping>(true);
                tone.mode.overrideState = true; tone.mode.value = TonemappingMode.ACES;
                changed = true;
            }

            if (!profile.TryGet<Vignette>(out var vig))
            {
                vig = profile.Add<Vignette>(true);
                vig.intensity.overrideState = true; vig.intensity.value = 0.28f;
                vig.smoothness.overrideState = true; vig.smoothness.value = 0.45f;
                changed = true;
            }

            if (!profile.TryGet<ChromaticAberration>(out var ca))
            {
                ca = profile.Add<ChromaticAberration>(true);
                ca.intensity.overrideState = true; ca.intensity.value = 0.12f;
                changed = true;
            }

            if (!profile.TryGet<ColorAdjustments>(out var col))
            {
                col = profile.Add<ColorAdjustments>(true);
                col.postExposure.overrideState = true; col.postExposure.value = 0.15f;
                col.contrast.overrideState = true; col.contrast.value = 14f;
                col.saturation.overrideState = true; col.saturation.value = 12f;
                changed = true;
            }

            if (changed) { EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets(); }
            return profile;
        }

        private static void EnsureWaterMaterial()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets", "Resources");

            EnsureShaderMat("MonoPath/AeroWater2D", "Assets/Resources/AeroWater2D.mat");
            EnsureShaderMat("MonoPath/LiquidGlassUI", "Assets/Resources/LiquidGlassUI.mat");
            EnsureShaderMat("MonoPath/AtmosphericLit2D", "Assets/Resources/AtmosphericLit2D.mat");
            EnsureShaderMat("MonoPath/RetroPixelDitherFlare", "Assets/Resources/RetroPixelDitherFlare.mat");
            EnsureShaderMat("MonoPath/RainSky2D", "Assets/Resources/RainSky2D.mat");
            EnsureRetroRendererFeature();
        }

        private static void EnsureRetroRendererFeature()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/RetroPixelDitherFlare.mat");
            var rendererData = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>("Assets/Settings/Renderer2D.asset");
            if (mat == null || rendererData == null) return;

            foreach (var f in rendererData.rendererFeatures)
            {
                if (f != null && f.name == "RetroPixelDitherFlare") return;
            }

            var feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
            feature.name = "RetroPixelDitherFlare";
            feature.passMaterial = mat;
            feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
            feature.fetchColorBuffer = true;

            AssetDatabase.AddObjectToAsset(feature, rendererData);
            rendererData.rendererFeatures.Add(feature);
            rendererData.SetDirty();
            EditorUtility.SetDirty(rendererData);
            AssetDatabase.SaveAssets();
        }

        private static void EnsureShaderMat(string shaderName, string matPath)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            var sh = Shader.Find(shaderName);
            if (sh != null && mat == null)
            {
                mat = new Material(sh);
                AssetDatabase.CreateAsset(mat, matPath);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
