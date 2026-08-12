using UnityEngine;

/// <summary>
/// Attached to every pooled environment object (ground tiles, obstacles, decorations).
/// Moves the object towards the player (negative Z) at the current game speed.
/// When it passes behind the player beyond recycleZ, it returns itself to the pool.
/// </summary>
public class EnvironmentMover : MonoBehaviour
{
    [HideInInspector] public ObjectPool ownerPool;
    [HideInInspector] public float recycleZ = -60f;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        GameManager.GameState state = GameManager.Instance.CurrentState;

        // Only move during playing
        if (state != GameManager.GameState.Playing)
            return;

        transform.Translate(0f, 0f, -GameManager.Instance.gameSpeed * Time.deltaTime, Space.World);

        // Recycle when past the camera
        if (transform.position.z < recycleZ)
        {
            ReturnToPool();
        }
    }

    public void ReturnToPool()
    {
        if (ownerPool != null)
        {
            ownerPool.Return(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
