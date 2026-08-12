using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// Editor tool to generate Chunk prefabs for the endless runner game.
/// Uses "Idyllic Fantasy Nature" assets for obstacles and decorations with GPU instancing enabled.
/// </summary>
public class ChunkGenerator
{
    private static readonly string PrefabDir = "Assets/Prefabs/Chunks";
    private static readonly string MatDir = "Assets/Materials";

    // Lane X positions
    private static readonly float[] Lanes = { -3f, 0f, 3f };

    // Obstacle prefabs
    private static readonly string[] LargeObstaclePaths = {
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Big_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Big_02.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Medium_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Cliff_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Fir_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Fir_02.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/BlossomTree_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/BroadleafTree_01_Green.prefab",
    };

    private static readonly string[] LowBarrierPaths = {
        "Assets/Idyllic Fantasy Nature/Prefabs/Bush_01_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Bush_02_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Small_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Medium_03.prefab"
    };

    private static readonly string[] TreePaths = {
        "Assets/Idyllic Fantasy Nature/Prefabs/Fir_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Fir_02.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/BlossomTree_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/BroadleafTree_01_Green.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/BroadleafTree_02_Red.prefab",
    };

    private static readonly string[] FloorDecorPaths = {
        "Assets/Idyllic Fantasy Nature/Prefabs/FlowerMeadow_Orange.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/FlowerMeadow_Red.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/FlowerMeadow_Purple.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Flower_Yellow.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Flower_Pink.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Bush_01_01.prefab",
        "Assets/Idyllic Fantasy Nature/Prefabs/Rock_Small_02.prefab",
    };

    private static Material groundMat;
    private static Material coinMat;

    [MenuItem("Tools/Rhino Runner/Generate Chunks")]
    public static void GenerateAllChunks()
    {
        if (!Directory.Exists(PrefabDir)) Directory.CreateDirectory(PrefabDir);
        if (!Directory.Exists(MatDir)) Directory.CreateDirectory(MatDir);

        CreateMaterials();
        CreateCoinPrefab();
        EnableFoliageGPUInstancing();

        CreateChunk_Start("StartChunk");

        CreateChunk_SingleLaneBlock("GameChunk_01");
        CreateChunk_DoubleLaneBlock("GameChunk_02");
        CreateChunk_ZigZagCoins("GameChunk_03");
        CreateChunk_CoinArcCenter("GameChunk_04");
        CreateChunk_LowBarrierJump("GameChunk_05");
        CreateChunk_AlternateLanes("GameChunk_06");
        CreateChunk_CoinMaze("GameChunk_07");
        CreateChunk_TripleThreat("GameChunk_08");
        CreateChunk_SideCoins("GameChunk_09");
        CreateChunk_GauntletMixed("GameChunk_10");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("✅ 11 Chunk prefabs generated in Assets/Prefabs/Chunks/ with GPU Instanced Grass!");
    }

    private static void CreateMaterials()
    {
        groundMat = GetOrCreateMat("GrassGround", new Color(0.35f, 0.55f, 0.25f));
        coinMat = GetOrCreateMat("CoinGold", new Color(1f, 0.82f, 0.1f));
    }

