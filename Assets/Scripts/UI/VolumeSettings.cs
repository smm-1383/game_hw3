using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        masterSlider.onValueChanged.AddListener(SetMaster);
        musicSlider.onValueChanged.AddListener(SetMusic);
        sfxSlider.onValueChanged.AddListener(SetSfx);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Refresh()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
        {
            return;
        }
        masterSlider.SetValueWithoutNotify(audio.MasterVolume);
        musicSlider.SetValueWithoutNotify(audio.MusicVolume);
        sfxSlider.SetValueWithoutNotify(audio.SfxVolume);
    }

    private void SetMaster(float value)
    {
        AudioManager.Instance.MasterVolume = value;
    }

    private void SetMusic(float value)
    {
        AudioManager.Instance.MusicVolume = value;
    }

    private void SetSfx(float value)
    {
        AudioManager.Instance.SfxVolume = value;
        GameEvents.Sfx?.Invoke(SfxType.Fire);
    }
}
