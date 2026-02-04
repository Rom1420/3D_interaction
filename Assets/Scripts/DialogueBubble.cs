using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueBubble : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text openingLaneText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Timings")]
    [SerializeField] private float fadeInDuration = 0.35f;
    [SerializeField] private float holdDuration = 2.0f;
    [SerializeField] private float fadeOutDuration = 0.35f;

    [Header("Default line")]
    [TextArea]
    [SerializeField] private string defaultLine = "Hmm... Et si j'allais à la fête foraine";

    private Coroutine _routine;

    private void Awake()
    {
        // Auto-find TMP (openingLane) if not assigned
        if (openingLaneText == null)
        {
            // cherche dans les enfants
            openingLaneText = GetComponentInChildren<TMP_Text>(true);
        }

        // CanvasGroup for fading
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // Start hidden (optional)
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void Start()
    {
        // Auto play at start
        Play(defaultLine);
    }

    public void Play(string message)
    {
        if (openingLaneText != null)
            openingLaneText.text = message;

        if (_routine != null) StopCoroutine(_routine);
        _routine = StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        yield return FadeTo(1f, fadeInDuration);
        yield return new WaitForSeconds(holdDuration);
        yield return FadeTo(0f, fadeOutDuration);
    }

    private IEnumerator FadeTo(float target, float duration)
    {
        float start = canvasGroup.alpha;

        if (duration <= 0f)
        {
            canvasGroup.alpha = target;
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            canvasGroup.alpha = Mathf.Lerp(start, target, k);
            yield return null;
        }

        canvasGroup.alpha = target;
    }
    
}
