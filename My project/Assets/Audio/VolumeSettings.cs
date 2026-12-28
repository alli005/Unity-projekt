using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider volumeSlider;

    void Start()
    {
      
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);


        volumeSlider.value = savedVolume;


        volumeSlider.onValueChanged.AddListener(SetVolume);

        SetVolume(savedVolume);
    }

    public void SetVolume(float volume)
    {
        float volumeDB = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;

        mixer.SetFloat("MasterVolume", volumeDB);

        // Save volume
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }
}