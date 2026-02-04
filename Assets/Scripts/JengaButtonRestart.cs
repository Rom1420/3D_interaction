using UnityEngine;

public class JengaButtonRestart : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private GameManager gameManager;

    [Header("Restart Options")]
    [SerializeField] private bool resetScoresOnRestart = false;
    [SerializeField] private bool startGameAfterReset = true;
    [SerializeField] private float restartCooldownSeconds = 0.5f;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = false;

    private float lastRestartTime = -999f;
    private bool loggedMissingManager;

    void Awake()
    {
        ResolveManager();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (enableDebugLogs)
        {
            string otherName = collision != null && collision.collider != null ? collision.collider.name : "Unknown";
            Debug.Log($"[JengaButtonRestart] Collision enter with {otherName}.", this);
        }
        TryRestart("collision");
    }

    void OnTriggerEnter(Collider other)
    {
        if (enableDebugLogs)
        {
            string otherName = other != null ? other.name : "Unknown";
            Debug.Log($"[JengaButtonRestart] Trigger enter with {otherName}.", this);
        }
        TryRestart("trigger");
    }

    private void TryRestart(string source)
    {
        if (Time.time - lastRestartTime < restartCooldownSeconds) return;

        ResolveManager();
        if (gameManager == null)
        {
            if (!loggedMissingManager)
            {
                loggedMissingManager = true;
                Debug.LogWarning("[JengaButtonRestart] GameManager not found.", this);
            }
            return;
        }

        lastRestartTime = Time.time;
        gameManager.RestartToSecretRoom();

        if (enableDebugLogs)
        {
            Debug.Log($"[JengaButtonRestart] Restarted via {source} => SecretRoom", this);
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
