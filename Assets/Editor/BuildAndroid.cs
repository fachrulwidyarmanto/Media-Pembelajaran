using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IpsKelasSembilan
{
    [InitializeOnLoad]
    public static class BuildAndroid
    {
        private const string BuildMenunggu = "MediaIPS.BuildAndroidMenunggu";
        private const string NamaApk = "PerubahanSosialIPS.apk";
        internal static bool SedangMenungguTarget => SessionState.GetBool(BuildMenunggu, false);

        static BuildAndroid()
        {
            if (!Application.isBatchMode && SedangMenungguTarget)
                JadwalkanBuild();
        }

        [MenuItem("Media IPS/Bangun APK Android", false, 23)]
        public static void Build()
        {
            if (!BisaBuild())
                return;

            try
            {
                PeriksaModulAndroid();
                if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
                {
                    BangunApk();
                    return;
                }

                SessionState.SetBool(BuildMenunggu, true);
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new BuildFailedException("Unity tidak dapat mengaktifkan target Android. Periksa File > Build Profiles.");

                JadwalkanBuild();
            }
            catch (Exception error)
            {
                SessionState.EraseBool(BuildMenunggu);
                LaporkanKegagalan(error);
            }
        }

        [MenuItem("Media IPS/Bangun APK Android", true)]
        private static bool BisaBuild() =>
            !EditorApplication.isPlayingOrWillChangePlaymode &&
            !EditorApplication.isCompiling &&
            !EditorApplication.isUpdating &&
            !BuildPipeline.isBuildingPlayer &&
            !SedangMenungguTarget;

        // Entry point for Unity -batchmode -buildTarget Android -executeMethod.
        public static void BuildFromCommandLine()
        {
            PeriksaModulAndroid();
            BangunApk();
        }

        private static void JadwalkanBuild()
        {
            // Unity can schedule platform-dependent compilation on the next Editor update.
            EditorApplication.update -= SetelahPembaruan;
            EditorApplication.update += SetelahPembaruan;
        }

        private static void SetelahPembaruan()
        {
            EditorApplication.update -= SetelahPembaruan;
            EditorApplication.delayCall -= LanjutkanBuild;
            EditorApplication.delayCall += LanjutkanBuild;
        }

        private static void LanjutkanBuild()
        {
            if (!SedangMenungguTarget)
                return;

            if (EditorApplication.isUpdating || EditorApplication.isCompiling)
            {
                JadwalkanBuild();
                return;
            }

            SessionState.EraseBool(BuildMenunggu);
            try
            {
                BangunApk();
            }
            catch (Exception error)
            {
                LaporkanKegagalan(error);
            }
        }

        private static void PeriksaModulAndroid()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                throw new BuildFailedException("Pasang Android Build Support, Android SDK & NDK Tools, dan OpenJDK untuk Unity 6000.0.30f1 melalui Unity Hub.");
        }

        private static void BangunApk()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new BuildFailedException("Keluar dari Play Mode sebelum membangun APK.");
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                throw new BuildFailedException("Target Android belum aktif. Jalankan kembali menu Bangun APK Android atau gunakan -buildTarget Android pada mode batch.");
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePembelajaran.Lokasi) == null)
                throw new BuildFailedException("Scene pembelajaran tidak ditemukan di " + ScenePembelajaran.Lokasi);

            AturAndroid();

            string folderBuild = Path.GetFullPath("Builds");
            string pathApk = Path.Combine(folderBuild, NamaApk);
            string folderSementara = Path.Combine(folderBuild, "android-" + Guid.NewGuid().ToString("N"));
            string apkSementara = Path.Combine(folderSementara, NamaApk);
            Directory.CreateDirectory(folderSementara);
            try
            {
                var opsi = new BuildPlayerOptions
                {
                    scenes = new[] { ScenePembelajaran.Lokasi },
                    locationPathName = apkSementara,
                    target = BuildTarget.Android,
                    options = BuildOptions.StrictMode
                };
                BuildReport laporan = BuildPipeline.BuildPlayer(opsi);
                if (laporan.summary.result != BuildResult.Succeeded || !File.Exists(apkSementara))
                    throw new BuildFailedException("Build berakhir dengan status " + laporan.summary.result +
                        ". Lihat Console untuk pesan dari Unity, Android SDK, atau Gradle.");

                if (File.Exists(pathApk))
                    File.Replace(apkSementara, pathApk, null);
                else
                    File.Move(apkSementara, pathApk);

                Debug.Log("APK selesai dibuat di " + pathApk);
                if (!Application.isBatchMode)
                    EditorUtility.RevealInFinder(pathApk);
            }
            finally
            {
                Directory.Delete(folderSementara, true);
            }
        }

        private static void AturAndroid()
        {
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
            EditorUserBuildSettings.buildAppBundle = false;
        }

        private static void LaporkanKegagalan(Exception error)
        {
            Debug.LogException(error);
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("APK belum terbentuk", error.Message, "Tutup");
        }
    }
}
