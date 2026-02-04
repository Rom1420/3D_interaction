using UnityEngine;

public class TargetHitCounter : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private string targetId;

    [Header("Hit Cooldown")]
    [SerializeField] private float hitCooldown = 0.05f;

    [Header("Manager")]
    [SerializeField] private TargetsManager managerOverride;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = false;

    private float lastHitTime = -999f;
    private int cachedHitCount;
    private bool loggedMissingManager;

    public string TargetId => string.IsNullOrEmpty(targetId) ? gameObject.name : targetId;

    public string DisplayName
    {
        get
        {
            if (!string.IsNullOrEmpty(targetId)) return targetId;
            return $"{gameObject.name}#{GetInstanceID()}";
        }
    }

    public int HitCount
    {
        get
        {
            TargetsManager mgr = ResolveManager(false);
            if (mgr == null) return cachedHitCount;
            return mgr.GetHits(this);
        }
    }

    void Awake()
    {
        ResolveManager(true);
    }

    void OnEnable()
    {
        TargetsManager mgr = ResolveManager(true);
        if (mgr != null)
        {
            mgr.Register(this);
            cachedHitCount = mgr.GetHits(this);
        }
    }

    void OnDisable()
    {
        ResolveManager(false)?.Unregister(this);
    }

    public bool NotifyHit(int amount = 1)
    {
        if (amount <= 0) return false;

        if (hitCooldown > 0f && Time.time - lastHitTime < hitCooldown)
        {
            return false;
        }

        lastHitTime = Time.time;

        TargetsManager mgr = ResolveManager(true);
        if (mgr == null) return false;

        cachedHitCount = mgr.AddHit(this, amount);

        if (enableDebugLogs)
        {
            Debug.Log($"[TargetHitCounter] {DisplayName} NotifyHit => {cachedHitCount}", this);
        }

        return true;
    }

    private TargetsManager ResolveManager(bool allowLog)
    {
        TargetsManager mgr = managerOverride != null ? managerOverride : TargetsManager.Instance;
        if (mgr == null && allowLog && enableDebugLogs && !loggedMissingManager)
        {
            loggedMissingManager = true;
            Debug.LogWarning("[TargetHitCounter] No TargetsManager found in scene.", this);
        }
        return mgr;
    }
}
