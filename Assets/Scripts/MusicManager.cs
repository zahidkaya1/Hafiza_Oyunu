using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [Header("Music")]
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        GameSettings.LoadSettings();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        ApplyMusicSetting();
    }

    private void Start()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void ApplyMusicSetting()
    {
        if (musicSource == null) return;

        musicSource.volume = GameSettings.MusicVolume;
    }
}