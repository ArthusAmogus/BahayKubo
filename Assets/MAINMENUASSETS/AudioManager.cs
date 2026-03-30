using UnityEngine;
using UnityEngine.UI;

public class MainMenu_AudioManager : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;
    public AudioSource bgmSource;
    public AudioSource buttonSFXSource;
    public GameObject muteMusicImage; // Image to deactivate/activate for music mute
    public GameObject muteSFXImage; // Image to deactivate/activate for SFX mute

    void Start()
    {
        // Add listeners to sliders to trigger the volume change events
        musicSlider.onValueChanged.AddListener(delegate { OnMusicVolumeChanged(); });
        sfxSlider.onValueChanged.AddListener(delegate { OnSFXVolumeChanged(); });

        // Initialize the volume and mute status
        OnMusicVolumeChanged();
        OnSFXVolumeChanged();
    }

    void OnMusicVolumeChanged()
    {
        // Set the background music volume to the slider value
        bgmSource.volume = musicSlider.value;

        // Check if the music is muted (volume is 0)
        if (musicSlider.value == 0)
        {
            muteMusicImage.SetActive(false); // Deactivate image when muted
        }
        else
        {
            muteMusicImage.SetActive(true); // Activate image when not muted
        }
    }

    void OnSFXVolumeChanged()
    {
        // Set the button SFX volume to the slider value
        buttonSFXSource.volume = sfxSlider.value;

        // Check if the SFX is muted (volume is 0)
        if (sfxSlider.value == 0)
        {
            muteSFXImage.SetActive(false); // Deactivate image when muted
        }
        else
        {
            muteSFXImage.SetActive(true); // Activate image when not muted
        }
    }
}
