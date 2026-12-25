using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Налаштування імпорту піксельних спрайтів і відкриття ігрової сцени при першому запуску.</summary>
public class ProjectSetup : AssetPostprocessor
{
    private const string MainScene = "Assets/Scenes/Main.unity";

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Sprites/")) return;
        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }

    [InitializeOnLoadMethod]
    private static void OpenSceneOnFirstLoad()
    {
        EditorApplication.delayCall += () =>
        {
            if (SessionState.GetBool("CorruptedRun.Opened", false)) return;
            SessionState.SetBool("CorruptedRun.Opened", true);
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path)) OpenMainScene();
        };
    }

    [MenuItem("Corrupted Run/Відкрити ігрову сцену")]
    private static void OpenMainScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScene) != null) EditorSceneManager.OpenScene(MainScene);
    }

    [MenuItem("Corrupted Run/Скинути рекорди")]
    private static void ResetRecords()
    {
        for (int i = 0; i < 5; i++) PlayerPrefs.DeleteKey("CorruptedRun.Record." + i);
        PlayerPrefs.Save();
        Debug.Log("Рекорди скинуто.");
    }
}
