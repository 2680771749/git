using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    public Slider resolutionSlider;
    public Slider volumeSlider;

    private void Start()
    {
        resolutionSlider.onValueChanged.AddListener(OnResolutionChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void OnResolutionChanged(float value)
    {
        // Adjust resolution based on slider value
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }
}