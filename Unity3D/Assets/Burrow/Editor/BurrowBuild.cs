using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MosaicBurrow.Editor
{
    internal sealed class AntImport : AssetPostprocessor
    {
        private void OnPreprocessModel()
        {
            if (!assetPath.EndsWith("/CopperAnt.fbx", StringComparison.Ordinal)) return;
            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Legacy;
            importer.importAnimation = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
        }
    }

    internal static class BurrowBuild
    {
        private const string AntPath = "Assets/Burrow/Art/CopperAnt.fbx";
        private const string ScenePath = "Assets/Burrow/LanternGlade.unity";

        private static void PrepareTrayTextures()
        {
            var paths = new System.Collections.Generic.List<string>();
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Burrow/Resources/TrayArt"}))
                paths.Add(AssetDatabase.GUIDToAssetPath(guid));
            paths.Add("Assets/Burrow/Resources/MenuTitle.png");
            paths.Add("Assets/Burrow/Resources/MenuDiorama.png");
            paths.Add("Assets/Burrow/Resources/MenuIcons.png");
            foreach(string assetPath in paths)
            {
                var importer=AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if(importer==null || (importer.textureCompression==TextureImporterCompression.Uncompressed &&
                    importer.npotScale==TextureImporterNPOTScale.None && importer.alphaIsTransparency && !importer.mipmapEnabled))continue;
                importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.npotScale=TextureImporterNPOTScale.None;
                importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;
                importer.wrapMode=TextureWrapMode.Clamp;
                importer.filterMode=FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
        }

        [MenuItem("PixelHunt/Prepare Scene")]
        public static void Prepare()
        {
            PrepareTrayTextures();
            AssetDatabase.ImportAsset(AntPath, ImportAssetOptions.ForceSynchronousImport);
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(AntPath);
            AnimationClip walk = AssetDatabase.LoadAllAssetsAtPath(AntPath)
                .OfType<AnimationClip>().FirstOrDefault(clip => !clip.name.StartsWith("__preview__"));
            Shader shader = Shader.Find("Standard");
            if (model == null || walk == null || shader == null)
                throw new InvalidOperationException("The ant model, its walk clip, or the Standard shader is missing.");
            if (!walk.legacy)
                throw new InvalidOperationException("The ant walk clip needs the Legacy import type.");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Lantern Glade");
            root.AddComponent<BurrowGame>().Configure(model, walk, shader);
            root.AddComponent<BurrowHud>();
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new IOException("Unable to save Lantern Glade.");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.productName = "PixelHunt";
            PlayerSettings.companyName = "PixelHunt";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.template = "PROJECT:MosaicBurrow";
            AssetDatabase.SaveAssets();
            Debug.Log("Lantern Glade prepared with ant walk clip " + walk.name + " (" + walk.length + " s)");
        }

        public static void Web()
        {
            Prepare();
            Build(BuildTarget.WebGL, "../Builds/PixelHunt-Web");
        }

        public static void Windows()
        {
            Prepare();
            Build(BuildTarget.StandaloneWindows64, "../Builds/PixelHunt-Windows/PixelHunt.exe");
        }

        private static void Build(BuildTarget target, string output)
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", output));
            Directory.CreateDirectory(target == BuildTarget.WebGL ? path : Path.GetDirectoryName(path));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = path,
                target = target,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Unity build ended with " + report.summary.result);
            Debug.Log("PixelHunt built to " + path + " (" + report.summary.totalSize + " bytes)");
        }
    }
}
