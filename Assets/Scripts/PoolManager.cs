using UnityEngine;
using System.Collections.Generic;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    [Header("Chunk Prefabs")]
    public GameObject startChunkPrefab;
    public List<GameObject> chunkPrefabs = new List<GameObject>();

    [Header("Spawning")]
    public int initialChunks = 5;
    
    private List<ObjectPool> chunkPools = new List<ObjectPool>();
    private ObjectPool startChunkPool;

    private List<GameObject> activeChunks = new List<GameObject>();
    private Transform furthestChunk;

    private bool isSpawning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        SetupDesertSkybox();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;

        InitializePools();
        PrePlaceChunks();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
    }

    private void InitializePools()
    {
        Transform poolParent = new GameObject("_PooledChunks").transform;
        poolParent.SetParent(transform);

        if (startChunkPrefab != null)
            startChunkPool = new ObjectPool(startChunkPrefab, 2, poolParent);

        foreach (var prefab in chunkPrefabs)
        {
            if (prefab != null)
            {
                chunkPools.Add(new ObjectPool(prefab, 3, poolParent));
            }
        }
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Playing)
        {
            isSpawning = true;
        }
        else if (state == GameManager.GameState.GameOver)
        {
            isSpawning = false;
        }
    }

    private void Update()
    {
        if (!isSpawning) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        ManageChunks();
    }

    private void PrePlaceChunks()
    {
        activeChunks.Clear();
        furthestChunk = null;

        // Spawn 2 Start chunks (empty)
        SpawnChunk(startChunkPool);
        SpawnChunk(startChunkPool);

        // Spawn rest as random chunks
        for (int i = 0; i < initialChunks - 2; i++)
        {
            SpawnRandomChunk();
        }
    }

    private void SpawnChunk(ObjectPool pool)
    {
        Vector3 spawnPos = Vector3.zero;
        if (furthestChunk != null)
        {
            Chunk prevChunk = furthestChunk.GetComponent<Chunk>();
            if (prevChunk != null && prevChunk.spawnPoint != null)
            {
                spawnPos = prevChunk.spawnPoint.position;
            }
            else
            {
                spawnPos = furthestChunk.position + new Vector3(0, 0, 50f);
            }
        }

        GameObject newChunk = pool.Get(spawnPos, Quaternion.identity);
        activeChunks.Add(newChunk);
        furthestChunk = newChunk.transform;

        EnvironmentMover mover = newChunk.GetComponent<EnvironmentMover>();
        if (mover != null) mover.ownerPool = pool;
    }

    private void SpawnRandomChunk()
    {
        if (chunkPools.Count == 0) return;
        
        int index = Random.Range(0, chunkPools.Count);
        SpawnChunk(chunkPools[index]);
    }

    private void ManageChunks()
    {
        // Clean up recycled chunks
        for (int i = activeChunks.Count - 1; i >= 0; i--)
        {
            if (activeChunks[i] == null || !activeChunks[i].activeInHierarchy)
            {
                activeChunks.RemoveAt(i);
            }
        }

        // Always keep 'initialChunks' number of chunks ahead
        while (activeChunks.Count < initialChunks)
        {
            SpawnRandomChunk();
        }
        
        // Update furthest chunk reference just in case
        if (activeChunks.Count > 0)
        {
            furthestChunk = activeChunks[activeChunks.Count - 1].transform;
        }
    }

    private void SetupDesertSkybox()
    {
        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material skyMat = new Material(skyShader);
            skyMat.SetColor("_SkyTint", new Color(0.55f, 0.75f, 0.95f));
            skyMat.SetColor("_GroundColor", new Color(0.85f, 0.75f, 0.55f));
            skyMat.SetFloat("_Exposure", 1.2f);
            skyMat.SetFloat("_AtmosphereThickness", 1.3f);
            skyMat.SetFloat("_SunSize", 0.06f);
            RenderSettings.skybox = skyMat;
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.9f, 0.85f, 0.7f);
        RenderSettings.ambientEquatorColor = new Color(0.8f, 0.7f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.6f, 0.5f, 0.35f);

        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.85f, 0.78f, 0.60f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 80f;
        RenderSettings.fogEndDistance = 250f;
    }
}
