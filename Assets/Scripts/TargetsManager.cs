using System;
using System.Collections.Generic;
using UnityEngine;

public class TargetsManager : MonoBehaviour
{
    public static TargetsManager Instance { get; private set; }

    [Header("Counts")]
    [SerializeField] private bool trackTotalHits = true;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = false;
    [SerializeField] private bool enableDebugResetKey = false;
    [SerializeField] private KeyCode debugResetKey = KeyCode.R;

    public event Action<TargetHitCounter, int> OnTargetHit;

    private readonly Dictionary<TargetHitCounter, int> hitCounts = new Dictionary<TargetHitCounter, int>();
    private int totalHits;

    public int TotalHits => totalHits;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (enableDebugLogs)
            {
                Debug.LogWarning("[TargetsManager] Duplicate instance, disabling this one.", this);
            }
            enabled = false;
            return;
        }

        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (!enableDebugResetKey) return;
        if (Input.GetKeyDown(debugResetKey))
        {
            ResetAll();
        }
    }

    public void Register(TargetHitCounter target)
    {
        if (target == null) return;

        if (!hitCounts.ContainsKey(target))
        {
            hitCounts.Add(target, 0);
            if (enableDebugLogs)
            {
                Debug.Log($"[TargetsManager] Register {target.DisplayName}", target);
            }
        }
    }

    public void Unregister(TargetHitCounter target)
    {
        if (target == null) return;

        if (hitCounts.Remove(target))
        {
            if (enableDebugLogs)
            {
                Debug.Log($"[TargetsManager] Unregister {target.DisplayName}", target);
            }
        }
    }

    public int AddHit(TargetHitCounter target, int amount = 1)
    {
        if (target == null || amount <= 0) return 0;

        if (!hitCounts.TryGetValue(target, out int current))
        {
            hitCounts[target] = 0;
            current = 0;
        }

        int newCount = current + amount;
        hitCounts[target] = newCount;

        if (trackTotalHits) totalHits += amount;

        OnTargetHit?.Invoke(target, newCount);

        if (enableDebugLogs)
        {
            Debug.Log($"[TargetsManager] {target.DisplayName} hit => count = {newCount}", target);
        }

        return newCount;
    }

    public int GetHits(TargetHitCounter target)
    {
        if (target == null) return 0;
        return hitCounts.TryGetValue(target, out int current) ? current : 0;
    }

    public void ResetAll()
    {
        var keys = new List<TargetHitCounter>(hitCounts.Keys);
        for (int i = 0; i < keys.Count; i++)
        {
            hitCounts[keys[i]] = 0;
            OnTargetHit?.Invoke(keys[i], 0);
        }

        if (trackTotalHits) totalHits = 0;

        if (enableDebugLogs)
        {
            Debug.Log("[TargetsManager] ResetAll", this);
        }
    }

    public void ResetTarget(TargetHitCounter target)
    {
        if (target == null) return;

        if (hitCounts.ContainsKey(target))
        {
            hitCounts[target] = 0;
            OnTargetHit?.Invoke(target, 0);

            if (enableDebugLogs)
            {
                Debug.Log($"[TargetsManager] ResetTarget {target.DisplayName}", target);
            }
        }
    }

    [ContextMenu("Reset All")]
    private void ContextMenuResetAll()
    {
        ResetAll();
    }
}
