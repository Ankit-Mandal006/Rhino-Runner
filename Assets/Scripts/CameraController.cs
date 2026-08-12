using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(gameObject); 
            return; 
        }
        Instance = this;
        
        impulseSource = GetComponent<CinemachineImpulseSource>();
        if (impulseSource == null)
        {
            impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
            
            // Generate a simple impulse signal
            var signal = ScriptableObject.CreateInstance<NoiseSettings>();
            // Just use a default if we don't have a complex one setup
            impulseSource.ImpulseDefinition.RawSignal = signal;
            impulseSource.ImpulseDefinition.AmplitudeGain = 2f;
            impulseSource.ImpulseDefinition.FrequencyGain = 2f;
            impulseSource.ImpulseDefinition.TimeEnvelope.DecayTime = 0.5f;
        }
    }

    /// <summary>
    /// Trigger a camera shake effect using Cinemachine Impulse.
    /// </summary>
    public void ShakeCamera()
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulse();
        }
    }
}
