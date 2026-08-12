using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

public class ParticleAssigner
{
    [MenuItem("Tools/Rhino Runner/Assign Particle FX")]
    public static void AssignParticles()
    {
        // 1. Update Coin Prefab
        string coinPath = "Assets/Prefabs/Coin.prefab";
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(coinPath);
        if (coinPrefab != null)
        {
            Coin coinScript = coinPrefab.GetComponent<Coin>();
            if (coinScript != null)
            {
                coinScript.coinSparklePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Essential 2D Particle FX/URP Compatible/Halo URP/Yellow Halo URP.prefab");
                EditorUtility.SetDirty(coinPrefab);
                Debug.Log("Assigned particle to Coin prefab.");
            }
        }
        
        // 2. Update RhinoPlayer in SampleScene
        Scene activeScene = SceneManager.GetActiveScene();
        if (activeScene.name != "SampleScene")
        {
            EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        }
        
        GameObject rhino = GameObject.Find("RhinoPlayer");
        if (rhino != null)
        {
            PlayerController pc = rhino.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.jumpDustPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Essential 2D Particle FX/URP Compatible/Dust URP/Yellow Dust URP.prefab");
                pc.runningDustPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Essential 2D Particle FX/URP Compatible/Dash URP/Yellow Dash URP.prefab");
                EditorUtility.SetDirty(pc);
                Debug.Log("Assigned particles to PlayerController in scene.");
            }
            
            CollisionHandler ch = rhino.GetComponent<CollisionHandler>();
            if (ch != null)
            {
                ch.hitImpactPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Essential 2D Particle FX/URP Compatible/Explosion URP 1/Yellow Explosion URP 1.prefab");
                EditorUtility.SetDirty(ch);
                Debug.Log("Assigned particle to CollisionHandler in scene.");
            }
            
            EditorSceneManager.SaveOpenScenes();
        }
        else
        {
            Debug.LogWarning("RhinoPlayer not found in scene.");
        }
        
        AssetDatabase.SaveAssets();
        Debug.Log("Particle assignment complete.");
    }
}