    private static Material GetOrCreateMat(string name, Color color)
    {
        string path = $"{MatDir}/{name}.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard")) { color = color };
            mat.SetFloat("_Metallic", 0.05f);
            mat.SetFloat("_Glossiness", 0.1f);
            mat.enableInstancing = true; // Enable GPU instancing for high performance
            AssetDatabase.CreateAsset(mat, path);
        }
        else
        {
            mat.enableInstancing = true;
        }
        return mat;
    }

    private static void EnableFoliageGPUInstancing()
    {
        // Enable GPU instancing on all materials in Idyllic Fantasy Nature folder for massive performance boost
        string[] guids = AssetDatabase.FindAssets("t:Material", new[] { "Assets/Idyllic Fantasy Nature" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null && !m.enableInstancing)
            {
                m.enableInstancing = true;
                EditorUtility.SetDirty(m);
            }
        }
    }

    private static GameObject coinPrefab;
    private static void CreateCoinPrefab()
    {
        string path = "Assets/Prefabs/Coin.prefab";
        coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (coinPrefab != null) return;

        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.transform.localScale = new Vector3(0.8f, 0.08f, 0.8f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f); 
        coin.GetComponent<Renderer>().sharedMaterial = coinMat;
        coin.GetComponent<CapsuleCollider>().isTrigger = true;
        coin.AddComponent<Coin>();

        coinPrefab = PrefabUtility.SaveAsPrefabAsset(coin, path);
        Object.DestroyImmediate(coin);
    }

    private static GameObject BeginChunk(string name, float length = 50f)
    {
        GameObject root = new GameObject(name);
        Chunk c = root.AddComponent<Chunk>();
        c.length = length;

        EnvironmentMover mover = root.AddComponent<EnvironmentMover>();
        mover.recycleZ = -65f;

        // Ground (Grass platform with GPU instancing)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(root.transform);
        ground.transform.localScale = new Vector3(26f, 0.5f, length);
        ground.transform.localPosition = new Vector3(0f, -0.25f, length * 0.5f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;
        Object.DestroyImmediate(ground.GetComponent<Collider>());

        ScatterGroundFoliage(root, length);

        GameObject sp = new GameObject("SpawnPoint");
        sp.transform.SetParent(root.transform);
        sp.transform.localPosition = new Vector3(0f, 0f, length);
        c.spawnPoint = sp.transform;

        return root;
    }

    private static void SaveChunk(GameObject root, string name)
    {
        AddSideDecorations(root);

        string path = $"{PrefabDir}/{name}.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
    }

    private static void ScatterGroundFoliage(GameObject parent, float length)
    {
        int numFoliage = Mathf.FloorToInt(length * 0.45f);
        for (int i = 0; i < numFoliage; i++)
        {
            string prefabPath = FloorDecorPaths[Random.Range(0, FloorDecorPaths.Length)];
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) continue;

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent.transform);

            float x = Random.Range(-12f, 12f);
            if (Mathf.Abs(x) < 4.5f)
            {
                if (Random.value > 0.15f) x = (Random.value > 0.5f ? 1 : -1) * Random.Range(4.5f, 12f);
            }

            float z = Random.Range(1f, length - 1f);
            inst.transform.localPosition = new Vector3(x, 0f, z);
            inst.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float scale = Random.Range(0.6f, 1.2f);
            inst.transform.localScale = new Vector3(scale, scale, scale);
        }
    }

    private static void AddLargeObstacle(GameObject parent, int lane, float z)
    {
        string path = LargeObstaclePaths[Random.Range(0, LargeObstaclePaths.Length)];
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return;

        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.transform.SetParent(parent.transform);
        inst.transform.localPosition = new Vector3(Lanes[lane], 0f, z);
        inst.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        
        BoxCollider col = inst.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(2.5f, 4f, 2.5f);
        col.center = new Vector3(0, 2f, 0);
        inst.tag = "Obstacle";
    }

    private static void AddLowBarrier(GameObject parent, float z)
    {
        for (int i = 0; i < 3; i++)
        {
            string path = LowBarrierPaths[Random.Range(0, LowBarrierPaths.Length)];
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.SetParent(parent.transform);
            inst.transform.localPosition = new Vector3(Lanes[i], 0f, z);
            inst.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            BoxCollider col = inst.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.8f, 1.2f, 1.5f);
            col.center = new Vector3(0, 0.6f, 0);
            inst.tag = "Obstacle";
        }
    }

    private static void AddCoin(GameObject parent, float x, float y, float z)
    {
        if (coinPrefab == null) return;
        GameObject c = (GameObject)PrefabUtility.InstantiatePrefab(coinPrefab);
        c.transform.SetParent(parent.transform);
        c.transform.localPosition = new Vector3(x, y, z);
        c.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private static void AddCoinLine(GameObject parent, int lane, float zStart, int count, float spacing = 2.5f, float y = 1f)
    {
        for (int i = 0; i < count; i++)
            AddCoin(parent, Lanes[lane], y, zStart + i * spacing);
    }

    private static void AddCoinArc(GameObject parent, int lane, float zStart, int count, float arcHeight = 3.5f)
    {
        for (int i = 0; i < count; i++)
        {
            float t = i / (float)(count - 1);
            float y = 1f + Mathf.Sin(t * Mathf.PI) * arcHeight;
            AddCoin(parent, Lanes[lane], y, zStart + i * 2.5f);
        }
    }

    private static void AddSideDecorations(GameObject parent)
    {
        Chunk c = parent.GetComponent<Chunk>();
        float len = c != null ? c.length : 50f;

        PlaceDecor(parent, -1, Random.Range(2f, len - 4f));
        PlaceDecor(parent, -1, Random.Range(2f, len - 4f));
        PlaceDecor(parent, -1, Random.Range(2f, len - 4f));

        PlaceDecor(parent, 1, Random.Range(2f, len - 4f));
        PlaceDecor(parent, 1, Random.Range(2f, len - 4f));
        PlaceDecor(parent, 1, Random.Range(2f, len - 4f));
    }

    private static void PlaceDecor(GameObject parent, int side, float z)
    {
        string[] pool = Random.value > 0.4f ? TreePaths : LargeObstaclePaths;
        SpawnPrefab(parent, pool[Random.Range(0, pool.Length)], side, z, Random.Range(7f, 13f));
    }

    private static void SpawnPrefab(GameObject parent, string assetPath, int side, float z, float xDist)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null) return;

        GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        inst.transform.SetParent(parent.transform);
        inst.transform.localPosition = new Vector3(side * xDist, 0f, z);
        inst.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        float s = Random.Range(0.85f, 1.4f);
        inst.transform.localScale = new Vector3(s, s, s);
    }

    private static void CreateChunk_Start(string name)
    {
        GameObject root = BeginChunk(name, 30f);
        AddCoinLine(root, 1, 8f, 4, 3.5f);
        SaveChunk(root, name);
    }

    private static void CreateChunk_SingleLaneBlock(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 0, 18f);
        AddLargeObstacle(root, 2, 35f);
        AddCoinLine(root, 1, 8f, 5);
        AddCoinLine(root, 1, 22f, 4);
        SaveChunk(root, name);
    }

    private static void CreateChunk_DoubleLaneBlock(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 0, 20f);
        AddLargeObstacle(root, 1, 20f);
        AddCoinLine(root, 2, 15f, 4);
        AddLargeObstacle(root, 1, 38f);
        AddLargeObstacle(root, 2, 38f);
        AddCoinLine(root, 0, 33f, 4);
        SaveChunk(root, name);
    }

    private static void CreateChunk_ZigZagCoins(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 0, 15f);
        AddCoinLine(root, 2, 10f, 3);
        AddLargeObstacle(root, 2, 28f);
        AddCoinLine(root, 0, 23f, 3);
        AddLargeObstacle(root, 1, 42f);
        AddCoinLine(root, 0, 37f, 3);
        SaveChunk(root, name);
    }

    private static void CreateChunk_CoinArcCenter(string name)
    {
        GameObject root = BeginChunk(name);
        AddLowBarrier(root, 22f);
        AddCoinArc(root, 1, 16f, 7, 3.5f);
        AddLargeObstacle(root, 0, 10f);
        AddLargeObstacle(root, 2, 10f);
        AddCoinLine(root, 1, 30f, 4);
        SaveChunk(root, name);
    }

    private static void CreateChunk_LowBarrierJump(string name)
    {
        GameObject root = BeginChunk(name);
        AddLowBarrier(root, 12f);
        AddLowBarrier(root, 28f);
        AddLowBarrier(root, 42f);
        AddCoinLine(root, 1, 6f, 3);
        AddCoinLine(root, 0, 20f, 3, 2.5f, 2.5f);
        AddCoinLine(root, 2, 35f, 3, 2.5f, 2.5f);
        SaveChunk(root, name);
    }

    private static void CreateChunk_AlternateLanes(string name)
    {
        GameObject root = BeginChunk(name);
        for (int i = 0; i < 3; i++)
        {
            float z = 12f + i * 14f;
            int blockedLane = i % 2 == 0 ? 0 : 2;
            AddLargeObstacle(root, blockedLane, z);
            int safeLane = blockedLane == 0 ? 2 : 0;
            AddCoinLine(root, safeLane, z - 4f, 3, 2f);
        }
        SaveChunk(root, name);
    }

    private static void CreateChunk_CoinMaze(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 0, 15f);
        AddLargeObstacle(root, 2, 15f);
        AddCoinLine(root, 1, 9f, 6, 2f);
        AddCoinArc(root, 1, 24f, 5, 3f);
        AddLargeObstacle(root, 1, 35f);
        AddCoinLine(root, 0, 30f, 3);
        AddCoinLine(root, 2, 30f, 3);
        SaveChunk(root, name);
    }

    private static void CreateChunk_TripleThreat(string name)
    {
        GameObject root = BeginChunk(name);
        int[][] patterns = {
            new int[]{ 0, 1 },
            new int[]{ 1, 2 },
            new int[]{ 0, 2 },
        };
        float[] zPos = { 12f, 26f, 40f };
        for (int i = 0; i < 3; i++)
        {
            AddLargeObstacle(root, patterns[i][0], zPos[i]);
            AddLargeObstacle(root, patterns[i][1], zPos[i]);
            int safe = 3 - patterns[i][0] - patterns[i][1];
            safe = Mathf.Clamp(safe, 0, 2);
            AddCoinLine(root, safe, zPos[i] - 5f, 3, 2f);
        }
        SaveChunk(root, name);
    }

    private static void CreateChunk_SideCoins(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 1, 18f);
        AddCoinLine(root, 0, 13f, 4, 2.5f, 1.5f);
        AddCoinLine(root, 2, 13f, 4, 2.5f, 1.5f);
        AddLargeObstacle(root, 1, 35f);
        AddCoinLine(root, 0, 30f, 3);
        AddCoinLine(root, 2, 30f, 3);
        SaveChunk(root, name);
    }

    private static void CreateChunk_GauntletMixed(string name)
    {
        GameObject root = BeginChunk(name);
        AddLargeObstacle(root, 0, 10f);
        AddLargeObstacle(root, 2, 10f);
        AddCoinLine(root, 1, 5f, 3);
        AddLowBarrier(root, 22f);
        AddCoinArc(root, 0, 18f, 4, 3f);
        AddLargeObstacle(root, 1, 33f);
        AddLargeObstacle(root, 0, 33f);
        AddCoinLine(root, 2, 28f, 4);
        AddLowBarrier(root, 44f);
        AddCoinLine(root, 1, 39f, 3, 2.5f, 2.5f);
        SaveChunk(root, name);
    }
}
