using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalSceneLoader : MonoBehaviour
{
    [Header("Scene")]
    [Tooltip("Nom exact de la scène à charger (doit être dans Build Settings)")]
    public string sceneName;

    [Header("Player detection")]
    [Tooltip("Tag du joueur qui déclenche le portail (ex: Player)")]
    public string playerTag = "Player";

    [Header("Animation (optionnel)")]
    [Tooltip("Animator du portail (anim ouverture / swirl / etc.)")]
    public Animator portalAnimator;
    [Tooltip("Trigger Animator à jouer quand on entre")]
    public string enterTriggerName = "Enter";

    [Header("FX (optionnel)")]
    [Tooltip("FX au niveau du portail au moment de l'entrée")]
    public GameObject portalFxPrefab;
    [Tooltip("FX sur le joueur au moment de l'entrée")]
    public GameObject playerFxPrefab;

    [Header("Fade (optionnel mais recommandé)")]
    [Tooltip("CanvasGroup d'un écran noir (0=transparent, 1=noir)")]
    public CanvasGroup fadeCanvas;
    public float fadeOutDuration = 0.35f;
    public float fadeInDuration = 0.35f;

    [Header("Timing")]
    [Tooltip("Petit délai avant de lancer le load (laisse le temps à l'anim/FX de démarrer)")]
    public float preLoadDelay = 0.25f;

    [Tooltip("Si vrai: on attend un peu en noir avant de fade-in (look plus ciné)")]
    public float blackHoldDuration = 0.05f;

    bool isLoading;

    void Reset()
    {
        // Pour éviter les erreurs classiques :
        // - Le portail doit avoir un Collider en "Is Trigger"
        // - Le joueur doit avoir un Rigidbody ou CharacterController (en général oui)
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isLoading) return;
        if (!other.CompareTag(playerTag)) return;

        isLoading = true;
        StartCoroutine(LoadRoutine(other.transform));
    }

    IEnumerator LoadRoutine(Transform player)
    {
        // 1) Anim portail
        if (portalAnimator != null && !string.IsNullOrEmpty(enterTriggerName))
            portalAnimator.SetTrigger(enterTriggerName);

        // 2) FX
        GameObject fxPortal = SpawnFx(portalFxPrefab, transform.position, transform.rotation, null);
        GameObject fxPlayer = SpawnFx(playerFxPrefab, player.position, Quaternion.identity, player);

        // 3) Fade out
        if (fadeCanvas != null)
        {
            yield return FadeCanvas(fadeCanvas, 0f, 1f, fadeOutDuration);
            if (blackHoldDuration > 0f) yield return new WaitForSeconds(blackHoldDuration);
        }

        // 4) Petit délai optionnel avant le load
        if (preLoadDelay > 0f)
            yield return new WaitForSeconds(preLoadDelay);

        // 5) Chargement async
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning($"{name}: sceneName est vide.");
            isLoading = false;
            yield break;
        }

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        op.allowSceneActivation = true;

        while (!op.isDone)
            yield return null;

        // Note: à partir d'ici, on est dans la nouvelle scène.
        // Si ton fadeCanvas n'est PAS en DontDestroyOnLoad, il sera détruit => fade-in impossible.
        // Solution: mettre le fadeCanvas sur un objet "FadeController" en DontDestroyOnLoad (voir plus bas).
        // On tente quand même le fade-in si l'objet existe encore.

        // 6) Fade in
        if (fadeCanvas != null)
            yield return FadeCanvas(fadeCanvas, 1f, 0f, fadeInDuration);

        // 7) Cleanup (dans le cas où certains fx survivent)
        if (fxPortal) Destroy(fxPortal);
        if (fxPlayer) Destroy(fxPlayer);

        isLoading = false;
    }

    GameObject SpawnFx(GameObject prefab, Vector3 pos, Quaternion rot, Transform parent)
    {
        if (!prefab) return null;
        return Instantiate(prefab, pos, rot, parent);
    }

    IEnumerator FadeCanvas(CanvasGroup cg, float from, float to, float duration)
    {
        cg.alpha = from;
        cg.blocksRaycasts = true;

        if (duration <= 0f)
        {
            cg.alpha = to;
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // fade même si timescale change
            cg.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        cg.alpha = to;
        cg.blocksRaycasts = (to > 0.001f);
    }
}
