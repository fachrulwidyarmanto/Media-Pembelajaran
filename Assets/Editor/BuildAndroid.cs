using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IpsKelasSembilan
{
    public static class BuildAndroid
    {
        private const string Scene = "Assets/Scenes/PerubahanSosial.unity";

        [MenuItem("Media IPS/Buka Scene Pembelajaran")]
        private static void OpenScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scene);
        }

        [MenuItem("Media IPS/Bangun APK Android")]
        public static void Build()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Pasang Android Build Support beserta SDK, NDK, dan OpenJDK melalui Unity Hub.");
                return;
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                Debug.LogError("Aktifkan profil Android di File > Build Profiles, lalu jalankan perintah ini lagi.");
                return;
            }

            PlayerSettings.productName = "Perubahan Sosial Masyarakat Indonesia";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "id.mediaips.perubahansosial");
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            BuildReport report = BuildPipeline.BuildPlayer(new[] { Scene }, "Builds/PerubahanSosialIPS.apk",
                BuildTarget.Android, BuildOptions.None);
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log("APK tersedia di " + Path.GetFullPath(report.summary.outputPath));
            else
                Debug.LogError("Hasil pembangunan APK: " + report.summary.result);
        }
    }
}
