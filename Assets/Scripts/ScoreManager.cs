using UnityEngine;

/// <summary>
/// Tracks score based on distance survived. Score increases continuously while playing.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Coins { get; private set; } // Coins collected in this run

    public System.Action<int> OnScoreChanged;
    public System.Action<int> OnCoinsChanged;

    private float distanceAccumulator = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (SaveManager.Instance != null)
        {
            HighScore = SaveManager.Instance.CurrentData.HighScore;
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        // Score = distance traveled (approximated by speed × time)
        distanceAccumulator += GameManager.Instance.gameSpeed * Time.deltaTime;

        int newScore = Mathf.FloorToInt(distanceAccumulator);
        if (newScore != Score)
        {
            Score = newScore;
            OnScoreChanged?.Invoke(Score);
        }
    }

    public void ResetScore()
    {
        Score = 0;
        Coins = 0;
        distanceAccumulator = 0f;
        OnScoreChanged?.Invoke(Score);
        OnCoinsChanged?.Invoke(Coins);
    }

    public void SaveHighScore()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.UpdateHighScore(Score);
            SaveManager.Instance.AddCoins(Coins);
        }
    }
    
    public void AddCoin()
    {
        Coins++;
        OnCoinsChanged?.Invoke(Coins);
    }
}
