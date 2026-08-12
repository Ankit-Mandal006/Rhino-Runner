using UnityEngine;
using UnityEditor;

/// <summary>
/// Wires the Essential 2D Particle FX prefabs into the CollisionHandler and PlayerController.
/// </summary>
public class GameJuiceSetup
{
    [MenuItem("Tools/Rhino Runner/Setup Game Juice")]
    public static void SetupGameJuice()
    {
        string jumpDustPath = "Assets/Essential 2D Particle FX/Built-in Compatible/Dust Built-in/Yellow Dust Built-in.prefab";
        string hitImpactPath = "Assets/Essential 2D Particle FX/Built-in Compatible/Death Particle Built-in/Red Death Particle Built-in.prefab";

        GameObject jumpDustPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(jumpDustPath);
        GameObject hitImpactPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(hitImpactPath);

        if (jumpDustPrefab == null || hitImpactPrefab == null)
        {
            Debug.LogError("Could not find Essential 2D Particle FX prefabs! Make sure the asset is imported.");
            return;
        }

        var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");

        CollisionHandler collision = Object.FindAnyObjectByType<CollisionHandler>();
        if (collision != null)
        {
            collision.hitImpactPrefab = hitImpactPrefab;
        }

        PlayerController player = Object.FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            player.jumpDustPrefab = jumpDustPrefab;
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
        Debug.Log("Game Juice (Essential 2D Particles) wired into Scene.");
    }
}
