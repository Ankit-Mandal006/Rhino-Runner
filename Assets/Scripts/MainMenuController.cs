using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("Stone UI Sprites")]
    public Sprite buttonSprite;

    private Canvas menuCanvas;
    private Text titleText;
    private Text totalCoinsText;
    private Button playButton;
    private Button quitButton;
    private RectTransform titleRect;
    private RectTransform playBtnRect;
    private Image playBtnImage;

    // Cutscene Text
    private GameObject cutsceneTextObj;
    private Text cutsceneText;
    private CanvasGroup cutsceneTextGroup;

    private float titlePulseTime = 0f;
    private float playButtonPulseTime = 0f;
    private Color playBtnBaseColor;
    private GameObject[] sandParticles;

    private void Start()
    {
        CreateMenu();
        SpawnSandParticles();
        StartCoroutine(AnimateMenuEntry());

        // Play BGM
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMainMenuBGM();
        }
    }

    private void Update()
    {
        AnimateTitle();
        AnimatePlayButton();
        AnimateParticles();
    }

    private void CreateMenu()
    {
        // --- Canvas ---
        GameObject canvasObj = new GameObject("MenuCanvas");
        canvasObj.transform.SetParent(transform);
        menuCanvas = canvasObj.AddComponent<Canvas>();
        menuCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        menuCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // EventSystem
        if (FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            esObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // --- Title: "RHINO RUNNER" ---
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(canvasObj.transform, false);
        titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.78f);
        titleRect.anchorMax = new Vector2(0.5f, 0.78f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(1000f, 150f);

        titleText = titleObj.AddComponent<Text>();
        titleText.text = "RHINO RUNNER";
        titleText.font = Font.CreateDynamicFontFromOSFont("Arial", 90);
        titleText.fontSize = 90;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = new Color(1f, 0.92f, 0.6f, 1f);
        titleText.fontStyle = FontStyle.Bold;
        titleText.raycastTarget = false;

        Outline titleOutline = titleObj.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        titleOutline.effectDistance = new Vector2(4f, -4f);

        // --- PLAY Button (Bigger: 420x100) ---
        playButton = CreateMenuButton(canvasObj.transform, "PlayButton", "P L A Y",
            new Vector2(0.5f, 0.40f), new Vector2(420f, 100f),
            new Color(0.9f, 0.7f, 0.2f, 1f), 46);
        playBtnRect = playButton.GetComponent<RectTransform>();
        playBtnImage = playButton.GetComponent<Image>();
        playBtnBaseColor = playBtnImage.color;
        playButton.onClick.AddListener(OnPlayClicked);

        // --- QUIT Button (Bigger: 320x80) ---
        quitButton = CreateMenuButton(canvasObj.transform, "QuitButton", "Q U I T",
            new Vector2(0.5f, 0.25f), new Vector2(320f, 80f),
            new Color(0.6f, 0.6f, 0.6f, 1f), 32);
        quitButton.onClick.AddListener(OnQuitClicked);

        // --- TOTAL COINS Text (Top Right) ---
        GameObject coinsObj = new GameObject("TotalCoins");
        coinsObj.transform.SetParent(canvasObj.transform, false);
        RectTransform coinsRect = coinsObj.AddComponent<RectTransform>();
        coinsRect.anchorMin = new Vector2(1f, 1f);
        coinsRect.anchorMax = new Vector2(1f, 1f);
        coinsRect.pivot = new Vector2(1f, 1f);
        coinsRect.anchoredPosition = new Vector2(-50f, -50f);
        coinsRect.sizeDelta = new Vector2(400f, 60f);

        totalCoinsText = coinsObj.AddComponent<Text>();
        int totalCoins = SaveManager.Instance != null ? SaveManager.Instance.CurrentData.TotalCoins : 0;
        totalCoinsText.text = "TOTAL COINS: " + totalCoins.ToString();
        totalCoinsText.font = Font.CreateDynamicFontFromOSFont("Arial", 40);
        totalCoinsText.fontSize = 40;
        totalCoinsText.alignment = TextAnchor.MiddleRight;
        totalCoinsText.color = new Color(1f, 0.8f, 0.2f, 1f);
        totalCoinsText.fontStyle = FontStyle.Bold;
        
        Shadow coinsShadow = coinsObj.AddComponent<Shadow>();
        coinsShadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
        coinsShadow.effectDistance = new Vector2(2f, -2f);

        // --- Cutscene Text (Hidden by default) ---
        cutsceneTextObj = new GameObject("CutsceneText");
        cutsceneTextObj.transform.SetParent(canvasObj.transform, false);
        RectTransform ctRect = cutsceneTextObj.AddComponent<RectTransform>();
        ctRect.anchorMin = new Vector2(0f, 0f);
        ctRect.anchorMax = new Vector2(1f, 1f);
        ctRect.offsetMin = Vector2.zero;
        ctRect.offsetMax = Vector2.zero;

        cutsceneText = cutsceneTextObj.AddComponent<Text>();
        cutsceneText.font = Font.CreateDynamicFontFromOSFont("Arial", 80);
        cutsceneText.fontSize = 100;
        cutsceneText.alignment = TextAnchor.MiddleCenter;
        cutsceneText.color = new Color(1f, 0.9f, 0.5f, 1f);
        cutsceneText.fontStyle = FontStyle.Bold;
        cutsceneText.raycastTarget = false;
        
        Outline ctOutline = cutsceneTextObj.AddComponent<Outline>();
        ctOutline.effectColor = Color.black;
        ctOutline.effectDistance = new Vector2(5f, -5f);

        cutsceneTextGroup = cutsceneTextObj.AddComponent<CanvasGroup>();
        cutsceneTextGroup.alpha = 0f;
    }

    private Button CreateMenuButton(Transform parent, string name, string label,
        Vector2 anchorPos, Vector2 size, Color bgColor, int fontSize)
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
            btnImg.type = Image.Type.Sliced;
        }

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        colors.fadeDuration = 0.1f;
        btn.colors = colors;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(btnObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
        labelText.fontSize = fontSize;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.color = Color.white;
        labelText.fontStyle = FontStyle.Bold;
        labelText.raycastTarget = false; // Disable raycast target on text!

        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        labelShadow.effectDistance = new Vector2(3f, -3f);

        return btn;
    }

    private void SpawnSandParticles()
    {
        int count = 30;
        sandParticles = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            GameObject p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "SandParticle_" + i;
            Object.Destroy(p.GetComponent<Collider>());

            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.9f, 0.8f, 0.5f, Random.Range(0.2f, 0.5f));
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            p.GetComponent<Renderer>().material = mat;

            float scale = Random.Range(0.02f, 0.06f);
            p.transform.localScale = new Vector3(scale, scale, scale);

            p.transform.position = new Vector3(
                Random.Range(-15f, 15f),
                Random.Range(-2f, 8f),
                Random.Range(5f, 15f)
            );

            sandParticles[i] = p;
        }
    }

    private void AnimateParticles()
    {
        if (sandParticles == null) return;
        for (int i = 0; i < sandParticles.Length; i++)
        {
            if (sandParticles[i] == null) continue;
            Transform t = sandParticles[i].transform;
            float speed = 0.5f + (i % 5) * 0.3f;
            float wobble = Mathf.Sin(Time.time * (1f + i * 0.1f)) * 0.02f;
            t.position += new Vector3(speed * Time.deltaTime, wobble, 0f);
            t.Rotate(Vector3.one * (20f + i * 5f) * Time.deltaTime);
            if (t.position.x > 18f) t.position = new Vector3(-18f, Random.Range(-2f, 8f), t.position.z);
        }
    }

    private IEnumerator AnimateMenuEntry()
    {
        if (titleRect != null) titleRect.localScale = Vector3.zero;
        if (playBtnRect != null) playBtnRect.localScale = Vector3.zero;

        yield return new WaitForSeconds(0.3f);
        float elapsed = 0f;
        while (elapsed < 0.8f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.8f;
            float scale = t < 1f ? 1f - Mathf.Pow(2f, -10f * t) * Mathf.Cos(t * Mathf.PI * 3f) : 1f;
            if (titleRect != null) titleRect.localScale = Vector3.one * Mathf.Max(0, scale);
            yield return null;
        }
        
        yield return new WaitForSeconds(0.2f);
        elapsed = 0f;
        while (elapsed < 0.5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.5f;
            float scale = t * t * (3f - 2f * t);
            if (playBtnRect != null) playBtnRect.localScale = Vector3.one * scale;
            yield return null;
        }
    }

    private void AnimateTitle()
    {
        if (titleText == null || titleRect == null) return;
        titlePulseTime += Time.deltaTime;
        float pulse = 1f + Mathf.Sin(titlePulseTime * 1.5f) * 0.03f;
        titleRect.localScale = Vector3.one * pulse;
    }

    private void AnimatePlayButton()
    {
        if (playBtnImage == null || playBtnRect == null) return;
        playButtonPulseTime += Time.deltaTime;
        float pulse = 1f + Mathf.Sin(playButtonPulseTime * 2.5f) * 0.05f;
        playBtnRect.localScale = Vector3.one * pulse;
        float glow = (Mathf.Sin(playButtonPulseTime * 3f) + 1f) * 0.5f;
        playBtnImage.color = Color.Lerp(playBtnBaseColor, new Color(1f, 0.7f, 0.2f, 1f), glow * 0.3f);
    }

    private void OnPlayClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        
        // Hide Main Menu UI
        if (titleRect != null) titleRect.gameObject.SetActive(false);
        if (playBtnRect != null) playBtnRect.gameObject.SetActive(false);
        if (quitButton != null) quitButton.gameObject.SetActive(false);
        if (totalCoinsText != null) totalCoinsText.gameObject.SetActive(false);

        // Hide sand particles
        if (sandParticles != null)
        {
            foreach (var p in sandParticles) if (p != null) p.SetActive(false);
        }

        // Start Cutscene
        CutsceneController cutscene = FindAnyObjectByType<CutsceneController>();
        if (cutscene != null)
        {
            cutscene.StartCutscene();
        }
        else
        {
            Debug.LogError("No CutsceneController found in MainMenu! Loading scene directly.");
            SceneManager.LoadScene("SampleScene");
        }
    }

    private void OnQuitClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public IEnumerator ShowCutsceneTextAnimated(string text, float duration)
    {
        if (cutsceneTextGroup == null) yield break;
        cutsceneText.text = text;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cutsceneTextGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            
            float scale = Mathf.Lerp(0.8f, 1.1f, elapsed / duration);
            cutsceneTextObj.transform.localScale = Vector3.one * scale;
            
            yield return null;
        }
        cutsceneTextGroup.alpha = 1f;
    }

    public IEnumerator HideCutsceneTextAnimated(float duration)
    {
        if (cutsceneTextGroup == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            cutsceneTextGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            
            float scale = Mathf.Lerp(1.1f, 1.2f, elapsed / duration);
            cutsceneTextObj.transform.localScale = Vector3.one * scale;

            yield return null;
        }
        cutsceneTextGroup.alpha = 0f;
    }
}
