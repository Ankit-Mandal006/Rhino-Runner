using UnityEngine;
using System.Collections.Generic;

public class Chunk : MonoBehaviour
{
    public float length = 50f;
    public Transform spawnPoint; // Where the next chunk should spawn relative to this one

    [HideInInspector]
    public EnvironmentMover mover;

    private void Awake()
    {
        mover = GetComponent<EnvironmentMover>();
    }

    private void OnEnable()
    {
        // Re-enable all coins when the chunk is spawned
        Coin[] coins = GetComponentsInChildren<Coin>(true);
        foreach (var coin in coins)
        {
            coin.gameObject.SetActive(true);
        }
    }
}
