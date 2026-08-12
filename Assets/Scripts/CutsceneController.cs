using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// Controls the opening cutscene sequence in the Main Menu using Cinemachine priorities.
/// </summary>
public class CutsceneController : MonoBehaviour
{
    [Header("Cinemachine Cameras")]
    public CinemachineCamera cmOrbit;
    public CinemachineCamera cmFaceZoom;

    [Header("Timing")]
    public float initialDelay = 0.5f;
    public float orbitDuration = 4f;
    public float orbitToZoomPause = 0.5f;
    public float zoomDuration = 2f;
    public float textFadeInDuration = 0.8f;
    public float textHoldDuration = 2f;
    public float textFadeOutDuration = 0.5f;
    public float postTextPause = 0.5f;

    private MainMenuController menuController;

    private void Start()
    {
        menuController = FindAnyObjectByType<MainMenuController>();
    }

    public void StartCutscene()
    {
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {
        yield return new WaitForSeconds(initialDelay);

        // Initially Orbit camera has highest priority (set in Editor script)
        if (cmOrbit != null) cmOrbit.Priority = 20;
        if (cmFaceZoom != null) cmFaceZoom.Priority = 10;

        // ===== PHASE 1: Camera orbits around the Rhino =====
        var orbitalFollow = cmOrbit != null ? cmOrbit.GetComponent<CinemachineOrbitalFollow>() : null;
        
        float elapsed = 0f;
        while (elapsed < orbitDuration)
        {
            elapsed += Time.deltaTime;
            if (orbitalFollow != null)
            {
                // Revolve 360 degrees over orbitDuration with ease in/out
                float t = elapsed / orbitDuration;
                float easedT = t * t * (3f - 2f * t);
                orbitalFollow.HorizontalAxis.Value = Mathf.Lerp(0f, 360f, easedT);
            }
            yield return null;
        }
        yield return new WaitForSeconds(orbitToZoomPause);

        // ===== PHASE 2: Camera zooms to Rhino's face =====
        if (cmFaceZoom != null) cmFaceZoom.Priority = 25; // Override Orbit
        yield return new WaitForSeconds(zoomDuration);

        // ===== PHASE 3: "Vasteguna Huiya" text appears + SFX plays =====
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayVasteguna();

        if (menuController != null)
        {
            yield return StartCoroutine(menuController.ShowCutsceneTextAnimated(
                "Vasteguna Huiya",
                textFadeInDuration
            ));
        }

        yield return new WaitForSeconds(textHoldDuration);

        if (menuController != null)
        {
            yield return StartCoroutine(menuController.HideCutsceneTextAnimated(textFadeOutDuration));
        }

        yield return new WaitForSeconds(postTextPause);

        // ===== PHASE 4: Load Game Scene =====
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
        else
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
