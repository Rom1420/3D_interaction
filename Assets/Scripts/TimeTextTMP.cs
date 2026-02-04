using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class TimeTextTMP : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private string prefix = "";
    [SerializeField] private string missingManagerText = "00:00";

    private TMP_Text label;
    private string lastText;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        if (label == null)
        {
            label = GetComponent<TMP_Text>();
        }

        ResolveManager();
        Refresh(true);
    }

    void Update()
    {
        if (gameManager == null)
        {
            ResolveManager();
            if (gameManager == null)
            {
                label.text = missingManagerText;
                return;
            }
        }

        Refresh(false);
    }

    private void Refresh(bool force)
    {
        string timeValue = gameManager != null ? gameManager.TimeFormatted : missingManagerText;
        string text = string.IsNullOrEmpty(prefix) ? timeValue : $"{prefix}{timeValue}";

        if (!force && text == lastText) return;
        lastText = text;
        label.text = text;
    }

    private void ResolveManager()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>(true);
        }
    }
}
