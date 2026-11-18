using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip startMusic;
    [SerializeField] private SfxEntry[] sfx;
    [SerializeField] private int voiceCount = 8;
    [SerializeField] private float fadeTime = 1.5f;

    private AudioSource otherMusic;
    private AudioSource[] voices;
    private int nextVoice;
    private float fade = 1f;
    private readonly Dictionary<SfxType, SfxEntry> entries = new Dictionary<SfxType, SfxEntry>();
    private readonly Dictionary<SfxType, float> lastPlayed = new Dictionary<SfxType, float>();

    public AudioClip CurrentMusic
    {
        get { return musicSource.clip; }
    }

    public float MasterVolume
    {
        get { return PlayerPrefs.GetFloat("MasterVolume", 1f); }
        set
        {
            Store("MasterVolume", value);
            ApplyVolumes();
        }
    }

    public float MusicVolume
    {
        get { return PlayerPrefs.GetFloat("MusicVolume", 0.7f); }
        set
        {
            Store("MusicVolume", value);
            ApplyVolumes();
        }
    }

    public float SfxVolume
    {
        get { return PlayerPrefs.GetFloat("SfxVolume", 1f); }
        set { Store("SfxVolume", value); }
    }

    public bool MusicOn
    {
        get { return PlayerPrefs.GetInt("MusicOn", 1) == 1; }
        set
        {
            PlayerPrefs.SetInt("MusicOn", value ? 1 : 0);
            ApplyVolumes();
        }
    }

    private void Store(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        Instance = this;
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }
        otherMusic = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        otherMusic.loop = true;
        musicSource.playOnAwake = false;
        otherMusic.playOnAwake = false;
        voices = new AudioSource[voiceCount];
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
        foreach (SfxEntry entry in sfx)
        {
            entries[entry.type] = entry;
        }
        ApplyVolumes();
    }

    private void OnEnable()
    {
        GameEvents.Sfx += PlaySfx;
        GameEvents.PlayerDamaged += OnPlayerDamaged;
        GameEvents.BossEnraged += OnBossEnraged;
        GameEvents.LevelCompleted += OnLevelCompleted;
        GameEvents.GameOver += OnGameOver;
        GameEvents.Victory += OnVictory;
    }

    private void OnDisable()
    {
        GameEvents.Sfx -= PlaySfx;
        GameEvents.PlayerDamaged -= OnPlayerDamaged;
        GameEvents.BossEnraged -= OnBossEnraged;
        GameEvents.LevelCompleted -= OnLevelCompleted;
        GameEvents.GameOver -= OnGameOver;
        GameEvents.Victory -= OnVictory;
    }

    private void Start()
    {
        PlayMusic(startMusic);
    }

    private void Update()
    {
        if (fade < 1f)
        {
            fade = Mathf.Min(1f, fade + Time.unscaledDeltaTime / fadeTime);
        }
        ApplyVolumes();
        if (fade >= 1f && otherMusic.isPlaying)
        {
            otherMusic.Stop();
        }
    }

    private void ApplyVolumes()
    {
        AudioListener.volume = MasterVolume;
        musicSource.volume = MusicVolume * fade;
        otherMusic.volume = MusicVolume * (1f - fade);
        musicSource.mute = !MusicOn;
        otherMusic.mute = !MusicOn;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource.clip == clip)
        {
            return;
        }
        AudioSource old = musicSource;
        musicSource = otherMusic;
        otherMusic = old;
        musicSource.clip = clip;
        musicSource.Play();
        fade = otherMusic.isPlaying ? 0f : 1f;
        ApplyVolumes();
    }

    public void PlaySfx(SfxType type)
    {
        if (!entries.TryGetValue(type, out SfxEntry entry) || entry.clips.Length == 0)
        {
            return;
        }
        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(type, out float last) && now - last < entry.cooldown)
        {
            return;
        }
        if (Random.value > entry.chance || (entry.maxOverlap > 0 && CountPlaying(entry) >= entry.maxOverlap))
        {
            return;
        }
        lastPlayed[type] = now;
        AudioSource voice = voices[nextVoice];
        nextVoice = (nextVoice + 1) % voices.Length;
        voice.clip = entry.clips[Random.Range(0, entry.clips.Length)];
        voice.volume = entry.volume * SfxVolume;
        voice.pitch = Random.Range(entry.pitchMin, entry.pitchMax);
        voice.Play();
    }

    private int CountPlaying(SfxEntry entry)
    {
        int count = 0;
        foreach (AudioSource voice in voices)
        {
            if (voice.isPlaying && System.Array.IndexOf(entry.clips, voice.clip) >= 0)
            {
                count++;
            }
        }
        return count;
    }

    private void OnPlayerDamaged()
    {
        PlaySfx(SfxType.PlayerHit);
    }

    private void OnBossEnraged()
    {
        PlaySfx(SfxType.BossRoar);
    }

    private void OnLevelCompleted(int level)
    {
        PlaySfx(SfxType.LevelComplete);
    }

    private void OnGameOver()
    {
        PlaySfx(SfxType.GameOver);
    }

    private void OnVictory()
    {
        PlaySfx(SfxType.Victory);
    }
}
