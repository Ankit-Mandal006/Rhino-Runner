using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM Tracks")]
    public AudioClip mainMenuBGM;
    public AudioClip game1BGM;
    public AudioClip game2BGM;

    [Header("SFX Tracks")]
    public AudioClip jumpSFX;
    public AudioClip coinSFX;
    public AudioClip hitSFX;
    public AudioClip clickSFX;
    public AudioClip vastegunaSFX;

    private AudioSource bgmSource1;
    private AudioSource bgmSource2;
    private bool isUsingSource1 = true;

    private List<AudioSource> sfxPool = new List<AudioSource>();
    private int sfxPoolSize = 5;
    
    private Coroutine bgmRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Setup AudioSources
        bgmSource1 = gameObject.AddComponent<AudioSource>();
        bgmSource2 = gameObject.AddComponent<AudioSource>();
        
        bgmSource1.loop = true;
        bgmSource2.loop = true;
        bgmSource1.playOnAwake = false;
        bgmSource2.playOnAwake = false;

        for (int i = 0; i < sfxPoolSize; i++)
        {
            AudioSource sfx = gameObject.AddComponent<AudioSource>();
            sfx.playOnAwake = false;
            sfxPool.Add(sfx);
        }
    }

    private void Start()
    {
        PlayMainMenuBGM();
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }
    }
    
    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.MainMenu)
        {
            PlayMainMenuBGM();
        }
        else if (state == GameManager.GameState.Playing)
        {
            PlayGameBGM();
        }
    }

    // ========================
    // BGM
    // ========================

    public void PlayMainMenuBGM()
    {
        if (bgmRoutine != null) StopCoroutine(bgmRoutine);
        CrossfadeBGM(mainMenuBGM, true);
    }

    public void PlayGameBGM()
    {
        if (bgmRoutine != null) StopCoroutine(bgmRoutine);
        bgmRoutine = StartCoroutine(GameBGMLoop());
    }

    private IEnumerator GameBGMLoop()
    {
        // Crossfade to Game 1
        CrossfadeBGM(game1BGM, false);
        
        while (true)
        {
            AudioSource activeSource = isUsingSource1 ? bgmSource1 : bgmSource2;
            
            // Wait until the current track is almost finished (1 second left)
            while (activeSource.isPlaying && activeSource.clip != null && 
                   activeSource.clip.length - activeSource.time > 1.0f)
            {
                yield return null;
            }

            // Crossfade to the next track
            AudioClip nextClip = activeSource.clip == game1BGM ? game2BGM : game1BGM;
            CrossfadeBGM(nextClip, false);
            
            // Short delay to allow crossfade to start
            yield return new WaitForSeconds(1.5f);
        }
    }

    private void CrossfadeBGM(AudioClip nextClip, bool loop)
    {
        AudioSource activeSource = isUsingSource1 ? bgmSource1 : bgmSource2;
        AudioSource newSource = isUsingSource1 ? bgmSource2 : bgmSource1;

        if (activeSource.clip == nextClip && activeSource.isPlaying) return;

        isUsingSource1 = !isUsingSource1;
        StartCoroutine(FadeOut(activeSource, 1f));
        
        newSource.clip = nextClip;
        newSource.loop = loop;
        newSource.volume = 0f;
        newSource.Play();
        StartCoroutine(FadeIn(newSource, 1f, 0.5f)); // Max volume 0.5 for BGM
    }

    private IEnumerator FadeOut(AudioSource source, float duration)
    {
        float startVolume = source.volume;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }
        source.Stop();
        source.volume = startVolume;
    }

    private IEnumerator FadeIn(AudioSource source, float duration, float targetVolume)
    {
        float elapsed = 0f;
        source.volume = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            source.volume = Mathf.Lerp(0f, targetVolume, elapsed / duration);
            yield return null;
        }
        source.volume = targetVolume;
    }

    // ========================
    // SFX
    // ========================

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        AudioSource source = GetAvailableSFXSource();
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }

    public void PlayJump() => PlaySFX(jumpSFX, 0.7f);
    public void PlayCoin() => PlaySFX(coinSFX, 0.6f);
    public void PlayHit() => PlaySFX(hitSFX, 0.9f);
    public void PlayClick() => PlaySFX(clickSFX, 0.8f);
    public void PlayVasteguna() => PlaySFX(vastegunaSFX, 1f);

    private AudioSource GetAvailableSFXSource()
    {
        foreach (var sfx in sfxPool)
        {
            if (!sfx.isPlaying)
                return sfx;
        }
        // If all are playing, just override the first one
        return sfxPool[0];
    }
}
