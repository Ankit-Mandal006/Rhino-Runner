using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotationSpeed = 120f;
    public GameObject coinSparklePrefab;
    private bool isCollected = false;
    private Collider coinCollider;

    private void Awake()
    {
        coinCollider = GetComponent<Collider>();
    }

    private void OnEnable()
    {
        isCollected = false;
        if (coinCollider != null) coinCollider.enabled = true;
        foreach(Transform child in transform)
            child.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!isCollected)
        {
            // Spin around the global Y axis so it looks like a floating coin
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;
            Collect();
            Destroy(this.gameObject);
        }
    }

    private void Collect()
    {
        // Add Score and Coin
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddCoin();

        // Play SFX
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCoin();

        // Spawn sparkle particle (Resized to 0.005x)
        if (coinSparklePrefab != null)
        {
            GameObject fx = Instantiate(coinSparklePrefab, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }

        // Disable collider and hide mesh so it is effectively "destroyed" for this run
        if (coinCollider != null) coinCollider.enabled = false;
        foreach(Transform child in transform)
            child.gameObject.SetActive(false);
    }
}
