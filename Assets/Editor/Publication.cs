using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Vetrisko.Editor
{
    // One playable scene, shared between both distributions.
    public static class Publication
    {
        const string Scene = "Assets/Vetrisko/Vetrisko.unity";

        [MenuItem("Vetrisko/Build web player")]
        public static void Browser()
        {
            if (PlayerSettings.WebGL.compressionFormat != WebGLCompressionFormat.Gzip ||
                !PlayerSettings.WebGL.decompressionFallback || PlayerSettings.WebGL.dataCaching ||
                PlayerSettings.WebGL.debugSymbolMode != WebGLDebugSymbolMode.Off)
                throw new BuildFailedException("Expected static hosting settings (gzip with fallback, no game cache or symbols).");
            Run(BuildTarget.WebGL, "Builds/Browser");
        }

        [MenuItem("Vetrisko/Build Windows player")]
        public static void Desktop()
        {
            // Roslyn puts an absolute CodeView path in the Mono assembly even if the
            // symbols stay behind. Map that path only during the release build.
            var platform = NamedBuildTarget.Standalone;
            var saved = PlayerSettings.GetAdditionalCompilerArguments(platform) ?? Array.Empty<string>();
            var release = new string[saved.Length+1];
            Array.Copy(saved,release,saved.Length);
            var project = Path.GetFullPath(".").Replace(",",",,").Replace("=","==");
            release[saved.Length] = "-pathmap:\"" + project + "=/_/vetrisko\"";
            try
            {
                PlayerSettings.SetAdditionalCompilerArguments(platform,release);
                Run(BuildTarget.StandaloneWindows64, "Builds/Windows/Vetrisko.exe");
            }
            finally
            {
                PlayerSettings.SetAdditionalCompilerArguments(platform,saved);
            }
        }

        static void Run(BuildTarget target, string path)
        {
            var args=Environment.GetCommandLineArgs();
            int output=Array.IndexOf(args,"-buildOutput");
            if(output>=0)
            {
                if(output+1>=args.Length||string.IsNullOrWhiteSpace(args[output+1]))
                    throw new BuildFailedException("Expected a build location.");
                path=args[output+1];
            }
            if (EditorUserBuildSettings.activeBuildTarget != target)
                throw new BuildFailedException("Switch the active platform to " + target + " before exporting.");
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene) || !File.Exists(Scene))
                throw new BuildFailedException("Missing valley.");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Scene },
                target = target,
                locationPathName = path,
                options = BuildOptions.StrictMode
            });
            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded || summary.totalErrors != 0)
                throw new BuildFailedException("Vetrisko " + target + " failed with " + summary.totalErrors + " errors.");
            Debug.Log("VETRISKO BUILD PASS " + target + " / " + summary.totalSize + " bytes / " + summary.totalWarnings + " warnings");
        }
    }
}
