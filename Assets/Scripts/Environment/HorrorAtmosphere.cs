using UnityEngine;

public class HorrorAtmosphere : MonoBehaviour
{
    [SerializeField] private Color fogColor = Color.gray;
    [SerializeField] private float fogDensity = 0.035f;
    [SerializeField] private AudioSource birds;
    [SerializeField] private AudioSource river;
    [SerializeField] private Light flashlight;

    public void ApplyFog()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
    }

    public void SilenceBirds() 
    { 
        if (birds != null) { birds.Stop(); }
    }

    public void SilenceRiver()
    {
        if (river != null) { river.Stop(); }
    }

    public void ToggleFlashlight()
    {
        if (flashlight != null)
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}