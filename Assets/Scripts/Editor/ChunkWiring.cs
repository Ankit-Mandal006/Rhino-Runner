using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Wires chunk prefabs into the PoolManager component in SampleScene.
/// </summary>
public class ChunkWiring
{
    [MenuItem("Tools/Rhino Runner/Wire Chunks to PoolManager")]
    public static void WireChunks()
    {
        // Load the game scene
        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");

        PoolManager poolManager = Object.FindAnyObjectByType<PoolManager>();
        if (poolManager == null)
        {
            Debug.LogError("PoolManager not found in SampleScene!");
            return;
        }

        string chunksDir = "Assets/Prefabs/Chunks";

        // Start chunk
        poolManager.startChunkPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{chunksDir}/StartChunk.prefab");

        // Gameplay chunks
        poolManager.chunkPrefabs.Clear();
        for (int i = 1; i <= 10; i++)
        {
            string path = $"{chunksDir}/GameChunk_{i:00}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
                poolManager.chunkPrefabs.Add(prefab);
            else
                Debug.LogWarning($"Could not find chunk prefab: {path}");
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        Debug.Log($"Wired {poolManager.chunkPrefabs.Count} gameplay chunks + 1 start chunk into PoolManager.");
    }
}
