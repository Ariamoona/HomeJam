using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string musicVolumeParameter = "MusicVolume";
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip[] playlist;

    [Header("UI Settings")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Text volumeValueText;
    [SerializeField] private string volumeTextFormat = "{0}%";

    [Header("Playback Settings")]
    [SerializeField] private bool shufflePlaylist = false;
    [SerializeField] private bool loopCurrentTrack = false;
    [SerializeField][Range(0f, 5f)] private float crossfadeDuration = 1f;

    private static MusicManager instance;
    private int currentTrackIndex = 0;
    private bool isCrossfading = false;
    private AudioSource secondaryAudioSource;

    public static MusicManager Instance
    {
        get { return instance; }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            secondaryAudioSource = gameObject.AddComponent<AudioSource>();
            secondaryAudioSource.outputAudioMixerGroup = musicSource.outputAudioMixerGroup;

            InitializeMusic();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadVolumeSettings();

        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void InitializeMusic()
    {
        if (playlist.Length > 0)
        {
            PlayTrack(0);
        }
    }

    void Update()
    {
        if (!musicSource.isPlaying && !isCrossfading && playlist.Length > 0)
        {
            PlayNextTrack();
        }
    }

    public void PlayTrack(int index)
    {
        if (playlist.Length == 0 || index < 0 || index >= playlist.Length)
            return;

        currentTrackIndex = index;

        if (crossfadeDuration > 0 && musicSource.isPlaying)
        {
            StartCoroutine(CrossfadeToTrack(playlist[currentTrackIndex]));
        }
        else
        {
            musicSource.clip = playlist[currentTrackIndex];
            musicSource.loop = loopCurrentTrack;
            musicSource.Play();
        }
    }

    private IEnumerator CrossfadeToTrack(AudioClip newClip)
    {
        isCrossfading = true;

        secondaryAudioSource.clip = newClip;
        secondaryAudioSource.volume = 0;
        secondaryAudioSource.loop = loopCurrentTrack;
        secondaryAudioSource.Play();

        float elapsedTime = 0;
        while (elapsedTime < crossfadeDuration)
        {
            float t = elapsedTime / crossfadeDuration;
            musicSource.volume = Mathf.Lerp(GetCurrentVolume(), 0, t);
            secondaryAudioSource.volume = Mathf.Lerp(0, GetCurrentVolume(), t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        musicSource.Stop();
        musicSource.volume = GetCurrentVolume();

        AudioSource temp = musicSource;
        musicSource = secondaryAudioSource;
        secondaryAudioSource = temp;

        isCrossfading = false;
    }

    public void PlayNextTrack()
    {
        if (playlist.Length == 0) return;

        if (shufflePlaylist)
        {
            int newIndex;
            do
            {
                newIndex = Random.Range(0, playlist.Length);
            } while (playlist.Length > 1 && newIndex == currentTrackIndex);

            PlayTrack(newIndex);
        }
        else
        {
            int nextIndex = (currentTrackIndex + 1) % playlist.Length;
            PlayTrack(nextIndex);
        }
    }

    public void PlayPreviousTrack()
    {
        if (playlist.Length == 0) return;

        int prevIndex = currentTrackIndex - 1;
        if (prevIndex < 0)
            prevIndex = playlist.Length - 1;

        PlayTrack(prevIndex);
    }

    public void SetVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dbVolume = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20;
            audioMixer.SetFloat(musicVolumeParameter, dbVolume);
        }
        else
        {
            musicSource.volume = volume;
        }

        PlayerPrefs.SetFloat("MusicVolume", volume);

        if (volumeValueText != null)
        {
            volumeValueText.text = string.Format(volumeTextFormat, Mathf.RoundToInt(volume * 100));
        }
    }

    private float GetCurrentVolume()
    {
        if (audioMixer != null)
        {
            float dbVolume;
            if (audioMixer.GetFloat(musicVolumeParameter, out dbVolume))
            {
                return Mathf.Pow(10, dbVolume / 20);
            }
        }
        return musicSource.volume;
    }

    private void LoadVolumeSettings()
    {
        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        SetVolume(savedVolume);
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        FindAndSetupVolumeSlider();
    }

    private void FindAndSetupVolumeSlider()
    {
        if (volumeSlider != null) return;

        GameObject sliderObject = GameObject.FindGameObjectWithTag("MusicVolumeSlider");
        if (sliderObject != null)
        {
            volumeSlider = sliderObject.GetComponent<Slider>();
            if (volumeSlider != null)
            {
                volumeSlider.value = GetCurrentVolume();
                volumeSlider.onValueChanged.AddListener(SetVolume);
            }
        }
    }

    public void TogglePause()
    {
        if (musicSource.isPlaying)
            musicSource.Pause();
        else
            musicSource.UnPause();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    void OnDestroy()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}