using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Idle,
        Running,
        Finished
    }

    [Header("Managers")]
    [SerializeField] private CanetteManager canetteManager;
    [SerializeField] private TargetsManager targetsManager;

    [Header("Teleport")]
    [SerializeField] private Transform tpStandDeDance;
    [SerializeField] private Transform playerRig;
    [SerializeField] private TeleportManager teleportManager;

    [Header("Game")]
    [SerializeField] private float gameDurationSeconds = 120f;
    [SerializeField] private bool startOnPlay = false;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = false;

    [Header("Hotkeys")]
    [SerializeField] private bool enableHotkeys = true;
    [SerializeField] private string sampleSceneName = "SampleScene 1";
    [SerializeField] private string secretRoomSceneName = "SecretRoom";

    [Header("Ending")]
    [SerializeField] private EndingController endingController;

    [Header("Scene Timer")]
    [SerializeField] private bool autoStartOnSampleScene = true;

    private GameState state = GameState.Idle;
    private float remainingSeconds;

    private int canetteScore;
    private int targetTotalHits;
    private int computedTargetHits;
    private bool useManagerTotalHits;
    private bool loggedMissingRig;
    private bool loggedMissingStand;
    private bool loggedMissingCanetteManager;
    private bool loggedMissingTargetsManager;
    private bool loggedMissingTeleportManager;
    private bool loggedMissingEndingController;

    private readonly Dictionary<TargetHitCounter, int> targetHitCache = new();

    public GameState State => state;
    public int CanetteScore => canetteScore;
    public int TargetTotalHits => targetTotalHits;
    public int CombinedScore => canetteScore + targetTotalHits;
    public float RemainingSeconds => remainingSeconds;
    public string TimeFormatted => FormatTime(remainingSeconds);

    private const string PlayerRigName = "[BuildingBlock] Camera Rig";
    private const string TpStandName = "TP_StandDeDance";

    void Awake()
    {
        ResolveReferences();
        remainingSeconds = Mathf.Max(0f, gameDurationSeconds);
    }

    void Start()
    {
        SyncScoresFromManagers();

        if (startOnPlay)
        {
            StartGame();
        }

        TryAutoStartForScene(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        ResolveReferences();
        SubscribeEvents();
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SceneManager.activeSceneChanged += HandleActiveSceneChanged;
    }

    void OnDisable()
    {
        UnsubscribeEvents();
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
    }

    void Update()
    {
        HandleHotkeys();

        if (state != GameState.Running) return;

        remainingSeconds -= Time.deltaTime;
        if (remainingSeconds <= 0f)
        {
            remainingSeconds = 0f;
            FinishGame();
        }
    }

    [ContextMenu("Start Game")]
    public void StartGame()
    {
        if (!IsSampleScene(SceneManager.GetActiveScene().name))
        {
            if (enableDebugLogs)
            {
                Debug.Log($"[GameManager] StartGame ignored: not in '{sampleSceneName}'.", this);
            }
            return;
        }

        if (state == GameState.Running) return;

        remainingSeconds = Mathf.Max(0f, gameDurationSeconds);
        state = GameState.Running;

        if (enableDebugLogs)
        {
            Debug.Log($"[GameManager] StartGame => duration={gameDurationSeconds:F1}s", this);
        }
    }

    [ContextMenu("Reset Game")]
    public void ResetGame()
    {
        ResetGame(false);
    }

    [ContextMenu("Reset Game + Scores")]
    public void ResetGameAndScores()
    {
        ResetGame(true);
    }

    public void ResetGame(bool resetScores = false)
    {
        state = GameState.Idle;
        remainingSeconds = Mathf.Max(0f, gameDurationSeconds);

        if (resetScores)
        {
            if (canetteManager != null) canetteManager.ResetScore();
            if (targetsManager != null) targetsManager.ResetAll();

            canetteScore = 0;
            targetTotalHits = 0;
            computedTargetHits = 0;
            targetHitCache.Clear();
            useManagerTotalHits = false;
        }
        else
        {
            SyncScoresFromManagers();
        }

        if (enableDebugLogs)
        {
            Debug.Log($"[GameManager] ResetGame => resetScores={resetScores}", this);
        }
    }

    public float GetRemainingTime()
    {
        return remainingSeconds;
    }

    [ContextMenu("End Game")]
    public void End()
    {
        if (state == GameState.Finished) return;

        state = GameState.Finished;

        if (endingController == null)
        {
            endingController = FindObjectOfType<EndingController>(true);
        }

        if (endingController != null)
        {
            endingController.StartEnding();
        }
        else if (!loggedMissingEndingController)
        {
            loggedMissingEndingController = true;
            Debug.LogWarning("[GameManager] EndingController not found.", this);
        }

        if (enableDebugLogs)
        {
            Debug.Log("[GameManager] End => EndingController started.", this);
        }
    }

    private void FinishGame()
    {
        if (state == GameState.Finished) return;

        End();

        bool teleported = false;
        if (teleportManager == null)
        {
            teleportManager = FindObjectOfType<TeleportManager>(true);
        }

        if (teleportManager != null)
        {
            teleported = teleportManager.TeleportToStandDeDance();
        }
        else if (!loggedMissingTeleportManager)
        {
            loggedMissingTeleportManager = true;
            Debug.LogWarning("[GameManager] TeleportManager not found.", this);
        }

        if (!teleported)
        {
            TeleportRigToStand();
        }

        Debug.Log($"[GameManager] Time up! Teleporting rig to {TpStandName}. Final score: {CombinedScore}", this);
    }

    private void SubscribeEvents()
    {
        if (canetteManager != null)
        {
            canetteManager.OnScoreChanged += HandleCanetteScoreChanged;
        }

        if (targetsManager != null)
        {
            targetsManager.OnTargetHit += HandleTargetHit;
        }
    }

    private void UnsubscribeEvents()
    {
        if (canetteManager != null)
        {
            canetteManager.OnScoreChanged -= HandleCanetteScoreChanged;
        }

        if (targetsManager != null)
        {
            targetsManager.OnTargetHit -= HandleTargetHit;
        }
    }

    private void HandleCanetteScoreChanged(int score, int total)
    {
        canetteScore = score;
    }

    private void HandleTargetHit(TargetHitCounter target, int newCount)
    {
        if (target == null) return;

        if (!targetHitCache.TryGetValue(target, out int previous))
        {
            previous = 0;
        }

        targetHitCache[target] = newCount;
        computedTargetHits += (newCount - previous);
        if (computedTargetHits < 0) computedTargetHits = 0;

        if (targetsManager != null)
        {
            if (!useManagerTotalHits && targetsManager.TotalHits > 0)
            {
                useManagerTotalHits = true;
            }

            if (useManagerTotalHits)
            {
                targetTotalHits = targetsManager.TotalHits;
                return;
            }
        }

        targetTotalHits = computedTargetHits;
    }

    private void SyncScoresFromManagers()
    {
        if (canetteManager == null)
        {
            canetteManager = FindObjectOfType<CanetteManager>(true);
        }

        if (targetsManager == null)
        {
            targetsManager = TargetsManager.Instance;
            if (targetsManager == null)
            {
                targetsManager = FindObjectOfType<TargetsManager>(true);
            }
        }

        if (canetteManager != null)
        {
            canetteScore = canetteManager.Score;
        }

        if (targetsManager != null)
        {
            targetTotalHits = targetsManager.TotalHits;
            useManagerTotalHits = targetsManager.TotalHits > 0;
        }
    }

    private void HandleHotkeys()
    {
        if (!enableHotkeys) return;

        if (Input.GetKeyDown(KeyCode.F1))
        {
            HardResetAndLoadSecretRoom();
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {
            LoadSceneByName(sampleSceneName, "F2");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            End();
        }
    }

    private void HardResetAndLoadSecretRoom()
    {
        ResolveReferences();

        ResetGame(true);

        if (canetteManager != null)
        {
            canetteManager.HardReset();
        }

        LoadSceneByName(secretRoomSceneName, "F1");
    }

    [ContextMenu("Restart Game (Secret Room)")]
    public void RestartToSecretRoom()
    {
        ResolveReferences();

        ResetGame(true);

        if (canetteManager != null)
        {
            canetteManager.HardReset();
        }

        LoadSceneByName(secretRoomSceneName, "Restart");
    }

    private void LoadSceneByName(string sceneName, string source)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogWarning($"[GameManager] Hotkey {source} ignored: scene name is empty.", this);
            return;
        }

        if (enableDebugLogs)
        {
            Debug.Log($"[GameManager] Hotkey {source} => load scene '{sceneName}'", this);
        }

        SceneManager.LoadScene(sceneName);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryAutoStartForScene(scene.name);
    }

    private void HandleActiveSceneChanged(Scene previous, Scene next)
    {
        if (!IsSampleScene(next.name))
        {
            if (state == GameState.Running)
            {
                state = GameState.Idle;
                remainingSeconds = Mathf.Max(0f, gameDurationSeconds);

                if (enableDebugLogs)
                {
                    Debug.Log($"[GameManager] Left '{sampleSceneName}' => timer stopped.", this);
                }
            }
        }
    }

    private void TryAutoStartForScene(string sceneName)
    {
        if (!autoStartOnSampleScene) return;
        if (!IsSampleScene(sceneName)) return;

        StartGame();
    }

    private bool IsSampleScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName) || string.IsNullOrWhiteSpace(sampleSceneName))
        {
            return false;
        }

        return string.Equals(sceneName, sampleSceneName, StringComparison.OrdinalIgnoreCase);
    }

    private void ResolveReferences()
    {
        if (playerRig == null)
        {
            GameObject rigObject = GameObject.Find(PlayerRigName);
            if (rigObject != null)
            {
                playerRig = rigObject.transform;
            }
        }

        if (tpStandDeDance == null)
        {
            GameObject stand = GameObject.Find(TpStandName);
            if (stand != null)
            {
                tpStandDeDance = stand.transform;
            }
        }

        if (canetteManager == null)
        {
            canetteManager = FindObjectOfType<CanetteManager>(true);
        }

        if (targetsManager == null)
        {
            targetsManager = TargetsManager.Instance;
            if (targetsManager == null)
            {
                targetsManager = FindObjectOfType<TargetsManager>(true);
            }
        }

        if (teleportManager == null)
        {
            teleportManager = FindObjectOfType<TeleportManager>(true);
        }

        if (endingController == null)
        {
            endingController = FindObjectOfType<EndingController>(true);
        }

        if (playerRig == null && !loggedMissingRig)
        {
            loggedMissingRig = true;
            Debug.LogWarning($"[GameManager] playerRig not set and '{PlayerRigName}' not found.", this);
        }

        if (tpStandDeDance == null && !loggedMissingStand)
        {
            loggedMissingStand = true;
            Debug.LogWarning($"[GameManager] tpStandDeDance not set and '{TpStandName}' not found.", this);
        }

        if (canetteManager == null && !loggedMissingCanetteManager)
        {
            loggedMissingCanetteManager = true;
            Debug.LogWarning("[GameManager] CanetteManager not found.", this);
        }

        if (targetsManager == null && !loggedMissingTargetsManager)
        {
            loggedMissingTargetsManager = true;
            Debug.LogWarning("[GameManager] TargetsManager not found.", this);
        }

        if (teleportManager == null && !loggedMissingTeleportManager)
        {
            loggedMissingTeleportManager = true;
            Debug.LogWarning("[GameManager] TeleportManager not found.", this);
        }

        if (endingController == null && !loggedMissingEndingController)
        {
            loggedMissingEndingController = true;
            Debug.LogWarning("[GameManager] EndingController not found.", this);
        }
    }

    private bool TeleportRigToStand()
    {
        if (playerRig == null || tpStandDeDance == null)
        {
            Debug.LogWarning("[GameManager] Teleport failed: missing playerRig or tpStandDeDance.", this);
            return false;
        }

        Vector3 targetPosition = tpStandDeDance.position;
        Quaternion targetRotation = tpStandDeDance.rotation;

        CharacterController controller = playerRig.GetComponent<CharacterController>();
        bool controllerWasEnabled = false;
        if (controller != null)
        {
            controllerWasEnabled = controller.enabled;
            controller.enabled = false;
        }

        Rigidbody rigBody = playerRig.GetComponent<Rigidbody>();
        if (rigBody != null)
        {
            rigBody.linearVelocity = Vector3.zero;
            rigBody.angularVelocity = Vector3.zero;

            if (!rigBody.isKinematic)
            {
                rigBody.MovePosition(targetPosition);
                rigBody.MoveRotation(targetRotation);
            }
            else
            {
                playerRig.SetPositionAndRotation(targetPosition, targetRotation);
            }

            rigBody.linearVelocity = Vector3.zero;
            rigBody.angularVelocity = Vector3.zero;
        }
        else
        {
            playerRig.SetPositionAndRotation(targetPosition, targetRotation);
        }

        if (controller != null && controllerWasEnabled)
        {
            controller.enabled = true;
        }

        return true;
    }

    private string FormatTime(float seconds)
    {
        int clamped = Mathf.Max(0, Mathf.CeilToInt(seconds));
        int minutes = clamped / 60;
        int secs = clamped % 60;
        return $"{minutes:00}:{secs:00}";
    }
}
