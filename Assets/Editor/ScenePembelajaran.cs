using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IpsKelasSembilan
{
    internal sealed class ScenePembelajaran : AssetPostprocessor
    {
        internal const string Lokasi = "Assets/Scenes/PerubahanSosial.unity";
        private const string SudahPeriksaBeranda = "MediaIPS.SudahPeriksaBeranda";

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
            string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
        {
            if (didDomainReload && !Application.isBatchMode && !SessionState.GetBool(SudahPeriksaBeranda, false))
                EditorApplication.delayCall += BukaSaatMulai;
        }

        private static void BukaSaatMulai()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            Scene aktif = SceneManager.GetActiveScene();
            if (!aktif.IsValid() || AssetDatabase.LoadAssetAtPath<SceneAsset>(Lokasi) == null)
                return;

            SessionState.SetBool(SudahPeriksaBeranda, true);
            if (SceneManager.sceneCount == 1 && string.IsNullOrEmpty(aktif.path) && !aktif.isDirty)
                EditorSceneManager.OpenScene(Lokasi);
        }

        [MenuItem("Media IPS/Jalankan Aplikasi", false, 10)]
        private static void Jalankan()
        {
            if (Buka())
                EditorApplication.EnterPlaymode();
        }

        [MenuItem("Media IPS/Buka Scene Pembelajaran", false, 11)]
        private static void BukaDariMenu() => Buka();

        [MenuItem("Media IPS/Jalankan Aplikasi", true)]
        [MenuItem("Media IPS/Buka Scene Pembelajaran", true)]
        private static bool BisaBuka() =>
            !EditorApplication.isPlayingOrWillChangePlaymode &&
            !EditorApplication.isCompiling &&
            !BuildPipeline.isBuildingPlayer &&
            !BuildAndroid.SedangMenungguTarget;

        private static bool Buka()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Lokasi) == null)
            {
                Debug.LogError("Scene pembelajaran tidak ditemukan di " + Lokasi);
                return false;
            }

            if (SceneManager.sceneCount == 1 && SceneManager.GetActiveScene().path == Lokasi)
                return true;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return false;

            EditorSceneManager.OpenScene(Lokasi, OpenSceneMode.Single);
            return true;
        }
    }
}
