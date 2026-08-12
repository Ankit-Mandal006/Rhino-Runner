using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Manages all in-game UI: score display, cutscene text, and game-over overlay.
/// All UI is created programmatically — no manual scene setup required.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Stone UI Sprites")]
    public Sprite panelSprite;
    public Sprite buttonSprite;

    // UI References (created at runtime)
    private Canvas mainCanvas;
    private Text scoreText;
    private Text coinsText;
    private Text cutsceneText;
    private GameObject gameOverPanel;
    private Text gameOverTitleText;
    private Text finalScoreText;
    private Text highScoreText;
    private Text totalCoinsText;
    private Button restartButton;
    private Button menuButton;

    private GameObject pausePanel;
    private Button pauseButton;

    // Fonts
    private Font uiFont;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        uiFont = Font.CreateDynamicFontFromOSFont("Arial", 24);
        CreateUI();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged += OnGameStateChanged;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScore;
            ScoreManager.Instance.OnCoinsChanged += UpdateCoins;
        }

        HideGameOver();
        HideCutsceneText();
        HideScore();
        HideCoins();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScore;
            ScoreManager.Instance.OnCoinsChanged -= UpdateCoins;
        }
    }

    private void OnGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Playing)
        {
            ShowScore();
            HideGameOver();
            HidePauseMenu();
            if (pauseButton != null) pauseButton.gameObject.SetActive(true);
        }
        else if (state == GameManager.GameState.Paused)
        {
            ShowPauseMenu();
            if (pauseButton != null) pauseButton.gameObject.SetActive(false);
        }
        else if (state == GameManager.GameState.GameOver)
        {
            ShowGameOver();
            HidePauseMenu();
            if (pauseButton != null) pauseButton.gameObject.SetActive(false);
        }
    }

    // ========================
    // UI CREATION
    // ========================

    private void CreateUI()
    {
        // --- Canvas ---
        GameObject canvasObj = new GameObject("GameCanvas");
        canvasObj.transform.SetParent(transform);
        mainCanvas = canvasObj.AddComponent<Canvas>();
        mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        mainCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Ensure EventSystem exists
        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // --- Score Text (top center) ---
        scoreText = CreateText(canvasObj.transform, "ScoreText", "SCORE: 0",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -40f), 36, TextAnchor.UpperCenter,
            new Color(1f, 1f, 1f, 0.9f));

        Shadow scoreShadow = scoreText.gameObject.AddComponent<Shadow>();
        scoreShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        scoreShadow.effectDistance = new Vector2(2f, -2f);

        // --- Coins Text (top right) ---
        coinsText = CreateText(canvasObj.transform, "CoinsText", "COINS: 0",
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-150f, -40f), 36, TextAnchor.UpperRight,
            new Color(1f, 0.8f, 0.2f, 0.9f));

        Shadow coinsShadow = coinsText.gameObject.AddComponent<Shadow>();
        coinsShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        coinsShadow.effectDistance = new Vector2(2f, -2f);

        // --- Cutscene Text (center, large) ---
        cutsceneText = CreateText(canvasObj.transform, "CutsceneText", "",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            Vector2.zero, 72, TextAnchor.MiddleCenter,
            new Color(1f, 0.9f, 0.5f, 1f));

        Outline cutsceneOutline = cutsceneText.gameObject.AddComponent<Outline>();
        cutsceneOutline.effectColor = new Color(0.5f, 0.2f, 0f, 0.8f);
        cutsceneOutline.effectDistance = new Vector2(3f, -3f);

        Shadow cutsceneShadow = cutsceneText.gameObject.AddComponent<Shadow>();
        cutsceneShadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        cutsceneShadow.effectDistance = new Vector2(4f, -4f);

        cutsceneText.gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(1200f, 200f);

        // --- Game Over Panel ---
        CreateGameOverPanel(canvasObj.transform);
        CreatePauseMenu(canvasObj.transform);
        CreatePauseButton(canvasObj.transform);
    }

    private void CreatePauseButton(Transform parent)
    {
        pauseButton = CreateButton(parent, "PauseButton", "| |",
            new Vector2(0.05f, 0.92f), new Vector2(100f, 100f),
            new Color(0.8f, 0.8f, 0.8f, 1f),
            Color.white);
        
        RectTransform rect = pauseButton.GetComponent<RectTransform>();
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(20f, -20f);
        
        pauseButton.onClick.AddListener(() => 
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (GameManager.Instance != null) GameManager.Instance.PauseGame();
        });
        
        pauseButton.gameObject.SetActive(false); // Hidden until playing
    }

    private void CreatePauseMenu(Transform parent)
    {
        pausePanel = new GameObject("PausePanel");
        pausePanel.transform.SetParent(parent, false);

        RectTransform panelRect = pausePanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelBg = pausePanel.AddComponent<Image>();
        if (panelSprite != null)
        {
            panelBg.sprite = panelSprite;
            panelBg.type = Image.Type.Sliced;
            panelBg.color = Color.white;
        }
        else
        {
            panelBg.color = new Color(0f, 0f, 0f, 0.85f);
        }

        // Title "PAUSED"
        Text pauseTitleText = CreateText(panelRect, "PauseTitle", "PAUSED",
            new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f),
            Vector2.zero, 84, TextAnchor.MiddleCenter,
            new Color(1f, 0.8f, 0.2f, 1f));

        Outline titleOutline = pauseTitleText.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0.3f, 0.1f, 0f, 0.8f);
        titleOutline.effectDistance = new Vector2(3f, -3f);

        pauseTitleText.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 120f);

        // Resume Button
        Button resumeBtn = CreateButton(panelRect, "ResumeButton", "RESUME",
            new Vector2(0.5f, 0.45f), new Vector2(400f, 90f),
            new Color(0.2f, 0.75f, 0.3f, 1f),
            Color.white);
        resumeBtn.onClick.AddListener(() => 
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (GameManager.Instance != null) GameManager.Instance.ResumeGame();
        });

        // Main Menu Button
        Button pMenuBtn = CreateButton(panelRect, "MenuButton", "MAIN MENU",
            new Vector2(0.5f, 0.30f), new Vector2(400f, 90f),
            new Color(0.85f, 0.35f, 0.25f, 1f),
            Color.white);
        pMenuBtn.onClick.AddListener(() => 
        {
            Time.timeScale = 1f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu();
        });
        
        pausePanel.SetActive(false);
    }
    
    private void ShowPauseMenu()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }
    
    private void HidePauseMenu()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void CreateGameOverPanel(Transform parent)
    {
        // Panel background
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(parent, false);

        RectTransform panelRect = gameOverPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelBg = gameOverPanel.AddComponent<Image>();
        if (panelSprite != null)
        {
            panelBg.sprite = panelSprite;
            panelBg.type = Image.Type.Sliced;
            panelBg.color = Color.white;
        }
        else
        {
            panelBg.color = new Color(0f, 0f, 0f, 0.85f);
        }

        // Title "GAME OVER"
        gameOverTitleText = CreateText(panelRect, "GameOverTitle", "GAME OVER",
            new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f),
            Vector2.zero, 84, TextAnchor.MiddleCenter,
            new Color(0.95f, 0.3f, 0.2f, 1f));

        Outline titleOutline = gameOverTitleText.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0.3f, 0f, 0f, 0.8f);
        titleOutline.effectDistance = new Vector2(3f, -3f);

        gameOverTitleText.GetComponent<RectTransform>().sizeDelta = new Vector2(800f, 120f);

        // Final score
        finalScoreText = CreateText(panelRect, "FinalScore", "SCORE: 0",
            new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f), new Vector2(0.5f, 0.54f),
            Vector2.zero, 52, TextAnchor.MiddleCenter,
            new Color(1f, 1f, 1f, 0.95f));

        finalScoreText.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 80f);

        // High score
        highScoreText = CreateText(panelRect, "HighScore", "HIGH SCORE: 0",
            new Vector2(0.5f, 0.46f), new Vector2(0.5f, 0.46f), new Vector2(0.5f, 0.46f),
            Vector2.zero, 34, TextAnchor.MiddleCenter,
            new Color(1f, 0.85f, 0.3f, 0.9f));

        highScoreText.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 60f);

        // Total Coins
        totalCoinsText = CreateText(panelRect, "TotalCoins", "TOTAL COINS: 0",
            new Vector2(0.5f, 0.40f), new Vector2(0.5f, 0.40f), new Vector2(0.5f, 0.40f),
            Vector2.zero, 30, TextAnchor.MiddleCenter,
            new Color(1f, 0.8f, 0.2f, 0.9f));

        totalCoinsText.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 60f);

        // Restart Button (Made bigger: 400x90)
        restartButton = CreateButton(panelRect, "RestartButton", "PLAY AGAIN",
            new Vector2(0.5f, 0.28f), new Vector2(400f, 90f),
            new Color(0.2f, 0.75f, 0.3f, 1f),
            new Color(1f, 1f, 1f, 1f));
        restartButton.onClick.AddListener(() => 
        {
            Time.timeScale = 1f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (GameManager.Instance != null) GameManager.Instance.RestartGame();
            else UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
        });

        // Main Menu Button (Made bigger: 400x90)
        menuButton = CreateButton(panelRect, "MenuButton", "MAIN MENU",
            new Vector2(0.5f, 0.16f), new Vector2(400f, 90f),
            new Color(0.85f, 0.35f, 0.25f, 1f),
            new Color(1f, 1f, 1f, 1f));
        menuButton.onClick.AddListener(() => 
        {
            Time.timeScale = 1f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu();
            else UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        });
    }

    // ========================
    // HELPER: CREATE TEXT
    // ========================

    private Text CreateText(Transform parent, string name, string content,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPosition, int fontSize, TextAnchor alignment, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(400f, 60f);

        Text text = textObj.AddComponent<Text>();
        text.text = content;
        text.font = uiFont;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false; // Prevents label text from blocking button clicks!

        return text;
    }

    // ========================
    // HELPER: CREATE BUTTON
    // ========================

    private Button CreateButton(Transform parent, string name, string label,
        Vector2 anchorPos, Vector2 size, Color bgColor, Color textColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorPos;
        rect.anchorMax = anchorPos;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.raycastTarget = true;
        if (buttonSprite != null)
        {
            btnImg.sprite = buttonSprite;
            btnImg.type = Image.Type.Sliced;
            btnImg.color = bgColor;
        }
        else
        {
            btnImg.color = bgColor;
        }

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.fadeDuration = 0.1f;
        btn.colors = colors;

        // Button label
        Text btnText = CreateText(btnObj.transform, "Label", label,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, 36, TextAnchor.MiddleCenter, textColor);
        RectTransform labelRect = btnText.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        return btn;
    }

    // ========================
    // PUBLIC API
    // ========================

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = "SCORE: " + score.ToString();
    }

    public void UpdateCoins(int coins)
    {
        if (coinsText != null)
            coinsText.text = "COINS: " + coins.ToString();
    }

    public void ShowScore()
    {
        if (scoreText != null)
            scoreText.gameObject.SetActive(true);
        if (coinsText != null)
            coinsText.gameObject.SetActive(true);
    }

    public void HideScore()
    {
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
    }
    
    public void HideCoins()
    {
        if (coinsText != null)
            coinsText.gameObject.SetActive(false);
    }

    public IEnumerator ShowCutsceneTextAnimated(string text, float fadeDuration)
    {
        if (cutsceneText == null) yield break;

        cutsceneText.text = text;
        cutsceneText.gameObject.SetActive(true);

        RectTransform rect = cutsceneText.GetComponent<RectTransform>();
        Color c = cutsceneText.color;

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            float scale = 1f + Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * 0.3f;
            scale = Mathf.Max(scale, 0.5f + t * 0.5f);
            rect.localScale = Vector3.one * scale;

            c.a = Mathf.Clamp01(t * 2f);
            cutsceneText.color = c;

            yield return null;
        }

        rect.localScale = Vector3.one;
        c.a = 1f;
        cutsceneText.color = c;
    }

    public void HideCutsceneText()
    {
        if (cutsceneText != null)
            cutsceneText.gameObject.SetActive(false);
    }

    public IEnumerator HideCutsceneTextAnimated(float fadeDuration)
    {
        if (cutsceneText == null) yield break;

        Color c = cutsceneText.color;
        RectTransform rect = cutsceneText.GetComponent<RectTransform>();
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            c.a = 1f - t;
            cutsceneText.color = c;

            rect.localScale = Vector3.one * (1f + t * 0.2f);

            yield return null;
        }

        cutsceneText.gameObject.SetActive(false);
        rect.localScale = Vector3.one;
    }

    private void ShowGameOver()
    {
        if (gameOverPanel == null) return;

        int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
        int highScore = ScoreManager.Instance != null ? ScoreManager.Instance.HighScore : 0;
        int totalCoins = SaveManager.Instance != null ? SaveManager.Instance.CurrentData.TotalCoins : 0;

        finalScoreText.text = "SCORE: " + score.ToString();
        highScoreText.text = "HIGH SCORE: " + Mathf.Max(score, highScore).ToString();
        
        if (totalCoinsText != null)
            totalCoinsText.text = "TOTAL COINS: " + totalCoins.ToString();

        gameOverPanel.SetActive(true);
        StartCoroutine(AnimateGameOverIn());
    }

    private void HideGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    private IEnumerator AnimateGameOverIn()
    {
        CanvasGroup group = gameOverPanel.GetComponent<CanvasGroup>();
        if (group == null)
            group = gameOverPanel.AddComponent<CanvasGroup>();

        group.alpha = 0f;
        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            group.alpha = t;
            yield return null;
        }

        group.alpha = 1f;
    }
}
