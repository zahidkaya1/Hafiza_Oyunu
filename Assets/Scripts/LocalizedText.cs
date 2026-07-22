using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;

    private TMP_Text tmpText;
    private Text legacyText;

    public string Key
    {
        get => key;
        set
        {
            key = value;
            RefreshText();
        }
    }

    private void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
        legacyText = GetComponent<Text>();
    }

    private void Start()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged += RefreshText;
        }

        RefreshText();
    }

    private void OnEnable()
    {
        RefreshText();
    }

    private void OnDestroy()
    {
        if (LanguageManager.Instance != null)
        {
            LanguageManager.Instance.OnLanguageChanged -= RefreshText;
        }
    }

    public void RefreshText()
    {
        if (string.IsNullOrEmpty(key) || LanguageManager.Instance == null)
        {
            return;
        }

        string translatedText = LanguageManager.Instance.GetText(key);

        if (string.IsNullOrEmpty(translatedText))
        {
            return;
        }

        if (tmpText != null)
        {
            tmpText.text = translatedText;
        }

        if (legacyText != null)
        {
            legacyText.text = translatedText;
        }
    }

    public void SetKey(string newKey)
    {
        key = newKey;
        RefreshText();
    }
}