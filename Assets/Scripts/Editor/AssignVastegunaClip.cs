using UnityEditor;
using UnityEngine;

public class AssignVastegunaClip
{
    [MenuItem("Tools/Rhino Runner/Assign Vasteguna SFX")]
    public static void Assign()
    {
        // Find AudioManager in scene
        AudioManager audioManager = Object.FindAnyObjectByType<AudioManager>();
        if (audioManager == null)
        {
            Debug.LogWarning("AudioManager not found in current scene. Please open the Main Menu scene and try again.");
            return;
        }

        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/vaste-gana-hoiyeinnn_Kff1pwkE.mp3");
        if (clip == null)
        {
            Debug.LogError("Vasteguna audio file not found at Assets/vaste-gana-hoiyeinnn_Kff1pwkE.mp3");
            return;
        }

        audioManager.vastegunaSFX = clip;
        EditorUtility.SetDirty(audioManager);
        UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes();
        Debug.Log("Vasteguna SFX assigned and scene saved!");
    }
}
