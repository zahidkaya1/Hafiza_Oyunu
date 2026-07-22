using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonClickSoundManager : MonoBehaviour
{
    public static ButtonClickSoundManager Instance;

    [Header("Button / Toggle Click Sound")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        RegisterUIElements();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RegisterUIElements();
    }

    private void RegisterUIElements()
    {
        RegisterButtons();
        RegisterToggles();
    }

    private void RegisterButtons()
    {
        Button[] buttons = FindObjectsByType<Button>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Button button in buttons)
        {
            button.onClick.RemoveListener(PlayClickSound);
            button.onClick.AddListener(PlayClickSound);
        }
    }

    private void RegisterToggles()
    {
        Toggle[] toggles = FindObjectsByType<Toggle>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Toggle toggle in toggles)
        {
            toggle.onValueChanged.RemoveListener(PlayToggleSound);
            toggle.onValueChanged.AddListener(PlayToggleSound);
        }
    }

    private void PlayToggleSound(bool isOn)
    {
        PlayClickSound();
    }

    private void PlayClickSound()
    {
        if (audioSource == null) return;
        if (clickSound == null) return;

        audioSource.PlayOneShot(clickSound, GameSettings.SfxVolume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}