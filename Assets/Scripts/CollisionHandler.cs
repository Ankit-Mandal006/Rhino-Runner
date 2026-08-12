using UnityEngine;
using System.Collections;

/// <summary>
/// Handles collision detection on the Rhino player.
/// When the Rhino hits an obstacle, triggers the death sequence:
/// Get_Hit animation → slow environment → Dead animation → camera shake → Game Over.
/// </summary>
public class CollisionHandler : MonoBehaviour
{
    [Header("Game Juice")]
    public GameObject hitImpactPrefab;

    private Animator animator;
    private PlayerController playerController;
    private bool isDead = false;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        if (other.CompareTag("Obstacle"))
        {
            isDead = true;
            StartCoroutine(DeathSequence());
        }
    }

    private IEnumerator DeathSequence()
    {
        // Disable player input
        if (playerController != null)
            playerController.SetInputEnabled(false);

        // Play Get_Hit animation
        if (animator != null)
            animator.SetTrigger("GetHit");

        // Rapidly slow down the environment
        float slowDownDuration = 0.5f;
        float elapsed = 0f;
        float startSpeed = GameManager.Instance.gameSpeed;

        while (elapsed < slowDownDuration)
        {
            elapsed += Time.deltaTime;
            GameManager.Instance.gameSpeed = Mathf.Lerp(startSpeed, 0f, elapsed / slowDownDuration);
            yield return null;
        }
        GameManager.Instance.gameSpeed = 0f;

        // Short pause to let hit animation play
        yield return new WaitForSeconds(0.3f);

        // Trigger dramatic death animation
        if (animator != null)
            animator.SetTrigger("Die");

        // Play Hit SFX
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayHit();

        // Camera shake
        if (CameraController.Instance != null)
            CameraController.Instance.ShakeCamera();

        // Spawn hit particle (Resized to 0.005x)
        if (hitImpactPrefab != null)
        {
            GameObject fx = Instantiate(hitImpactPrefab, transform.position + Vector3.up * 1.2f, Quaternion.identity);
            Destroy(fx, 3f);
        }

        // Wait for death animation to play out
        yield return new WaitForSeconds(2.2f);

        // Save high score
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.SaveHighScore();

        // Trigger game over state
        GameManager.Instance.SetState(GameManager.GameState.GameOver);
    }

    public void ResetDeath()
    {
        isDead = false;
    }
}
