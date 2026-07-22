using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;

    private TMP_Text tmpText;
    private Text legacyText;

    private void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
        legacyText = GetComponent<Text>();
    }

    private void OnEnable()
    {
        RefreshText();
    }

    public void RefreshText()
    {
        if (LanguageManager.Instance == null)
        {
            return;
        }

        string translatedText = LanguageManager.Instance.GetText(key);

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