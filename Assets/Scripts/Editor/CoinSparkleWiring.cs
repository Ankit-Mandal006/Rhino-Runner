using UnityEngine;
using UnityEditor;

/// <summary>
/// Wires the Essential 2D Particle FX (Yellow Halo) into all Coin prefabs.
/// </summary>
public class CoinSparkleWiring
{
    [MenuItem("Tools/Rhino Runner/Wire Coin Sparkle")]
    public static void WireCoinSparkle()
    {
        string sparklePath = "Assets/Essential 2D Particle FX/Built-in Compatible/Halo Built-in/Yellow Halo Built-in.prefab";
        GameObject sparkle = AssetDatabase.LoadAssetAtPath<GameObject>(sparklePath);
        
        if (sparkle == null)
        {
            Debug.LogError("Essential 2D Particle FX 'Yellow Halo' not found! Make sure the asset is imported.");
            return;
        }

        string coinPath = "Assets/Prefabs/Coin.prefab";
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(coinPath);
        if (coinPrefab != null)
        {
            using (var editScope = new PrefabUtility.EditPrefabContentsScope(coinPath))
            {
                Coin coin = editScope.prefabContentsRoot.GetComponent<Coin>();
                if (coin != null)
                {
                    coin.coinSparklePrefab = sparkle;
                }
            }
        }

        AssetDatabase.SaveAssets();
        Debug.Log("CoinSparkle (Essential 2D) wired into Coin prefab.");
    }
}
