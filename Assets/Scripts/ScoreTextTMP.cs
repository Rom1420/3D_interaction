using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class ScoreTextTMP : MonoBehaviour
{
    public enum ScoreSource
    {
        Combined,
        Canette,
        Targets
    }

    [SerializeField] private GameManager gameManager;
    [SerializeField] private ScoreSource scoreSource = ScoreSource.Combined;
    [SerializeField] private string prefix = "Score: ";
    [SerializeField] private string missingManagerText = "Score: --";

    private TMP_Text label;
    private int lastScore = int.MinValue;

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
        int current = GetScore();
        if (!force && current == lastScore) return;
        lastScore = current;

        if (string.IsNullOrEmpty(prefix))
        {
            label.text = current.ToString();
        }
        else
        {
            label.text = $"{prefix}{current}";
        }
    }

    private int GetScore()
    {
        if (gameManager == null) return 0;

        switch (scoreSource)
        {
            case ScoreSource.Canette:
                return gameManager.CanetteScore;
            case ScoreSource.Targets:
                return gameManager.TargetTotalHits;
            default:
                return gameManager.CombinedScore;
        }
    }

    private void ResolveManager()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>(true);
        }
    }
}
