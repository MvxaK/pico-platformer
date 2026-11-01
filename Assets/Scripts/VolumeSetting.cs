using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    public Slider volumeSlider;

    void Start()
    {
        if (BackgroundMusic.Instance != null && volumeSlider != null)
        {
            volumeSlider.value = BackgroundMusic.Instance.GetVolume();
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        if (BackgroundMusic.Instance != null)
            BackgroundMusic.Instance.ChangeVolume(value);
        
    }
}